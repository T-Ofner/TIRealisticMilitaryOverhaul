using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000020 RID: 32
	[RequiredByNativeCode]
	[NativeHeader("Modules/Physics/BoxCollider.h")]
	public class BoxCollider : Collider
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600014C RID: 332 RVA: 0x0000314C File Offset: 0x0000134C
		// (set) Token: 0x0600014D RID: 333 RVA: 0x00003162 File Offset: 0x00001362
		public Vector3 center
		{
			get
			{
				Vector3 vector;
				this.get_center_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_center_Injected(ref value);
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600014E RID: 334 RVA: 0x0000316C File Offset: 0x0000136C
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00003182 File Offset: 0x00001382
		public Vector3 size
		{
			get
			{
				Vector3 vector;
				this.get_size_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_size_Injected(ref value);
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000150 RID: 336 RVA: 0x0000318C File Offset: 0x0000138C
		// (set) Token: 0x06000151 RID: 337 RVA: 0x000031AE File Offset: 0x000013AE
		[Obsolete("Use BoxCollider.size instead.")]
		public Vector3 extents
		{
			get
			{
				return this.size * 0.5f;
			}
			set
			{
				this.size = value * 2f;
			}
		}

		// Token: 0x06000153 RID: 339
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_center_Injected(out Vector3 ret);

		// Token: 0x06000154 RID: 340
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_center_Injected(ref Vector3 value);

		// Token: 0x06000155 RID: 341
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_size_Injected(out Vector3 ret);

		// Token: 0x06000156 RID: 342
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_size_Injected(ref Vector3 value);
	}
}
