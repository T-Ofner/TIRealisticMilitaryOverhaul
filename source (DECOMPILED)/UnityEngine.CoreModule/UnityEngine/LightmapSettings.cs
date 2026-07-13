using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200011C RID: 284
	[StaticAccessor("GetLightmapSettings()")]
	[NativeHeader("Runtime/Graphics/LightmapSettings.h")]
	public sealed class LightmapSettings : Object
	{
		// Token: 0x060008EB RID: 2283 RVA: 0x0000D992 File Offset: 0x0000BB92
		private LightmapSettings()
		{
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060008EC RID: 2284
		// (set) Token: 0x060008ED RID: 2285
		public static extern LightmapData[] lightmaps
		{
			[FreeFunction]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[FreeFunction(ThrowsException = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060008EE RID: 2286
		// (set) Token: 0x060008EF RID: 2287
		public static extern LightmapsMode lightmapsMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[FreeFunction(ThrowsException = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060008F0 RID: 2288
		// (set) Token: 0x060008F1 RID: 2289
		public static extern LightProbes lightProbes
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[FreeFunction]
			[NativeName("SetLightProbes")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x060008F2 RID: 2290
		[NativeName("ResetAndAwakeFromLoad")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void Reset();

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x0000D99C File Offset: 0x0000BB9C
		// (set) Token: 0x060008F4 RID: 2292 RVA: 0x00004097 File Offset: 0x00002297
		[Obsolete("Use lightmapsMode instead.", false)]
		public static LightmapsModeLegacy lightmapsModeLegacy
		{
			get
			{
				return LightmapsModeLegacy.Single;
			}
			set
			{
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x0000D9B0 File Offset: 0x0000BBB0
		// (set) Token: 0x060008F6 RID: 2294 RVA: 0x00004097 File Offset: 0x00002297
		[Obsolete("Use QualitySettings.desiredColorSpace instead.", false)]
		public static ColorSpace bakedColorSpace
		{
			get
			{
				return QualitySettings.desiredColorSpace;
			}
			set
			{
			}
		}
	}
}
