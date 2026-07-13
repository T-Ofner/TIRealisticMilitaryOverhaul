using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000024 RID: 36
	[NativeHeader("Modules/Physics/HingeJoint.h")]
	[NativeClass("Unity::HingeJoint")]
	public class HingeJoint : Joint
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00003328 File Offset: 0x00001528
		// (set) Token: 0x06000192 RID: 402 RVA: 0x0000333E File Offset: 0x0000153E
		public JointMotor motor
		{
			get
			{
				JointMotor jointMotor;
				this.get_motor_Injected(out jointMotor);
				return jointMotor;
			}
			set
			{
				this.set_motor_Injected(ref value);
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00003348 File Offset: 0x00001548
		// (set) Token: 0x06000194 RID: 404 RVA: 0x0000335E File Offset: 0x0000155E
		public JointLimits limits
		{
			get
			{
				JointLimits jointLimits;
				this.get_limits_Injected(out jointLimits);
				return jointLimits;
			}
			set
			{
				this.set_limits_Injected(ref value);
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00003368 File Offset: 0x00001568
		// (set) Token: 0x06000196 RID: 406 RVA: 0x0000337E File Offset: 0x0000157E
		public JointSpring spring
		{
			get
			{
				JointSpring jointSpring;
				this.get_spring_Injected(out jointSpring);
				return jointSpring;
			}
			set
			{
				this.set_spring_Injected(ref value);
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000197 RID: 407
		// (set) Token: 0x06000198 RID: 408
		public extern bool useMotor
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000199 RID: 409
		// (set) Token: 0x0600019A RID: 410
		public extern bool useLimits
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600019B RID: 411
		// (set) Token: 0x0600019C RID: 412
		public extern bool useSpring
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600019D RID: 413
		public extern float velocity
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600019E RID: 414
		public extern float angle
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x060001A0 RID: 416
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_motor_Injected(out JointMotor ret);

		// Token: 0x060001A1 RID: 417
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_motor_Injected(ref JointMotor value);

		// Token: 0x060001A2 RID: 418
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_limits_Injected(out JointLimits ret);

		// Token: 0x060001A3 RID: 419
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_limits_Injected(ref JointLimits value);

		// Token: 0x060001A4 RID: 420
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_spring_Injected(out JointSpring ret);

		// Token: 0x060001A5 RID: 421
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_spring_Injected(ref JointSpring value);
	}
}
