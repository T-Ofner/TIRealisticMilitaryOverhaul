using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003DC RID: 988
	public class SupportedRenderingFeatures
	{
		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x060021BA RID: 8634 RVA: 0x000391B0 File Offset: 0x000373B0
		// (set) Token: 0x060021BB RID: 8635 RVA: 0x000391DD File Offset: 0x000373DD
		public static SupportedRenderingFeatures active
		{
			get
			{
				bool flag = SupportedRenderingFeatures.s_Active == null;
				if (flag)
				{
					SupportedRenderingFeatures.s_Active = new SupportedRenderingFeatures();
				}
				return SupportedRenderingFeatures.s_Active;
			}
			set
			{
				SupportedRenderingFeatures.s_Active = value;
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x060021BC RID: 8636 RVA: 0x000391E6 File Offset: 0x000373E6
		// (set) Token: 0x060021BD RID: 8637 RVA: 0x000391EE File Offset: 0x000373EE
		public SupportedRenderingFeatures.ReflectionProbeModes reflectionProbeModes { get; set; } = SupportedRenderingFeatures.ReflectionProbeModes.None;

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x060021BE RID: 8638 RVA: 0x000391F7 File Offset: 0x000373F7
		// (set) Token: 0x060021BF RID: 8639 RVA: 0x000391FF File Offset: 0x000373FF
		public SupportedRenderingFeatures.LightmapMixedBakeModes defaultMixedLightingModes { get; set; } = SupportedRenderingFeatures.LightmapMixedBakeModes.None;

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x060021C0 RID: 8640 RVA: 0x00039208 File Offset: 0x00037408
		// (set) Token: 0x060021C1 RID: 8641 RVA: 0x00039210 File Offset: 0x00037410
		public SupportedRenderingFeatures.LightmapMixedBakeModes mixedLightingModes { get; set; } = SupportedRenderingFeatures.LightmapMixedBakeModes.IndirectOnly | SupportedRenderingFeatures.LightmapMixedBakeModes.Subtractive | SupportedRenderingFeatures.LightmapMixedBakeModes.Shadowmask;

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x060021C2 RID: 8642 RVA: 0x00039219 File Offset: 0x00037419
		// (set) Token: 0x060021C3 RID: 8643 RVA: 0x00039221 File Offset: 0x00037421
		public LightmapBakeType lightmapBakeTypes { get; set; } = LightmapBakeType.Realtime | LightmapBakeType.Baked | LightmapBakeType.Mixed;

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x060021C4 RID: 8644 RVA: 0x0003922A File Offset: 0x0003742A
		// (set) Token: 0x060021C5 RID: 8645 RVA: 0x00039232 File Offset: 0x00037432
		public LightmapsMode lightmapsModes { get; set; } = LightmapsMode.CombinedDirectional;

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x060021C6 RID: 8646 RVA: 0x0003923B File Offset: 0x0003743B
		// (set) Token: 0x060021C7 RID: 8647 RVA: 0x00039243 File Offset: 0x00037443
		public bool enlighten { get; set; } = true;

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x060021C8 RID: 8648 RVA: 0x0003924C File Offset: 0x0003744C
		// (set) Token: 0x060021C9 RID: 8649 RVA: 0x00039254 File Offset: 0x00037454
		public bool lightProbeProxyVolumes { get; set; } = true;

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x060021CA RID: 8650 RVA: 0x0003925D File Offset: 0x0003745D
		// (set) Token: 0x060021CB RID: 8651 RVA: 0x00039265 File Offset: 0x00037465
		public bool motionVectors { get; set; } = true;

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x060021CC RID: 8652 RVA: 0x0003926E File Offset: 0x0003746E
		// (set) Token: 0x060021CD RID: 8653 RVA: 0x00039276 File Offset: 0x00037476
		public bool receiveShadows { get; set; } = true;

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x060021CE RID: 8654 RVA: 0x0003927F File Offset: 0x0003747F
		// (set) Token: 0x060021CF RID: 8655 RVA: 0x00039287 File Offset: 0x00037487
		public bool reflectionProbes { get; set; } = true;

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x060021D0 RID: 8656 RVA: 0x00039290 File Offset: 0x00037490
		// (set) Token: 0x060021D1 RID: 8657 RVA: 0x00039298 File Offset: 0x00037498
		public bool rendererPriority { get; set; } = false;

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x060021D2 RID: 8658 RVA: 0x000392A1 File Offset: 0x000374A1
		// (set) Token: 0x060021D3 RID: 8659 RVA: 0x000392A9 File Offset: 0x000374A9
		public bool terrainDetailUnsupported { get; set; } = false;

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x060021D4 RID: 8660 RVA: 0x000392B2 File Offset: 0x000374B2
		// (set) Token: 0x060021D5 RID: 8661 RVA: 0x000392BA File Offset: 0x000374BA
		public bool rendersUIOverlay { get; set; }

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x060021D6 RID: 8662 RVA: 0x000392C3 File Offset: 0x000374C3
		// (set) Token: 0x060021D7 RID: 8663 RVA: 0x000392CB File Offset: 0x000374CB
		public bool overridesEnvironmentLighting { get; set; } = false;

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x060021D8 RID: 8664 RVA: 0x000392D4 File Offset: 0x000374D4
		// (set) Token: 0x060021D9 RID: 8665 RVA: 0x000392DC File Offset: 0x000374DC
		public bool overridesFog { get; set; } = false;

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060021DA RID: 8666 RVA: 0x000392E5 File Offset: 0x000374E5
		// (set) Token: 0x060021DB RID: 8667 RVA: 0x000392ED File Offset: 0x000374ED
		public bool overridesRealtimeReflectionProbes { get; set; } = false;

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060021DC RID: 8668 RVA: 0x000392F6 File Offset: 0x000374F6
		// (set) Token: 0x060021DD RID: 8669 RVA: 0x000392FE File Offset: 0x000374FE
		public bool overridesOtherLightingSettings { get; set; } = false;

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x060021DE RID: 8670 RVA: 0x00039307 File Offset: 0x00037507
		// (set) Token: 0x060021DF RID: 8671 RVA: 0x0003930F File Offset: 0x0003750F
		public bool editableMaterialRenderQueue { get; set; } = true;

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x060021E0 RID: 8672 RVA: 0x00039318 File Offset: 0x00037518
		// (set) Token: 0x060021E1 RID: 8673 RVA: 0x00039320 File Offset: 0x00037520
		public bool overridesLODBias { get; set; } = false;

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x060021E2 RID: 8674 RVA: 0x00039329 File Offset: 0x00037529
		// (set) Token: 0x060021E3 RID: 8675 RVA: 0x00039331 File Offset: 0x00037531
		public bool overridesMaximumLODLevel { get; set; } = false;

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x060021E4 RID: 8676 RVA: 0x0003933A File Offset: 0x0003753A
		// (set) Token: 0x060021E5 RID: 8677 RVA: 0x00039342 File Offset: 0x00037542
		public bool rendererProbes { get; set; } = true;

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x060021E6 RID: 8678 RVA: 0x0003934B File Offset: 0x0003754B
		// (set) Token: 0x060021E7 RID: 8679 RVA: 0x00039353 File Offset: 0x00037553
		public bool particleSystemInstancing { get; set; } = true;

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x060021E8 RID: 8680 RVA: 0x0003935C File Offset: 0x0003755C
		// (set) Token: 0x060021E9 RID: 8681 RVA: 0x00039364 File Offset: 0x00037564
		public bool autoAmbientProbeBaking { get; set; } = true;

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x060021EA RID: 8682 RVA: 0x0003936D File Offset: 0x0003756D
		// (set) Token: 0x060021EB RID: 8683 RVA: 0x00039375 File Offset: 0x00037575
		public bool autoDefaultReflectionProbeBaking { get; set; } = true;

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x060021EC RID: 8684 RVA: 0x0003937E File Offset: 0x0003757E
		// (set) Token: 0x060021ED RID: 8685 RVA: 0x00039386 File Offset: 0x00037586
		public bool overridesShadowmask { get; set; } = false;

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x060021EE RID: 8686 RVA: 0x0003938F File Offset: 0x0003758F
		// (set) Token: 0x060021EF RID: 8687 RVA: 0x00039397 File Offset: 0x00037597
		public string overrideShadowmaskMessage { get; set; } = "";

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x060021F0 RID: 8688 RVA: 0x000393A0 File Offset: 0x000375A0
		public string shadowmaskMessage
		{
			get
			{
				bool flag = !this.overridesShadowmask;
				string text;
				if (flag)
				{
					text = "The Shadowmask Mode used at run time can be set in the Quality Settings panel.";
				}
				else
				{
					text = this.overrideShadowmaskMessage;
				}
				return text;
			}
		}

		// Token: 0x060021F1 RID: 8689 RVA: 0x000393D0 File Offset: 0x000375D0
		internal unsafe static MixedLightingMode FallbackMixedLightingMode()
		{
			MixedLightingMode mixedLightingMode;
			SupportedRenderingFeatures.FallbackMixedLightingModeByRef(new IntPtr((void*)(&mixedLightingMode)));
			return mixedLightingMode;
		}

		// Token: 0x060021F2 RID: 8690 RVA: 0x000393F4 File Offset: 0x000375F4
		[RequiredByNativeCode]
		internal unsafe static void FallbackMixedLightingModeByRef(IntPtr fallbackModePtr)
		{
			MixedLightingMode* ptr = (MixedLightingMode*)(void*)fallbackModePtr;
			bool flag = SupportedRenderingFeatures.active.defaultMixedLightingModes != SupportedRenderingFeatures.LightmapMixedBakeModes.None && (SupportedRenderingFeatures.active.mixedLightingModes & SupportedRenderingFeatures.active.defaultMixedLightingModes) == SupportedRenderingFeatures.active.defaultMixedLightingModes;
			if (flag)
			{
				SupportedRenderingFeatures.LightmapMixedBakeModes defaultMixedLightingModes = SupportedRenderingFeatures.active.defaultMixedLightingModes;
				SupportedRenderingFeatures.LightmapMixedBakeModes lightmapMixedBakeModes = defaultMixedLightingModes;
				if (lightmapMixedBakeModes != SupportedRenderingFeatures.LightmapMixedBakeModes.Subtractive)
				{
					if (lightmapMixedBakeModes != SupportedRenderingFeatures.LightmapMixedBakeModes.Shadowmask)
					{
						*ptr = MixedLightingMode.IndirectOnly;
					}
					else
					{
						*ptr = MixedLightingMode.Shadowmask;
					}
				}
				else
				{
					*ptr = MixedLightingMode.Subtractive;
				}
			}
			else
			{
				bool flag2 = SupportedRenderingFeatures.IsMixedLightingModeSupported(MixedLightingMode.Shadowmask);
				if (flag2)
				{
					*ptr = MixedLightingMode.Shadowmask;
				}
				else
				{
					bool flag3 = SupportedRenderingFeatures.IsMixedLightingModeSupported(MixedLightingMode.Subtractive);
					if (flag3)
					{
						*ptr = MixedLightingMode.Subtractive;
					}
					else
					{
						*ptr = MixedLightingMode.IndirectOnly;
					}
				}
			}
		}

		// Token: 0x060021F3 RID: 8691 RVA: 0x00039490 File Offset: 0x00037690
		internal unsafe static bool IsMixedLightingModeSupported(MixedLightingMode mixedMode)
		{
			bool flag;
			SupportedRenderingFeatures.IsMixedLightingModeSupportedByRef(mixedMode, new IntPtr((void*)(&flag)));
			return flag;
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x000394B4 File Offset: 0x000376B4
		[RequiredByNativeCode]
		internal unsafe static void IsMixedLightingModeSupportedByRef(MixedLightingMode mixedMode, IntPtr isSupportedPtr)
		{
			bool* ptr = (bool*)(void*)isSupportedPtr;
			bool flag = !SupportedRenderingFeatures.IsLightmapBakeTypeSupported(LightmapBakeType.Mixed);
			if (flag)
			{
				*ptr = false;
			}
			else
			{
				*ptr = (mixedMode == MixedLightingMode.IndirectOnly && (SupportedRenderingFeatures.active.mixedLightingModes & SupportedRenderingFeatures.LightmapMixedBakeModes.IndirectOnly) == SupportedRenderingFeatures.LightmapMixedBakeModes.IndirectOnly) || (mixedMode == MixedLightingMode.Subtractive && (SupportedRenderingFeatures.active.mixedLightingModes & SupportedRenderingFeatures.LightmapMixedBakeModes.Subtractive) == SupportedRenderingFeatures.LightmapMixedBakeModes.Subtractive) || (mixedMode == MixedLightingMode.Shadowmask && (SupportedRenderingFeatures.active.mixedLightingModes & SupportedRenderingFeatures.LightmapMixedBakeModes.Shadowmask) == SupportedRenderingFeatures.LightmapMixedBakeModes.Shadowmask);
			}
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x0003951C File Offset: 0x0003771C
		internal unsafe static bool IsLightmapBakeTypeSupported(LightmapBakeType bakeType)
		{
			bool flag;
			SupportedRenderingFeatures.IsLightmapBakeTypeSupportedByRef(bakeType, new IntPtr((void*)(&flag)));
			return flag;
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x00039540 File Offset: 0x00037740
		[RequiredByNativeCode]
		internal unsafe static void IsLightmapBakeTypeSupportedByRef(LightmapBakeType bakeType, IntPtr isSupportedPtr)
		{
			bool* ptr = (bool*)(void*)isSupportedPtr;
			bool flag = bakeType == LightmapBakeType.Mixed;
			if (flag)
			{
				bool flag2 = SupportedRenderingFeatures.IsLightmapBakeTypeSupported(LightmapBakeType.Baked);
				bool flag3 = !flag2 || SupportedRenderingFeatures.active.mixedLightingModes == SupportedRenderingFeatures.LightmapMixedBakeModes.None;
				if (flag3)
				{
					*ptr = false;
					return;
				}
			}
			*ptr = (SupportedRenderingFeatures.active.lightmapBakeTypes & bakeType) == bakeType;
			bool flag4 = bakeType == LightmapBakeType.Realtime && !SupportedRenderingFeatures.active.enlighten;
			if (flag4)
			{
				*ptr = false;
			}
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x000395B4 File Offset: 0x000377B4
		internal unsafe static bool IsLightmapsModeSupported(LightmapsMode mode)
		{
			bool flag;
			SupportedRenderingFeatures.IsLightmapsModeSupportedByRef(mode, new IntPtr((void*)(&flag)));
			return flag;
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x000395D8 File Offset: 0x000377D8
		[RequiredByNativeCode]
		internal unsafe static void IsLightmapsModeSupportedByRef(LightmapsMode mode, IntPtr isSupportedPtr)
		{
			bool* ptr = (bool*)(void*)isSupportedPtr;
			*ptr = (SupportedRenderingFeatures.active.lightmapsModes & mode) == mode;
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x00039600 File Offset: 0x00037800
		internal unsafe static bool IsLightmapperSupported(int lightmapper)
		{
			bool flag;
			SupportedRenderingFeatures.IsLightmapperSupportedByRef(lightmapper, new IntPtr((void*)(&flag)));
			return flag;
		}

		// Token: 0x060021FA RID: 8698 RVA: 0x00039624 File Offset: 0x00037824
		[RequiredByNativeCode]
		internal unsafe static void IsLightmapperSupportedByRef(int lightmapper, IntPtr isSupportedPtr)
		{
			bool* ptr = (bool*)(void*)isSupportedPtr;
			*ptr = ((lightmapper == 0 && !SupportedRenderingFeatures.active.enlighten) ? false : true);
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x00039650 File Offset: 0x00037850
		[RequiredByNativeCode]
		internal unsafe static void IsUIOverlayRenderedBySRP(IntPtr isSupportedPtr)
		{
			bool* ptr = (bool*)(void*)isSupportedPtr;
			*ptr = SupportedRenderingFeatures.active.rendersUIOverlay;
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x00039674 File Offset: 0x00037874
		[RequiredByNativeCode]
		internal unsafe static void IsAutoAmbientProbeBakingSupported(IntPtr isSupportedPtr)
		{
			bool* ptr = (bool*)(void*)isSupportedPtr;
			*ptr = SupportedRenderingFeatures.active.autoAmbientProbeBaking;
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x00039698 File Offset: 0x00037898
		[RequiredByNativeCode]
		internal unsafe static void IsAutoDefaultReflectionProbeBakingSupported(IntPtr isSupportedPtr)
		{
			bool* ptr = (bool*)(void*)isSupportedPtr;
			*ptr = SupportedRenderingFeatures.active.autoDefaultReflectionProbeBaking;
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x000396BC File Offset: 0x000378BC
		internal unsafe static int FallbackLightmapper()
		{
			int num;
			SupportedRenderingFeatures.FallbackLightmapperByRef(new IntPtr((void*)(&num)));
			return num;
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x000396E0 File Offset: 0x000378E0
		[RequiredByNativeCode]
		internal unsafe static void FallbackLightmapperByRef(IntPtr lightmapperPtr)
		{
			int* ptr = (int*)(void*)lightmapperPtr;
			*ptr = 1;
		}

		// Token: 0x04000C77 RID: 3191
		private static SupportedRenderingFeatures s_Active = new SupportedRenderingFeatures();

		// Token: 0x020003DD RID: 989
		[Flags]
		public enum ReflectionProbeModes
		{
			// Token: 0x04000C93 RID: 3219
			None = 0,
			// Token: 0x04000C94 RID: 3220
			Rotation = 1
		}

		// Token: 0x020003DE RID: 990
		[Flags]
		public enum LightmapMixedBakeModes
		{
			// Token: 0x04000C96 RID: 3222
			None = 0,
			// Token: 0x04000C97 RID: 3223
			IndirectOnly = 1,
			// Token: 0x04000C98 RID: 3224
			Subtractive = 2,
			// Token: 0x04000C99 RID: 3225
			Shadowmask = 4
		}
	}
}
