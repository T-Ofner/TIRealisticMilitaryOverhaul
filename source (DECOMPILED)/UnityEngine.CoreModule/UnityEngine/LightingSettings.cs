using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000106 RID: 262
	[PreventReadOnlyInstanceModification]
	[NativeHeader("Runtime/Graphics/LightingSettings.h")]
	public sealed class LightingSettings : Object
	{
		// Token: 0x06000712 RID: 1810 RVA: 0x00004097 File Offset: 0x00002297
		[RequiredByNativeCode]
		internal void LightingSettingsDontStripMe()
		{
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0000B07A File Offset: 0x0000927A
		public LightingSettings()
		{
			LightingSettings.Internal_Create(this);
		}

		// Token: 0x06000714 RID: 1812
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Internal_Create([Writable] LightingSettings self);

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000715 RID: 1813
		// (set) Token: 0x06000716 RID: 1814
		[NativeName("EnableBakedLightmaps")]
		public extern bool bakedGI
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000717 RID: 1815
		// (set) Token: 0x06000718 RID: 1816
		[NativeName("EnableRealtimeLightmaps")]
		public extern bool realtimeGI
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000719 RID: 1817
		// (set) Token: 0x0600071A RID: 1818
		[NativeName("RealtimeEnvironmentLighting")]
		public extern bool realtimeEnvironmentLighting
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}
	}
}
