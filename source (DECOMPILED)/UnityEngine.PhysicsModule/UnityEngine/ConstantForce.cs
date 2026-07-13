using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000022 RID: 34
	[RequireComponent(typeof(Rigidbody))]
	[NativeHeader("Modules/Physics/ConstantForce.h")]
	public class ConstantForce : Behaviour
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600015E RID: 350 RVA: 0x000031E4 File Offset: 0x000013E4
		// (set) Token: 0x0600015F RID: 351 RVA: 0x000031FA File Offset: 0x000013FA
		public Vector3 force
		{
			get
			{
				Vector3 vector;
				this.get_force_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_force_Injected(ref value);
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00003204 File Offset: 0x00001404
		// (set) Token: 0x06000161 RID: 353 RVA: 0x0000321A File Offset: 0x0000141A
		public Vector3 relativeForce
		{
			get
			{
				Vector3 vector;
				this.get_relativeForce_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_relativeForce_Injected(ref value);
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00003224 File Offset: 0x00001424
		// (set) Token: 0x06000163 RID: 355 RVA: 0x0000323A File Offset: 0x0000143A
		public Vector3 torque
		{
			get
			{
				Vector3 vector;
				this.get_torque_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_torque_Injected(ref value);
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00003244 File Offset: 0x00001444
		// (set) Token: 0x06000165 RID: 357 RVA: 0x0000325A File Offset: 0x0000145A
		public Vector3 relativeTorque
		{
			get
			{
				Vector3 vector;
				this.get_relativeTorque_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_relativeTorque_Injected(ref value);
			}
		}

		// Token: 0x06000167 RID: 359
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_force_Injected(out Vector3 ret);

		// Token: 0x06000168 RID: 360
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_force_Injected(ref Vector3 value);

		// Token: 0x06000169 RID: 361
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_relativeForce_Injected(out Vector3 ret);

		// Token: 0x0600016A RID: 362
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_relativeForce_Injected(ref Vector3 value);

		// Token: 0x0600016B RID: 363
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_torque_Injected(out Vector3 ret);

		// Token: 0x0600016C RID: 364
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_torque_Injected(ref Vector3 value);

		// Token: 0x0600016D RID: 365
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_relativeTorque_Injected(out Vector3 ret);

		// Token: 0x0600016E RID: 366
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_relativeTorque_Injected(ref Vector3 value);
	}
}
