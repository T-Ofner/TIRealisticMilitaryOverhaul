using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x0200020C RID: 524
	internal static class ConsoleDriver
	{
		// Token: 0x060018B5 RID: 6325 RVA: 0x0005E1E8 File Offset: 0x0005C3E8
		static ConsoleDriver()
		{
			if (!ConsoleDriver.IsConsole)
			{
				ConsoleDriver.driver = ConsoleDriver.CreateNullConsoleDriver();
				return;
			}
			if (Environment.IsRunningOnWindows)
			{
				ConsoleDriver.driver = ConsoleDriver.CreateWindowsConsoleDriver();
				return;
			}
			string environmentVariable = Environment.GetEnvironmentVariable("TERM");
			if (environmentVariable == "dumb")
			{
				ConsoleDriver.is_console = false;
				ConsoleDriver.driver = ConsoleDriver.CreateNullConsoleDriver();
				return;
			}
			ConsoleDriver.driver = ConsoleDriver.CreateTermInfoDriver(environmentVariable);
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x0005E24D File Offset: 0x0005C44D
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static IConsoleDriver CreateNullConsoleDriver()
		{
			return new NullConsoleDriver();
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x0005E254 File Offset: 0x0005C454
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static IConsoleDriver CreateWindowsConsoleDriver()
		{
			return new WindowsConsoleDriver();
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x0005E25B File Offset: 0x0005C45B
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static IConsoleDriver CreateTermInfoDriver(string term)
		{
			return new TermInfoDriver(term);
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x0005E263 File Offset: 0x0005C463
		public static bool Initialized
		{
			get
			{
				return ConsoleDriver.driver.Initialized;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x060018BA RID: 6330 RVA: 0x0005E26F File Offset: 0x0005C46F
		// (set) Token: 0x060018BB RID: 6331 RVA: 0x0005E27B File Offset: 0x0005C47B
		public static ConsoleColor BackgroundColor
		{
			get
			{
				return ConsoleDriver.driver.BackgroundColor;
			}
			set
			{
				if (value < ConsoleColor.Black || value > ConsoleColor.White)
				{
					throw new ArgumentOutOfRangeException("value", "Not a ConsoleColor value.");
				}
				ConsoleDriver.driver.BackgroundColor = value;
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x060018BC RID: 6332 RVA: 0x0005E2A1 File Offset: 0x0005C4A1
		// (set) Token: 0x060018BD RID: 6333 RVA: 0x0005E2AD File Offset: 0x0005C4AD
		public static int BufferHeight
		{
			get
			{
				return ConsoleDriver.driver.BufferHeight;
			}
			set
			{
				ConsoleDriver.driver.BufferHeight = value;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060018BE RID: 6334 RVA: 0x0005E2BA File Offset: 0x0005C4BA
		// (set) Token: 0x060018BF RID: 6335 RVA: 0x0005E2C6 File Offset: 0x0005C4C6
		public static int BufferWidth
		{
			get
			{
				return ConsoleDriver.driver.BufferWidth;
			}
			set
			{
				ConsoleDriver.driver.BufferWidth = value;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x0005E2D3 File Offset: 0x0005C4D3
		public static bool CapsLock
		{
			get
			{
				return ConsoleDriver.driver.CapsLock;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x0005E2DF File Offset: 0x0005C4DF
		// (set) Token: 0x060018C2 RID: 6338 RVA: 0x0005E2EB File Offset: 0x0005C4EB
		public static int CursorLeft
		{
			get
			{
				return ConsoleDriver.driver.CursorLeft;
			}
			set
			{
				ConsoleDriver.driver.CursorLeft = value;
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060018C3 RID: 6339 RVA: 0x0005E2F8 File Offset: 0x0005C4F8
		// (set) Token: 0x060018C4 RID: 6340 RVA: 0x0005E304 File Offset: 0x0005C504
		public static int CursorSize
		{
			get
			{
				return ConsoleDriver.driver.CursorSize;
			}
			set
			{
				ConsoleDriver.driver.CursorSize = value;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060018C5 RID: 6341 RVA: 0x0005E311 File Offset: 0x0005C511
		// (set) Token: 0x060018C6 RID: 6342 RVA: 0x0005E31D File Offset: 0x0005C51D
		public static int CursorTop
		{
			get
			{
				return ConsoleDriver.driver.CursorTop;
			}
			set
			{
				ConsoleDriver.driver.CursorTop = value;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060018C7 RID: 6343 RVA: 0x0005E32A File Offset: 0x0005C52A
		// (set) Token: 0x060018C8 RID: 6344 RVA: 0x0005E336 File Offset: 0x0005C536
		public static bool CursorVisible
		{
			get
			{
				return ConsoleDriver.driver.CursorVisible;
			}
			set
			{
				ConsoleDriver.driver.CursorVisible = value;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060018C9 RID: 6345 RVA: 0x0005E343 File Offset: 0x0005C543
		public static bool KeyAvailable
		{
			get
			{
				return ConsoleDriver.driver.KeyAvailable;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060018CA RID: 6346 RVA: 0x0005E34F File Offset: 0x0005C54F
		// (set) Token: 0x060018CB RID: 6347 RVA: 0x0005E35B File Offset: 0x0005C55B
		public static ConsoleColor ForegroundColor
		{
			get
			{
				return ConsoleDriver.driver.ForegroundColor;
			}
			set
			{
				if (value < ConsoleColor.Black || value > ConsoleColor.White)
				{
					throw new ArgumentOutOfRangeException("value", "Not a ConsoleColor value.");
				}
				ConsoleDriver.driver.ForegroundColor = value;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060018CC RID: 6348 RVA: 0x0005E381 File Offset: 0x0005C581
		public static int LargestWindowHeight
		{
			get
			{
				return ConsoleDriver.driver.LargestWindowHeight;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x0005E38D File Offset: 0x0005C58D
		public static int LargestWindowWidth
		{
			get
			{
				return ConsoleDriver.driver.LargestWindowWidth;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060018CE RID: 6350 RVA: 0x0005E399 File Offset: 0x0005C599
		public static bool NumberLock
		{
			get
			{
				return ConsoleDriver.driver.NumberLock;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060018CF RID: 6351 RVA: 0x0005E3A5 File Offset: 0x0005C5A5
		// (set) Token: 0x060018D0 RID: 6352 RVA: 0x0005E3B1 File Offset: 0x0005C5B1
		public static string Title
		{
			get
			{
				return ConsoleDriver.driver.Title;
			}
			set
			{
				ConsoleDriver.driver.Title = value;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060018D1 RID: 6353 RVA: 0x0005E3BE File Offset: 0x0005C5BE
		// (set) Token: 0x060018D2 RID: 6354 RVA: 0x0005E3CA File Offset: 0x0005C5CA
		public static bool TreatControlCAsInput
		{
			get
			{
				return ConsoleDriver.driver.TreatControlCAsInput;
			}
			set
			{
				ConsoleDriver.driver.TreatControlCAsInput = value;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060018D3 RID: 6355 RVA: 0x0005E3D7 File Offset: 0x0005C5D7
		// (set) Token: 0x060018D4 RID: 6356 RVA: 0x0005E3E3 File Offset: 0x0005C5E3
		public static int WindowHeight
		{
			get
			{
				return ConsoleDriver.driver.WindowHeight;
			}
			set
			{
				ConsoleDriver.driver.WindowHeight = value;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060018D5 RID: 6357 RVA: 0x0005E3F0 File Offset: 0x0005C5F0
		// (set) Token: 0x060018D6 RID: 6358 RVA: 0x0005E3FC File Offset: 0x0005C5FC
		public static int WindowLeft
		{
			get
			{
				return ConsoleDriver.driver.WindowLeft;
			}
			set
			{
				ConsoleDriver.driver.WindowLeft = value;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060018D7 RID: 6359 RVA: 0x0005E409 File Offset: 0x0005C609
		// (set) Token: 0x060018D8 RID: 6360 RVA: 0x0005E415 File Offset: 0x0005C615
		public static int WindowTop
		{
			get
			{
				return ConsoleDriver.driver.WindowTop;
			}
			set
			{
				ConsoleDriver.driver.WindowTop = value;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060018D9 RID: 6361 RVA: 0x0005E422 File Offset: 0x0005C622
		// (set) Token: 0x060018DA RID: 6362 RVA: 0x0005E42E File Offset: 0x0005C62E
		public static int WindowWidth
		{
			get
			{
				return ConsoleDriver.driver.WindowWidth;
			}
			set
			{
				ConsoleDriver.driver.WindowWidth = value;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060018DB RID: 6363 RVA: 0x0005E43B File Offset: 0x0005C63B
		public static bool IsErrorRedirected
		{
			get
			{
				return !ConsoleDriver.Isatty(MonoIO.ConsoleError);
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060018DC RID: 6364 RVA: 0x0005E44A File Offset: 0x0005C64A
		public static bool IsOutputRedirected
		{
			get
			{
				return !ConsoleDriver.Isatty(MonoIO.ConsoleOutput);
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x0005E459 File Offset: 0x0005C659
		public static bool IsInputRedirected
		{
			get
			{
				return !ConsoleDriver.Isatty(MonoIO.ConsoleInput);
			}
		}

		// Token: 0x060018DE RID: 6366 RVA: 0x0005E468 File Offset: 0x0005C668
		public static void Beep(int frequency, int duration)
		{
			ConsoleDriver.driver.Beep(frequency, duration);
		}

		// Token: 0x060018DF RID: 6367 RVA: 0x0005E476 File Offset: 0x0005C676
		public static void Clear()
		{
			ConsoleDriver.driver.Clear();
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x0005E484 File Offset: 0x0005C684
		public static void MoveBufferArea(int sourceLeft, int sourceTop, int sourceWidth, int sourceHeight, int targetLeft, int targetTop)
		{
			ConsoleDriver.MoveBufferArea(sourceLeft, sourceTop, sourceWidth, sourceHeight, targetLeft, targetTop, ' ', ConsoleColor.Black, ConsoleColor.Black);
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x0005E4A4 File Offset: 0x0005C6A4
		public static void MoveBufferArea(int sourceLeft, int sourceTop, int sourceWidth, int sourceHeight, int targetLeft, int targetTop, char sourceChar, ConsoleColor sourceForeColor, ConsoleColor sourceBackColor)
		{
			ConsoleDriver.driver.MoveBufferArea(sourceLeft, sourceTop, sourceWidth, sourceHeight, targetLeft, targetTop, sourceChar, sourceForeColor, sourceBackColor);
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x0005E4C9 File Offset: 0x0005C6C9
		public static void Init()
		{
			ConsoleDriver.driver.Init();
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x0005E4D8 File Offset: 0x0005C6D8
		public static int Read()
		{
			return (int)ConsoleDriver.ReadKey(false).KeyChar;
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x0005E4F3 File Offset: 0x0005C6F3
		public static string ReadLine()
		{
			return ConsoleDriver.driver.ReadLine();
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x0005E4FF File Offset: 0x0005C6FF
		public static ConsoleKeyInfo ReadKey(bool intercept)
		{
			return ConsoleDriver.driver.ReadKey(intercept);
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x0005E50C File Offset: 0x0005C70C
		public static void ResetColor()
		{
			ConsoleDriver.driver.ResetColor();
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x0005E518 File Offset: 0x0005C718
		public static void SetBufferSize(int width, int height)
		{
			ConsoleDriver.driver.SetBufferSize(width, height);
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x0005E526 File Offset: 0x0005C726
		public static void SetCursorPosition(int left, int top)
		{
			ConsoleDriver.driver.SetCursorPosition(left, top);
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x0005E534 File Offset: 0x0005C734
		public static void SetWindowPosition(int left, int top)
		{
			ConsoleDriver.driver.SetWindowPosition(left, top);
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x0005E542 File Offset: 0x0005C742
		public static void SetWindowSize(int width, int height)
		{
			ConsoleDriver.driver.SetWindowSize(width, height);
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060018EB RID: 6379 RVA: 0x0005E550 File Offset: 0x0005C750
		public static bool IsConsole
		{
			get
			{
				if (ConsoleDriver.called_isatty)
				{
					return ConsoleDriver.is_console;
				}
				ConsoleDriver.is_console = ConsoleDriver.Isatty(MonoIO.ConsoleOutput) && ConsoleDriver.Isatty(MonoIO.ConsoleInput);
				ConsoleDriver.called_isatty = true;
				return ConsoleDriver.is_console;
			}
		}

		// Token: 0x060018EC RID: 6380
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool Isatty(IntPtr handle);

		// Token: 0x060018ED RID: 6381
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int InternalKeyAvailable(int ms_timeout);

		// Token: 0x060018EE RID: 6382
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal unsafe static extern bool TtySetup(string keypadXmit, string teardown, out byte[] control_characters, out int* address);

		// Token: 0x060018EF RID: 6383
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool SetEcho(bool wantEcho);

		// Token: 0x060018F0 RID: 6384
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool SetBreak(bool wantBreak);

		// Token: 0x04000C8A RID: 3210
		internal static IConsoleDriver driver;

		// Token: 0x04000C8B RID: 3211
		private static bool is_console;

		// Token: 0x04000C8C RID: 3212
		private static bool called_isatty;
	}
}
