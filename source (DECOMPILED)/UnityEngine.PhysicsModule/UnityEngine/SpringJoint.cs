using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000025 RID: 37
	[NativeClass("Unity::SpringJoint")]
	[NativeHeader("Modules/Physics/SpringJoint.h")]
	public class SpringJoint : Joint
	{
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060001A6 RID: 422
		// (set) Token: 0x060001A7 RID: 423
		public extern float spring
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060001A8 RID: 424
		// (set) Token: 0x060001A9 RID: 425
		public extern float damper
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060001AA RID: 426
		// (set) Token: 0x060001AB RID: 427
		public extern float minDistance
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060001AC RID: 428
		// (set) Token: 0x060001AD RID: 429
		public extern float maxDistance
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060001AE RID: 430
		// (set) Token: 0x060001AF RID: 431
		public extern float tolerance
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}
	}
}
