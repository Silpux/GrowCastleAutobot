using gca.Classes;
using gca.Script;
using gca.Structs;
using System.IO;
using System.Windows;
using System.Windows.Media;
using static gca.Classes.Utils;

namespace gca
{
    public partial class Autobot
    {
        private const int SCREENS_COUNT = 24;
        private const int WHOLE_PATH_TIME = 2000;

        private int frameWait;

        private DateTime lastScreenTime;
        private int currentFrameWait;

        private int captchaAnswer;

        private void CheckDllErrors(int returnValue)
        {
            if (returnValue == -1)
            {
                Log.F($"Didn't call gca_captcha_solver.dll");
                OnFailed?.Invoke("gca_captcha_solver.dll is missing or cannot be called. Should be in core folder");
                Halt();
            }
            else if (returnValue == 20)
            {
                Log.F($"For some reason couldn't get current directory path");
                OnFailed?.Invoke("For some reason couldn't get current directory path. Try removing spaces and cyrillic symbols from path to core folder");
                Halt();
            }

        }

        private void InitCaptchaParams()
        {
            Log.C("Init captcha parameters");
            frameWait = (int)((float)WHOLE_PATH_TIME / (SCREENS_COUNT - 1));
            lastScreenTime = DateTime.MinValue;
            currentFrameWait = 0;
            captchaAnswer = -1;
        }

        private void SolveCaptcha(bool testMode = false)
        {

            if (!CaptchaOnScreen())
            {
                Log.E($"{nameof(SolveCaptcha)} called without captcha on screen");
                return;
            }

            freezeDetectionEnabled = false;
            if (dungeonFarmGlobal)
            {
                dungeonFarm = true;
                makeReplays = false;
                OnSwitchFromReplaysToDungeons?.Invoke();
            }

            int failCounter = 0;
            bool finished = false;
            DateTime startSolvingTime = DateTime.Now;

            int restarts = 0;

            Log.C("Captcha solving start");

            while (!finished && failCounter < 4)
            {

                bool foundCrystal = false;
                solvingCaptcha = true;

                while (!foundCrystal && !finished)
                {
                    Wait(50);

                    G();

                    currentScreen = Colormode(5, currentScreen);

                    if (P(744, 447) == Col(95, 223, 255))
                    {
                        foundCrystal = true;
                    }
                    else
                    {

                        if (!CheckSky())
                        {

                            Log.E("couldn't find crystal on captcha. Restart");

                            if (testMode)
                            {
                                return;
                            }

                            ScreenshotError(screenshotCaptchaErrors, Cst.SCREENSHOT_CAPTCHA_ERRORS_PATH);

                            if(restarts >= 1)
                            {
                                Log.E("couldn't find crystal on captcha 2 times in a row. Will Stop after restart");
                                Restart();
                                Halt();
                            }

                            restarts++;
                            Log.E(restarts + " restarts");
                            Restart();
                            Replay();

                        }
                        else
                        {
                            Log.E("Got in captcha solve block and didn't find crystal");
                            finished = true;
                        }
                    }

                }

                if (foundCrystal)
                {

                    G();

                    while (P(618, 706) == Col(219, 219, 219))
                    {
                        Log.W("wait for captcha timer");
                        Wait(1000);
                        G();
                    }

                    InitCaptchaParams();

                    Log.C("start click");
                    DateTime startClick = DateTime.Now;

                    RCI(1002, 671, 1123, 731);

                    int screenCounter = 0;

                    List<Bitmap> captchaScreens = new List<Bitmap>(SCREENS_COUNT);

                    // captcha block coords whole window: 504, 204, 972, 672

                    int captchaBlockX1 = 504 - Cst.RENDER_DEFAULT_SHIFT_X + (captureInnerWindow ? 0 : ldRenderShiftX);
                    int captchaBlockY1 = 204 - Cst.RENDER_DEFAULT_SHIFT_Y + (captureInnerWindow ? 0 : ldRenderShiftY);
                    int captchaBlockX2 = 972 - Cst.RENDER_DEFAULT_SHIFT_X + (captureInnerWindow ? 0 : ldRenderShiftX);
                    int captchaBlockY2 = 672 - Cst.RENDER_DEFAULT_SHIFT_Y + (captureInnerWindow ? 0 : ldRenderShiftY);

                    while (screenCounter < SCREENS_COUNT - 1)
                    {
                        lastScreenTime = DateTime.Now;

                        //Getscreen(captchaBlockX1, captchaBlockY1, captchaBlockX2, captchaBlockY2);
                        G();
                        captchaScreens.Add(CropBitmap(currentScreen, captchaBlockX1, captchaBlockY1, captchaBlockX2, captchaBlockY2));
                        currentFrameWait = (lastScreenTime - DateTime.Now + TimeSpan.FromMilliseconds(frameWait)).Milliseconds;

                        if (currentFrameWait > 0)
                        {
                            Wait(currentFrameWait);
                        }

                        screenCounter++;

                    }

                    G();
                    captchaScreens.Add(CropBitmap(currentScreen, captchaBlockX1, captchaBlockY1, captchaBlockX2, captchaBlockY2));

                    Log.C("Saved screenshots");

                    byte[] imageBytes = BitmapsToByteArray(captchaScreens, out int count, out int w, out int h, out int channels);

                    Log.C("execute gca_captcha_solver.dll");

                    int returnedValue = -1;
                    double ratio0_1 = -1;
                    int trackedNumber = -1;

                    DateTime solvingStart = DateTime.Now;
                    try
                    {
                        returnedValue = execute(imageBytes, w, h, channels, count, captchaSaveScreenshotsAlways, false, out trackedNumber, out captchaAnswer, out ratio0_1, 0);
                    }
                    catch (Exception e) when (e is not OperationCanceledException)
                    {
                        Log.F($"Error occurred while executing gca_captcha_solver.dll: {e.Message}");
                        OnFailed?.Invoke("Error occurred while solving captcha: \n" + e.Message);
                        Halt();
                    }
                    TimeSpan timeSolving = DateTime.Now - solvingStart;

                    CheckDllErrors(returnedValue);

                    Log.C("returnedValue: " + returnedValue);
                    Log.C("solving time: " + timeSolving);

                    Log.C("answer: " + captchaAnswer);
                    Log.C("0-1 ratio: " + ratio0_1.ToString("P2", System.Globalization.CultureInfo.InvariantCulture));
                    Log.C("Time solving: " + timeSolving);

                    // wait to make sure that all boxes are clickable
                    if (DateTime.Now - startClick < TimeSpan.FromSeconds(4))
                    {
                        Wait((startClick - DateTime.Now + TimeSpan.FromSeconds(4)).Milliseconds);
                    }

                    int additionalWait = rand.Next(500, 1500);
                    Log.C($"Will wait another {additionalWait}ms.");
                    Wait(additionalWait);

                    Action<Bounds> clickAction = testMode ? RandomMoveInNoBackground : RCI;

                    if(captchaAnswer >= 0 && captchaAnswer <= 7)
                    {
                        clickAction(Cst.CaptchaBoxesBounds[captchaAnswer]);
                    }
                    else
                    {
                        Log.E("Wrong captcha answer");
                    }

                    if (testMode)
                    {
                        return;
                    }

                    Wait(500);
                    G();

                    TimeSpan totalSolvingTime = DateTime.Now - startSolvingTime;

                    bool solved = false;

                    if (P(1122, 372) == Col(98, 87, 73))
                    {

                        _ = LogCaptchaFailed();
                        failCounter++;
                        Log.E("Fail " + failCounter);

                        LC(790, 714);

                        if (captchaSaveFailedScreenshots)
                        {

                            Log.W("execute gca_captcha_solver.dll (FAIL mode)");

                            DateTime failModeSolvingStart = DateTime.Now;
                            try
                            {
                                returnedValue = execute(imageBytes, w, h, channels, count, captchaSaveScreenshotsAlways, true, out trackedNumber, out captchaAnswer, out ratio0_1, 0);
                            }
                            catch (Exception e) when (e is not OperationCanceledException)
                            {
                                Log.F($"Error occurred while executing gca_captcha_solver.dll in fail mode: {e.Message}");
                                OnFailed?.Invoke("Error occurred while solving captcha in fail mode: \n" + e.Message);
                                Halt();
                            }
                            timeSolving = DateTime.Now - failModeSolvingStart;

                            CheckDllErrors(returnedValue);
                            string durationSolving = timeSolving.ToString("hh\\:mm\\:ss\\.fffffff");

                            Log.C($"Saved screens of failed captcha in {durationSolving}");

                            Wait(200);

                        }

                    }
                    else
                    {
                        TotalCaptchasSolved++;
                        Settings.Default.CaptchasSolved = TotalCaptchasSolved;
                        Settings.Default.Save();
                        _ = LogCaptchaSolved();
                        solved = true;
                        solvingCaptcha = false;

                        Log.C($"Catpcha solved in {totalSolvingTime}");

                        finished = true;

                        lastReplayTime = DateTime.Now;

                        if (restarts > 0 && dungeonFarm && dungeonToFarm.IsDungeon())
                        {
                            Log.C($"Exit green dragon");

                            if (WaitUntilDeferred(() => HasPausePanel(), StepBack, Cst.MAX_WAIT_FOR_PAUSE_ON_STEPPING_BACK, Cst.STEP_BACK_FOR_PAUSE_WAIT))
                            {
                                RCI(Cst.PausePanelExitButtonBounds);
                                Wait(300);
                            }
                            else
                            {
                                Log.E($"Couldn't exit green dragon");
                            }
                        }

                    }

                    string solvedStateString = solved ? "+" : "-";
                    string startTimeString = startSolvingTime.ToString("dd.MM.yyyy HH:mm:ss.fff");
                    string solvingTimeString = totalSolvingTime.ToString("hh\\:mm\\:ss\\.fffffff");
                    string trackedAndAnswer = $"{trackedNumber} => {captchaAnswer}";
                    string ratioString = $"Ratio: {ratio0_1.ToString("P5", System.Globalization.CultureInfo.InvariantCulture)}";
                    string restartsString = solved ? restarts > 0 ? $" Restarts: {restarts}" : string.Empty : string.Empty;

                    string captchaLogEntry = $"[{solvedStateString}] [{startTimeString}] [{solvingTimeString}] [{trackedAndAnswer}] {ratioString}{restartsString}\n";

                    File.AppendAllText(Cst.CAPTCHA_LOG_FILE_PATH, captchaLogEntry);

                    G();

                }
            }

            freezeDetectionEnabled = true;

            if(failCounter >= 4)
            {
                Log.F("Script couldn't solve captcha in 4 attempts");
                StopScript();
            }


        }

    }
}
