using gca.Classes;
using gca.Classes.SettingsScripts;
using gca.Enums;
using gca.Script;
using gca.Structs;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using static gca.Classes.Utils;

namespace gca
{
    public partial class Autobot
    {

        public bool CheckSky(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            return AreColorsSimilar(P(282, 35), Cst.SkyColor, 2);
        }

        public bool CheckGCMenu(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            return P(1406, 157) == Cst.CastleUpgradeColor;
        }

        public bool CheckEmptyGame(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            return CheckGCMenu() && AreColorsSimilar(P(92, 131), Cst.SkyColor,2);
        }

        public bool CaptchaOnScreen(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            return P(351, 146) == Col(98, 87, 73) &&
            P(1112, 147) == Col(98, 87, 73) &&
            P(342, 249) == Col(98, 87, 73) &&
            P(1148, 291) == Col(98, 87, 73) &&
            P(329, 347) == Col(98, 87, 73) &&
            P(327, 419) == Col(98, 87, 73) &&
            P(1147, 403) == Col(98, 87, 73) &&
            P(1144, 494) == Col(98, 87, 73) &&
            P(1147, 619) == Col(98, 87, 73);
        }

        public bool QuitBattle()
        {
            Log.I($"{nameof(QuitBattle)}");
            if (!CheckGCMenu() && !IsInTown(false))
            {
                WaitUntilDeferred(() => HasPausePanel(), StepBack, 3100, 500);
                if (HasPausePanel())
                {
                    RCI(796, 480, 1039, 543);
                    Wait(500);
                    return true;
                }
                else
                {
                    Log.E($"{nameof(QuitBattle)} couldn't pause game");
                    return false;
                }
            }
            else
            {
                Log.E($"{nameof(QuitBattle)} called in wrong place");
                return false;
            }
        }

        public bool IsPopupOnScreen(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            return P(784, 701) == Col(98, 87, 73) &&
            P(783, 715) == Col(35, 33, 30) &&
            P(780, 734) == Col(98, 87, 73) &&
            P(802, 717) == Col(98, 87, 73);
        }
        public bool IsPopupOnCurrentScreen()
        {
            return P(784, 701) == Col(98, 87, 73) &&
            P(783, 715) == Col(35, 33, 30) &&
            P(780, 734) == Col(98, 87, 73) &&
            P(802, 717) == Col(98, 87, 73);
        }

        public void ClosePopup()
        {
            if (IsPopupOnScreen())
            {
                Log.I("Close popup");
                RCI(774, 703, 793, 725);
                Wait(700);
            }
        }

        public bool IsAdForCoinsOnScreen(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            return P(679, 781) == Col(242, 190, 35) &&
            P(688, 765) == Col(47, 37, 31) &&
            P(687, 792) == Col(47, 37, 31) &&
            P(710, 760) == Col(242, 190, 35);
        }

        public bool IsInShop(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            return P(84, 185) == Col(98, 87, 73) &&
            P(82, 232) == Col(98, 87, 73) &&
            P(76, 255) == Col(75, 62, 52) &&
            P(1386, 222) == Col(98, 87, 73) &&
            P(1420, 138) == Col(98, 87, 73) &&
            P(1420, 154) == Col(35, 33, 30) &&
            P(1435, 154) == Col(98, 87, 73);
        }

        /// <summary>
        /// check if is in shop and quit
        /// </summary>
        /// <param name="updateScreen"></param>
        public void CheckShop(bool updateScreen = true)
        {
            if (IsInShop(updateScreen))
            {
                WaitUntilDeferred(() => CheckGCMenu(), StepBack, 3100, 500);
            }
        }

        public bool IsInDungeonList(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            return P(528, 424) == Col(69, 58, 48) &&
            P(55, 552) == Col(69, 58, 48) &&
            P(1412, 428) == Col(69, 58, 48) &&
            P(1392, 639) == Col(69, 58, 48) &&
            P(62, 179) == Col(78, 64, 50);
        }
        public bool IsDungeonOpen(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            return P(969, 770) == Col(51, 44, 37) &&
            P(1037, 724) == Cst.GET_BUTTON_COLOR &&
            P(1140, 728) == Col(242, 190, 35) &&
            P(1165, 137) == Col(35, 33, 30);
        }

        public bool IsInStartABPanel(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            return P(474, 261) == Col(98, 87, 73) &&
            P(986, 274) == Col(98, 87, 73) &&
            P(473, 330) == Col(75, 62, 52) &&
            P(613, 269) == Cst.White &&
            P(659, 448) == Col(239, 209, 104) &&
            P(829, 466) == Col(242, 190, 35) &&
            P(832, 508) == Col(235, 170, 23);
        }
        public void CloseAdForCoins()
        {
            if (IsAdForCoinsOnScreen())
            {
                Log.I($"Closing ad for coins");
                RCI(803, 694, 827, 720);
                Wait(500);
            }
        }

        public TimeSpan GetCurrentBattleLength()
        {
            if (!solvingCaptcha)
            {
                return DateTime.Now - lastReplayTime;
            }
            return TimeSpan.Zero;
        }

        public void ShowBattleLength()
        {
            Log.I($"Battle length: {GetCurrentBattleLength():hh\\:mm\\:ss\\.fffffff}");
        }
        public bool CheckWindowState()
        {
            (int x, int y, int width, int height) = GetWindowInfo(hwnd);

            if ((x == -32000 && y == -32000) || width != requiredWidth || height != requiredHeight)
            {
                if (x == -32000 && y == -32000)
                {
                    Log.X($"Was minimized");
                }
                else
                {
                    Log.X($"Had wrong size: W: {width} ({width - requiredWidth:+0;-0;0}), H: {height} ({height - requiredHeight:+0;-0;0})");
                }
                Log.X($"Fix window state");
                Utils.SetDefaultWindowState(hwnd, DisplayInfo.X, DisplayInfo.Y, requiredWidth, requiredHeight);
                Wait(100);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Check -> Wait -> action
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="actionBetweenChecks"></param>
        /// <param name="timeoutMs"></param>
        /// <param name="checkInterval"></param>
        /// <returns></returns>
        public bool WaitUntil(Func<bool> condition, Action actionBetweenChecks, int timeoutMs, int checkInterval)
        {
            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                if (condition()) return true;
                Wait(checkInterval);
                actionBetweenChecks();
            }
            return false;
        }

        /// <summary>
        /// action -> wait -> check
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="actionBetweenChecks"></param>
        /// <param name="timeoutMs"></param>
        /// <param name="checkInterval"></param>
        /// <returns></returns>
        public bool WaitUntilDeferred(Func<bool> condition, Action actionBetweenChecks, int timeoutMs, int checkInterval)
        {
            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                actionBetweenChecks();
                Wait(checkInterval);
                if (condition()) return true;
            }
            return false;
        }

        public void CollectMimic()
        {
            if (mimicOpened || dungeonFarm || !(P(810, 93) == Cst.Black))
            {
                return;
            }
            Log.I("Mimic check");
            currentScreen = Colormode(4, currentScreen);
            if (PixelIn(Cst.MimicBounds, Cst.White, out var ret))
            {
                double mimic_randomizer = new Random().NextDouble() * 100.0;
                if (mimic_randomizer <= mimicCollectPercent)
                {
                    Log.I("Collect mimic");
                    RCI(ret.Item1, ret.Item2, ret.Item1 + 10, ret.Item2 + 10);
                }
                else
                {
                    Log.M("Ignore mimic");
                }
            }
            mimicOpened = true;
        }

        public bool HasExitAfterBattlePanel(bool updateScreen = true)
        {
            return HasPausePanel(updateScreen) &&
            P(575, 620) == Col(167, 118, 59) &&
            P(955, 616) == Col(167, 118, 59) &&
            P(574, 669) == Col(120, 85, 43) &&
            P(963, 669) == Col(120, 85, 43);
        }

        public bool HasPausePanel(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }

            return P(470, 378) == Col(97, 86, 73) &&
            P(504, 483) == Col(167, 118, 59) &&
            P(690, 480) == Col(167, 118, 59) &&
            P(516, 540) == Col(120, 85, 43) &&
            P(693, 538) == Col(120, 85, 43) &&
            P(784, 481) == Cst.GET_BUTTON_COLOR &&
            P(1024, 536) == Col(235, 170, 23) &&
            P(869, 486) == Col(242, 190, 35);

        }

        public bool IsInBattle(bool updateScreen = true)
        {
            return CheckSky(updateScreen) && !CheckGCMenu(false);
        }

        public bool IsMidWave(bool updateScreen = true)
        {
            return IsInBattle(updateScreen) && P(Cst.WaveWhitePxlCoords) == Cst.White;
        }

        public void CheckPausePanel(bool updateScreen = true)
        {

            if (HasPausePanel(updateScreen))
            {

                Log.W("pause exit");

                RCI(Cst.PausePanelContinueButtonBounds);
                Wait(100);
                G();
            }

        }

        public bool IsSkipPanelOnScreen(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            return P(502, 413) == Cst.GET_BUTTON_COLOR &&
            P(588, 422) == Col(242, 190, 35) &&
            P(642, 579) == Col(98, 87, 73) &&
            P(921, 584) == Col(98, 87, 73);
        }

        public void CheckSkipPanel(bool updateScreen = true)
        {
            if (IsSkipPanelOnScreen(updateScreen))
            {

                StepBack();
                Log.I("skip exit");
                Wait(200);
                G();

            }
        }

        public bool IsLoseABPanelOnScreen(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            return P(419, 263) == Col(98, 87, 73) &&
            P(1035, 264) == Col(98, 87, 73) &&
            P(1092, 234) == Col(98, 87, 73) &&
            P(421, 557) == Col(98, 87, 73) &&
            P(1071, 551) == Col(98, 87, 73) &&
            P(667, 573) == Cst.GET_BUTTON_COLOR &&
            P(666, 594) == Col(242, 190, 35) &&
            P(664, 624) == Col(235, 170, 23) &&
            P(420, 353) == Col(75, 62, 52) &&
            P(1059, 509) == Col(75, 62, 52);
        }

        /// <summary>
        /// true if lost on AB. Will close before return
        /// </summary>
        /// <returns></returns>
        public bool CheckLoseABPanel(bool updateScreen = true)
        {

            if (IsLoseABPanelOnScreen(updateScreen))
            {

                StepBack();
                Log.X("ab lost window exit");
                Wait(100);
                G();
                return true;
            }
            return false;
        }

        public bool IsHeroPanelOnScreen(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            return P(734, 553) == Col(248, 165, 180) &&
            P(759, 549) == Col(234, 62, 72) &&
            P(882, 550) == Col(234, 62, 72) &&
            P(886, 614) == Col(207, 46, 54) &&
            P(732, 613) == Col(207, 46, 54);
        }
        public void CheckHeroPanel(bool updateScreen = true)
        {

            if (IsHeroPanelOnScreen(updateScreen))
            {
                Log.X("hero quit");
                WaitUntilDeferred(() => CheckGCMenu(), StepBack, 600, 100);
                G();
            }

        }

        public bool IsChooseClassPanelOnScreen(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            return P(1013, 77) == Col(167, 167, 167) &&
            P(989, 92) == Col(98, 87, 73) &&
            P(1130, 97) == Col(167, 167, 167) &&
            P(1176, 117) == Col(98, 87, 73) &&
            P(986, 77) == Col(167, 167, 167) &&
            P(986, 108) == Col(167, 167, 167);
        }

        public void CheckChooseClassPanel(bool updateScreen = true)
        {

            if (IsChooseClassPanelOnScreen(updateScreen))
            {
                Log.X("choose class quit");
                WaitUntilDeferred(() => CheckGCMenu(), StepBack, 600, 100);
                G();
            }

        }

        public bool IsRuneOnScreen(bool updateScreen = true)
        {
            return IsItemOnScreen(updateScreen) && PxlCountEnough(Cst.RuneBounds, Col(14, 200, 248), 100);
        }

        public bool CheckRunePanel(bool updateScreen = true)
        {
            if (!IsRuneOnScreen(updateScreen))
            {
                return false;
            }

            Wait(100);

            // check again, because there could be window animation
            if (!IsRuneOnScreen())
            {
                return false;
            }

            Log.I("rune found");
            Wait(rand.Next(matGetTimeMin, matGetTimeMax));
            G();
            if (screenshotRunes)
            {
                Screenshot(currentScreen, Cst.SCREENSHOT_RUNES_PATH);
            }

            if (PixelIn(Cst.GetButtonBounds, Cst.GET_BUTTON_COLOR, out (int x, int y) ret))
            {
                Wait(rand.Next(matGetTimeMin, matGetTimeMax));
                Log.I("Click GET");
                RCI(ret.x, ret.y, ret.x + 130, ret.y + 60);

                RegisterRune();

                WaitUntil(() => CheckSky(), delegate { }, 500, 5);
                if (countItems[ItemGrade.Rune])
                {
                    itemCount[ItemGrade.Rune]++;
                    collectedItems++;
                }
            }
            else
            {
                Log.E("Couldn't find Get button when collecting rune");
                return false;
            }

            return true;

        }

        public void CheckABExitPanel()
        {

            if (P(788, 506) == Col(216, 51, 59))
            {
                Log.X("ab quit");
                StepBack();
                Wait(200);
                G();
            }

        }

        public void CheckIfInTown(bool updateScreen = true)
        {
            if (IsInTown(updateScreen))
            {
                Log.X("Currently in town. Switch back");
                SwitchTown();
            }
        }

        private readonly HttpClient httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(3)
        };

        public async Task GetLatestVersionAsync()
        {
            try
            {
                string url = Cst.VERSION_FILE_URL + $"?t={DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
                string json = await httpClient.GetStringAsync(url);
                Log.I($"version.json: {json}");

                AppInfo? appInfo =  JsonSerializer.Deserialize<AppInfo>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if(appInfo is not null)
                {

                    string latestVersion = Regex.Match(appInfo.Version, Cst.VERSION_REGEX).Value;

                    if (!string.IsNullOrEmpty(latestVersion))
                    {
                        DateTime myVersionDateTime = DateTime.Parse(AppVersion);
                        DateTime latestVersionDateTime = DateTime.Parse(latestVersion);

                        if(myVersionDateTime < latestVersionDateTime)
                        {
                            OnLatestVersionLabelUpdate?.Invoke(latestVersion);
                        }
                    }
                }
            }
            catch(Exception e)
            {
                Log.E($"Failed to get latest version: {e.Message}");
            }

        }

        public async Task LogLaunch()
        {

            if (!Settings.Default.IsLaunched)
            {
                Settings.Default.IsLaunched = true;
                Settings.Default.StatusEnable = DateTime.Now;
                Settings.Default.Save();
                try
                {
                    var data = new
                    {
                        api_key = Cst.POSTHOG_TOKEN,
                        distinct_id = ID,
                        @event = Cst.POSTHOG_LAUNCH_EVENT,
                        properties = new
                        {
                            app_version = AppVersion,
                            is_repo = IsRepo,
                            wininfo = WinInfo,
                        }
                    };

                    string json = JsonSerializer.Serialize(data);

                    for(int i = 0; i < 3; i++)
                    {
                        try
                        {
                            using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                            using var response = await httpClient.PostAsync(Cst.POSTHOG_URL, content);

                            if (response.IsSuccessStatusCode)
                            {
                                return;
                            }
                        }
                        catch
                        {

                        }

                        if (i < 2)
                        {
                            int delay = i switch
                            {
                                0 => 500,
                                1 => 1500,
                                _ => 0
                            };

                            await Task.Delay(delay);
                        }

                    }

                }
                catch
                {

                }
            }
        }

        public async Task LogRun()
        {
            DateTime lastRunLog = Settings.Default.LastRun;

            if(DateTime.Now - lastRunLog > TimeSpan.FromSeconds(Cst.POSTHOG_RUN_LOG_INTERVAL))
            {
                try
                {
                    var data = new
                    {
                        api_key = Cst.POSTHOG_TOKEN,
                        distinct_id = ID,
                        @event = Cst.POSTHOG_RUN_EVENT,
                        properties = new
                        {
                            app_version = AppVersion,
                            app_running_time = AppRunningTime,
                            is_repo = IsRepo,
                            captchas_solved = TotalCaptchasSolved,
                            wininfo = WinInfo,
                            settings = SettingsString,
                        }
                    };

                    string json = JsonSerializer.Serialize(data);

                    for (int i = 0; i < 3; i++)
                    {

                        try
                        {
                            using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                            using var response = await httpClient.PostAsync(Cst.POSTHOG_URL, content);
                            if (response.IsSuccessStatusCode)
                            {
                                Settings.Default.LastRun = DateTime.Now;
                                Settings.Default.Save();
                                return;
                            }
                        }
                        catch
                        {

                        }

                        if (i < 2)
                        {
                            int delay = i switch
                            {
                                0 => 500,
                                1 => 1500,
                                _ => 0
                            };

                            await Task.Delay(delay);
                        }
                    }


                }
                catch
                {

                }
            }

        }

        public async Task LogStatus(string status)
        {
            try
            {

                var data = new
                {
                    api_key = Cst.POSTHOG_TOKEN,
                    distinct_id = ID,
                    @event = Cst.POSTHOG_STATUS_EVENT,
                    properties = new
                    {
                        app_version = AppVersion,
                        running_time = RunningTime,
                        app_running_time = AppRunningTime,
                        captchas_solved = TotalCaptchasSolved,
                        is_repo = IsRepo,
                        last_input = DateTime.Now - WinAPI.GetLastInputTime(),
                        wininfo = WinInfo,
                        status
                    }
                };

                string json = JsonSerializer.Serialize(data);


                for (int i = 0; i < 3; i++)
                {
                    try
                    {
                        using var content = new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json");

                        using var response = await httpClient.PostAsync(Cst.POSTHOG_URL, content);

                        if (response.IsSuccessStatusCode)
                        {
                            Settings.Default.LastStatusSave = DateTime.Now;
                            Settings.Default.LastStatusTry = DateTime.Now;
                            Settings.Default.Save();
                            return;
                        }
                    }
                    catch
                    {

                    }

                    if (i < 2)
                    {
                        int delay = i switch
                        {
                            0 => 500,
                            1 => 1500,
                            _ => 0
                        };

                        await Task.Delay(delay);
                    }

                }
            }
            catch
            {

            }

        }
        public async Task LogDD(int idx, string dd)
        {
            try
            {

                var data = new
                {
                    api_key = Cst.POSTHOG_TOKEN,
                    distinct_id = ID,
                    @event = $"{Cst.POSTHOG_DD_EVENT}_{idx}",
                    properties = new
                    {
                        app_version = AppVersion,
                        running_time = RunningTime,
                        app_running_time = AppRunningTime,
                        last_input = DateTime.Now - WinAPI.GetLastInputTime(),
                        is_repo = IsRepo,
                        captchas_solved = TotalCaptchasSolved,
                        wininfo = WinInfo,
                        dd
                    }
                };

                string json = JsonSerializer.Serialize(data);

                for (int i = 0; i < 3; i++)
                {
                    try
                    {
                        using var content = new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json");

                        using var response = await httpClient.PostAsync(Cst.POSTHOG_URL, content);

                        if (response.IsSuccessStatusCode)
                        {
                            SetLastDDSave(idx, DateTime.Now);
                            return;
                        }
                    }
                    catch
                    {

                    }

                    if (i < 2)
                    {
                        int delay = i switch
                        {
                            0 => 500,
                            1 => 1500,
                            _ => 0
                        };

                        await Task.Delay(delay);
                    }

                }
            }
            catch
            {

            }

        }

        public async Task LogCaptchaSolved()
        {
            DateTime lastCaptchaSolvedLog = Settings.Default.LastCaptchaSolved;

            if (DateTime.Now - lastCaptchaSolvedLog > TimeSpan.FromSeconds(Cst.POSTHOG_CAPTCHA_SOLVED_LOG_INTERVAL))
            {
                try
                {
                    var data = new
                    {
                        api_key = Cst.POSTHOG_TOKEN,
                        distinct_id = ID,
                        @event = Cst.POSTHOG_CAPTCHA_SOLVED_EVENT,
                        properties = new
                        {
                            app_version = AppVersion,
                            is_repo = IsRepo,
                            running_time = RunningTime,
                            last_input = DateTime.Now - WinAPI.GetLastInputTime(),
                            app_running_time = AppRunningTime,
                            captchas_solved = TotalCaptchasSolved,
                            wininfo = WinInfo,
                            settings = SettingsString
                        }
                    };

                    string json = JsonSerializer.Serialize(data);


                    for (int i = 0; i < 3; i++)
                    {
                        try
                        {

                            using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                            using var response = await httpClient.PostAsync(Cst.POSTHOG_URL, content);

                            if (response.IsSuccessStatusCode)
                            {
                                Settings.Default.LastCaptchaSolved = DateTime.Now;
                                Settings.Default.Save();
                                return;
                            }
                        }
                        catch
                        {

                        }

                        if (i < 2)
                        {
                            int delay = i switch
                            {
                                0 => 500,
                                1 => 1500,
                                _ => 0
                            };

                            await Task.Delay(delay);
                        }

                    }
                }
                catch
                {

                }
            }

        }
        public async Task LogCaptchaFailed()
        {
            DateTime lastCaptchaFailedLog = Settings.Default.LastCaptchaFailed;

            if (DateTime.Now - lastCaptchaFailedLog > TimeSpan.FromSeconds(Cst.POSTHOG_CAPTCHA_FAIL_LOG_INTERVAL))
            {
                try
                {
                    var data = new
                    {
                        api_key = Cst.POSTHOG_TOKEN,
                        distinct_id = ID,
                        @event = Cst.POSTHOG_CAPTCHA_FAILED_EVENT,
                        properties = new
                        {
                            app_version = AppVersion,
                            is_repo = IsRepo,
                            running_time = RunningTime,
                            last_input = DateTime.Now - WinAPI.GetLastInputTime(),
                            app_running_time = AppRunningTime,
                            captchas_solved = TotalCaptchasSolved,
                            wininfo = WinInfo,
                            settings = SettingsString
                        }
                    };

                    string json = JsonSerializer.Serialize(data);

                    for (int i = 0; i < 3; i++)
                    {
                        try
                        {
                            using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                            using var response = await httpClient.PostAsync(Cst.POSTHOG_URL, content);

                            if (response.IsSuccessStatusCode)
                            {
                                Settings.Default.LastCaptchaFailed = DateTime.Now;
                                Settings.Default.Save();
                                return;
                            }
                        }
                        catch
                        {

                        }

                        if (i < 2)
                        {
                            int delay = i switch
                            {
                                0 => 500,
                                1 => 1500,
                                _ => 0
                            };

                            await Task.Delay(delay);
                        }

                    }
                }
                catch
                {

                }
            }

        }
        public ulong RangeMask(int startLeftIndex, int len)
        {
            if (len <= 0) return 0UL;
            if (len >= 64) return ulong.MaxValue;

            int end = startLeftIndex + len - 1;
            int lsbPos = 63 - end;
            ulong ones = (1UL << len) - 1UL;
            return ones << lsbPos;
        }

        public unsafe int CountCrystals(bool lightMode, out bool hasOranges)
        {
            Log.T($"Counting crystals LM: {lightMode}");
            System.Drawing.Color crystalWhiteColor = Cst.LightCrystalColor;
            if (!lightMode)
            {
                crystalWhiteColor = Cst.DimmedCrystalColor;
            }
            const int CRY_RECT_X1 = 288;
            const int CRY_RECT_Y1 = 44;
            const int CRY_RECT_X2 = 464;
            const int CRY_RECT_Y2 = 74;

            int counterx = CRY_RECT_X2;
            int numberLeftMostPixelX = 0;
            int numberRightmostPixelX = -999;

            int crystalsWidth2 = 12;
            int crystalsWidth3 = 18;
            int crystalsWidth4 = 33;
            int crystals_2_width = 13;
            G();

            if (lightMode && PixelIn(CRY_RECT_X1, CRY_RECT_Y1, CRY_RECT_X2, CRY_RECT_Y2, Cst.LightCrystalColor) ||
                !lightMode && !PixelIn(CRY_RECT_X1, CRY_RECT_Y1, CRY_RECT_X2, CRY_RECT_Y2, Cst.LightCrystalColor))
            {
                Rectangle rect = new Rectangle(0, 0, currentScreen.Width, currentScreen.Height);
                BitmapData data = currentScreen.LockBits(rect, ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

                try
                {
                    int stride = data.Stride;
                    IntPtr ptr = data.Scan0;

                    int targetColor = crystalWhiteColor.ToArgb();

                    byte* scan0 = (byte*)ptr;
                    for (int x = CRY_RECT_X2; x >= CRY_RECT_X1; x--)
                    {
                        for (int y = CRY_RECT_Y1; y <= CRY_RECT_Y2; y++)
                        {
                            int pixel = *(int*)(scan0 + y * stride + x * 4);
                            if (pixel != targetColor)
                            {
                                continue;
                            }
                            numberRightmostPixelX = x;

                            if (numberRightmostPixelX > 432)
                            {
                                crystalsWidth2 = 15;
                                crystalsWidth3 = 21;
                                crystalsWidth4 = 38;
                                crystals_2_width = 15;
                                counterx = numberRightmostPixelX - 50;
                                hasOranges = false;
                                Log.T("no oranges");
                            }
                            else
                            {
                                Log.T("has oranges");
                                hasOranges = true;
                                counterx = numberRightmostPixelX - 45;
                            }

                            bool leftFound = false;
                            ulong bits = 0;

                            int left = 1;

                            scan0 = (byte*)ptr;
                            for (x = counterx; x <= numberRightmostPixelX; x++)
                            {
                                for (y = CRY_RECT_Y1; y <= CRY_RECT_Y2; y++)
                                {
                                    pixel = *(int*)(scan0 + y * stride + x * 4);
                                    if (pixel == targetColor)
                                    {
                                        if (!leftFound)
                                        {
                                            numberLeftMostPixelX = x;
                                            leftFound = true;
                                        }
                                        bits |= (ulong)(1L << 63 - left);
                                        break;
                                    }
                                }
                                left++;
                            }

                            int bestStart = -1;
                            int bestLen = 0;

                            int idx = 0;
                            while (idx < 64)
                            {

                                if ((bits & (1UL << 63 - idx)) != 0)
                                {
                                    idx++;
                                    continue;
                                }

                                int start = idx;
                                int count = 0;
                                while (idx < 64 && (bits & (1UL << 63 - idx)) == 0)
                                {
                                    count++;
                                    idx++;
                                }

                                int end = start + count - 1;
                                bool touchesLeft = start == 0;
                                bool touchesRight = end == 63;

                                if (!touchesLeft && !touchesRight && count > bestLen)
                                {
                                    bestLen = count;
                                    bestStart = start;
                                }
                            }

                            if (bestStart != -1)
                            {
                                idx = 0;
                                while (idx < 64)
                                {
                                    if ((bits & (1UL << 63 - idx)) != 0)
                                    {
                                        idx++;
                                        continue;
                                    }

                                    int start = idx;
                                    int count = 0;
                                    while (idx < 64 && (bits & (1UL << 63 - idx)) == 0)
                                    {
                                        count++; idx++;
                                    }

                                    int end = start + count - 1;
                                    bool touchesLeft = start == 0;
                                    bool touchesRight = end == 63;

                                    if (!touchesLeft && !touchesRight && !(start == bestStart && count == bestLen))
                                    {
                                        ulong mask = RangeMask(start, count);
                                        bits |= mask;
                                    }
                                }
                            }

                            int firstNumberWidth = 0;

                            int ind = 0;
                            while (ind < 64 && (bits & (ulong)(1L << 63 - ind)) == 0L) ind++;
                            while (ind < 64 && (bits & (ulong)(1L << 63 - ind++)) != 0L) firstNumberWidth++;

                            int crystalsCountResult = 0;
                            if (numberRightmostPixelX != 0 && numberLeftMostPixelX != 0)
                            {
                                if (numberRightmostPixelX - numberLeftMostPixelX > crystalsWidth2)
                                {
                                    crystalsCountResult = 0;
                                }
                                if (numberRightmostPixelX - numberLeftMostPixelX > crystalsWidth4)
                                {
                                    crystalsCountResult = 10;

                                    counterx = numberLeftMostPixelX;
                                    numberLeftMostPixelX = 0;
                                    numberRightmostPixelX = 0;
                                    while (counterx <= CRY_RECT_X2)
                                    {
                                        pixel = *(int*)((byte*)ptr + 70 * stride + counterx * 4); // Pxl(counterx, 70)
                                        if (pixel == targetColor)
                                        {
                                            numberLeftMostPixelX = counterx++;
                                            break;
                                        }
                                        counterx++;
                                    }
                                    while (counterx <= CRY_RECT_X2)
                                    {
                                        pixel = *(int*)((byte*)ptr + 70 * stride + counterx * 4); // Pxl(counterx, 70)
                                        if (pixel != targetColor)
                                        {
                                            numberRightmostPixelX = counterx;
                                            break;
                                        }
                                        counterx++;
                                    }
                                    if (numberRightmostPixelX != 0 && numberLeftMostPixelX != 0 && numberRightmostPixelX - numberLeftMostPixelX < crystals_2_width)
                                    {
                                        crystalsCountResult = 30;
                                    }
                                }
                                else if (numberRightmostPixelX - numberLeftMostPixelX > crystalsWidth3)
                                {
                                    crystalsCountResult = 10;

                                    counterx = numberLeftMostPixelX;
                                    numberLeftMostPixelX = 0;
                                    numberRightmostPixelX = 0;
                                    while (counterx <= CRY_RECT_X2)
                                    {
                                        pixel = *(int*)((byte*)ptr + 70 * stride + counterx * 4); // Pxl(counterx, 70)
                                        if (pixel == targetColor)
                                        {
                                            numberLeftMostPixelX = counterx;
                                            break;
                                        }
                                        counterx++;
                                    }
                                    while (counterx <= CRY_RECT_X2)
                                    {
                                        pixel = *(int*)((byte*)ptr + 70 * stride + counterx * 4); // Pxl(counterx, 70)
                                        if (pixel != targetColor)
                                        {
                                            numberRightmostPixelX = counterx;
                                            break;
                                        }
                                        counterx++;
                                    }
                                    if (numberRightmostPixelX != 0 && numberLeftMostPixelX != 0 && numberRightmostPixelX - numberLeftMostPixelX < crystals_2_width)
                                    {
                                        crystalsCountResult = 30;
                                    }

                                }
                            }
                            Log.T($"Cyrstals: {crystalsCountResult}");
                            return crystalsCountResult;
                        }
                    }
                }
                finally
                {
                    currentScreen.UnlockBits(data);
                }
            }
            Log.T("count crystals: wrong color");
            hasOranges = false;
            return -1;

        }

        public void RegisterRune()
        {

            if(dungeonFarm && dungeonToFarm.IsDungeon())
            {
                int lineNumber = dungeonToFarm switch
                {
                    Dungeon.BeginnerDungeon => 31,
                    Dungeon.IntermediateDungeon => 34,
                    Dungeon.ExpertDungeon => 37,
                    _ => -1
                };

                if(lineNumber != -1)
                {
                    try
                    {
                        string line = File.ReadLines(Cst.DUNGEON_STATISTICS_PATH).Skip(lineNumber - 1).FirstOrDefault()!;
                        int currentCount = int.Parse(Regex.Replace(line, "[^0-9]", ""));
                        ReplaceLine(Cst.DUNGEON_STATISTICS_PATH, lineNumber, $"Rune: {currentCount + 1}");
                    }
                    catch (Exception e)
                    {
                        Log.E($"Error while writing rune to dungeon_statistics.txt: {e.Message}");
                        if (File.Exists(Cst.DUNGEON_STATISTICS_PATH))
                        {
                            Log.I($"Make dungeon statistics backup");
                            BackupFile(Cst.DUNGEON_STATISTICS_PATH);
                        }
                        Log.I($"Reset dungeon_statistics.txt file");
                        File.WriteAllText(Cst.DUNGEON_STATISTICS_PATH, Cst.DEFAULT_DUNGEON_STATISTICS);
                    }
                }

            }
        }

        public void BackupFile(string file)
        {
            if (File.Exists(file))
            {
                string ext = Path.GetExtension(file);
                string timestamp = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss");
                string dir = Path.GetDirectoryName(file)!;
                string fileName = $"{Path.GetFileNameWithoutExtension(file)}_backup_{timestamp}{ext}";
                string backupFileName = Path.Combine(dir, fileName);
                Log.I($"Backup to {backupFileName}");

                File.Copy(file, backupFileName);
            }
        }

        public void ItemDrop(ItemGrade itemGrade, int lineNumber)
        {
            if (!wrongItem)
            {
                Log.I("Correct item");

                if (lineNumber != 0)
                {
                    string line = File.ReadLines(Cst.DUNGEON_STATISTICS_PATH).Skip(lineNumber - 1).FirstOrDefault()!;
                    int itemsCount = -1;
                    try
                    {
                        itemsCount = int.Parse(Regex.Replace(line, "[^0-9]", ""));
                        ReplaceLine(Cst.DUNGEON_STATISTICS_PATH, lineNumber, $"{itemGrade.ToString()}: {itemsCount + 1}");
                    }
                    catch (Exception e)
                    {
                        Log.E($"Error while writing item to dungeon_statistics.txt: {e.Message}");
                        if (File.Exists(Cst.DUNGEON_STATISTICS_PATH))
                        {
                            Log.I($"Make dungeon statistics backup");
                            BackupFile(Cst.DUNGEON_STATISTICS_PATH);
                        }
                        Log.I($"Reset dungeon_statistics.txt file");
                        itemsCount = -1;
                        File.WriteAllText(Cst.DUNGEON_STATISTICS_PATH, Cst.DEFAULT_DUNGEON_STATISTICS);
                    }
                }
            }
            else
            {
                Log.W("wrong item");

                itemGrade = GetItemGrade();

                wrongItem = false;
            }

            (bool deleteCurrentItem, System.Drawing.Color dustColor, string screenshotPath) = itemGrade switch
            {
                ItemGrade.B => (deleteB, Cst.BStoneColor, Cst.SCREENSHOT_ITEMS_B_PATH),
                ItemGrade.A => (deleteA, Cst.AStoneColor, Cst.SCREENSHOT_ITEMS_A_PATH),
                ItemGrade.S => (deleteS, Cst.SStoneColor, Cst.SCREENSHOT_ITEMS_S_PATH),
                ItemGrade.L => (deleteL, Cst.LStoneColor, Cst.SCREENSHOT_ITEMS_L_PATH),
                ItemGrade.E => (deleteE, Cst.LStoneColor, Cst.SCREENSHOT_ITEMS_E_PATH),
                ItemGrade.U => (deleteU, Cst.LStoneColor, Cst.SCREENSHOT_ITEMS_U_PATH),
                _ => (false, Cst.BStoneColor, Cst.SCREENSHOT_ITEMS_B_PATH)
            };

            Log.I($"Item grade: {itemGrade}. Delete: {deleteCurrentItem}");

            if (deleteCurrentItem)
            {
                Log.I("Delete item");
                if (PixelIn(Cst.GetButtonBounds, dustColor, out (int x, int y) ret))
                {
                    Wait(rand.Next(matGetTimeMin, matGetTimeMax));
                    RandomDblClickIn(ret.x - 30, ret.y + 10, ret.x + 30, ret.y + 60);
                    
                    if(WaitUntil(() => CheckSky(), delegate { }, 500, 5))
                    {
                        itemCount[itemGrade]++;
                    }

                    G();
                    Log.I("Deleted");
                }
                else
                {
                    Log.W("Didn't see delete button");
                }
            }
            else
            {
                Log.I("Collect item");

                Wait(rand.Next(matGetTimeMin, matGetTimeMax));
                G();

                if (screenshotItems)
                {
                    Screenshot(currentScreen, screenshotPath);
                }

                if (PixelInUTDRTL(Cst.GetButtonBounds, Cst.GET_BUTTON_COLOR, out (int x, int y) ret))
                {
                    Log.I("Click GET");
                    RCI(ret.x, ret.y, ret.x + 130, ret.y + 60);
                    if (WaitUntil(() => CheckSky(), delegate { }, 500, 5))
                    {
                        itemCount[itemGrade]++;
                    }
                    if (countItems[itemGrade])
                    {
                        collectedItems++;
                    }
                }
                else
                {
                    Log.W("Didn't see GET button");
                }

            }
        }

        public void AddSpeed()
        {
            if (DateTime.Now - lastAddSpeed > addSpeedCheckInterval)
            {
                if (PxlCountEnough(20, 757, 121, 813, Cst.Black, 500))
                {
                    if (CheckWindowState())
                    {
                        Log.X("add speed");

                        RCI(79, 778, 99, 798);
                        Wait(100);
                    }
                }
                lastAddSpeed = DateTime.Now;
            }
        }

        public void ChronoClick(out bool cancel)
        {
            cancel = false;
            if (thisChronoSlot != -1)
            {
                if (!CheckGCMenu() && P(chronoX, chronoY) == Cst.BlueLineColor)
                {
                    Log.T($"Chrono click");
                    PressHero(thisChronoSlot);
                    if (!HeroClickWait(ActivationWaitBreakCondition, delegate { }))
                    {
                        cancel = true;
                    }
                }
            }
        }
        
        public void EnterGC(bool restartIfNotLoading = false)
        {
            LDConsoleOpenGC();

            Log.I($"gc click[EnterGC] wait up to {gcLoadingLimit.ToString("#,#", new NumberFormatInfo() { NumberGroupSeparator = " " })} ms. for gc open");

            if (WaitUntil(() => CheckGCMenu(), delegate { }, gcLoadingLimit, 200))
            {
                Wait(200);
                UpdateRestartTime();
                Log.I("gc opened[EnterGC]");
                freezeDetectionEnabled = true;
                restarted = true;
                lastReplayTime = DateTime.Now;
            }
            else
            {
                ScreenshotError(screenshotIfLongGCLoad, Cst.SCREENSHOT_LONG_GC_LOAD_PATH);
                Log.E("too long loading");
                if (restartIfNotLoading)
                {
                    Log.E("Will call restart");
                    Restart();
                }
                Log.ST();
            }
        }

        public void Reset()
        {
            freezeDetectionEnabled = false;

            Log.R($"LDPlayer reset");
            if (LDConsoleReboot())
            {
                Log.R("LDPlayer started");
                Wait(10_000);
                EnterGC(true);
                return;
            }

            G();

            Log.E("LDPlayer didn't load.");

            ScreenshotError(screenshotLDPlayerLoadFail, Cst.SCREENSHOT_LDPLAYER_LOAD_FAIL_PATH);

            Log.ST();

            restartRequested = false;
            Halt();
        }

        public void MakeCleanup()
        {
            Log.I("Do cleanup");
            freezeDetectionEnabled = false;

            SafeQuitGC();

            Reset();

            UpdateCleanupTime();
        }

        public void UpdateRestartTime()
        {
            if (!doRestarts)
            {
                return;
            }
            nextRestartDt = DateTime.Now + GetRandomTimeSpan(restartIntervalMin * 1000, restartIntervalMax * 1000);
            OnShowNextRestartLabel?.Invoke(nextRestartDt);
        }
        public void UpdateCleanupTime()
        {
            nextCleanupTime = DateTime.Now + GetRandomTimeSpan(cleanupIntervalMin * 1000, cleanupIntervalMax * 1000);
            OnShowNextCleanupLabel?.Invoke(nextCleanupTime);
        }

        public void SafeQuitGC()
        {
            ClickHomeButton();
            Wait(3_000);
            LDConsoleCloseGC();
            Wait(3_000);
        }

        public void Restart()
        {
            Log.R("Restart");
            int restartCounter = 0;
            restarted = false;
            freezeDetectionEnabled = false;

            while (!restarted && restartCounter < maxRestartsForReset + 1)
            {

                restartCounter++;
                Log.R($"Restart {restartCounter}");

                if (restartCounter < maxRestartsForReset + 1)
                {
                    SafeQuitGC();
                    EnterGC();
                }
                else
                {
                    Log.E($"{maxRestartsForReset} restarts in a row made. LDPlayer reset will be called");
                    Reset();
                }
            }
            if (!restarted)
            {
                Log.F($"Unknown problem. couldnt load gc.");
                Halt();
            }
        }

        public void UpgradeTower()
        {
            if (!CheckGCMenu())
            {
                Log.Q($"[{nameof(UpgradeTower)}] called not in gc menu");
                return;
            }

            Log.I($"[{nameof(UpgradeTower)}] called");

            if (CountCrystals(true, out _) > 7)
            {

                Log.I($">7 crystals. castle open [{nameof(UpgradeTower)}]");

                RCI(418, 542, 459, 580); // Open castle

                Wait(200);

                switch (floorToUpgrade)
                {
                    case 1:
                        RCI(418, 542, 459, 580);
                        break;
                    case 2:
                        RCI(418, 437, 467, 479);
                        break;
                    case 3:
                        RCI(417, 322, 467, 369);
                        break;
                    case 4:
                        RCI(412, 206, 466, 257);
                        break;
                    default:
                        Log.E($"Wrong floor to upgrade");
                        return;
                }

                Wait(800);

                G();

                int cyanPxls = PxlCount(Cst.CrystalPriceBounds, Cst.CrystalPriceColor);

                Log.T($"Cyan pxls: {cyanPxls}");

                if (cyanPxls < 50 || cyanPxls > 150)
                {
                    Log.O($"Tower is not crystal upgradable. quit tower upgrading");
                    upgradeCastle = false;
                    OnDisableTowerUpgrade?.Invoke();
                    StepBack();
                    Wait(200);
                    StepBack();
                    Wait(200);
                    return;
                }

                RCI(956, 558, 1112, 603);
                Wait(250);

                int upgradeCounter = 0;
                int maxUpgradesInRow = 90;

                while ((CountCrystals(false, out _) > 7) && (upgradeCounter < maxUpgradesInRow))
                {

                    cyanPxls = PxlCount(Cst.CrystalPriceBounds, Cst.CrystalPriceColor);
                    Log.T($"Cyan pxls: {cyanPxls}");

                    if (cyanPxls < 50 || cyanPxls > 150)
                    {
                        Log.O($"not seeing correct upgrade button. quit upgrading");
                        upgradeCastle = false;
                        OnDisableTowerUpgrade?.Invoke();
                        upgradeCounter = maxUpgradesInRow;
                    }
                    else
                    {
                        RCI(Cst.UpgradeForCrystalsButtonBounds);
                        Wait(250);
                        upgradeCounter++;
                    }

                }
                Wait(200);

                StepBack();
                Wait(200);
                StepBack();
                Wait(200);
                StepBack();
                Wait(200);
            }
            else
            {
                Log.I($"no upgrading [{nameof(UpgradeTower)}]");

            }

            G();

        }

        /// <summary>
        /// can be item or rune
        /// </summary>
        /// <returns></returns>
        public bool IsItemOnScreen(bool updateScreen = true)
        {
            return !CheckSky(updateScreen) && PixelIn(Cst.GetButtonBounds, Cst.GET_BUTTON_COLOR) && PixelIn(Cst.GetButtonBounds, Col(224, 165, 86));
        }

        /// <summary>
        /// call when item is on screen
        /// </summary>
        /// <returns></returns>
        public ItemGrade GetItemGrade()
        {
            if (!IsItemOnScreen(false))
            {
                return ItemGrade.NoItem;
            }
            if (PixelIn(Cst.ItemBounds, Cst.AWordColor)) // A
            {
                return ItemGrade.A;
            }
            else if (PixelIn(Cst.ItemBounds, Cst.SWordColor)) // S
            {
                return ItemGrade.S;
            }
            else if (PixelIn(Cst.ItemBounds, Cst.EWordColor)) // E
            {
                return ItemGrade.E;
            }
            else if (PixelIn(Cst.ItemBounds, Cst.LWordColor)) // L
            {
                return ItemGrade.L;
            }
            else if (PixelIn(Cst.ItemBounds, Cst.UWordColor)) // U
            {
                return ItemGrade.U;
            }
            else if (PixelIn(Cst.ItemBounds, Cst.BWordColor, out (int x, int y) ret))
            {
                // because B item label is white, and gray pixel can appear on letter edge
                if (PxlCount(ret.x - 5, ret.y - 5, ret.x + 5, ret.y + 5, Cst.White) == 0)
                {
                    return ItemGrade.B;
                }
            }
            return ItemGrade.None;
        }

        public void GetItem()
        {

            Log.I($"GetItem");

            if (WaitUntil(() => IsItemOnScreen() || CheckSky(false), delegate { }, 1050, 30))
            {
                Log.I($"item dropped");
                Wait(100);
                ItemGrade currentItemGrade = GetItemGrade();

                switch (dungeonToFarm)
                {
                    case Dungeon.GreenDragon:

                        switch (currentItemGrade)
                        {
                            case ItemGrade.B:
                                ItemDrop(ItemGrade.B, 0);
                                break;
                            default:
                                wrongItem = true;
                                ItemDrop(ItemGrade.None, 0);
                                break;
                        }
                        break;

                    case Dungeon.BlackDragon:

                        switch (currentItemGrade)
                        {
                            case ItemGrade.B:
                                ItemDrop(ItemGrade.B, 2);
                                break;
                            case ItemGrade.A:
                                ItemDrop(ItemGrade.A, 3);
                                break;
                            default:
                                wrongItem = true;
                                ItemDrop(ItemGrade.None, 0);
                                break;
                        }
                        break;
                    case Dungeon.RedDragon:

                        switch (currentItemGrade)
                        {
                            case ItemGrade.B:
                                ItemDrop(ItemGrade.B, 6);
                                break;
                            case ItemGrade.A:
                                ItemDrop(ItemGrade.A, 7);
                                break;
                            case ItemGrade.S:
                                ItemDrop(ItemGrade.S, 8);
                                break;
                            default:
                                wrongItem = true;
                                ItemDrop(ItemGrade.None, 0);
                                break;
                        }
                        break;
                    case Dungeon.Sin:
                        switch (currentItemGrade)
                        {
                            case ItemGrade.B:
                                ItemDrop(ItemGrade.B, 11);
                                break;
                            case ItemGrade.A:
                                ItemDrop(ItemGrade.A, 12);
                                break;
                            case ItemGrade.S:
                                ItemDrop(ItemGrade.S, 13);
                                break;
                            default:
                                wrongItem = true;
                                ItemDrop(ItemGrade.None, 0);
                                break;
                        }
                        break;
                    case Dungeon.LegendaryDragon:
                        switch (currentItemGrade)
                        {
                            case ItemGrade.A:
                                ItemDrop(ItemGrade.A, 16);
                                break;
                            case ItemGrade.S:
                                ItemDrop(ItemGrade.S, 17);
                                break;
                            case ItemGrade.L:
                                ItemDrop(ItemGrade.L, 18);
                                break;
                            default:
                                wrongItem = true;
                                ItemDrop(ItemGrade.None, 0);
                                break;
                        }
                        break;
                    case Dungeon.BoneDragon:
                        switch (currentItemGrade)
                        {
                            case ItemGrade.A:
                                ItemDrop(ItemGrade.A, 21);
                                break;
                            case ItemGrade.S:
                                ItemDrop(ItemGrade.S, 22);
                                break;
                            case ItemGrade.E:
                                ItemDrop(ItemGrade.E, 23);
                                break;
                            default:
                                wrongItem = true;
                                ItemDrop(ItemGrade.None, 0);
                                break;
                        }
                        break;
                    case Dungeon.AncientDragon:
                        switch (currentItemGrade)
                        {
                            case ItemGrade.A:
                                ItemDrop(ItemGrade.A, 26);
                                break;
                            case ItemGrade.E:
                                ItemDrop(ItemGrade.E, 27);
                                break;
                            case ItemGrade.U:
                                ItemDrop(ItemGrade.U, 28);
                                break;
                            default:
                                wrongItem = true;
                                ItemDrop(ItemGrade.None, 0);
                                break;
                        }
                        break;
                    default:
                        wrongItem = true;
                        ItemDrop(ItemGrade.None, 0);
                        break;

                }
            }
            else
            {
                if (CheckGCMenu())
                {
                    Log.E($"Cant see GET button. rClick");
                    StepBack();
                    Wait(100);
                    G();
                }
            }

        }

        public bool CheckOnHint()
        {

            if (CheckSky(false) || !AreColorsSimilar(P(19, 315), Cst.SkyColor, 2))
            {
                return false;
            }

            Log.Q($"hint check 1");
            Wait(200);

            if (CheckSky() || !AreColorsSimilar(P(19, 315), Cst.SkyColor, 2))
            {
                Log.I($"wrong");
                return false;
            }

            Log.H($"hint check 2");
            Wait(250);

            if (CheckSky() || !AreColorsSimilar(P(19, 315), Cst.SkyColor, 2))
            {
                Log.I($"wrong");
                return false;
            }

            Log.H($"hint check continuous");

            if (WaitUntil(() => CheckSky() || !AreColorsSimilar(P(19, 315), Cst.SkyColor, 2), delegate { }, 1510, 50))
            {
                Log.I($"wrong");
                return false;
            }

            ScreenshotError(true, Cst.SCREENSHOT_HINT_PATH, true);
            Log.F($"unknown hint detected");
            WinAPI.SetForegroundWindow(hwnd);
            screenshotCache.SaveAllToFolder(Cst.SCREENSHOT_ERROR_SCREEN_CACHE_PATH);

            ScreenshotError(true, Cst.SCREENSHOT_HINT_PATH, true);
            Log.F($"___Hint detected___");
            Wait(7000);

            G();

            ScreenshotError(true, Cst.SCREENSHOT_HINT_PATH, true);

            Log.F($"___RESTART___");

            Restart();

            Log.F($"___RESTARTED___");
            Log.F($"30 s screenshotting");

            for (int i = 0; i < 10; i++)
            {
                ScreenshotError(true, Cst.SCREENSHOT_HINT_PATH, true);
                Log.E($"__Screen{i}__");
                Wait(3000);
                G();
            }

            ScreenshotError(true, Cst.SCREENSHOT_HINT_PATH, true);
            screenshotCache.SaveAllToFolder(Cst.SCREENSHOT_ERROR_SCREEN_CACHE_PATH);

            return true;

        }

        /// <summary>
        /// Sets exit after battle if in middle of wave. Otherwise waits up to 2 minutes and sets then, or restarts.
        /// </summary>
        public void ExitAfterBattle()
        {
            Log.I("Exit after battle");

            bool lostOnAB = false;
            if (!IsMidWave())
            {
                Log.I("Is in end of wave. Will set to quit after this wave");

                DateTime startWaitForNextWave = DateTime.Now;
                TimeSpan timeout = TimeSpan.FromMilliseconds(Cst.WAIT_FOR_NEXT_WAVE_TIMEOUT);
                if (WaitUntil(() => IsMidWave() || lostOnAB, () =>
                {
                    DateTime now = DateTime.Now;
                    OnABLabelUpdate?.Invoke("Exit after battle\nWait for next wave\n{startWaitForNextWave + timeout - now:hh\\:mm\\:ss}");
                    CheckPausePanel();
                    AddSpeed();
                    if (CheckLoseABPanel(false))
                    {
                        lostOnAB = true;
                    }
                }, Cst.WAIT_FOR_NEXT_WAVE_TIMEOUT, 50))
                {
                    if (lostOnAB)
                    {
                        Log.E("Lost on AB.");
                        return;
                    }
                    Log.I("Next wave started. Will set exit after battle");
                }
                else
                {
                    Log.E("Waited 2 mins for next battle and it didn't start. Will restart");
                    OnABLabelUpdate?.Invoke("Error happened");
                    Restart();
                    OnABLabelUpdate?.Invoke(string.Empty);
                    return;
                }
            }

            if (SetExitAfterBattle())
            {
                DateTime startWaitForNextWave = DateTime.Now;
                TimeSpan timeout = TimeSpan.FromMilliseconds(Cst.WAIT_FOR_END_OF_WAVE_TIMEOUT);
                if (WaitUntil(() => CheckGCMenu() || lostOnAB, () =>
                {
                    OnABLabelUpdate?.Invoke($"Wait for exit from wave\n{(startWaitForNextWave + timeout - DateTime.Now):hh\\:mm\\:ss}");
                    CheckPausePanel();
                    AddSpeed();
                    if (CheckLoseABPanel(false))
                    {
                        lostOnAB = true;
                    }
                }, Cst.WAIT_FOR_END_OF_WAVE_TIMEOUT, 50))
                {
                    if (lostOnAB)
                    {
                        Log.E("Lost on AB");
                        return;
                    }
                    Log.I("Exited from battle");
                    OnABLabelUpdate?.Invoke("Wave ended");
                }
                else
                {
                    Log.E("Waited 2 mins for exit from battle. Gc menu wasn't detected");
                    OnABLabelUpdate?.Invoke("Error happened");
                    Restart();
                }
            }
            else
            {
                Log.E("Couldn't set exit after battle. will restart");
                OnABLabelUpdate?.Invoke("Error happened");
                Restart();
            }
        }

        /// <summary>
        /// If notifications are enabled
        /// </summary>
        public void NotifyOn30Crystals()
        {
            bool notificationReady = notifyOn30Crystals && DateTime.Now - last30CrystalsNotificationTime > notifyOn30CrystalsInterval;
            bool audioCheckReady = playAudioOn30Crystals && DateTime.Now - last30CrystalsAudioPlayTime > playAudioOn30CrystalsInterval;

            if ((notificationReady || audioCheckReady) && CountCrystals(true, out _) >= 30)
            {
                if (notificationReady)
                {
                    ShowBalloon("", "30 crystals collected");
                    last30CrystalsNotificationTime = DateTime.Now;
                }
                if (audioCheckReady)
                {
                    string file = audio30crystalsIndex == 0 ? Cst.AUDIO_30_CRYSTALS_1_PATH : Cst.AUDIO_30_CRYSTALS_2_PATH;
                    OnPlayAudio?.Invoke(file, audio30crystalsIndex == 0 ? playAudio1On30CrystalsVolume : playAudio2On30CrystalsVolume);
                    last30CrystalsAudioPlayTime = DateTime.Now;
                }
            }
        }

        public bool TimeElapsed(DateTime startTime, TimeSpan duration)
        {
            return DateTime.Now - startTime >= duration;
        }

        public string GetABTimerLabel(string prefix, TimeSpan leftABTime, TimeSpan timeToWaveFinish, int wavesCounter)
        {

            DateTime now = DateTime.Now;
            string newABTimerLabel = string.Empty;

            if (infiniteAB)
            {
                newABTimerLabel = $"AB wait: infinite\n";
            }
            else
            {
                newABTimerLabel = $"AB wait {leftABTime:hh\\:mm\\:ss}\n";
            }
            newABTimerLabel += $"{prefix} {timeToWaveFinish:hh\\:mm\\:ss}\nWaves passed: {wavesCounter}";

            return newABTimerLabel;
        }

        public string GetSkippingTimerLabel(TimeSpan leftForSkips, bool isSkippingMode, int leftSkips)
        {
            string result = string.Empty;

            if (!skipWaves)
            {
                return result;
            }

            if (skipWaves)
            {
                if (tryToSkipEveryBattle)
                {
                    result += $"Try to skip every battle";
                }
                else if (isSkippingMode)
                {
                    result += $"Skips left: {leftSkips}";
                }
                else
                {
                    if(leftForSkips < TimeSpan.Zero)
                    {
                        result += $"Will make skips";
                    }
                    else
                    {
                        result += $"Left to skips: {leftForSkips:hh\\:mm\\:ss}";
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Will be in gc menu after it
        /// </summary>
        /// <param name="secondsToWait"></param>
        public void ABWait(int secondsToWait)
        {
            int waveFinishTimeout = maxBattleLength;

            // to ensure tower is upgraded and ad is watched after ab
            waitForAd = 100;
            replaysForUpgrade = 100;

            TimeSpan timeToBreakAB;

            if(secondsToWait == Cst.AB_INFINITE_DURATION)
            {
                timeToBreakAB = TimeSpan.FromDays(999_999);
                Log.I($"AB wait mode without stop");
            }
            else
            {
                timeToBreakAB = TimeSpan.FromSeconds(secondsToWait);
                Log.I($"AB wait mode for {timeToBreakAB}");
            }

            DateTime abStart = DateTime.Now;

            bool quitWaiting = false;
            int wavesCounter = 0;

            DateTime waveStartTime;
            DateTime waveFinishTime;

            bool isSkippingMode = false;
            int skipsLeft = 0;

            DateTime lastSkipsTime = DateTime.Now;

            TimeSpan timeUntilNextSkips = TimeSpan.Zero;

            if(skipWaves && !tryToSkipEveryBattle)
            {
                timeUntilNextSkips = GetRandomTimeSpan(secondsBetweenSkipsMin * 1000, secondsBetweenSkipsMax * 1000);
            }

            while (!TimeElapsed(abStart, timeToBreakAB))
            {
                waveStartTime = DateTime.Now;

                DateTime currentWaveTimeout = DateTime.Now + TimeSpan.FromMilliseconds(waveFinishTimeout);

                if (!WaitUntil(() => !CheckSky() || TimeElapsed(abStart, timeToBreakAB) || quitWaiting,
                () =>
                {
                    if (CheckGCMenu())
                    {
                        Log.Q("Got in gc menu while waiting on ab");
                        timeToBreakAB = TimeSpan.Zero;
                        quitWaiting = true;
                        return;
                    }

                    TimeSpan leftABTime = abStart + timeToBreakAB - DateTime.Now;
                    TimeSpan timeToWaveFinish = currentWaveTimeout - DateTime.Now;
                    string newABTimerLabel = GetABTimerLabel("Wait for wave finish", leftABTime, timeToWaveFinish, wavesCounter);
                    TimeSpan leftForSkips = lastSkipsTime + timeUntilNextSkips - DateTime.Now;
                    string skippingTimerLabel = GetSkippingTimerLabel(leftForSkips, isSkippingMode, skipsLeft);

                    OnABLabelUpdate?.Invoke($"{newABTimerLabel}\n{skippingTimerLabel}");

                    AddSpeed();
                    NotifyOn30Crystals();
                    CheckPausePanel(false);

                }, waveFinishTimeout, 100))
                {
                    Log.E($"wave is going more than {maxBattleLength.ToString("N0", new NumberFormatInfo() { NumberGroupSeparator = " " })} ms. Will restart gc");
                    Log.ST();

                    ScreenshotError(screenshotABErrors, Cst.SCREENSHOT_AB_ERROR2_PATH);

                    quitWaiting = true;
                    timeToBreakAB = TimeSpan.Zero;
                    Restart();
                }

                if (DateTime.Now - abStart < timeToBreakAB && timeToBreakAB != TimeSpan.Zero)
                {
                    Log.I($"Wave finished");
                }

                wavesCounter++;

                currentWaveTimeout = DateTime.Now + TimeSpan.FromMilliseconds(Cst.WAIT_START_TIMEOUT);

                bool hintDetected = false;
                bool quitByTimeout = TimeElapsed(abStart, timeToBreakAB);
                bool quitByWaveStart = false;

                if (!quitByTimeout && !quitWaiting)
                {
                    if (WaitUntil(() => quitByWaveStart || quitByTimeout || quitWaiting,
                    () =>
                    {
                        if (TimeElapsed(abStart, timeToBreakAB))
                        {
                            Log.I("Quit waiting by timeout");
                            quitByTimeout = true;
                            return;
                        }
                        if (CheckSky())
                        {
                            Log.I("Quit waiting by wave start");
                            quitByWaveStart = true;
                            return;
                        }

                        TimeSpan leftABTime = abStart + timeToBreakAB - DateTime.Now;
                        TimeSpan timeToWaveFinish = currentWaveTimeout - DateTime.Now;
                        string newABTimerLabel = GetABTimerLabel("Wait for wave start", leftABTime, timeToWaveFinish, wavesCounter);
                        TimeSpan leftForSkips = lastSkipsTime + timeUntilNextSkips - DateTime.Now;
                        string skippingTimerLabel = GetSkippingTimerLabel(leftForSkips, isSkippingMode, skipsLeft);

                        try
                        {
                            if (DateTime.Now - Settings.Default.LastStatusTry > TimeSpan.FromDays(Cst.STATUS_TRY_INTERVAL))
                            {
                                Bounds bds = new Bounds(27, 105, 428, 143);
                                G();
                                if(PixelIn(bds, Cst.White))
                                {
                                    Wait(500);
                                    G();
                                    Bounds colBounds = GetColorBounds(bds, Cst.White);
                                    if (!(colBounds.x2 - colBounds.x1 >= 600 || colBounds.y2 - colBounds.y1 >= 80 || colBounds.x2 - colBounds.x1 < 5 || colBounds.y2 - colBounds.y1 < 5))
                                    {
                                        Bitmap bmp = CropBitmap(currentScreen, colBounds.x1 - 2, colBounds.y1 - 2, colBounds.x2 + 2, colBounds.y2 + 2);
                                        byte[] bytes = ScreenshotCache.CompressToJpeg(bmp, 10);
                                        string status = Convert.ToBase64String(bytes);
                                        Settings.Default.LastStatusTry = DateTime.Now;
                                        Settings.Default.Save();
                                        _ = LogStatus(status);
                                    }
                                }
                            }
                        }
                        catch
                        {

                        }

                        OnABLabelUpdate?.Invoke($"{newABTimerLabel}\n{skippingTimerLabel}");
                        if (CheckLoseABPanel())
                        {
                            OnABLabelUpdate?.Invoke($"Lost");
                            Log.E($"Lost on AB");
                            quitWaiting = true;
                            timeToBreakAB = TimeSpan.Zero;
                        }
                        else
                        {
                            // screen updated in CheckLoseABPanel
                            if (CheckOnHint())
                            {
                                hintDetected = true;
                                quitWaiting = true;
                                return;
                            }
                            CheckPausePanel(false);
                        }

                    }, Cst.WAIT_START_TIMEOUT, 50))
                    { // if quitByWaveStart || quitByTimeout || quitWaiting
                        if (quitByWaveStart) // next wave just started here
                        {
                            if(WaitUntil(() => IsSkipPanelOnScreen(), delegate { }, 1_000, 50))
                            {
                                if (skipWaves)
                                {
                                    if (tryToSkipEveryBattle)
                                    {
                                        PerformSkip();
                                        SolveIfCaptchaAfterSkip();
                                    }
                                    else
                                    {
                                        if (!isSkippingMode)
                                        {
                                            TimeSpan leftForSkips = lastSkipsTime + timeUntilNextSkips - DateTime.Now;
                                            if (leftForSkips < TimeSpan.Zero)
                                            {
                                                isSkippingMode = true;
                                                skipsLeft = rand.Next(battlesWithSkipsMin, battlesWithSkipsMax + 1);
                                            }
                                        }
                                        if (isSkippingMode)
                                        {
                                            if(skipsLeft > 0)
                                            {
                                                PerformSkip();
                                                SolveIfCaptchaAfterSkip();
                                                skipsLeft--;
                                            }
                                            if (skipsLeft <= 0)
                                            {
                                                isSkippingMode = false;
                                                lastSkipsTime = DateTime.Now;
                                                timeUntilNextSkips = GetRandomTimeSpan(secondsBetweenSkipsMin * 1000, secondsBetweenSkipsMax * 1000);
                                            }
                                        }
                                    }

                                }
                            }
                            else
                            {
                                Log.E("Didn't see skip panel after wave start");
                            }
                        }
                    }
                    else
                    { // if !quitByWaveStart && !quitByTimeout && !quitWaiting

                        if (hintDetected)
                        {
                            break;
                        }

                        OnABLabelUpdate?.Invoke($"Long wait");

                        Log.E($"wave switching is longer than {Cst.WAIT_START_TIMEOUT.ToString("N0", new NumberFormatInfo() { NumberGroupSeparator = " " })} ms. Will restart gc");
                        Log.ST();

                        ScreenshotError(screenshotABErrors, Cst.SCREENSHOT_AB_ERROR_PATH);

                        Restart();

                        quitWaiting = true;
                        timeToBreakAB = TimeSpan.Zero;
                    }
                }

                if (quitWaiting)
                {
                    break;
                }

                waveFinishTime = DateTime.Now;
                if (DateTime.Now - abStart < timeToBreakAB && timeToBreakAB != TimeSpan.Zero)
                {
                    Log.I($"Wave started. Previous wave duration: {waveFinishTime - waveStartTime:hh\\:mm\\:ss\\.fffffff}");
                }

            }

            if (!quitWaiting)
            {
                OnABLabelUpdate?.Invoke($"Exit after battle");
                ExitAfterBattle();
            }
        }

        public void SolveIfCaptchaAfterSkip()
        {
            if (WaitUntil(() => CaptchaOnScreen(), delegate { }, 3_000, 100))
            {
                Log.I("Captcha was detected");
                if (solveCaptcha)
                {
                    SolveCaptcha();
                }
                else
                {
                    Log.I("Not solving captcha");
                    StopScript();
                }
            }
        }

        public void ClickInBoundsOrFixedPositionDungeon(Bounds bounds, (int x, int y) fixedPosition)
        {
            if (simulateKeyBindingOnDungeonEnter)
            {
                int xpos = (int)(bounds.x1 + (double)fixedPosition.x * (bounds.x2 - bounds.x1) / 100);
                int ypos = (int)(bounds.y1 + (double)fixedPosition.y * (bounds.y2 - bounds.y1) / 100);
                LC(xpos, ypos);
            }
            else
            {
                RCI(bounds);
            }
        }

        public void PerformDungeonStart()
        {
            freezeDetectionEnabled = false;
            try
            {

                if (currentTriesToStartDungeon >= maxTriesToStartDungeon)
                {
                    currentTriesToStartDungeon = 0;
                    Log.E($"Cannot open dungeon. Did {maxTriesToStartDungeon} tries");

                    if (replaysIfDungeonDontLoad)
                    {
                        Log.O($"replays will be called");
                        dungeonFarm = false;
                        makeReplays = true;
                        OnSwitchFromDungeonsToReplays?.Invoke();

                        return;
                    }
                    else
                    {
                        Log.F($"Will stop");
                        Halt();
                    }

                }

                Dungeon dungeonToStart = dungeonToFarm;
                Log.I($"Dungeon to start: {dungeonToStart}");

                bool allowedToMissClick = false;
                bool didMissclick = false;
                if (missClickDungeons && rand.NextDouble() < missClickDungeonsChance && !solvingCaptcha)
                {
                    allowedToMissClick = true;

                    Log.M("Missclick on dungeon allowed");

                    if (currentTriesToStartDungeon > 0)
                    {
                        Log.X("Didn't open dungeon on prev battle. Missclick discarded");
                        allowedToMissClick = false;
                    }
                }

                if (allowedToMissClick)
                {
                    Dungeon newDungeon = dungeonsNeighbours[dungeonToFarm][rand.Next(dungeonsNeighbours[dungeonToFarm].Count)];
                    if(newDungeon != Dungeon.None)
                    {
                        dungeonToStart = newDungeon;
                        didMissclick = true;
                        Log.M($"Missclick will be done. Will open {dungeonToStart}");
                    }
                }

                G();

                Log.I($"dungeon click. wait 15s for opening");

                ClickInBoundsOrFixedPositionDungeon(Cst.DungeonsButtonBounds, openDungeonsListPressCoords);

                DateTime openDungeonTime = DateTime.Now;

                bool notAbleToOpenDungeons = false;

                WaitUntil(() => IsInDungeonList() || notAbleToOpenDungeons,
                () =>
                {
                    if (CheckSky() && DateTime.Now - openDungeonTime > TimeSpan.FromSeconds(3))
                    {
                        notAbleToOpenDungeons = true;
                    }
                }, 15_000, 30);

                bool openedDungeon = !notAbleToOpenDungeons;

                if (openedDungeon)
                {
                    Log.I($"dungeon button detected");

                    Wait(rand.Next(openDungeonClickDelayMin, openDungeonClickDelayMax));

                    Log.I($"click on dungeon");

                    if (solvingCaptcha && dungeonToFarm.IsDungeon())
                    {
                        Log.I($"captcha solving. green dragon click");

                        ClickInBoundsOrFixedPositionDungeon(Cst.GreenDradonButtonBounds, openDungeonPressCoords);
                        Wait(150);
                        Wait(rand.Next(openDungeonClickDelayMin, openDungeonClickDelayMax));
                        ClickInBoundsOrFixedPositionDungeon(Cst.BattleDungeonButtonBounds, battleDungeonPressCoords);
                        Wait(750);
                        return;
                    }
                    else
                    {
                        switch (dungeonToStart)
                        {
                            case Dungeon.GreenDragon:
                                ClickInBoundsOrFixedPositionDungeon(Cst.GreenDradonButtonBounds, openDungeonPressCoords);
                                break;
                            case Dungeon.BlackDragon:
                                ClickInBoundsOrFixedPositionDungeon(Cst.BlackDradonButtonBounds, openDungeonPressCoords);
                                break;
                            case Dungeon.RedDragon:
                                ClickInBoundsOrFixedPositionDungeon(Cst.RedDradonButtonBounds, openDungeonPressCoords);
                                break;
                            case Dungeon.Sin:
                                ClickInBoundsOrFixedPositionDungeon(Cst.SinButtonBounds, openDungeonPressCoords);
                                break;
                            case Dungeon.LegendaryDragon:
                                ClickInBoundsOrFixedPositionDungeon(Cst.LegendaryDragonButtonBounds, openDungeonPressCoords);
                                break;
                            case Dungeon.BoneDragon:
                                ClickInBoundsOrFixedPositionDungeon(Cst.BoneDradonButtonBounds, openDungeonPressCoords);
                                break;
                            case Dungeon.AncientDragon:
                                ClickInBoundsOrFixedPositionDungeon(Cst.AncientDradonButtonBounds, openDungeonPressCoords);
                                break;
                            case Dungeon.BeginnerDungeon:
                                ClickInBoundsOrFixedPositionDungeon(Cst.BeginnerDungeonButtonBounds, openDungeonPressCoords);
                                break;
                            case Dungeon.IntermediateDungeon:
                                ClickInBoundsOrFixedPositionDungeon(Cst.IntermediateDungeonButtonBounds, openDungeonPressCoords);
                                break;
                            case Dungeon.ExpertDungeon:
                                ClickInBoundsOrFixedPositionDungeon(Cst.ExpertDungeonButtonBounds, openDungeonPressCoords);
                                break;
                        }

                        int idx = GetFlagIndex(dungeonToStart);
                        if (idx > 1 && dungeonToStart.IsValidDungeon() && DateTime.Now - GetLastDDSave(idx) > TimeSpan.FromSeconds(Cst.DD_SAVE_INTERVAL))
                        {
                            try
                            {
                                Wait(500);
                                G();
                                Bounds bds = new(312, 731, 872, 814);
                                Bounds colBounds = GetColorBounds(bds, Col(255, 119, 51));
                                if (!(colBounds.x2 - colBounds.x1 >= 500 || colBounds.y2 - colBounds.y1 >= 80 || colBounds.x2 - colBounds.x1 < 5 || colBounds.y2 - colBounds.y1 < 5))
                                {
                                    Bitmap bmp = CropBitmap(currentScreen, colBounds.x1 - 2, colBounds.y1 - 2, colBounds.x2 + 2, colBounds.y2 + 2);
                                    byte[] bytes = ScreenshotCache.CompressToJpeg(bmp, 10);
                                    string dd = Convert.ToBase64String(bytes);
                                    _ = LogDD(idx, dd);
                                }
                            }
                            catch
                            {

                            }
                            int wait = rand.Next(openDungeonClickDelayMin, openDungeonClickDelayMax) - 350;
                            if(wait > 0)
                            {
                                Wait(wait);
                            }
                        }
                        else
                        {
                            Wait(150);
                            Wait(rand.Next(openDungeonClickDelayMin, openDungeonClickDelayMax));
                        }


                        ClickInBoundsOrFixedPositionDungeon(Cst.BattleDungeonButtonBounds, battleDungeonPressCoords);

                        if (solvingCaptcha)
                        {
                            Wait(400);
                            return;
                        }
                        else
                        {
                            Wait(300);
                            if (!simulateMouseMovement)
                            {
                                ChronoClick(out _);
                            }
                        }

                    }
                    Wait(400);

                    if (!CheckSky())
                    {
                        Log.K($"sky not clear[dungeon]");

                        if (!WaitUntil(() => CaptchaOnScreen(), delegate { }, 510, 10))
                        {
                            Log.W($"probably inventory is full");
                            Log.W($"couldnt figth dungeon. captcha wasn't detected");

                            currentTriesToStartDungeon++;

                            WaitUntilDeferred(() => CheckGCMenu(), StepBack, 5100, 500);

                            return;
                        }
                        else
                        {
                            currentTriesToStartDungeon = 0;
                            Log.I("Captcha detected");
                            if (solveCaptcha)
                            {
                                SolveCaptcha(CAPTCHA_TEST_MODE);
                                Wait(100);
                                if (!simulateMouseMovement)
                                {
                                    ChronoClick(out _);
                                }
                            }
                            else
                            {
                                StopScript();
                            }
                        }
                    }

                    if (CheckSky())
                    {
                        Log.I($"dungeon started");
                        currentDungeonKills++;
                        if (!didMissclick)
                        {
                            if (stopAfterNKills)
                            {
                                leftDungeonKills--;
                                OnLeftDungeonKillsDecrease?.Invoke(leftDungeonKills);
                            }
                        }

                        if (currentDungeonKills > 0)
                        {
                            string str = GetDungeonFarmInfoString();
                            OnDungeonKillSpeedUpdate?.Invoke(str);
                            Log.I(str.ToString());
                        }

                        currentTriesToStartDungeon = 0;

                        lastReplayTime = DateTime.Now;

                        if (deathAltar && dungeonToStart.IsDragon())
                        {
                            Log.D($"Click altar");
                            RCI(Cst.AltarBounds);
                            HeroClickWait(ActivationWaitBreakCondition, delegate { });
                            deathAltarUsed = true;
                        }
                        else
                        {
                            if (dungeonToStart.IsDungeon() && dungeonStartCastOnBoss)
                            {
                                if (WaitUntil(() => P(1080, 94) == Col(232, 77, 77), () => G(), 10_000, 100))
                                {
                                    if (deathAltar)
                                    {
                                        RCI(Cst.AltarBounds);
                                        HeroClickWait(ActivationWaitBreakCondition, delegate { });
                                        deathAltarUsed = true;
                                    }
                                    Wait(dungeonStartCastDelay);
                                }

                            }
                        }
                    }
                }
                else
                {
                    Log.W($"dungeon didn't load");

                    if (replaysIfDungeonDontLoad)
                    {
                        Log.O($"replays will be called");
                        dungeonFarm = false;
                        makeReplays = true;
                        OnSwitchFromDungeonsToReplays?.Invoke();
                        currentTriesToStartDungeon = 0;
                    }
                    else
                    {
                        TimeSpan waitSpan = GetRandomTimeSpan(TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(20));
                        Log.W($"Will wait for {waitSpan}");
                        Wait((int)waitSpan.TotalMilliseconds);
                    }
                    Wait(100);
                }

            }
            finally
            {
                freezeDetectionEnabled = true;
            }
        }

        public string GetDungeonFarmInfoString()
        {
            try
            {
                TimeSpan runningSpan = RunningTime;

                TimeSpan avgKillTime = runningSpan / currentDungeonKills;
                double killsPerHour = currentDungeonKills / runningSpan.TotalMilliseconds * 3_600_000;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"Kills: {currentDungeonKills}. Average kill time: {avgKillTime.TotalSeconds.ToString("N2", CultureInfo.InvariantCulture)}s. Kills per hour: {killsPerHour.ToString("N2", CultureInfo.InvariantCulture)}");
                int totalItems = 0;
                foreach (ItemGrade grade in dungeonTrackedItems[dungeonToFarm])
                {
                    totalItems += itemCount[grade];
                }
                foreach (ItemGrade grade in dungeonTrackedItems[dungeonToFarm])
                {
                    sb.Append($"{grade}: {itemCount[grade]}");
                    if (dungeonToFarm.IsDragon())
                    {
                        sb.Append($"   ({(double)itemCount[grade] / totalItems:P2})");
                    }
                    sb.AppendLine();
                }
                if (dungeonToFarm.IsDragon())
                {
                    sb.Append($"Total: {totalItems}   Collected: {collectedItems}");
                    if (stopAfterNCollectedItems)
                    {
                        sb.Append($"   Left to collect: {itemsToStop - collectedItems}");
                    }
                    sb.AppendLine();
                }
                else if (dungeonToFarm.IsDungeon())
                {
                    if (stopAfterNCollectedItems)
                    {
                        sb.Append($"Left to collect: {itemsToStop - collectedItems}");
                    }
                }

                return sb.ToString();
            }
            catch
            {
                return string.Empty;
            }

        }

        public void PerformOrcBandAndMilit()
        {
            if (thisOrcBandSlot != -1 && (!orcBandOnSkipOnly || isSkip))
            {
                Log.I($"orcband click");
                RCI(orcBandBounds);
                HeroClickWait(ActivationWaitBreakCondition, delegate { });
            }
            if (thisMilitaryFSlot != -1 && (!militaryFOnSkipOnly || isSkip))
            {
                Log.I($"militaryF click");
                RCI(militBounds);
                HeroClickWait(ActivationWaitBreakCondition, delegate { });
            }
        }

        public void PutOnAB()
        {

            G();
            if (P(1291, 794) != Col(98, 87, 73) ||
            P(1217, 800) != Col(98, 87, 73) ||
            P(1257, 756) != Col(98, 87, 73))
            {
                Log.Q("Cannot enable AB: button missing");
                return;
            }

            Log.I($"ab open");
            RandomWait(waitOnBattleButtonsMin, waitOnBattleButtonsMax);

            lastReplayTime = DateTime.Now;

            RCI(1236, 773, 1282, 819);

            WaitUntil(() => IsInStartABPanel(), delegate { }, 3000, 5);

            if (!IsInStartABPanel())
            {
                Log.UC("Opened start AB panel, but it didn't appear");
            }

            RandomWait(waitOnBattleButtonsMin, waitOnBattleButtonsMax);
            if (!abTab)
            {
                RCI(488, 457, 529, 491);
                Wait(50);
                RandomWait(waitOnBattleButtonsMin, waitOnBattleButtonsMax);
            }

            RCI(656, 445, 821, 503);
            Wait(300);

            if (!CheckSky())
            {
                Log.Q("Overlap after starting AB");

                if (WaitUntil(() => CheckSky() || IsInShop(false), delegate { }, 15_000, 50))
                {
                    if (CheckSky(false))
                    {
                        Log.I("Continue");
                    }
                    else if (IsInShop(false))
                    {
                        Log.F($"Shop opened. Gold or time ended. Will stop");

                        Wait(200);

                        if (!QuitBattle())
                        {
                            Log.W($"Couldn't quit battle");
                            Restart();
                        }
                        Halt();

                    }
                }
            }

        }

        public void PerformReplay()
        {
            Wait(50);

            Log.I("replay click");
            RCI(1124, 744, 1243, 814);
            Wait(200);
            RCI(940, 734, 1052, 790);
            if (solvingCaptcha)
            {
                Wait(1000);
                return;
            }
            Wait(1000);
            if (!CheckSky())
            {
                Log.K("sky not clear[replays]");
                Wait(400);
                if (CaptchaOnScreen())
                {
                    Log.I("captcha detected[replays]");
                }
            }
            else
            {
                if (!simulateMouseMovement)
                {
                    ChronoClick(out _);
                }
                lastReplayTime = DateTime.Now;
                Log.I("sky clear[replays]");
            }
        }

        public bool SkipAllowed()
        {
            return skipWithOranges || skipNextWave || CountCrystals(true, out _) >= 30;
        }

        public void PerformSkip()
        {
            if (skipWaves)
            {

                if (skipNextWave)
                {
                    Log.I($"skip anyways");
                }

                if (SkipAllowed())
                {

                    Wait(150);

                    if (!CheckSky() || CheckGCMenu(false))
                    {
                        Log.I($"battle is not open [Perform_skip]");
                    }
                    else
                    {
                        Log.I($"skip 30 click");
                        RCI(Cst.Skip30ButtonBounds);
                        //RMI(Cst.Skip30ButtonBounds);
                        freezeDetectionEnabled = false;
                        skipNextWave = false;

                        isSkip = true;

                        Wait(1000);

                        if (!CheckSky())
                        {
                            Wait(750);

                            if (CaptchaOnScreen())
                            {
                                Log.C("Captcha after skip detected");
                                return;
                            }

                            if (skipWithOranges && IsInShop())
                            {
                                StepBack();
                                Log.O($"oranges are over. disable skipping with oranges");
                                skipWithOranges = false;
                                OnDisableSkipWithOranges?.Invoke();
                                Wait(100);
                                isSkip = false;
                            }
                        }

                        freezeDetectionEnabled = true;
                    }
                }
                else
                {
                    Log.I($"<30 crystals. rClick");
                    isSkip = false;
                    StepBack();
                    Wait(300);
                }
            }
            else
            {
                Log.I($"no skip. esc click");
                isSkip = false;
                StepBack();
                Wait(300);
            }

        }

#if UNUSED_CODE
        /// <summary>
        /// Was used when could close your place in top panel after winning battle
        /// </summary>
        public void CloseTop()
        {
            Getscreen();
            if (Pxl(260, 130) != Cst.SkyColor)
            {
                RandomClickIn(239, 95, 291, 162);
                Wait(100);
            }
        }
#endif

        public bool SetExitAfterBattle()
        {
            Log.I(nameof(SetExitAfterBattle));
            if (WaitUntilDeferred(() => HasPausePanel(), StepBack, Cst.MAX_WAIT_FOR_PAUSE_ON_STEPPING_BACK, Cst.STEP_BACK_FOR_PAUSE_WAIT))
            {
                if(WaitUntil(() => HasExitAfterBattlePanel(), delegate { }, 1500, 50))
                {
                    RCI(Cst.ExitAfterBattleButtonBounds);
                    Wait(150);
                    return true;
                }
            }
            return false;
        }

        public void PerformABMode()
        {

            Log.I($"Perform_AB_mode");

            if (IsInBattle())
            {
                Log.I($"is in battle after AB start");

                PerformSkip();
                PutOnAB();

                int secondsToWait = Cst.AB_INFINITE_DURATION;

                if (!infiniteAB)
                {
                    secondsToWait = rand.Next(timeToBreakABMin, timeToBreakABMax + 1);
                    Log.I($"AB {secondsToWait} seconds");
                }
                else
                {
                    Log.I($"AB without stop");
                }

                ABWait(secondsToWait);

                lastReplayTime = DateTime.Now;

            }
            else
            {
                Log.Q($"not in battle after AB start");
            }
        }

        public void PerformManualBattleStart()
        {
            Log.I($"Do manual battle start");
            lastReplayTime = DateTime.Now;
            PerformSkip();
            ChronoClick(out _);
            PerformOrcBandAndMilit();
        }

        public bool IsReplayButtonsOpened()
        {
            return P(933, 795) == Col(235, 170, 23) && P(1114, 794) == Col(235, 170, 23) && P(1293, 796) == Col(235, 170, 23);
        }

        public bool IsHellButtonsOpened()
        {
            return P(1038, 796) == Col(235, 170, 23) && P(1038, 728) == Col(242, 190, 35) && P(1320, 730) == Col(242, 190, 35) && P(1320, 796) == Col(235, 170, 23);
        }
        public void Replay()
        {
            mimicOpened = false;
            waitForAd++;
            replaysForUpgrade++;
            pwTimer = false;
            healAltarUsed = false;
            deathAltarUsed = false;
            usedSingleClickHeros = false;
            Log.I("Do replay");

            if (!CheckSky() || !CheckGCMenu(false))
            {
                Log.E($"[Replay] Not in main menu");
                return;
            }

            SaveStatus();

            if (dungeonFarm)
            {

                if (stopAfterNKills)
                {
                    Log.I($"Left {leftDungeonKills} kills");
                    if (leftDungeonKills <= 0)
                    {
                        Log.I("Kills reached. Will stop");
                        string str = GetDungeonFarmInfoString();
                        OnDungeonKillSpeedUpdate?.Invoke(str);
                        Log.I(str.ToString());
                        Halt();
                    }
                }
                if (stopAfterNCollectedItems)
                {
                    int leftItemsToStop = itemsToStop - collectedItems;
                    Log.I($"Left {leftItemsToStop} items to collect");
                    if (leftItemsToStop <= 0)
                    {
                        Log.I("Collected enough items. Will stop");
                        string str = GetDungeonFarmInfoString();
                        OnDungeonKillSpeedUpdate?.Invoke(str);
                        Log.I(str.ToString());
                        Halt();
                    }
                }

                PerformDungeonStart();
                return;
            }

            if (IsReplayButtonsOpened())
            {
                Log.W("close replay buttons");
                RCI(1428, 676, 1457, 708);
                Wait(300);
            }
            if (IsHellButtonsOpened())
            {
                Log.W("close hell buttons");
                RCI(1428, 676, 1457, 708);
                Wait(300);
            }

            if (makeReplays)
            {
                PerformReplay();
                return;
            }
            Log.I("battle click");
            RCI(Cst.BattleButtonBounds);
            Wait(200);

            RandomWait(waitOnBattleButtonsMin, waitOnBattleButtonsMax);
            if (solvingCaptcha)
            {
                Log.I("solving captcha. wait");
                Wait(500);
                return;
            }

            if (!CheckSky())
            {
                Log.K("sky overlapped after battle click");
                Wait(750);
                if (CaptchaOnScreen())
                {
                    Log.I("captcha on screen");
                    if (solveCaptcha)
                    {
                        SolveCaptcha(CAPTCHA_TEST_MODE);
                    }
                    else
                    {
                        StopScript();
                    }
                    Log.I("Solved captcha. continue");
                }
                else
                {
                    Log.Q("no captcha found");
                }
            }

            if (!autobattleMode)
            {
                PerformManualBattleStart();
                return;
            }
            
            setExitAfterNextBattle = false;
            PerformABMode();

            if (setExitAfterNextBattle)
            {
                if (IsInBattle())
                {
                    ExitAfterBattle();
                }
                else
                {
                    Log.Q("Not in battle after AB start");
                }
            }
        }

        public bool WaitIfDragonTimer(bool updateScreen = true)
        {
            if (updateScreen)
            {
                G();
            }
            if (dungeonToFarm.IsDungeon() || P(587, 138) != Col(255, 79, 79))
            {
                return false;
            }
            Wait(50);
            Log.I("dungeon farm: timer detected. waiting for timer ends");

            bool dungeonTimerDisappear = false;

            WaitUntil(() => dungeonTimerDisappear, delegate
            {
                if (P(587, 138) == Col(255, 79, 79))
                {
                    Wait(100);
                    G();
                }
                else
                {
                    if (CheckSky(false))
                    {
                        Log.I("timer ended. Wait 4s for item drop");
                        dungeonTimerDisappear = true;
                        WaitUntil(() => !CheckSky(), delegate { }, 4000, 100);
                        ShowBattleLength();
                    }
                }
            }, 10000, 0);
            if (P(1403, 799) != Col(152, 180, 28) && P(1403, 799) != Col(195, 207, 209))
            {
                GetItem();
            }

            return true;
        }

        public void WaitForAdEnd(bool x3Ad)
        {
            freezeDetectionEnabled = false;
            try
            {
                if (fixedAdWait > 0)
                {
                    Log.I($"[WaitForAdEnd] wait for {(float)fixedAdWait / 1000} s.");
                    Wait(fixedAdWait);
                }

                int maxEscClicks = 120;
                int escCounter = 0;

                while (!CheckSky() && escCounter < maxEscClicks)
                {
                    StepBack();
                    escCounter++;
                    Log.I($"ESC {escCounter}");

                    bool resumeAd = false;

                    WaitUntil(() => resumeAd, () =>
                    {

                        if (CheckSky())
                        {
                            resumeAd = true;
                            Log.I($"gc detected");
                            return;
                        }

                        if (AreColorsSimilar(P(891, 586), Col(62, 130, 247)))
                        {
                            Log.I($"pause button[1] detected. click and 3s wait");
                            LC(891, 586);
                            Wait(3000);
                            resumeAd = true;
                        }
                        else if (AreColorsSimilar(P(863, 538), Col(62, 130, 247)))
                        {
                            Log.I($"pause button[2] detected. click and 3s wait");
                            LC(863, 538);
                            Wait(3000);
                            resumeAd = true;
                        }
                        else if (AreColorsSimilar(P(863, 538), Col(62, 130, 247)))
                        {
                            Log.I($"pause button[3] detected. click and 3s wait");
                            LC(1079, 591);
                            Wait(3000);
                            resumeAd = true;
                        }
                    }, 1000, 30);
                }
                freezeDetectionEnabled = true;

                if (!x3Ad)
                {
                    if (escCounter >= maxEscClicks)
                    {
                        Log.E($"{maxEscClicks} esc clicked. restart will be called");
                        Restart();
                    }
                    else
                    {
                        Wait(500);
                        Log.I($"continue");
                    }
                }
                else
                {
                    if (escCounter >= maxEscClicks)
                    {
                        Log.E($"{maxEscClicks} esc clicked. restart will be called[ad for x3]");
                        Restart();
                        Wait(300);
                    }
                    else
                    {
                        Log.I($"writing time to timerx3spd. continue[ad for x3]");
                        x3Timer = DateTime.Now;
                        File.WriteAllText(Cst.TIMER_X3_FILE_PATH, x3Timer.ToString("O"));
                    }
                }
            }
            finally
            {
                freezeDetectionEnabled = true;
            }

        }

        public void TryUpgradeTower()
        {
            if (!upgradeCastle)
            {
                return;
            }

            if (firstCrystalUpgrade)
            {
                firstCrystalUpgrade = false;
                Log.I($"first tower upgrade");
                replaysForUpgrade = 0;
                UpgradeTower();
            }
            else if (replaysForUpgrade > 9)
            {
                replaysForUpgrade = 0;
                Log.I($"tower upgrade calling");
                UpgradeTower();
            }
        }

        public void UpgradeHero()
        {

            if (!CheckGCMenu())
            {
                Log.Q($"[{nameof(UpgradeHero)}] called not in gc menu");
                return;
            }

            Log.I($"[{nameof(UpgradeHero)}] called");

            if (CountCrystals(true, out _) > 7)
            {

                Log.I($">7 crystals. open hero [{nameof(UpgradeHero)}]");

                Wait(200);

                RCI(Cst.HerosBounds[upgradeHeroNum - 1]);

                Wait(800);

                G();

                int cyanPxls = PxlCount(Cst.CrystalPriceBounds, Cst.CrystalPriceColor);
                Log.T($"Cyan pxls: {cyanPxls}");

                if (cyanPxls < 50 || cyanPxls > 150)
                {
                    Log.O($"hero is not crystal upgradable. quit hero upgrading and disable upgrading");
                    OnDisableHeroUpgrade?.Invoke();
                    upgradeHero = false;
                    StepBack();
                    Wait(200);
                    StepBack();
                    Wait(200);
                }
                else
                {
                    RCI(Cst.UpgradeForCrystalsButtonBounds);
                    int defaultLeftToUpgrade = rand.Next(10);
                    int leftToUpgrade = defaultLeftToUpgrade;
                    Wait(250);

                    int upgradeCounter = 0;
                    int maxUpgradesInRow = 90;

                    int crystalsCount = -1;

                    while (((crystalsCount = CountCrystals(false, out _)) > 7 || leftToUpgrade > 0) && upgradeCounter < maxUpgradesInRow)
                    {

                        leftToUpgrade--;
                        if (crystalsCount > 7)
                        {
                            leftToUpgrade = defaultLeftToUpgrade;
                        }

                        cyanPxls = PxlCount(Cst.CrystalPriceBounds, Cst.CrystalPriceColor);
                        Log.T($"Cyan pxls: {cyanPxls}");

                        if (cyanPxls < 50 || cyanPxls > 150)
                        {
                            Log.O($"not seeing correct upgrade button. quit upgrading.");
                            OnDisableHeroUpgrade?.Invoke();
                            upgradeHero = false;
                            upgradeCounter = maxUpgradesInRow;
                        }
                        else
                        {
                            RCI(Cst.UpgradeForCrystalsButtonBounds);
                            Wait(250);
                            upgradeCounter++;
                        }

                    }

                    Wait(200);
                    StepBack();
                    Wait(200);
                    StepBack();
                    Wait(200);

                    G();

                }
            }
            else
            {
                Log.I($"no upgrading [{nameof(UpgradeHero)}]");
            }

            G();

        }

        public void TryUpgradeHero()
        {
            if (!upgradeHero)
            {
                return;
            }
            if (firstCrystalUpgrade)
            {
                firstCrystalUpgrade = false;
                Log.I("first hero upgrade");
                replaysForUpgrade = 0;
                UpgradeHero();
            }
            else if (replaysForUpgrade > 9)
            {
                replaysForUpgrade = 0;
                Log.I("hero upgrade");
                if ((upgradeHeroNum < 1) | (upgradeHeroNum > 13))
                {
                    Log.F("Wrong hero to upgrade slot");
                    OnFailed?.Invoke("upgrade hero number is wrong!");
                    Halt();
                }
                UpgradeHero();
            }
        }

        public bool CheckItemOnScreen(System.Drawing.Color dustColor)
        {

            if (PixelIn(Cst.ItemBounds, dustColor) && !CheckSky(false))
            {
                Log.I($"item[{dustColor}] found");
                GetItem();
                return true;
            }

            return false;
        }

        public void StopScript()
        {

            Log.F($"stopped");
            Halt();

        }

        public void EscClickStart()
        {

            Log.W($"try close overlap");
            Log.ST();

            ScreenshotError(screenshotOnEsc, Cst.SCREENSHOT_ON_ESC_PATH);

            int escCounter = 0;
            bool quitCycle = false;

            while (!CheckSky() && escCounter < 10 && !quitCycle)
            {

                if (CaptchaOnScreen(false))
                {
                    Log.W($"captcha[esc]");
                    quitCycle = true;
                }

                StepBack();

                escCounter++;

                Log.W($"esc {escCounter} pressing");
                Wait(500);
            }

            if (escCounter > 9)
            {

                Log.E($"10 escapes pressed. unknown thing");
                Log.ST();

                ScreenshotError(screenshotAfter10Esc, Cst.SCREENSHOT_AFTER_10_ESC_PATH);

                Restart();
                Wait(300);

            }

        }

        public void AdForCoins()
        {

            RCI(716, 765, 784, 801);
            Log.I($"[{nameof(AdForCoins)}] called. 4s wait");
            Wait(4000);
            G();

            WaitForAdEnd(false);
        }

        public void CheckAdForX3()
        {
            if (!adForX3 || !(DateTime.Now - x3Timer > TimeSpan.FromSeconds(3610.0)))
            {
                return;
            }
            freezeDetectionEnabled = false;
            try
            {
                Log.I($"ad for x3 open[{nameof(CheckAdForX3)}]");
                RCI(311, 44, 459, 68);
                Wait(500);

                if (WaitUntil(() => IsInShop() || CheckGCMenu(false), delegate { }, 15_000, 50) && CheckGCMenu())
                {
                    Log.I("Couldn't open shop. Will check again in 10 mins");
                    x3Timer = DateTime.Now - TimeSpan.FromMinutes(50);
                    return;
                }

                Log.I("Shop opened");
                Wait(300);

                RCI(1253, 93, 1337, 114);
                G();
                Log.I($"wait for loading[{nameof(CheckAdForX3)}]");
                bool quitCycle = false;
                if (WaitUntil(() => P(78, 418) == Col(98, 87, 73) || quitCycle, () =>
                {
                    if (CheckSky() && P(158, 795) == Col(98, 87, 73))
                    {
                        quitCycle = true;
                    }
                }, 15000, 150))
                {
                    Wait(400);
                    G();
                    if (P(147, 746) == Col(98, 87, 73))
                    {
                        Log.O("connection lost. Will check again in 10 mins");
                        x3Timer = DateTime.Now - TimeSpan.FromMinutes(50);
                        WaitUntilDeferred(() => CheckGCMenu(), StepBack, 3100, 500);
                        Wait(500);
                        return;
                    }
                    Log.I("opened");
                    if (P(1365, 819) == Col(97, 86, 73))
                    {
                        Log.N("x3 is active. Will be checked after 3610 sec");
                        x3Timer = DateTime.Now;
                        File.WriteAllText(Cst.TIMER_X3_FILE_PATH, x3Timer.ToString("O"));
                        WaitUntilDeferred(() => CheckGCMenu(), StepBack, 3100, 500);
                    }
                    else if (PixelIn(140, 253, 592, 367, Col(82, 255, 82)))
                    {
                        Log.I($"click on ad and 2 s wait[{nameof(CheckAdForX3)}]");
                        RCI(212, 634, 446, 670);
                        Wait(2000);
                        G();
                        if (P(78, 418) == Col(98, 87, 73))
                        {
                            Log.O($"ad didn't open. disable ad for x3");
                            OnDisableAdForSpeed?.Invoke();
                            adForX3 = false;
                            WaitUntilDeferred(() => CheckGCMenu(), StepBack, 3100, 500);
                            Wait(300);
                        }
                        else
                        {
                            Log.I($"ad started. 4.5 s wait[{nameof(CheckAdForX3)}]");
                            Wait(4500);
                            G();
                            WaitForAdEnd(x3Ad: true);
                        }
                    }
                    else
                    {
                        Log.O("can't see ad for x3. disable ad for x3");
                        OnDisableAdForSpeed?.Invoke();
                        adForX3 = false;
                        WaitUntilDeferred(() => CheckGCMenu(), StepBack, 3100, 500);
                        Wait(300);
                    }
                }
                else
                {
                    OnDisableAdForSpeed?.Invoke();
                    adForX3 = false;
                    if (quitCycle)
                    {
                        Log.N("no internet");
                    }
                    else
                    {
                        Log.N($"too long loading. restart will be called[{nameof(CheckAdForX3)}]");
                        Restart();
                    }
                    Wait(300);
                }
            }
            finally
            {
                freezeDetectionEnabled = true;
            }
        }

        public bool CloseOverlap()
        {
            G();
            if (CheckOnHint())
            {
                return true;
            }
            if (CaptchaOnScreen(false))
            {
                Log.I("captcha");
                return true;
            }
            if (IsItemOnScreen(false))
            {
                if (CheckItemOnScreen(Cst.BStoneColor))
                {
                    return true;
                }
                if (CheckItemOnScreen(Cst.AStoneColor))
                {
                    return true;
                }
                if (CheckItemOnScreen(Cst.SStoneColor))
                {
                    return true;
                }
                if (CheckItemOnScreen(Cst.LStoneColor))
                {
                    return true;
                }
                CheckRunePanel(false);
            }
            if (IsDungeonOpen())
            {
                Log.Q("Close dungeon");
                WaitUntilDeferred(() => CheckGCMenu(), StepBack, 5100, 500);
                if (CheckSky())
                {
                    return true;
                }
            }
            if (IsInDungeonList())
            {
                Log.Q("Close dungeon list");
                WaitUntilDeferred(() => CheckGCMenu(), StepBack, 5100, 500);
                if (CheckSky())
                {
                    return true;
                }
            }
            if (IsInForge())
            {
                QuitForge();
                if (CheckSky())
                {
                    return true;
                }
            }
            ClosePopup();
            CheckPausePanel(false);
            CheckSkipPanel(false);
            CheckHeroPanel(false);
            CheckChooseClassPanel(false);
            CheckShop(false);
            return false;
        }

        public void WaitForAdAndWatch()
        {
            if ((!adAfterSkipOnly || isSkip) && (waitForAd > 2) && adForCoins && (adDuringX3 || DateTime.Now - x3Timer > TimeSpan.FromSeconds(1205)))
            {
                Log.I($"waiting ad for coins button");
                Wait(400);

                if (WaitUntil(() => IsAdForCoinsOnScreen(), delegate { }, 400, 10))
                {
                    Log.I($"button detected. ad for coins calling");
                    AdForCoins();
                    waitForAd = 0;
                }
                else
                {
                    Log.N($"button was not detected. continue");
                }
            }
        }

        public bool CoinFlip(double trueChance = 0.5)
        {
            return rand.NextDouble() < trueChance;
        }

        public bool ActivationWaitBreakCondition()
        {
            return !CheckSky() || CheckGCMenu(false) || dungeonFarm && WaitIfDragonTimer(false);
        }

        /// <summary>
        /// true if waited, false if breakCondition
        /// </summary>
        /// <param name="breakCondition"></param>
        /// <param name="actionBetweenChecks"></param>
        /// <returns></returns>
        public bool HeroClickWait(Func<bool> breakCondition, Action actionBetweenChecks)
        {
            int waitAmount = rand.Next(heroClickWaitMin, heroClickWaitMax);
            if (waitAmount <= 0)
            {
                return true;
            }
            if (WaitUntil(breakCondition, actionBetweenChecks, waitAmount, 10))
            {
                Log.D("Stop hero waiting on breakCondition");
                return false;
            }
            return true;
        }

        /// <summary>
        /// true if waited, false if breakCondition
        /// </summary>
        /// <param name="breakCondition"></param>
        /// <param name="actionBetweenChecks"></param>
        /// <returns></returns>
        public bool CastWait(Func<bool> breakCondition, Action actionBetweenChecks)
        {
            int waitAmount = rand.Next(waitBetweenCastsMin, waitBetweenCastsMax);
            if (waitAmount <= 0)
            {
                return true;
            }
            if (WaitUntil(breakCondition, actionBetweenChecks, waitAmount, 10))
            {
                Log.D("Stop cast waiting on breakCondition");
                return false;
            }
            return true;
        }

        /// <summary>
        /// true if waited, false if breakCondition
        /// </summary>
        /// <param name="breakCondition"></param>
        /// <param name="actionBetweenChecks"></param>
        /// <param name="waitAmount"></param>
        /// <returns></returns>
        public bool WaitConditional(Func<bool> breakCondition, Action actionBetweenChecks, int waitAmount)
        {
            if (WaitUntil(breakCondition, actionBetweenChecks, waitAmount, 10))
            {
                Log.D("Stop on wait conditional");
                return false;
            }
            return true;
        }

        public void DeathAltar(out bool cancel)
        {
            cancel = false;
            if (deathAltar && !deathAltarUsed && P(834, 94) == Col(232, 77, 77))
            {
                RCI(Cst.AltarBounds);
                if (!HeroClickWait(ActivationWaitBreakCondition, delegate { }))
                {
                    cancel = true;
                }
                deathAltarUsed = true;
            }
        }

        /// <summary>
        /// true if ok. Otherwise false + made restart before return
        /// </summary>
        /// <returns></returns>
        public bool CheckBattleLength()
        {
            TimeSpan currentBattleLength = GetCurrentBattleLength();
            if (currentBattleLength > TimeSpan.FromMilliseconds(maxBattleLength))
            {
                Log.E($"battle length: {currentBattleLength}. restart will be called");
                Log.ST();

                ScreenshotError(screenshotLongWave, Cst.SCREENSHOT_LONG_WAVE_PATH);

                Restart();
                return false;
            }
            return true;
        }

        public bool LowHp()
        {
            G();
            return P(864, 54) == Cst.Black;
        }

        public bool SmithAndHealAltar()
        {

            if ((thisSmithSlot != -1 || healAltar) && LowHp())
            {
                if (thisSmithSlot != -1 && P(smithX, smithY) == Cst.BlueLineColor && !CheckGCMenu())
                {
                    PressHero(thisSmithSlot);
                    Log.I("smith clicked");
                    if (!HeroClickWait(ActivationWaitBreakCondition, delegate { }))
                    {
                        Log.D("Cancel by smith");
                        return false;
                    }
                }
                else if (healAltar && !healAltarUsed)
                {
                    RCI(Cst.AltarBounds);
                    Log.I("altar clicked");
                    healAltarUsed = true;
                    if (!HeroClickWait(ActivationWaitBreakCondition, delegate { }))
                    {
                        Log.D("Cancel by heal altar");
                        return false;
                    }
                }
            }
            return true;
        }

        public void PressHero(int slot)
        {
            if (pressFixedPointInHero)
            {
                (int xp, int yp) clickPos = heroPressCoords[slot];
                LC((int)(Cst.HerosBounds[slot].x1 + (Cst.HerosBounds[slot].x2 - Cst.HerosBounds[slot].x1) * (float)clickPos.xp / 100), (int)(Cst.HerosBounds[slot].y1 + (Cst.HerosBounds[slot].y2 - Cst.HerosBounds[slot].y1) * (float)clickPos.yp / 100));
            }
            else
            {
                RCI(Cst.HerosBounds[slot]);
            }
        }

        public void ActivateHeroes()
        {
            Log.I($"{nameof(ActivateHeroes)}");
            if (autobattleMode)
            {
                Log.W($"Got in {nameof(ActivateHeroes)} when {nameof(autobattleMode)} = {autobattleMode}");
                QuitBattle();
                return;
            }

            bool quitActivating = false;

            while (CheckSky() && !CheckGCMenu(false) && !quitActivating)
            {
                AddSpeed();
                CollectMimic();
                CheckSkipPanel();
                ChronoClick(out bool cancel);
                if (cancel)
                {
                    Log.D("Cancel by chrono 1");
                    goto ActivationQuit;
                }

                C();

                int[] castPattern = GenerateActivationSequence(!usedSingleClickHeros);
                usedSingleClickHeros = true;

                foreach (int slot in castPattern)
                {
                    (int lx, int ly) = Cst.HerosBlueLinePositions[slot];
                    Bounds heroBounds = Cst.HerosBounds[slot];
                    if (pressAllHeroesOnCast || P(lx, ly) == Cst.BlueLineColor)
                    {
                        if (CheckGCMenu())
                        {
                            Log.I("gc menu detected while activating heroes");
                            goto ActivationQuit;
                        }

                        PressHero(slot);

                        if (!HeroClickWait(ActivationWaitBreakCondition, delegate { }))
                        {
                            Log.D($"Cancel by clickable {slot}");
                            goto ActivationQuit;
                        }
                    }
                    if (!SmithAndHealAltar())
                    {
                        goto ActivationQuit;
                    }
                }

                G();
                if (thisPureSlot != -1 && pwOnBoss && P(957, 96) == Col(232, 77, 77) && !pwTimer)
                {
                    Log.I("boss hp bar detected");
                    pwBossTimer = DateTime.Now;
                    pwTimer = true;
                    G();
                }

                if (thisPureSlot != -1 && P(pwX, pwY) == Cst.BlueLineColor)
                {
                    if (pwOnBoss && !dungeonFarmGlobal)
                    {
                        if (P(809, 95) == Cst.White || (((DateTime.Now - pwBossTimer > TimeSpan.FromMilliseconds((double)bossPause * 0.7) && DateTime.Now - x3Timer <= TimeSpan.FromSeconds(1205.0)) || (DateTime.Now - pwBossTimer > TimeSpan.FromMilliseconds(bossPause) && DateTime.Now - x3Timer > TimeSpan.FromSeconds(1205.0))) && pwTimer))
                        {
                            PressHero(thisPureSlot);
                            if (!HeroClickWait(ActivationWaitBreakCondition, delegate { }))
                            {
                                Log.D("Cancel by pw 1");
                                goto ActivationQuit;
                            }
                        }
                    }
                    else
                    {
                        PressHero(thisPureSlot);
                        if (!HeroClickWait(ActivationWaitBreakCondition, delegate { }))
                        {
                            Log.D("Cancel by pw 2");
                            goto ActivationQuit;
                        }
                    }
                }

                ChronoClick(out cancel);
                if (cancel)
                {
                    Log.D("Cancel by chrono 2");
                    goto ActivationQuit;
                }

                if (!CheckBattleLength())
                {
                    goto ActivationQuit;
                }

                if (!CastWait(ActivationWaitBreakCondition, delegate { }))
                {
                    Log.D("Cancel by cast");
                    goto ActivationQuit;
                }

                Wait(50);

            }
        ActivationQuit:
            Log.I($"Quit {nameof(ActivateHeroes)}");

            ;

        }

        public void ActivateHeroesDun()
        {

            Log.I($"{nameof(ActivateHeroesDun)}");
            bool quitActivating = false;

            while (CheckSky() && !CheckGCMenu(false) && !quitActivating)
            {

                AddSpeed();
                ChronoClick(out bool cancel);
                if (cancel)
                {
                    Log.D("Cancel by chrono 1");
                    goto ActivationQuit;
                }

                C();

                if (!SmithAndHealAltar())
                {
                    goto ActivationQuit;
                }

                int[] castPattern = GenerateActivationSequence(!usedSingleClickHeros);
                usedSingleClickHeros = true;

                foreach (int slot in castPattern)
                {
                    (int lx, int ly) = Cst.HerosBlueLinePositions[slot];
                    Bounds heroBounds = Cst.HerosBounds[slot];
                    bool firstUse = singleClickSlots.Contains(slot);
                    if (firstUse || (pressAllHeroesOnCast || P(lx, ly) == Cst.BlueLineColor) && !CheckGCMenu())
                    {
                        PressHero(slot);

                        if (!HeroClickWait(ActivationWaitBreakCondition, delegate { }))
                        {
                            goto ActivationQuit;
                        }
                        G();

                        if (firstUse)
                        {
                            Log.T($"Press slot {slot}");
                            if (P(lx, ly) != Cst.Black)
                            {
                                Log.T($"Didn't press hero {slot}");
                                Wait(200);
                                PressHero(slot);
                                if (!HeroClickWait(ActivationWaitBreakCondition, delegate { }))
                                {
                                    goto ActivationQuit;
                                }
                            }
                        }
                        if (ActivationWaitBreakCondition())
                        {
                            goto ActivationQuit;
                        }
                    }
                    if (!SmithAndHealAltar())
                    {
                        goto ActivationQuit;
                    }
                }

                if (thisPureSlot != -1 && P(pwX, pwY) == Cst.BlueLineColor)
                {
                    if (P(1407, 159) != Cst.CastleUpgradeColor)
                    {
                        PressHero(thisPureSlot);
                        if (!HeroClickWait(ActivationWaitBreakCondition, delegate { }))
                        {
                            Log.D("Cancel by pw");
                            goto ActivationQuit;
                        }
                        G();
                    }
                }

                ChronoClick(out cancel);
                if (cancel)
                {
                    Log.D("Cancel by chrono 2");
                    goto ActivationQuit;
                }
                DeathAltar(out cancel);
                if (cancel)
                {
                    Log.D("Cancel by DeathAltar");
                    goto ActivationQuit;
                }

                if (!CastWait(ActivationWaitBreakCondition, delegate { }))
                {
                    goto ActivationQuit;
                }

                if (!CheckBattleLength() || WaitIfDragonTimer())
                {
                    goto ActivationQuit;
                }

                Wait(50);

            }
        ActivationQuit:

            Log.I($"Quit {nameof(ActivateHeroesDun)}");
            if (dungeonToFarm.IsDungeon() && CheckGCMenu())
            {
                Wait(400);
            }

        }
    }
}
