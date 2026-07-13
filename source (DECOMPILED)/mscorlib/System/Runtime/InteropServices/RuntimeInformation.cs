using System;
using Mono;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200090C RID: 2316
	public static class RuntimeInformation
	{
		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x060055D3 RID: 21971 RVA: 0x001295E5 File Offset: 0x001277E5
		public static string FrameworkDescription
		{
			get
			{
				return "Mono " + Runtime.GetDisplayName();
			}
		}

		// Token: 0x060055D4 RID: 21972 RVA: 0x001295F8 File Offset: 0x001277F8
		public static bool IsOSPlatform(OSPlatform osPlatform)
		{
			switch (Environment.Platform)
			{
			case PlatformID.Win32NT:
				return osPlatform == OSPlatform.Windows;
			case PlatformID.Unix:
				return osPlatform == OSPlatform.Linux;
			case PlatformID.MacOSX:
				return osPlatform == OSPlatform.OSX;
			}
			return false;
		}

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x060055D5 RID: 21973 RVA: 0x0012964E File Offset: 0x0012784E
		public static string OSDescription
		{
			get
			{
				return Environment.OSVersion.VersionString;
			}
		}

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x060055D6 RID: 21974 RVA: 0x0012965A File Offset: 0x0012785A
		public static Architecture OSArchitecture
		{
			get
			{
				if (!Environment.Is64BitOperatingSystem)
				{
					return Architecture.X86;
				}
				return Architecture.X64;
			}
		}

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x060055D7 RID: 21975 RVA: 0x00129666 File Offset: 0x00127866
		public static Architecture ProcessArchitecture
		{
			get
			{
				if (!Environment.Is64BitProcess)
				{
					return Architecture.X86;
				}
				return Architecture.X64;
			}
		}
	}
}
