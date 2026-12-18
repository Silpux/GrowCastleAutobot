using gca.Classes;
using gca.Classes.MouseMove;
using gca.Script;
using gca.Structs;
using System.Drawing.Imaging;
using System.Text;
using System.Windows;
using static gca.Classes.Utils;
using static gca.Classes.WinAPI;

namespace gca
{
    public partial class Autobot
    {

        private readonly List<ScreenshotEntry> frameHistory = new();
        private readonly TimeSpan freezeDuration = TimeSpan.FromSeconds(2);
        private readonly TimeSpan minTimeToDetectFreeze = TimeSpan.FromSeconds(1);

        private System.Drawing.Size lastSize = System.Drawing.Size.Empty;

        private bool freezeDetectionEnabled = true;

        public int CaptureFlags { get; set; }
        private int ldRenderShiftX = 0;
        private int ldRenderShiftY = 0;

        public void CheckForFreeze(Bitmap currentScreen, DateTime timestamp)
        {
            if (!freezeDetectionEnabled)
            {
                return;
            }

            System.Drawing.Size size = currentScreen.Size;

            frameHistory.RemoveAll(entry => (timestamp - entry.Timestamp) > freezeDuration);

            if (size != lastSize)
            {
                frameHistory.Clear();
                lastSize = size;
            }

            frameHistory.Add(new ScreenshotEntry { Hash = BmpHash(currentScreen), Timestamp = timestamp });

            if (frameHistory.Count >= 10 && AllBitmapsEqual(frameHistory) && frameHistory[^1].Timestamp - frameHistory[0].Timestamp >= minTimeToDetectFreeze)
            {
                OnWindowFreezeDetected();
            }
        }

        private void OnWindowFreezeDetected()
        {

            if (screenshotOnFreezing)
            {
                Screenshot(currentScreen, Cst.SCREENSHOT_ON_FREEZE_PATH);
            }

            Log.F($"Freeze detected. Will reset");
            Thread.Sleep(100);
            Reset();

            restartRequested = true;
            Halt();
        }

        /// <summary>
        /// getscreen
        /// </summary>
        private void G(bool saveScreen = false) => Getscreen(saveScreen);

        private void Getscreen(bool saveScreen = false)
        {
#if false
            CheckWindowState();
#endif
            if (backgroundMode)
            {
                currentScreen = CaptureWindow(captureHwnd);
                if (monitorFreezing)
                {
                    CheckForFreeze(currentScreen, DateTime.Now);
                }
            }
            else
            {
                currentScreen = CaptureScreen();
            }
            screenshotCache.AddScreenshot(currentScreen, saveScreen);
            if (screenshotPopups && DateTime.Now - lastPopupScreenshot > popupScreenshotInterval && IsPopupOnCurrentScreen())
            {
                Log.P("Popup detected. Will screenshot");
                Screenshot(currentScreen, Cst.SCREENSHOT_POPUPS_PATH);
                lastPopupScreenshot = DateTime.Now;
            }
        }

        private void ScreenshotError(bool save, string relativePath, bool ignoreCache = false)
        {
            OnScriptError?.Invoke();
            if (save)
            {
                Screenshot(currentScreen, relativePath);
            }
            if (!ignoreCache && saveScreenshotsOnError)
            {
                screenshotCache.SaveAllToFolder(Cst.SCREENSHOT_ERROR_SCREEN_CACHE_PATH);
            }
        }

        public Bitmap CaptureArea(int x, int y, int width, int height)
        {

            Bitmap bmp = null!;
            if (currentScreen == null || currentScreen.Width != width || currentScreen.Height != height)
            {
                bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            }
            else
            {
                bmp = currentScreen;
            }
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(x, y, 0, 0, new System.Drawing.Size(width, height), CopyPixelOperation.SourceCopy);
            }
            return bmp;
        }

        public Bitmap CaptureWindow(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero)
            {
                throw new ArgumentException("Invalid HWND");
            }

            if (!WinAPI.GetWindowRect(hWnd, out WinAPI.RECT rect))
            {
                throw new Exception("Could not get window bounds");
            }

            int width = rect.Right - rect.Left;
            int height = rect.Bottom - rect.Top;

            Bitmap bmp = null!;

            if (currentScreen == null || currentScreen.Width != width || currentScreen.Height != height)
            {
                bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            }
            else
            {
                bmp = currentScreen;
            }

            using (Graphics gfxBmp = Graphics.FromImage(bmp))
            {
                IntPtr hdcBitmap = gfxBmp.GetHdc();

                bool succeeded = WinAPI.PrintWindow(hWnd, hdcBitmap, CaptureFlags);
                gfxBmp.ReleaseHdc(hdcBitmap);

                if (!succeeded)
                {
                    bmp.Dispose();
                    throw new Exception("PrintWindow failed");
                }
            }

            return bmp;
        }

        public Bitmap CaptureScreen()
        {
            Bitmap bmp = null!;

            if (currentScreen == null || currentScreen.Width != DisplayInfo.Width || currentScreen.Height != DisplayInfo.Height)
            {
                bmp = new Bitmap(DisplayInfo.Width, DisplayInfo.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            }
            else
            {
                bmp = currentScreen;
            }
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(DisplayInfo.X, DisplayInfo.Y, 0, 0, bmp.Size, CopyPixelOperation.SourceCopy);
            }
            return bmp;
        }

        private nint WndFind(string windowName)
        {
            return WinAPI.FindWindow(null!, windowName);
        }

        /// <summary>
        /// Pxl
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        private Color P(int x, int y) => Pxl(x, y);
        private Color P(Tupfel point) => Pxl(point.x, point.y);

        private Color Pxl(int x, int y)
        {
            if (currentScreen is null)
            {
                G();
            }

            x -= Cst.RENDER_DEFAULT_SHIFT_X;
            y -= Cst.RENDER_DEFAULT_SHIFT_Y;

            if (!captureInnerWindow)
            {
                x += ldRenderShiftX;
                y += ldRenderShiftY;
            }

            if (x < 0 || y < 0)
            {
                coordNotTakenCounter++;
                Log.E($"Wrong coordinates to take pixel: ({x}, {y})");
                return Color.Black;
            }
            else if (x >= currentScreen!.Width || y >= currentScreen.Height)
            {
                coordNotTakenCounter++;
                Log.E($"Wrong coordinates: ({x}, {y}). bmp size: ({currentScreen.Width}, {currentScreen.Height})");

                if (!CheckWindowState())
                {
                    Log.E($"Getscreen again");
                    G();
                    if (x >= currentScreen.Width || y >= currentScreen.Height)
                    {
                        Log.E($"Point is still outside of bounds");
                        return Color.Black;
                    }
                }
                else
                {
                    Log.E($"Window was not minimized");
                    return Color.Black;
                }

            }
            if (coordNotTakenCounter > 30)
            {
                ScreenshotError(screenshotOnEsc, Cst.SCREENSHOT_ON_ESC_PATH);
                Log.F("Coordinated are outside of LDPlayer window. Couldn't fix LDPlayer window");
                Halt();
            }
            return currentScreen.GetPixel(x, y);

        }

        private void MoveCursorTo(int x, int y)
        {
            MouseMovement movement = new BezierMouseMovement(new PointF(previousMousePosition.x, previousMousePosition.y), new PointF(x, y));
            movement.SpeedFactor = 1f;

            foreach (var p in movement.GetPoints())
            {
                SetCursor((int)p.X, (int)p.Y);
                Wait(1);
            }

            previousMousePosition.x = x;
            previousMousePosition.y = y;
        }

        /// <summary>
        /// Set cursor position directly
        /// </summary>
        private void SetCursor(int x, int y)
        {
            if (backgroundMode)
            {
                MoveBackground(renderHwnd, x, y);
            }
            else
            {
                x += DisplayInfo.X;
                y += DisplayInfo.Y;
                SetCursorPos(x, y);
            }
        }

        /// <summary>
        /// Move cursor to coords. If simulateMouseMovement is true => will move smoothly
        /// </summary>
        private void Move(int x, int y)
        {
            if (simulateMouseMovement)
            {
                MoveCursorTo(x, y);
            }
            else
            {
                SetCursor(x, y);
            }
        }

        /// <summary>
        /// Depends on backgroundMode
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        private void LC(int x, int y) => LClick(x, y);

        /// <summary>
        /// Depends on backgroundMode
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        private void LClick(int x, int y)
        {

            if (simulateMouseMovement)
            {
                MoveCursorTo(x, y);
            }

            if (backgroundMode)
            {
                LeftClickBackground(renderHwnd, x, y);
            }
            else
            {
                LeftClick(x, y);
            }
        }

        private void DblClick(int x, int y)
        {
            LC(x, y);
            Wait(100);
            LC(x, y);
        }

        /// <summary>
        /// Depends on backgroundMode
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        private void RClick(int x, int y)
        {

            if (simulateMouseMovement)
            {
                MoveCursorTo(x, y);
            }

            if (backgroundMode)
            {
                RightClickBackground(renderHwnd, x, y);
            }
            else
            {
                RightClick(x, y);
            }
        }

        /// <summary>
        /// RandomClickIn
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        private void RCI(int x1, int y1, int x2, int y2) => RandomClickIn(x1, y1, x2, y2);
        private void RCI(Bounds bounds) => RCI(bounds.x1, bounds.y1, bounds.x2, bounds.y2);

        private void StepBack()
        {
            ClickBackButton();
        }

        private void RandomClickIn(int x1, int y1, int x2, int y2)
        {
            LC(x1 + (int)((x2 - x1) * rand.NextDouble()), y1 + (int)((y2 - y1) * rand.NextDouble()));
        }

        /// <summary>
        /// RandomMoveIn
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        private void RMI(int x1, int y1, int x2, int y2) => RandomMoveIn(x1, y1, x2, y2);
        private void RMI(Bounds bounds) => RandomMoveIn(bounds.x1, bounds.y1, bounds.x2, bounds.y2);

        private void RandomMoveIn(int x1, int y1, int x2, int y2)
        {
            Move(x1 + (int)((x2 - x1) * rand.NextDouble()), y1 + (int)((y2 - y1) * rand.NextDouble()));
        }

        /// <summary>
        /// Ignores background mode
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        private void RandomMoveInNoBackground(int x1, int y1, int x2, int y2)
        {
            SetCursorPos(x1 + (int)((x2 - x1) * rand.NextDouble()), y1 + (int)((y2 - y1) * rand.NextDouble()));
        }
        private void RandomMoveInNoBackground(Bounds bounds) => RandomMoveInNoBackground(bounds.x1, bounds.y1, bounds.x2, bounds.y2);


        private void RandomDblClickIn(int x1, int y1, int x2, int y2)
        {
            DblClick(x1 + (int)((x2 - x1) * rand.NextDouble()), y1 + (int)((y2 - y1) * rand.NextDouble()));
        }

        /// <summary>
        /// Depends on backgroundMode
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="delta"></param>
        private void Mouse_Wheel(int x, int y, int delta)
        {

            Move(x, y);

            if (backgroundMode)
            {
                WheelBackground(renderHwnd, x, y, delta);
            }
            else
            {
                ScrollWheel(delta);
            }
        }

        /// <summary>
        /// This will bring window to top, because otherwise key will not be pressed
        /// </summary>
        /// <param name="key"></param>
        private void SendKey(Enums.Keys key)
        {
            IntPtr wParam = (IntPtr)key;
            SetForegroundWindow(hwnd);
            SendMessage(hwnd, WM_KEYDOWN, wParam, 0);
            SendMessage(hwnd, WM_KEYUP, wParam, 0);
        }

        private void RandomWait(int min, int max)
        {
            int wait = rand.Next(min, max + 1);
            Log.T($"Wait {wait} ms.");
            Wait(wait);
        }

        public unsafe bool PixelIn(int x1, int y1, int x2, int y2, Color targetColor, out (int x, int y) ret)
        {
            ret = (-1, -1);
            Rectangle rect = new Rectangle(0, 0, currentScreen.Width, currentScreen.Height);
            BitmapData data = currentScreen.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);

            try
            {
                int stride = data.Stride;
                IntPtr ptr = data.Scan0;
                int width = currentScreen.Width;
                int height = currentScreen.Height;

                x2 = Math.Min(x2, width - 1);
                y2 = Math.Min(y2, height - 1);

                int target = targetColor.ToArgb();

                byte* scan0 = (byte*)ptr;
                for (int y = y1; y <= y2; y++)
                {
                    byte* row = scan0 + y * stride;
                    for (int x = x1; x <= x2; x++)
                    {
                        int pixel = *(int*)(row + x * 4);
                        if (pixel == target)
                        {
                            ret = (x, y);
                            return true;
                        }
                    }
                }
            }
            finally
            {
                currentScreen.UnlockBits(data);
            }

            return false;
        }


        public unsafe bool PixelInUTDRTL(int x1, int y1, int x2, int y2, Color targetColor, out (int x, int y) ret)
        {
            ret = (-1, -1);
            Rectangle rect = new Rectangle(0, 0, currentScreen.Width, currentScreen.Height);
            BitmapData data = currentScreen.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);

            try
            {
                int stride = data.Stride;
                IntPtr ptr = data.Scan0;
                int width = currentScreen.Width;
                int height = currentScreen.Height;

                x2 = Math.Min(x2, width - 1);
                y2 = Math.Min(y2, height - 1);

                int target = targetColor.ToArgb();

                byte* scan0 = (byte*)ptr;
                for (int x = x2; x >= x1; x--)
                {
                    for (int y = y1; y <= y2; y++)
                    {
                        int pixel = *(int*)(scan0 + y * stride + x * 4);
                        if (pixel == target)
                        {
                            ret = (x, y);
                            return true;
                        }
                    }
                }
            }
            finally
            {
                currentScreen.UnlockBits(data);
            }

            return false;
        }

        public bool PixelIn(Bounds bounds, Color targetColor, out (int x, int y) ret)
        {
            return PixelIn(bounds.x1, bounds.y1, bounds.x2, bounds.y2, targetColor, out ret);
        }
        public bool PixelInUTDRTL(Bounds bounds, Color targetColor, out (int x, int y) ret)
        {
            return PixelInUTDRTL(bounds.x1, bounds.y1, bounds.x2, bounds.y2, targetColor, out ret);
        }

        public bool PixelIn(int x1, int y1, int x2, int y2, Color color)
        {

            if (currentScreen == null)
            {
                Getscreen();
            }

            return PixelIn(x1, y1, x2, y2, color, out _);
        }

        public bool PixelIn(Bounds bounds, Color color)
        {
            return PixelIn(bounds.x1, bounds.y1, bounds.x2, bounds.y2, color, out _);
        }

        public unsafe bool PxlCountEnough(int x1, int y1, int x2, int y2, Color targetColor, int amount)
        {
            if (currentScreen == null)
            {
                Getscreen();
            }

            int count = 0;

            Rectangle rect = new Rectangle(0, 0, currentScreen!.Width, currentScreen!.Height);
            BitmapData data = currentScreen.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);

            try
            {
                int stride = data.Stride;
                IntPtr ptr = data.Scan0;
                int width = currentScreen.Width;
                int height = currentScreen.Height;

                x1 = Math.Max(0, x1);
                y1 = Math.Max(0, y1);
                x2 = Math.Min(x2, width - 1);
                y2 = Math.Min(y2, height - 1);

                int target = targetColor.ToArgb();

                byte* scan0 = (byte*)ptr;
                for (int y = y1; y <= y2; y++)
                {
                    byte* row = scan0 + y * stride;
                    for (int x = x1; x <= x2; x++)
                    {
                        int pixel = *(int*)(row + x * 4);
                        if (pixel == target)
                        {
                            count++;
                            if (count >= amount)
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            finally
            {
                currentScreen.UnlockBits(data);
            }

            return false;
        }
        public unsafe bool PxlCountEnough(Bounds bounds, Color targetColor, int amount)
        {
            return PxlCountEnough(bounds.x1, bounds.y1, bounds.x2, bounds.y2, targetColor, amount);
        }

        public Bounds GetColorBounds(Bounds bounds, Color targetColor)
        {
            int leftX = -1;
            int rightX = -1;
            int topY = -1;
            int bottomY = -1;

            for (int x = bounds.x1; x <= bounds.x2; x++)
            {
                if (PixelIn(new Bounds(x, bounds.y1, x, bounds.y2), targetColor))
                {
                    leftX = x;
                    break;
                }
            }
            for (int x = bounds.x2; x >= bounds.x1; x--)
            {
                if (PixelIn(new Bounds(x, bounds.y1, x, bounds.y2), targetColor))
                {
                    rightX = x;
                    break;
                }
            }
            for (int y = bounds.y1; y <= bounds.y2; y++)
            {
                if (PixelIn(new Bounds(bounds.x1, y, bounds.x2, y), targetColor))
                {
                    topY = y;
                    break;
                }
            }
            for (int y = bounds.y2; y >= bounds.y1; y--)
            {
                if (PixelIn(new Bounds(bounds.x1, y, bounds.x2, y), targetColor))
                {
                    bottomY = y;
                    break;
                }
            }

            return new Bounds(leftX, topY, rightX, bottomY);
        }

        public unsafe int PxlCount(int x1, int y1, int x2, int y2, Color targetColor)
        {
            if (currentScreen == null)
            {
                Getscreen();
            }

            int count = 0;

            Rectangle rect = new Rectangle(0, 0, currentScreen!.Width, currentScreen!.Height);
            BitmapData data = currentScreen.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);

            try
            {
                int stride = data.Stride;
                IntPtr ptr = data.Scan0;
                int width = currentScreen.Width;
                int height = currentScreen.Height;

                x1 = Math.Max(0, x1);
                y1 = Math.Max(0, y1);
                x2 = Math.Min(x2, width - 1);
                y2 = Math.Min(y2, height - 1);

                int target = targetColor.ToArgb();

                byte* scan0 = (byte*)ptr;
                for (int y = y1; y <= y2; y++)
                {
                    byte* row = scan0 + y * stride;
                    for (int x = x1; x <= x2; x++)
                    {
                        int pixel = *(int*)(row + x * 4);
                        if (pixel == target)
                        {
                            count++;
                        }
                    }
                }
            }
            finally
            {
                currentScreen.UnlockBits(data);
            }

            return count;
        }

        public unsafe int PxlCount(Bounds bounds, Color targetColor)
        {
            return PxlCount(bounds.x1, bounds.y1, bounds.x2, bounds.y2, targetColor);
        }

        public int[] GetRandomCastOrder(bool includeSingleClick)
        {

            bool[,] matrix;
            if (includeSingleClick)
            {
                matrix = MatrixCopy(buildMatrix);
                foreach (var c in singleClickSlots)
                {
                    (int y, int x) = GetMatrixPosition(c);
                    matrix[y, x] = true;
                }
            }
            else
            {
                matrix = buildMatrix;
            }

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            var rnd = new Random();

            var positions = new List<(int y, int x)>(15);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j])
                    {
                        positions.Add((i, j));
                    }
                }
            }

            if (positions.Count == 0)
            {
                return new int[] { };
            }

            var current = positions[rnd.Next(positions.Count)];
            var sequence = new List<(int y, int x)> { current };
            positions.Remove(current);

            while (positions.Count > 0)
            {
                int minDist = int.MaxValue;
                var closest = new List<(int y, int x)>(15);

                foreach (var pos in positions)
                {
                    int dx = Math.Abs(pos.x - current.x);
                    int dy = Math.Abs(pos.y - current.y);
                    int dist = Math.Max(dx, dy);

                    if (dist < minDist)
                    {
                        minDist = dist;
                        closest.Clear();
                        closest.Add(pos);
                    }
                    else if (dist == minDist)
                    {
                        closest.Add(pos);
                    }
                }
                var next = closest[rnd.Next(closest.Count)];
                sequence.Add(next);
                positions.Remove(next);
                current = next;
            }

            int[] result = new int[sequence.Count];

            for (int i = 0; i < sequence.Count; i++)
            {
                result[i] = GetSlotIndex(sequence[i]);
            }

            return result;
        }

        private int[] GetPredefinedCastPattern(bool includeSingleClick)
        {
            var p = new List<int>(15);
            for (int i = 0; i < 15; i++)
            {
                if (thisDeck[heroPressOrder[i]] || includeSingleClick && singleClickSlots.Contains(heroPressOrder[i]))
                {
                    p.Add(heroPressOrder[i]);
                }
            }

            if (screwUpCast)
            {
                ScrewUpCast(p);
            }

            return p.ToArray();
        }

        private void ScrewUpCast(List<int> sequence)
        {
            for (int i = 0; i < sequence.Count - 1; i++)
            {
                if(rand.NextDouble() < castHeroOnEndChance)
                {
                    int val = sequence[i];
                    sequence.RemoveAt(i);
                    sequence.Add(val);
                }
                if (rand.NextDouble() < swapNeighbourHerosChance)
                {
                    int t = sequence[i];
                    sequence[i] = sequence[i + 1];
                    sequence[i + 1] = t;
                    i++;
                }
            }
        }

        public int[] GenerateActivationSequence(bool includeSingleClick = false)
        {
            if (randomizeClickSequence)
            {
                return GetRandomCastOrder(includeSingleClick);
            }

            return GetPredefinedCastPattern(includeSingleClick);
        }

        public List<DateTime> GetLastDDSaveList()
        {
            List<DateTime> result = new(10);
            string[] all = Settings.Default.LastDDSave.Split("|");
            if(all.Length != 10)
            {
                for(int i = 0; i < 10; i++)
                {
                    result.Add(DateTime.MinValue);
                }
            }
            else
            {
                for(int i = 0; i < 10; i++)
                {
                    if (DateTime.TryParse(all[i], out DateTime res))
                    {
                        result.Add(res);
                        continue;
                    }
                    result.Add(DateTime.MinValue);
                }
            }
            return result;

        }

        public string ToLastDDSaveString(List<DateTime> list)
        {
            return string.Join("|", list.Select(x => x.ToString("O")));
        }

        public DateTime GetLastDDSave(int idx)
        {
            return GetLastDDSaveList()[idx];
        }

        public void SetLastDDSave(int idx, DateTime dateTime)
        {
            List<DateTime> list = GetLastDDSaveList();
            list[idx] = dateTime;
            Settings.Default.LastDDSave = ToLastDDSaveString(list);
            Settings.Default.Save();
        }

        public static int GetFlagIndex<T>(T value) where T : Enum
        {
            ulong number = Convert.ToUInt64(value);

            if (number == 0)
            {
                return -1;
            }

            int index = 0;

            while ((number & 1) == 0)
            {
                number >>= 1;
                index++;
            }

            return index;
        }

        public unsafe bool IsPlainScreen()
        {

            if (currentScreen == null)
            {
                Getscreen();
            }

            Rectangle rect = new Rectangle(0, 0, currentScreen!.Width, currentScreen!.Height);
            BitmapData data = currentScreen.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);

            try
            {

                int x1 = 42;
                int y1 = 53;
                int x2 = 1449;
                int y2 = 841;

                int step = 13;

                int stride = data.Stride;
                IntPtr ptr = data.Scan0;
                int width = currentScreen.Width;
                int height = currentScreen.Height;

                byte* scan0 = (byte*)ptr;

                int firstPixelColor = *(int*)(scan0 + y1 * stride + x1 * 4);

                for (int y = y1; y <= y2; y+=step)
                {
                    byte* row = scan0 + y * stride;
                    for (int x = x1; x <= x2; x+=step)
                    {
                        int pixel = *(int*)(row + x * 4);
                        if (pixel != firstPixelColor)
                        {
                            return false;
                        }
                    }
                }
            }
            finally
            {
                currentScreen.UnlockBits(data);
            }

            return true;
        }

    }
}
