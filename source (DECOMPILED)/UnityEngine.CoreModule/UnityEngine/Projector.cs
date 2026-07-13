using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000138 RID: 312
	[NativeHeader("Runtime/Camera/Projector.h")]
	public sealed class Projector : Behaviour
	{
		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000CC1 RID: 3265
		// (set) Token: 0x06000CC2 RID: 3266
		public extern float nearClipPlane
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000CC3 RID: 3267
		// (set) Token: 0x06000CC4 RID: 3268
		public extern float farClipPlane
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000CC5 RID: 3269
		// (set) Token: 0x06000CC6 RID: 3270
		public extern float fieldOfView
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000CC7 RID: 3271
		// (set) Token: 0x06000CC8 RID: 3272
		public extern float aspectRatio
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000CC9 RID: 3273
		// (set) Token: 0x06000CCA RID: 3274
		public extern bool orthographic
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000CCB RID: 3275
		// (set) Token: 0x06000CCC RID: 3276
		public extern float orthographicSize
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000CCD RID: 3277
		// (set) Token: 0x06000CCE RID: 3278
		public extern int ignoreLayers
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000CCF RID: 3279
		// (set) Token: 0x06000CD0 RID: 3280
		public extern Material material
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}
	}
}
