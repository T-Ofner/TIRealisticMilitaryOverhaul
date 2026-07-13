using System;

namespace UnityEngine
{
	// Token: 0x020000C6 RID: 198
	public enum RuntimePlatform
	{
		// Token: 0x04000224 RID: 548
		OSXEditor,
		// Token: 0x04000225 RID: 549
		OSXPlayer,
		// Token: 0x04000226 RID: 550
		WindowsPlayer,
		// Token: 0x04000227 RID: 551
		[Obsolete("WebPlayer export is no longer supported in Unity 5.4+.", true)]
		OSXWebPlayer,
		// Token: 0x04000228 RID: 552
		[Obsolete("Dashboard widget on Mac OS X export is no longer supported in Unity 5.4+.", true)]
		OSXDashboardPlayer,
		// Token: 0x04000229 RID: 553
		[Obsolete("WebPlayer export is no longer supported in Unity 5.4+.", true)]
		WindowsWebPlayer,
		// Token: 0x0400022A RID: 554
		WindowsEditor = 7,
		// Token: 0x0400022B RID: 555
		IPhonePlayer,
		// Token: 0x0400022C RID: 556
		[Obsolete("Xbox360 export is no longer supported in Unity 5.5+.")]
		XBOX360 = 10,
		// Token: 0x0400022D RID: 557
		[Obsolete("PS3 export is no longer supported in Unity >=5.5.")]
		PS3 = 9,
		// Token: 0x0400022E RID: 558
		Android = 11,
		// Token: 0x0400022F RID: 559
		[Obsolete("NaCl export is no longer supported in Unity 5.0+.")]
		NaCl,
		// Token: 0x04000230 RID: 560
		[Obsolete("FlashPlayer export is no longer supported in Unity 5.0+.")]
		FlashPlayer = 15,
		// Token: 0x04000231 RID: 561
		LinuxPlayer = 13,
		// Token: 0x04000232 RID: 562
		LinuxEditor = 16,
		// Token: 0x04000233 RID: 563
		WebGLPlayer,
		// Token: 0x04000234 RID: 564
		[Obsolete("Use WSAPlayerX86 instead")]
		MetroPlayerX86,
		// Token: 0x04000235 RID: 565
		WSAPlayerX86 = 18,
		// Token: 0x04000236 RID: 566
		[Obsolete("Use WSAPlayerX64 instead")]
		MetroPlayerX64,
		// Token: 0x04000237 RID: 567
		WSAPlayerX64 = 19,
		// Token: 0x04000238 RID: 568
		[Obsolete("Use WSAPlayerARM instead")]
		MetroPlayerARM,
		// Token: 0x04000239 RID: 569
		WSAPlayerARM = 20,
		// Token: 0x0400023A RID: 570
		[Obsolete("Windows Phone 8 was removed in 5.3")]
		WP8Player,
		// Token: 0x0400023B RID: 571
		[Obsolete("BlackBerryPlayer export is no longer supported in Unity 5.4+.")]
		BlackBerryPlayer,
		// Token: 0x0400023C RID: 572
		[Obsolete("TizenPlayer export is no longer supported in Unity 2017.3+.")]
		TizenPlayer,
		// Token: 0x0400023D RID: 573
		[Obsolete("PSP2 is no longer supported as of Unity 2018.3")]
		PSP2,
		// Token: 0x0400023E RID: 574
		PS4,
		// Token: 0x0400023F RID: 575
		[Obsolete("PSM export is no longer supported in Unity >= 5.3")]
		PSM,
		// Token: 0x04000240 RID: 576
		XboxOne,
		// Token: 0x04000241 RID: 577
		[Obsolete("SamsungTVPlayer export is no longer supported in Unity 2017.3+.")]
		SamsungTVPlayer,
		// Token: 0x04000242 RID: 578
		[Obsolete("Wii U is no longer supported in Unity 2018.1+.")]
		WiiU = 30,
		// Token: 0x04000243 RID: 579
		tvOS,
		// Token: 0x04000244 RID: 580
		Switch,
		// Token: 0x04000245 RID: 581
		Lumin,
		// Token: 0x04000246 RID: 582
		Stadia,
		// Token: 0x04000247 RID: 583
		CloudRendering,
		// Token: 0x04000248 RID: 584
		[Obsolete("GameCoreScarlett is deprecated, please use GameCoreXboxSeries (UnityUpgradable) -> GameCoreXboxSeries", false)]
		GameCoreScarlett = -1,
		// Token: 0x04000249 RID: 585
		GameCoreXboxSeries = 36,
		// Token: 0x0400024A RID: 586
		GameCoreXboxOne,
		// Token: 0x0400024B RID: 587
		PS5
	}
}
