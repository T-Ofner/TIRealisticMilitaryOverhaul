using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000169 RID: 361
	[NativeHeader("Runtime/Camera/LightProbeProxyVolume.h")]
	public sealed class LightProbeProxyVolume : Behaviour
	{
		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000D3C RID: 3388
		public static extern bool isFeatureSupported
		{
			[NativeName("IsFeatureSupported")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x0001126C File Offset: 0x0000F46C
		[NativeName("GlobalAABB")]
		public Bounds boundsGlobal
		{
			get
			{
				Bounds bounds;
				this.get_boundsGlobal_Injected(out bounds);
				return bounds;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000D3E RID: 3390 RVA: 0x00011284 File Offset: 0x0000F484
		// (set) Token: 0x06000D3F RID: 3391 RVA: 0x0001129A File Offset: 0x0000F49A
		[NativeName("BoundingBoxSizeCustom")]
		public Vector3 sizeCustom
		{
			get
			{
				Vector3 vector;
				this.get_sizeCustom_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_sizeCustom_Injected(ref value);
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x000112A4 File Offset: 0x0000F4A4
		// (set) Token: 0x06000D41 RID: 3393 RVA: 0x000112BA File Offset: 0x0000F4BA
		[NativeName("BoundingBoxOriginCustom")]
		public Vector3 originCustom
		{
			get
			{
				Vector3 vector;
				this.get_originCustom_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_originCustom_Injected(ref value);
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000D42 RID: 3394
		// (set) Token: 0x06000D43 RID: 3395
		public extern float probeDensity
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000D44 RID: 3396
		// (set) Token: 0x06000D45 RID: 3397
		public extern int gridResolutionX
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000D46 RID: 3398
		// (set) Token: 0x06000D47 RID: 3399
		public extern int gridResolutionY
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000D48 RID: 3400
		// (set) Token: 0x06000D49 RID: 3401
		public extern int gridResolutionZ
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000D4A RID: 3402
		// (set) Token: 0x06000D4B RID: 3403
		public extern LightProbeProxyVolume.BoundingBoxMode boundingBoxMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000D4C RID: 3404
		// (set) Token: 0x06000D4D RID: 3405
		public extern LightProbeProxyVolume.ResolutionMode resolutionMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000D4E RID: 3406
		// (set) Token: 0x06000D4F RID: 3407
		public extern LightProbeProxyVolume.ProbePositionMode probePositionMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000D50 RID: 3408
		// (set) Token: 0x06000D51 RID: 3409
		public extern LightProbeProxyVolume.RefreshMode refreshMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000D52 RID: 3410
		// (set) Token: 0x06000D53 RID: 3411
		public extern LightProbeProxyVolume.QualityMode qualityMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000D54 RID: 3412
		// (set) Token: 0x06000D55 RID: 3413
		public extern LightProbeProxyVolume.DataFormat dataFormat
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x000112C4 File Offset: 0x0000F4C4
		public void Update()
		{
			this.SetDirtyFlag(true);
		}

		// Token: 0x06000D57 RID: 3415
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void SetDirtyFlag(bool flag);

		// Token: 0x06000D59 RID: 3417
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_boundsGlobal_Injected(out Bounds ret);

		// Token: 0x06000D5A RID: 3418
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_sizeCustom_Injected(out Vector3 ret);

		// Token: 0x06000D5B RID: 3419
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_sizeCustom_Injected(ref Vector3 value);

		// Token: 0x06000D5C RID: 3420
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_originCustom_Injected(out Vector3 ret);

		// Token: 0x06000D5D RID: 3421
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_originCustom_Injected(ref Vector3 value);

		// Token: 0x0200016A RID: 362
		public enum ResolutionMode
		{
			// Token: 0x040004EE RID: 1262
			Automatic,
			// Token: 0x040004EF RID: 1263
			Custom
		}

		// Token: 0x0200016B RID: 363
		public enum BoundingBoxMode
		{
			// Token: 0x040004F1 RID: 1265
			AutomaticLocal,
			// Token: 0x040004F2 RID: 1266
			AutomaticWorld,
			// Token: 0x040004F3 RID: 1267
			Custom
		}

		// Token: 0x0200016C RID: 364
		public enum ProbePositionMode
		{
			// Token: 0x040004F5 RID: 1269
			CellCorner,
			// Token: 0x040004F6 RID: 1270
			CellCenter
		}

		// Token: 0x0200016D RID: 365
		public enum RefreshMode
		{
			// Token: 0x040004F8 RID: 1272
			Automatic,
			// Token: 0x040004F9 RID: 1273
			EveryFrame,
			// Token: 0x040004FA RID: 1274
			ViaScripting
		}

		// Token: 0x0200016E RID: 366
		public enum QualityMode
		{
			// Token: 0x040004FC RID: 1276
			Low,
			// Token: 0x040004FD RID: 1277
			Normal
		}

		// Token: 0x0200016F RID: 367
		public enum DataFormat
		{
			// Token: 0x040004FF RID: 1279
			HalfFloat,
			// Token: 0x04000500 RID: 1280
			Float
		}
	}
}
