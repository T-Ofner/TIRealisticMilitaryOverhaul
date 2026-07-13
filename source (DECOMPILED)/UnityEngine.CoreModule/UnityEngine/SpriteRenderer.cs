using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000241 RID: 577
	[RequireComponent(typeof(Transform))]
	[NativeType("Runtime/Graphics/Mesh/SpriteRenderer.h")]
	public sealed class SpriteRenderer : Renderer
	{
		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x060018E8 RID: 6376
		internal extern bool shouldSupportTiling
		{
			[NativeMethod("ShouldSupportTiling")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x060018E9 RID: 6377
		// (set) Token: 0x060018EA RID: 6378
		public extern Sprite sprite
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x060018EB RID: 6379
		// (set) Token: 0x060018EC RID: 6380
		public extern SpriteDrawMode drawMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x060018ED RID: 6381 RVA: 0x00028244 File Offset: 0x00026444
		// (set) Token: 0x060018EE RID: 6382 RVA: 0x0002825A File Offset: 0x0002645A
		public Vector2 size
		{
			get
			{
				Vector2 vector;
				this.get_size_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_size_Injected(ref value);
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x060018EF RID: 6383
		// (set) Token: 0x060018F0 RID: 6384
		public extern float adaptiveModeThreshold
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x060018F1 RID: 6385
		// (set) Token: 0x060018F2 RID: 6386
		public extern SpriteTileMode tileMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x060018F3 RID: 6387 RVA: 0x00028264 File Offset: 0x00026464
		// (set) Token: 0x060018F4 RID: 6388 RVA: 0x0002827A File Offset: 0x0002647A
		public Color color
		{
			get
			{
				Color color;
				this.get_color_Injected(out color);
				return color;
			}
			set
			{
				this.set_color_Injected(ref value);
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x060018F5 RID: 6389
		// (set) Token: 0x060018F6 RID: 6390
		public extern SpriteMaskInteraction maskInteraction
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x060018F7 RID: 6391
		// (set) Token: 0x060018F8 RID: 6392
		public extern bool flipX
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x060018F9 RID: 6393
		// (set) Token: 0x060018FA RID: 6394
		public extern bool flipY
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x060018FB RID: 6395
		// (set) Token: 0x060018FC RID: 6396
		public extern SpriteSortPoint spriteSortPoint
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x00028284 File Offset: 0x00026484
		[NativeMethod(Name = "GetSpriteBounds")]
		internal Bounds Internal_GetSpriteBounds(SpriteDrawMode mode)
		{
			Bounds bounds;
			this.Internal_GetSpriteBounds_Injected(mode, out bounds);
			return bounds;
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x0002829C File Offset: 0x0002649C
		internal Bounds GetSpriteBounds()
		{
			return this.Internal_GetSpriteBounds(this.drawMode);
		}

		// Token: 0x06001900 RID: 6400
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_size_Injected(out Vector2 ret);

		// Token: 0x06001901 RID: 6401
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_size_Injected(ref Vector2 value);

		// Token: 0x06001902 RID: 6402
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_color_Injected(out Color ret);

		// Token: 0x06001903 RID: 6403
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_color_Injected(ref Color value);

		// Token: 0x06001904 RID: 6404
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Internal_GetSpriteBounds_Injected(SpriteDrawMode mode, out Bounds ret);
	}
}
