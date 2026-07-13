using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009EC RID: 2540
	public class WaypointTrajectorySequence : ITrajectory, IPathDetail
	{
		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x06006038 RID: 24632 RVA: 0x002CBE85 File Offset: 0x002CA085
		public static WaypointTrajectorySequence InvalidTrajectorySequence
		{
			get
			{
				if (WaypointTrajectorySequence.s_InvalidTrajectorySequence == null)
				{
					WaypointTrajectorySequence.s_InvalidTrajectorySequence = new WaypointTrajectorySequence();
					WaypointTrajectorySequence.s_InvalidTrajectorySequence.IsTrajectoryValid = false;
				}
				return WaypointTrajectorySequence.s_InvalidTrajectorySequence;
			}
		}

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x06006039 RID: 24633 RVA: 0x002CBEA8 File Offset: 0x002CA0A8
		public float intendedLinearAcceleration
		{
			get
			{
				return this._intendedLinearAcceleration;
			}
		}

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x0600603A RID: 24634 RVA: 0x002CBEB0 File Offset: 0x002CA0B0
		private float linearAcceleration
		{
			get
			{
				return Mathf.Min(this._constraints.LinearAcceleration, this._intendedLinearAcceleration);
			}
		}

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x0600603B RID: 24635 RVA: 0x002CBEC8 File Offset: 0x002CA0C8
		public bool IsCoasting
		{
			get
			{
				return this._drift == null && this._preBurn == null && this._burn == null && this._postBurn == null;
			}
		}

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x0600603C RID: 24636 RVA: 0x002CBEED File Offset: 0x002CA0ED
		// (set) Token: 0x0600603D RID: 24637 RVA: 0x002CBEF5 File Offset: 0x002CA0F5
		public bool IsTrajectoryValid { get; private set; }

		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x0600603E RID: 24638 RVA: 0x002CBEFE File Offset: 0x002CA0FE
		// (set) Token: 0x0600603F RID: 24639 RVA: 0x002CBF06 File Offset: 0x002CA106
		private IPreviousTrajectory Start { get; set; }

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x06006040 RID: 24640 RVA: 0x002CBF0F File Offset: 0x002CA10F
		// (set) Token: 0x06006041 RID: 24641 RVA: 0x002CBF17 File Offset: 0x002CA117
		public IPreviousTrajectory End { get; private set; }

		// Token: 0x06006042 RID: 24642 RVA: 0x002CBF20 File Offset: 0x002CA120
		public bool IsInBurn(TIDateTime time)
		{
			return this.Start.IsInBurn(time);
		}

		// Token: 0x06006043 RID: 24643 RVA: 0x002CBF2E File Offset: 0x002CA12E
		public bool IsAcceleratingRight(TIDateTime time)
		{
			return this.Start.IsAcceleratingRight(time);
		}

		// Token: 0x06006044 RID: 24644 RVA: 0x002CBF3C File Offset: 0x002CA13C
		public bool IsAcceleratingLeft(TIDateTime time)
		{
			return this.Start.IsAcceleratingLeft(time);
		}

		// Token: 0x06006045 RID: 24645 RVA: 0x002CBF4A File Offset: 0x002CA14A
		public bool IsAcceleratingUp(TIDateTime time)
		{
			return this.Start.IsAcceleratingUp(time);
		}

		// Token: 0x06006046 RID: 24646 RVA: 0x002CBF58 File Offset: 0x002CA158
		public bool IsAcceleratingDown(TIDateTime time)
		{
			return this.Start.IsAcceleratingDown(time);
		}

		// Token: 0x06006047 RID: 24647 RVA: 0x002CBF66 File Offset: 0x002CA166
		public bool IsAcceleratingRollRight(TIDateTime time)
		{
			return this.Start.IsAcceleratingRollRight(time);
		}

		// Token: 0x06006048 RID: 24648 RVA: 0x002CBF74 File Offset: 0x002CA174
		public bool IsAcceleratingRollLeft(TIDateTime time)
		{
			return this.Start.IsAcceleratingRollLeft(time);
		}

		// Token: 0x06006049 RID: 24649 RVA: 0x002CBF82 File Offset: 0x002CA182
		public Vector3 PositionAt(TIDateTime time)
		{
			return this.Start.PositionAt(time);
		}

		// Token: 0x0600604A RID: 24650 RVA: 0x002CBF90 File Offset: 0x002CA190
		public Vector3 VelocityAt(TIDateTime time)
		{
			return this.Start.VelocityAt(time);
		}

		// Token: 0x0600604B RID: 24651 RVA: 0x002CBF9E File Offset: 0x002CA19E
		public Vector3 AccelerationAt(TIDateTime time)
		{
			return this.Start.AccelerationAt(time);
		}

		// Token: 0x0600604C RID: 24652 RVA: 0x002CBFAC File Offset: 0x002CA1AC
		public float AngularVelocityAt_Rad(TIDateTime time)
		{
			return this.Start.AngularVelocityAt_Rad(time);
		}

		// Token: 0x0600604D RID: 24653 RVA: 0x002CBFBA File Offset: 0x002CA1BA
		public Vector3 HeadingAt(TIDateTime time)
		{
			return this.Start.HeadingAt(time);
		}

		// Token: 0x0600604E RID: 24654 RVA: 0x002CBFC8 File Offset: 0x002CA1C8
		public Quaternion RotationAt(TIDateTime time)
		{
			return this.Start.RotationAt(time);
		}

		// Token: 0x0600604F RID: 24655 RVA: 0x002CBFD6 File Offset: 0x002CA1D6
		public ITrajectory TrajectoryAt(TIDateTime time)
		{
			return this.Start.TrajectoryAt(time);
		}

		// Token: 0x06006050 RID: 24656 RVA: 0x002CBFE4 File Offset: 0x002CA1E4
		[return: TupleElementNames(new string[] { "time", "isBurn" })]
		public List<ValueTuple<TIDateTime, bool>> GetBurnTimings()
		{
			return this.Start.GetBurnTimings();
		}

		// Token: 0x06006051 RID: 24657 RVA: 0x002CBFF1 File Offset: 0x002CA1F1
		public void UpdatePathNodes(TIDateTime timingCutoff, Camera cam, Vector3 shipPosition)
		{
			IPreviousTrajectory start = this.Start;
			if (start == null)
			{
				return;
			}
			start.UpdatePathNodes(timingCutoff, cam, shipPosition);
		}

		// Token: 0x06006052 RID: 24658 RVA: 0x002CC006 File Offset: 0x002CA206
		private WaypointTrajectorySequence()
		{
		}

		// Token: 0x06006053 RID: 24659 RVA: 0x002CC010 File Offset: 0x002CA210
		private WaypointTrajectorySequence(IWaypoint start, IProposedWaypoint target, float desiredDisplacement, AccelerationConstraints constraints, float intendedAcceleration)
		{
			this.IsTrajectoryValid = true;
			this._constraints = constraints;
			this._intendedLinearAcceleration = intendedAcceleration;
			this.Start = new AnchorTrajectory(start);
			IPreviousTrajectory previousTrajectory = this.Start;
			if (target.RotationAllowed)
			{
				if (constraints.AngularAcceleration > 1E-45f)
				{
					previousTrajectory = this.HandlePreBurnRotation(previousTrajectory, target);
				}
				if (intendedAcceleration > 1E-45f)
				{
					previousTrajectory = this.HandleBurn(previousTrajectory, target, desiredDisplacement);
				}
				previousTrajectory = this.HandleHold(previousTrajectory, target);
			}
			else
			{
				previousTrajectory = this.HandlePreBurnDrift(previousTrajectory, target, this.linearAcceleration);
				previousTrajectory = this.HandleHold(previousTrajectory, target);
			}
			this.End = previousTrajectory;
		}

		// Token: 0x06006054 RID: 24660 RVA: 0x002CC0AC File Offset: 0x002CA2AC
		private WaypointTrajectorySequence(IWaypoint start, IProposedWaypoint target, AccelerationConstraints constraints, float availableTime)
		{
			this.IsTrajectoryValid = true;
			this._constraints = constraints;
			this._intendedLinearAcceleration = constraints.LinearAcceleration;
			this.Start = new AnchorTrajectory(start);
			if (target.RotationAllowed)
			{
				this.End = this.HandlePreBurnRotation(this.Start, target, availableTime, this._constraints.AngularAcceleration, this._constraints.MaxAngularVelocity);
				return;
			}
			this.End = this.HandlePreBurnDrift(this.Start, target, availableTime, this.linearAcceleration);
		}

		// Token: 0x06006055 RID: 24661 RVA: 0x002CC134 File Offset: 0x002CA334
		private WaypointTrajectorySequence(IWaypoint start, float timingInterval, float targetAlphaBlendValue)
		{
			this.IsTrajectoryValid = true;
			this.Start = new AnchorTrajectory(start);
			this.End = this.HandleHold(this.Start, timingInterval, targetAlphaBlendValue);
		}

		// Token: 0x06006056 RID: 24662 RVA: 0x002CC163 File Offset: 0x002CA363
		public static WaypointTrajectorySequence CreateHoldTrajectory(IWaypoint start, float timingInterval, float targetAlpha)
		{
			return new WaypointTrajectorySequence(start, timingInterval, targetAlpha);
		}

		// Token: 0x06006057 RID: 24663 RVA: 0x002CC170 File Offset: 0x002CA370
		public static WaypointTrajectorySequence CreateConstrainedTrajectory(IWaypoint start, IProposedWaypoint target, AccelerationConstraints constraints, bool preserveRoll = false, bool useMaxThrust = false, float timeRequestedForPostBurn = 0f, float forceAcceleration = -1f)
		{
			if (!WaypointTrajectorySequence.IsManeuveringPossible(constraints))
			{
				return WaypointTrajectorySequence.InvalidTrajectorySequence;
			}
			float num = (float)(target.Timing - start.Timing).TotalSeconds;
			Vector3 vector = PhysicsHelpers.PositionFromVelocityAndTime(start.Position, start.Velocity, num);
			Vector3 vector2 = target.Position - vector;
			float num2 = (target.RotationAllowed ? WaypointTrajectorySequence.TimeRequiredForHeadingRotation(start.Rotation, target.Rotation, constraints.AngularAcceleration, constraints.MaxAngularVelocity) : 0f);
			if (num2 <= num || num2 == 3.4028235E+38f)
			{
				if (num2 == 3.4028235E+38f)
				{
					target.Heading = start.Heading;
				}
				float magnitude = vector2.magnitude;
				float num3 = num - num2 - timeRequestedForPostBurn;
				float num4 = PhysicsHelpers.AccelerationFromDisplacementAndTime(magnitude, num3);
				float num5 = (useMaxThrust ? constraints.LinearAcceleration : ((forceAcceleration >= 0f) ? forceAcceleration : Mathf.Clamp(num4, constraints.CruiseLinearAcceleration, constraints.LinearAcceleration)));
				float num6 = PhysicsHelpers.DisplacementFromAccelerationAndTime(num5, num3);
				if (!WaypointTrajectorySequence.IsTargetReachable(magnitude, num6))
				{
					if (target.IsPositionLocked)
					{
						return WaypointTrajectorySequence.InvalidTrajectorySequence;
					}
					target.Position = vector + vector2.normalized * num6;
				}
				if (target.RotationAllowed && magnitude > 0.01f && constraints.AngularAcceleration > 1E-45f)
				{
					target.SetHeading(vector2.normalized, preserveRoll);
				}
				return new WaypointTrajectorySequence(start, target, magnitude, constraints, num5);
			}
			if (!target.IsPositionLocked)
			{
				target.Position = vector;
				WaypointTrajectorySequence waypointTrajectorySequence = new WaypointTrajectorySequence(start, target, constraints, num);
				waypointTrajectorySequence.AdjustEndHeading(target, constraints, false);
				return waypointTrajectorySequence;
			}
			return WaypointTrajectorySequence.InvalidTrajectorySequence;
		}

		// Token: 0x06006058 RID: 24664 RVA: 0x002CC2FE File Offset: 0x002CA4FE
		private static float TimeRequiredForDrift(Vector3 desiredDisplacementVector, float linearAcceleration)
		{
			return DriftTrajectory.TimeRequiredForDisplacement(desiredDisplacementVector, linearAcceleration, false);
		}

		// Token: 0x06006059 RID: 24665 RVA: 0x002CC308 File Offset: 0x002CA508
		public static float TimeRequiredForHeadingRotation(Quaternion currentRotation, Quaternion requiredRotation, float angularAcceleration, float maxAngularVelocity)
		{
			return RotationTrajectory.TimeRequiredForHeadingRotation(currentRotation, requiredRotation, angularAcceleration, maxAngularVelocity);
		}

		// Token: 0x0600605A RID: 24666 RVA: 0x002CC313 File Offset: 0x002CA513
		private static bool IsManeuveringPossible(AccelerationConstraints constraints)
		{
			return constraints.AngularAcceleration > 0f;
		}

		// Token: 0x0600605B RID: 24667 RVA: 0x002CC322 File Offset: 0x002CA522
		private static bool IsTargetReachable(float requiredDisplacement, float possibleDisplacement)
		{
			return requiredDisplacement <= possibleDisplacement;
		}

		// Token: 0x0600605C RID: 24668 RVA: 0x002CC32B File Offset: 0x002CA52B
		private IPreviousTrajectory HandlePreBurnDrift(IPreviousTrajectory start, IProposedWaypoint target, float linearAcceleration)
		{
			this._drift = new DriftTrajectory(start, target, linearAcceleration, false);
			return this._drift;
		}

		// Token: 0x0600605D RID: 24669 RVA: 0x002CC342 File Offset: 0x002CA542
		private IPreviousTrajectory HandlePreBurnDrift(IPreviousTrajectory start, IProposedWaypoint target, float availableTime, float linearAcceleration)
		{
			this._drift = new DriftTrajectory(start, target, availableTime, linearAcceleration, false);
			return this._drift;
		}

		// Token: 0x0600605E RID: 24670 RVA: 0x002CC35B File Offset: 0x002CA55B
		private IPreviousTrajectory HandlePreBurnRotation(IPreviousTrajectory start, IProposedWaypoint target, float availableTime, float angularAcceleration, float maxAngularVelocity)
		{
			this._preBurn = new RotationTrajectory(start, target, availableTime, angularAcceleration, maxAngularVelocity);
			return this._preBurn;
		}

		// Token: 0x0600605F RID: 24671 RVA: 0x002CC378 File Offset: 0x002CA578
		private IPreviousTrajectory HandlePreBurnRotation(IPreviousTrajectory current, IProposedWaypoint target)
		{
			if (this.IsRotationRequired(current.Rotation, target.Rotation))
			{
				this._preBurn = new RotationTrajectory(current, target, this._constraints.AngularAcceleration, this._constraints.MaxAngularVelocity);
				return this._preBurn;
			}
			return current;
		}

		// Token: 0x06006060 RID: 24672 RVA: 0x002CC3C4 File Offset: 0x002CA5C4
		private bool IsRotationRequired(Quaternion currentRotation, Quaternion targetRotation)
		{
			return Math.Abs(PhysicsHelpers.RadianAngleBetweenQuaternions(currentRotation, targetRotation)) > 0f;
		}

		// Token: 0x06006061 RID: 24673 RVA: 0x002CC3DC File Offset: 0x002CA5DC
		private IPreviousTrajectory HandleBurn(IPreviousTrajectory current, IProposedWaypoint target, float desiredDisplacement)
		{
			if (!this.IsRotationRequired(current.Rotation, target.Rotation))
			{
				float num = (float)(target.Timing - current.Timing).TotalSeconds;
				float.IsNaN(num - Mathf.Sqrt(num * num - PhysicsHelpers.TimeSquaredFromDisplacementAndAcceleration(desiredDisplacement, this.linearAcceleration)));
				this._burn = new BurnTrajectory(current, target, desiredDisplacement, this.linearAcceleration);
				this.IsTrajectoryValid = this._burn.IsValidBurnTrajectory;
				return this._burn;
			}
			return current;
		}

		// Token: 0x06006062 RID: 24674 RVA: 0x002CC464 File Offset: 0x002CA664
		private IPreviousTrajectory HandleHold(IPreviousTrajectory current, float timingInterval, float targetAlphaBlendValue)
		{
			ProposedWaypoint proposedWaypoint = new ProposedWaypoint
			{
				AlphaBlendValue = targetAlphaBlendValue,
				Position = current.Position + current.Velocity * timingInterval,
				Velocity = current.Velocity,
				Rotation = current.Rotation,
				Timing = new TIDateTime(current.Timing)
			};
			proposedWaypoint.Timing.AddSeconds((double)timingInterval);
			this._hold = new HoldTrajectory(current, proposedWaypoint);
			return this._hold;
		}

		// Token: 0x06006063 RID: 24675 RVA: 0x002CC4E4 File Offset: 0x002CA6E4
		private IPreviousTrajectory HandleHold(IPreviousTrajectory current, IProposedWaypoint target)
		{
			if (current.Timing != target.Timing)
			{
				this._hold = new HoldTrajectory(current, target);
				return this._hold;
			}
			return current;
		}

		// Token: 0x06006064 RID: 24676 RVA: 0x002CC510 File Offset: 0x002CA710
		public void AdjustEndHeading(IProposedWaypoint target, AccelerationConstraints constraints, bool useMaxThrust = false)
		{
			this._constraints = constraints;
			bool flag = false;
			IPreviousTrajectory previousTrajectory = this.Start;
			if (this._constraints.AngularAcceleration <= 1E-45f)
			{
				target.Heading = this.Start.Heading;
				this._hold = new HoldTrajectory(this.Start, target);
				this.End = this._hold;
				return;
			}
			if (this._preBurn != null && this._burn == null)
			{
				float num = WaypointTrajectorySequence.TimeRequiredForHeadingRotation(this.Start.Rotation, target.Rotation, this._constraints.AngularAcceleration, this._constraints.MaxAngularVelocity);
				float num2 = (float)(target.Timing - this.Start.Timing).TotalSeconds;
				if (num > num2 && num != 3.4028235E+38f)
				{
					this.End = this.HandlePreBurnRotation(this.Start, target, num2, this._constraints.AngularAcceleration, this._constraints.MaxAngularVelocity);
				}
				else
				{
					IPreviousTrajectory previousTrajectory2 = this.HandlePreBurnRotation(this.Start, target);
					previousTrajectory2 = this.HandleHold(previousTrajectory2, target);
					this.End = previousTrajectory2;
				}
			}
			else if (this._burn != null)
			{
				flag = this.IsRotationRequired(this._burn.Rotation, target.Rotation);
				previousTrajectory = this._burn;
				if (!flag && this._postBurn != null)
				{
					this._hold = new HoldTrajectory(this._burn, target);
					this.End = this._hold;
				}
			}
			else
			{
				flag = this.IsRotationRequired(this.End.Rotation, target.Rotation);
				previousTrajectory = this.Start;
			}
			if (flag)
			{
				float num3 = (float)(target.Timing - previousTrajectory.Timing).TotalSeconds;
				float num4 = WaypointTrajectorySequence.TimeRequiredForHeadingRotation(previousTrajectory.Rotation, target.Rotation, this._constraints.AngularAcceleration, this._constraints.MaxAngularVelocity);
				if (previousTrajectory == this._burn && this._burn != null)
				{
					RotationTrajectory preBurn = this._preBurn;
					TIDateTime tidateTime = ((preBurn != null) ? preBurn.Timing : null) ?? this.Start.Timing;
					float num5 = (float)(target.Timing - tidateTime).TotalSeconds;
					float num6 = num5 - num4;
					Vector3 vector = this._burn.PositionAt(tidateTime);
					Vector3 vector2 = this._burn.VelocityAt(tidateTime);
					Vector3 vector3 = this._burn.PositionAt(target.Timing);
					Vector3 vector4 = vector + vector2 * num5;
					float magnitude = (vector3 - vector4).magnitude;
					float num7 = PhysicsHelpers.AccelerationFromDisplacementTimeAndBurnDuration(magnitude, num5, num6);
					float num8 = (useMaxThrust ? constraints.LinearAcceleration : Mathf.Clamp(num7, constraints.CruiseLinearAcceleration, constraints.LinearAcceleration));
					if (num8 > 1E-45f)
					{
						this._intendedLinearAcceleration = num8;
						ProposedWaypoint proposedWaypoint = new ProposedWaypoint
						{
							Position = target.Position,
							Velocity = target.Velocity,
							Rotation = this._burn.RotationAt(tidateTime),
							Timing = target.Timing
						};
						IPreviousTrajectory preBurn2 = this._preBurn;
						previousTrajectory = this.HandleBurn(preBurn2 ?? this.Start, proposedWaypoint, magnitude);
					}
				}
				this._postBurn = new RotationTrajectory(previousTrajectory, target, num3, this._constraints.AngularAcceleration, this._constraints.MaxAngularVelocity);
				this._hold = new HoldTrajectory(this._postBurn, target);
				this.End = this._hold;
			}
		}

		// Token: 0x04004393 RID: 17299
		private const float TARGET_FADE_DURATION_SECONDS = 10f;

		// Token: 0x04004394 RID: 17300
		private static WaypointTrajectorySequence s_InvalidTrajectorySequence;

		// Token: 0x04004395 RID: 17301
		private AccelerationConstraints _constraints;

		// Token: 0x04004396 RID: 17302
		private float _intendedLinearAcceleration;

		// Token: 0x04004397 RID: 17303
		private DriftTrajectory _drift;

		// Token: 0x04004398 RID: 17304
		private RotationTrajectory _preBurn;

		// Token: 0x04004399 RID: 17305
		private BurnTrajectory _burn;

		// Token: 0x0400439A RID: 17306
		private RotationTrajectory _postBurn;

		// Token: 0x0400439B RID: 17307
		private HoldTrajectory _hold;
	}
}
