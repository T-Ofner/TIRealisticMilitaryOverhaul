using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000027 RID: 39
	[NativeHeader("Modules/Physics/CharacterJoint.h")]
	[NativeClass("Unity::CharacterJoint")]
	public class CharacterJoint : Joint
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00003394 File Offset: 0x00001594
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x000033AA File Offset: 0x000015AA
		public Vector3 swingAxis
		{
			get
			{
				Vector3 vector;
				this.get_swingAxis_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_swingAxis_Injected(ref value);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x000033B4 File Offset: 0x000015B4
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x000033CA File Offset: 0x000015CA
		public SoftJointLimitSpring twistLimitSpring
		{
			get
			{
				SoftJointLimitSpring softJointLimitSpring;
				this.get_twistLimitSpring_Injected(out softJointLimitSpring);
				return softJointLimitSpring;
			}
			set
			{
				this.set_twistLimitSpring_Injected(ref value);
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x000033D4 File Offset: 0x000015D4
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x000033EA File Offset: 0x000015EA
		public SoftJointLimitSpring swingLimitSpring
		{
			get
			{
				SoftJointLimitSpring softJointLimitSpring;
				this.get_swingLimitSpring_Injected(out softJointLimitSpring);
				return softJointLimitSpring;
			}
			set
			{
				this.set_swingLimitSpring_Injected(ref value);
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x000033F4 File Offset: 0x000015F4
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x0000340A File Offset: 0x0000160A
		public SoftJointLimit lowTwistLimit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_lowTwistLimit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_lowTwistLimit_Injected(ref value);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00003414 File Offset: 0x00001614
		// (set) Token: 0x060001BB RID: 443 RVA: 0x0000342A File Offset: 0x0000162A
		public SoftJointLimit highTwistLimit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_highTwistLimit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_highTwistLimit_Injected(ref value);
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060001BC RID: 444 RVA: 0x00003434 File Offset: 0x00001634
		// (set) Token: 0x060001BD RID: 445 RVA: 0x0000344A File Offset: 0x0000164A
		public SoftJointLimit swing1Limit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_swing1Limit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_swing1Limit_Injected(ref value);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060001BE RID: 446 RVA: 0x00003454 File Offset: 0x00001654
		// (set) Token: 0x060001BF RID: 447 RVA: 0x0000346A File Offset: 0x0000166A
		public SoftJointLimit swing2Limit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_swing2Limit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_swing2Limit_Injected(ref value);
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060001C0 RID: 448
		// (set) Token: 0x060001C1 RID: 449
		public extern bool enableProjection
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060001C2 RID: 450
		// (set) Token: 0x060001C3 RID: 451
		public extern float projectionDistance
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060001C4 RID: 452
		// (set) Token: 0x060001C5 RID: 453
		public extern float projectionAngle
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x060001C7 RID: 455
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_swingAxis_Injected(out Vector3 ret);

		// Token: 0x060001C8 RID: 456
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_swingAxis_Injected(ref Vector3 value);

		// Token: 0x060001C9 RID: 457
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_twistLimitSpring_Injected(out SoftJointLimitSpring ret);

		// Token: 0x060001CA RID: 458
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_twistLimitSpring_Injected(ref SoftJointLimitSpring value);

		// Token: 0x060001CB RID: 459
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_swingLimitSpring_Injected(out SoftJointLimitSpring ret);

		// Token: 0x060001CC RID: 460
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_swingLimitSpring_Injected(ref SoftJointLimitSpring value);

		// Token: 0x060001CD RID: 461
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_lowTwistLimit_Injected(out SoftJointLimit ret);

		// Token: 0x060001CE RID: 462
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_lowTwistLimit_Injected(ref SoftJointLimit value);

		// Token: 0x060001CF RID: 463
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_highTwistLimit_Injected(out SoftJointLimit ret);

		// Token: 0x060001D0 RID: 464
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_highTwistLimit_Injected(ref SoftJointLimit value);

		// Token: 0x060001D1 RID: 465
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_swing1Limit_Injected(out SoftJointLimit ret);

		// Token: 0x060001D2 RID: 466
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_swing1Limit_Injected(ref SoftJointLimit value);

		// Token: 0x060001D3 RID: 467
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_swing2Limit_Injected(out SoftJointLimit ret);

		// Token: 0x060001D4 RID: 468
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_swing2Limit_Injected(ref SoftJointLimit value);

		// Token: 0x04000070 RID: 112
		[Obsolete("TargetRotation not in use for Unity 5 and assumed disabled.", true)]
		public Quaternion targetRotation;

		// Token: 0x04000071 RID: 113
		[Obsolete("TargetAngularVelocity not in use for Unity 5 and assumed disabled.", true)]
		public Vector3 targetAngularVelocity;

		// Token: 0x04000072 RID: 114
		[Obsolete("RotationDrive not in use for Unity 5 and assumed disabled.")]
		public JointDrive rotationDrive;
	}
}
