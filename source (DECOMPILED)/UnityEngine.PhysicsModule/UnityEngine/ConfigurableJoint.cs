using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000028 RID: 40
	[NativeHeader("Modules/Physics/ConfigurableJoint.h")]
	[NativeClass("Unity::ConfigurableJoint")]
	public class ConfigurableJoint : Joint
	{
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00003474 File Offset: 0x00001674
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x0000348A File Offset: 0x0000168A
		public Vector3 secondaryAxis
		{
			get
			{
				Vector3 vector;
				this.get_secondaryAxis_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_secondaryAxis_Injected(ref value);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060001D7 RID: 471
		// (set) Token: 0x060001D8 RID: 472
		public extern ConfigurableJointMotion xMotion
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060001D9 RID: 473
		// (set) Token: 0x060001DA RID: 474
		public extern ConfigurableJointMotion yMotion
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060001DB RID: 475
		// (set) Token: 0x060001DC RID: 476
		public extern ConfigurableJointMotion zMotion
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060001DD RID: 477
		// (set) Token: 0x060001DE RID: 478
		public extern ConfigurableJointMotion angularXMotion
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060001DF RID: 479
		// (set) Token: 0x060001E0 RID: 480
		public extern ConfigurableJointMotion angularYMotion
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060001E1 RID: 481
		// (set) Token: 0x060001E2 RID: 482
		public extern ConfigurableJointMotion angularZMotion
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00003494 File Offset: 0x00001694
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x000034AA File Offset: 0x000016AA
		public SoftJointLimitSpring linearLimitSpring
		{
			get
			{
				SoftJointLimitSpring softJointLimitSpring;
				this.get_linearLimitSpring_Injected(out softJointLimitSpring);
				return softJointLimitSpring;
			}
			set
			{
				this.set_linearLimitSpring_Injected(ref value);
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x000034B4 File Offset: 0x000016B4
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x000034CA File Offset: 0x000016CA
		public SoftJointLimitSpring angularXLimitSpring
		{
			get
			{
				SoftJointLimitSpring softJointLimitSpring;
				this.get_angularXLimitSpring_Injected(out softJointLimitSpring);
				return softJointLimitSpring;
			}
			set
			{
				this.set_angularXLimitSpring_Injected(ref value);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x000034D4 File Offset: 0x000016D4
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x000034EA File Offset: 0x000016EA
		public SoftJointLimitSpring angularYZLimitSpring
		{
			get
			{
				SoftJointLimitSpring softJointLimitSpring;
				this.get_angularYZLimitSpring_Injected(out softJointLimitSpring);
				return softJointLimitSpring;
			}
			set
			{
				this.set_angularYZLimitSpring_Injected(ref value);
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x000034F4 File Offset: 0x000016F4
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000350A File Offset: 0x0000170A
		public SoftJointLimit linearLimit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_linearLimit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_linearLimit_Injected(ref value);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00003514 File Offset: 0x00001714
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000352A File Offset: 0x0000172A
		public SoftJointLimit lowAngularXLimit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_lowAngularXLimit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_lowAngularXLimit_Injected(ref value);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00003534 File Offset: 0x00001734
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000354A File Offset: 0x0000174A
		public SoftJointLimit highAngularXLimit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_highAngularXLimit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_highAngularXLimit_Injected(ref value);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00003554 File Offset: 0x00001754
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000356A File Offset: 0x0000176A
		public SoftJointLimit angularYLimit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_angularYLimit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_angularYLimit_Injected(ref value);
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00003574 File Offset: 0x00001774
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000358A File Offset: 0x0000178A
		public SoftJointLimit angularZLimit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_angularZLimit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_angularZLimit_Injected(ref value);
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x00003594 File Offset: 0x00001794
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x000035AA File Offset: 0x000017AA
		public Vector3 targetPosition
		{
			get
			{
				Vector3 vector;
				this.get_targetPosition_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_targetPosition_Injected(ref value);
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x000035B4 File Offset: 0x000017B4
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x000035CA File Offset: 0x000017CA
		public Vector3 targetVelocity
		{
			get
			{
				Vector3 vector;
				this.get_targetVelocity_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_targetVelocity_Injected(ref value);
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x000035D4 File Offset: 0x000017D4
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x000035EA File Offset: 0x000017EA
		public JointDrive xDrive
		{
			get
			{
				JointDrive jointDrive;
				this.get_xDrive_Injected(out jointDrive);
				return jointDrive;
			}
			set
			{
				this.set_xDrive_Injected(ref value);
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x000035F4 File Offset: 0x000017F4
		// (set) Token: 0x060001FA RID: 506 RVA: 0x0000360A File Offset: 0x0000180A
		public JointDrive yDrive
		{
			get
			{
				JointDrive jointDrive;
				this.get_yDrive_Injected(out jointDrive);
				return jointDrive;
			}
			set
			{
				this.set_yDrive_Injected(ref value);
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00003614 File Offset: 0x00001814
		// (set) Token: 0x060001FC RID: 508 RVA: 0x0000362A File Offset: 0x0000182A
		public JointDrive zDrive
		{
			get
			{
				JointDrive jointDrive;
				this.get_zDrive_Injected(out jointDrive);
				return jointDrive;
			}
			set
			{
				this.set_zDrive_Injected(ref value);
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00003634 File Offset: 0x00001834
		// (set) Token: 0x060001FE RID: 510 RVA: 0x0000364A File Offset: 0x0000184A
		public Quaternion targetRotation
		{
			get
			{
				Quaternion quaternion;
				this.get_targetRotation_Injected(out quaternion);
				return quaternion;
			}
			set
			{
				this.set_targetRotation_Injected(ref value);
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060001FF RID: 511 RVA: 0x00003654 File Offset: 0x00001854
		// (set) Token: 0x06000200 RID: 512 RVA: 0x0000366A File Offset: 0x0000186A
		public Vector3 targetAngularVelocity
		{
			get
			{
				Vector3 vector;
				this.get_targetAngularVelocity_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_targetAngularVelocity_Injected(ref value);
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000201 RID: 513
		// (set) Token: 0x06000202 RID: 514
		public extern RotationDriveMode rotationDriveMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000203 RID: 515 RVA: 0x00003674 File Offset: 0x00001874
		// (set) Token: 0x06000204 RID: 516 RVA: 0x0000368A File Offset: 0x0000188A
		public JointDrive angularXDrive
		{
			get
			{
				JointDrive jointDrive;
				this.get_angularXDrive_Injected(out jointDrive);
				return jointDrive;
			}
			set
			{
				this.set_angularXDrive_Injected(ref value);
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00003694 File Offset: 0x00001894
		// (set) Token: 0x06000206 RID: 518 RVA: 0x000036AA File Offset: 0x000018AA
		public JointDrive angularYZDrive
		{
			get
			{
				JointDrive jointDrive;
				this.get_angularYZDrive_Injected(out jointDrive);
				return jointDrive;
			}
			set
			{
				this.set_angularYZDrive_Injected(ref value);
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000207 RID: 519 RVA: 0x000036B4 File Offset: 0x000018B4
		// (set) Token: 0x06000208 RID: 520 RVA: 0x000036CA File Offset: 0x000018CA
		public JointDrive slerpDrive
		{
			get
			{
				JointDrive jointDrive;
				this.get_slerpDrive_Injected(out jointDrive);
				return jointDrive;
			}
			set
			{
				this.set_slerpDrive_Injected(ref value);
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000209 RID: 521
		// (set) Token: 0x0600020A RID: 522
		public extern JointProjectionMode projectionMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600020B RID: 523
		// (set) Token: 0x0600020C RID: 524
		public extern float projectionDistance
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600020D RID: 525
		// (set) Token: 0x0600020E RID: 526
		public extern float projectionAngle
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600020F RID: 527
		// (set) Token: 0x06000210 RID: 528
		public extern bool configuredInWorldSpace
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000211 RID: 529
		// (set) Token: 0x06000212 RID: 530
		public extern bool swapBodies
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x06000214 RID: 532
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_secondaryAxis_Injected(out Vector3 ret);

		// Token: 0x06000215 RID: 533
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_secondaryAxis_Injected(ref Vector3 value);

		// Token: 0x06000216 RID: 534
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_linearLimitSpring_Injected(out SoftJointLimitSpring ret);

		// Token: 0x06000217 RID: 535
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_linearLimitSpring_Injected(ref SoftJointLimitSpring value);

		// Token: 0x06000218 RID: 536
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_angularXLimitSpring_Injected(out SoftJointLimitSpring ret);

		// Token: 0x06000219 RID: 537
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_angularXLimitSpring_Injected(ref SoftJointLimitSpring value);

		// Token: 0x0600021A RID: 538
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_angularYZLimitSpring_Injected(out SoftJointLimitSpring ret);

		// Token: 0x0600021B RID: 539
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_angularYZLimitSpring_Injected(ref SoftJointLimitSpring value);

		// Token: 0x0600021C RID: 540
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_linearLimit_Injected(out SoftJointLimit ret);

		// Token: 0x0600021D RID: 541
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_linearLimit_Injected(ref SoftJointLimit value);

		// Token: 0x0600021E RID: 542
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_lowAngularXLimit_Injected(out SoftJointLimit ret);

		// Token: 0x0600021F RID: 543
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_lowAngularXLimit_Injected(ref SoftJointLimit value);

		// Token: 0x06000220 RID: 544
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_highAngularXLimit_Injected(out SoftJointLimit ret);

		// Token: 0x06000221 RID: 545
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_highAngularXLimit_Injected(ref SoftJointLimit value);

		// Token: 0x06000222 RID: 546
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_angularYLimit_Injected(out SoftJointLimit ret);

		// Token: 0x06000223 RID: 547
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_angularYLimit_Injected(ref SoftJointLimit value);

		// Token: 0x06000224 RID: 548
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_angularZLimit_Injected(out SoftJointLimit ret);

		// Token: 0x06000225 RID: 549
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_angularZLimit_Injected(ref SoftJointLimit value);

		// Token: 0x06000226 RID: 550
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_targetPosition_Injected(out Vector3 ret);

		// Token: 0x06000227 RID: 551
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_targetPosition_Injected(ref Vector3 value);

		// Token: 0x06000228 RID: 552
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_targetVelocity_Injected(out Vector3 ret);

		// Token: 0x06000229 RID: 553
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_targetVelocity_Injected(ref Vector3 value);

		// Token: 0x0600022A RID: 554
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_xDrive_Injected(out JointDrive ret);

		// Token: 0x0600022B RID: 555
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_xDrive_Injected(ref JointDrive value);

		// Token: 0x0600022C RID: 556
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_yDrive_Injected(out JointDrive ret);

		// Token: 0x0600022D RID: 557
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_yDrive_Injected(ref JointDrive value);

		// Token: 0x0600022E RID: 558
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_zDrive_Injected(out JointDrive ret);

		// Token: 0x0600022F RID: 559
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_zDrive_Injected(ref JointDrive value);

		// Token: 0x06000230 RID: 560
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_targetRotation_Injected(out Quaternion ret);

		// Token: 0x06000231 RID: 561
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_targetRotation_Injected(ref Quaternion value);

		// Token: 0x06000232 RID: 562
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_targetAngularVelocity_Injected(out Vector3 ret);

		// Token: 0x06000233 RID: 563
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_targetAngularVelocity_Injected(ref Vector3 value);

		// Token: 0x06000234 RID: 564
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_angularXDrive_Injected(out JointDrive ret);

		// Token: 0x06000235 RID: 565
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_angularXDrive_Injected(ref JointDrive value);

		// Token: 0x06000236 RID: 566
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_angularYZDrive_Injected(out JointDrive ret);

		// Token: 0x06000237 RID: 567
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_angularYZDrive_Injected(ref JointDrive value);

		// Token: 0x06000238 RID: 568
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_slerpDrive_Injected(out JointDrive ret);

		// Token: 0x06000239 RID: 569
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_slerpDrive_Injected(ref JointDrive value);
	}
}
