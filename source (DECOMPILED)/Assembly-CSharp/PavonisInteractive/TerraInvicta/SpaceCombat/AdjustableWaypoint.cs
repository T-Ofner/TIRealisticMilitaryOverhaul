using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009DB RID: 2523
	public class AdjustableWaypoint : BasicWaypoint, IPreviousWaypoint, IWaypoint, INextWaypoint, IPathDetail, IMovableWaypoint
	{
		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06005F3C RID: 24380 RVA: 0x002C9278 File Offset: 0x002C7478
		// (remove) Token: 0x06005F3D RID: 24381 RVA: 0x002C92B0 File Offset: 0x002C74B0
		public event Action OnPositionRotationChange;

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x06005F3E RID: 24382 RVA: 0x002C92E5 File Offset: 0x002C74E5
		private float _intendedAcceleration
		{
			get
			{
				return this._activeTrajectorySequence.intendedLinearAcceleration;
			}
		}

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x06005F3F RID: 24383 RVA: 0x002C92F2 File Offset: 0x002C74F2
		public bool IsCoastOnly
		{
			get
			{
				WaypointTrajectorySequence activeTrajectorySequence = this._activeTrajectorySequence;
				return activeTrajectorySequence == null || activeTrajectorySequence.IsCoasting;
			}
		}

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x06005F40 RID: 24384 RVA: 0x002C9308 File Offset: 0x002C7508
		public ITrajectory ValidTrajectorySequence
		{
			get
			{
				if (!this._activeTrajectorySequence.IsTrajectoryValid)
				{
					return this._nextWaypoint.ValidTrajectorySequence;
				}
				return this._activeTrajectorySequence;
			}
		}

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x06005F41 RID: 24385 RVA: 0x002C9336 File Offset: 0x002C7536
		public IPreviousWaypoint PreviousWaypoint
		{
			get
			{
				return this._previousWaypoint;
			}
		}

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x06005F42 RID: 24386 RVA: 0x002C933E File Offset: 0x002C753E
		public int UID
		{
			get
			{
				return this._uid;
			}
		}

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x06005F43 RID: 24387 RVA: 0x002C9346 File Offset: 0x002C7546
		// (set) Token: 0x06005F44 RID: 24388 RVA: 0x002C934E File Offset: 0x002C754E
		public bool IsInputLocked { get; set; }

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x06005F45 RID: 24389 RVA: 0x002C9357 File Offset: 0x002C7557
		public bool IsRecursivelyLocked
		{
			get
			{
				return this.IsInputLocked || this._nextWaypoint.IsRecursivelyLocked;
			}
		}

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x06005F46 RID: 24390 RVA: 0x002C936E File Offset: 0x002C756E
		// (set) Token: 0x06005F47 RID: 24391 RVA: 0x002C9376 File Offset: 0x002C7576
		public bool IsCoreWaypoint { get; private set; }

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x06005F48 RID: 24392 RVA: 0x002C937F File Offset: 0x002C757F
		// (set) Token: 0x06005F49 RID: 24393 RVA: 0x002C9387 File Offset: 0x002C7587
		public bool RenderTrajectoryLines { get; set; } = true;

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x06005F4A RID: 24394 RVA: 0x002C9390 File Offset: 0x002C7590
		// (set) Token: 0x06005F4B RID: 24395 RVA: 0x002C9398 File Offset: 0x002C7598
		public bool PadlockEnabled { get; set; }

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x06005F4C RID: 24396 RVA: 0x002C93A1 File Offset: 0x002C75A1
		// (set) Token: 0x06005F4D RID: 24397 RVA: 0x002C93A9 File Offset: 0x002C75A9
		public bool AllStopEnabled { get; set; }

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x06005F4E RID: 24398 RVA: 0x002C93B2 File Offset: 0x002C75B2
		// (set) Token: 0x06005F4F RID: 24399 RVA: 0x002C93BA File Offset: 0x002C75BA
		public bool MatchVelocityEnabled { get; set; }

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x06005F50 RID: 24400 RVA: 0x002C93C3 File Offset: 0x002C75C3
		// (set) Token: 0x06005F51 RID: 24401 RVA: 0x002C93CB File Offset: 0x002C75CB
		public bool DefensiveManueversEnabled { get; set; }

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x06005F52 RID: 24402 RVA: 0x002C93D4 File Offset: 0x002C75D4
		// (set) Token: 0x06005F53 RID: 24403 RVA: 0x002C93DC File Offset: 0x002C75DC
		public bool CollisionWarningNeeded { get; set; }

		// Token: 0x06005F54 RID: 24404 RVA: 0x002C93E5 File Offset: 0x002C75E5
		public bool IsInBurn(TIDateTime time)
		{
			return this.ValidTrajectorySequence.IsInBurn(time);
		}

		// Token: 0x06005F55 RID: 24405 RVA: 0x002C93F3 File Offset: 0x002C75F3
		public bool IsAcceleratingRight(TIDateTime time)
		{
			return this.ValidTrajectorySequence.IsAcceleratingRight(time);
		}

		// Token: 0x06005F56 RID: 24406 RVA: 0x002C9401 File Offset: 0x002C7601
		public bool IsAcceleratingLeft(TIDateTime time)
		{
			return this.ValidTrajectorySequence.IsAcceleratingLeft(time);
		}

		// Token: 0x06005F57 RID: 24407 RVA: 0x002C940F File Offset: 0x002C760F
		public bool IsAcceleratingUp(TIDateTime time)
		{
			return this.ValidTrajectorySequence.IsAcceleratingUp(time);
		}

		// Token: 0x06005F58 RID: 24408 RVA: 0x002C941D File Offset: 0x002C761D
		public bool IsAcceleratingDown(TIDateTime time)
		{
			return this.ValidTrajectorySequence.IsAcceleratingDown(time);
		}

		// Token: 0x06005F59 RID: 24409 RVA: 0x002C942B File Offset: 0x002C762B
		public bool IsAcceleratingRollRight(TIDateTime time)
		{
			return this.ValidTrajectorySequence.IsAcceleratingRollRight(time);
		}

		// Token: 0x06005F5A RID: 24410 RVA: 0x002C9439 File Offset: 0x002C7639
		public bool IsAcceleratingRollLeft(TIDateTime time)
		{
			return this.ValidTrajectorySequence.IsAcceleratingRollLeft(time);
		}

		// Token: 0x06005F5B RID: 24411 RVA: 0x002C9447 File Offset: 0x002C7647
		public Vector3 PositionAt(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.ValidTrajectorySequence.PositionAt(time);
			}
			return this._nextWaypoint.PositionAt(time);
		}

		// Token: 0x06005F5C RID: 24412 RVA: 0x002C9470 File Offset: 0x002C7670
		public Vector3 VelocityAt(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.ValidTrajectorySequence.VelocityAt(time);
			}
			return this._nextWaypoint.VelocityAt(time);
		}

		// Token: 0x06005F5D RID: 24413 RVA: 0x002C9499 File Offset: 0x002C7699
		public Vector3 AccelerationAt(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.ValidTrajectorySequence.AccelerationAt(time);
			}
			return this._nextWaypoint.AccelerationAt(time);
		}

		// Token: 0x06005F5E RID: 24414 RVA: 0x002C94C2 File Offset: 0x002C76C2
		public Vector3 HeadingAt(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.ValidTrajectorySequence.HeadingAt(time);
			}
			return this._nextWaypoint.HeadingAt(time);
		}

		// Token: 0x06005F5F RID: 24415 RVA: 0x002C94EB File Offset: 0x002C76EB
		public Quaternion RotationAt(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.ValidTrajectorySequence.RotationAt(time);
			}
			return this._nextWaypoint.RotationAt(time);
		}

		// Token: 0x06005F60 RID: 24416 RVA: 0x002C9514 File Offset: 0x002C7714
		public float AngularVelocityAt_Rad(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.ValidTrajectorySequence.AngularVelocityAt_Rad(time);
			}
			return this._nextWaypoint.AngularVelocityAt_Rad(time);
		}

		// Token: 0x06005F61 RID: 24417 RVA: 0x002C953D File Offset: 0x002C773D
		public HoldTrajectory TrajectoryAt(TIDateTime time)
		{
			return this.ValidTrajectorySequence.TrajectoryAt(time) as HoldTrajectory;
		}

		// Token: 0x06005F62 RID: 24418 RVA: 0x002C9550 File Offset: 0x002C7750
		[return: TupleElementNames(new string[] { "time", "isBurn" })]
		public List<ValueTuple<TIDateTime, bool>> GetBurnTimings()
		{
			return this.ValidTrajectorySequence.GetBurnTimings();
		}

		// Token: 0x06005F63 RID: 24419 RVA: 0x002C955D File Offset: 0x002C775D
		public void UpdatePathRender(TIDateTime timingStart, Camera cam, Vector3 shipPosition)
		{
			this._nextWaypoint.UpdatePathRender(timingStart, cam, shipPosition);
			if (this.RenderTrajectoryLines)
			{
				this._activeTrajectorySequence.UpdatePathNodes(timingStart, cam, shipPosition);
			}
		}

		// Token: 0x06005F64 RID: 24420 RVA: 0x002C9583 File Offset: 0x002C7783
		public void UpdateAccelerationConstraints(AccelerationConstraints constraints)
		{
			this._constraints = constraints;
		}

		// Token: 0x06005F65 RID: 24421 RVA: 0x002C958C File Offset: 0x002C778C
		public float LinearAcceleration()
		{
			return Mathf.Min(this._constraints.LinearAcceleration, this._intendedAcceleration);
		}

		// Token: 0x06005F66 RID: 24422 RVA: 0x002C95A4 File Offset: 0x002C77A4
		public AdjustableWaypoint(AccelerationConstraints constraints)
		{
			this._uid = AdjustableWaypoint._UIDGenerator++;
			this.IsCoreWaypoint = false;
			this._constraints = constraints;
			this._changeProposal = new ProposedWaypoint();
			this._proposedTrajectorySequence = WaypointTrajectorySequence.InvalidTrajectorySequence;
			this._activeTrajectorySequence = WaypointTrajectorySequence.InvalidTrajectorySequence;
		}

		// Token: 0x06005F67 RID: 24423 RVA: 0x002C9600 File Offset: 0x002C7800
		public AdjustableWaypoint(IPreviousWaypoint previousWaypoint, AccelerationConstraints constraints, float alphaValue)
		{
			this._uid = AdjustableWaypoint._UIDGenerator++;
			this.IsCoreWaypoint = true;
			this._constraints = constraints;
			this._changeProposal = new ProposedWaypoint();
			this.SetData(previousWaypoint);
			base.AlphaBlendValue = alphaValue;
			this.EstablishDesiredPreviousPoint(previousWaypoint);
		}

		// Token: 0x06005F68 RID: 24424 RVA: 0x002C965B File Offset: 0x002C785B
		public void SetPreviousWaypoint(IPreviousWaypoint previousWaypoint)
		{
			this._previousWaypoint = previousWaypoint;
		}

		// Token: 0x06005F69 RID: 24425 RVA: 0x002C9664 File Offset: 0x002C7864
		public void EstablishDesiredPreviousPoint(IPreviousWaypoint previousWaypoint)
		{
			IPreviousWaypoint previousWaypoint2 = this._previousWaypoint;
			if (previousWaypoint2 != null)
			{
				previousWaypoint2.SetNextWaypoint(null);
			}
			this._previousWaypoint = previousWaypoint;
			this.SetNextWaypoint(null);
			this._proposedTrajectorySequence = WaypointTrajectorySequence.InvalidTrajectorySequence;
			this._activeTrajectorySequence = WaypointTrajectorySequence.InvalidTrajectorySequence;
		}

		// Token: 0x06005F6A RID: 24426 RVA: 0x002C969C File Offset: 0x002C789C
		public void ResetCurrentWaypointSequence()
		{
			this._previousWaypoint.ResetNextWaypointSequence();
		}

		// Token: 0x06005F6B RID: 24427 RVA: 0x002C96A9 File Offset: 0x002C78A9
		public void ResetNextWaypointSequence()
		{
			this._nextWaypoint.ResetLocksRecursive();
			this._proposedTrajectorySequence = this._activeTrajectorySequence;
			this._changeProposal.SetData(this);
			this.IsChangeProposalValidForNextWaypoints();
		}

		// Token: 0x06005F6C RID: 24428 RVA: 0x002C96D5 File Offset: 0x002C78D5
		public void ResetLocksRecursive()
		{
			this.IsInputLocked = false;
			this._nextWaypoint.ResetLocksRecursive();
		}

		// Token: 0x06005F6D RID: 24429 RVA: 0x002C96EC File Offset: 0x002C78EC
		public void RecalculateTrajectoryPathRecursive()
		{
			ProposedWaypoint proposedWaypoint = new ProposedWaypoint();
			proposedWaypoint.SetData(this);
			WaypointTrajectorySequence waypointTrajectorySequence = WaypointTrajectorySequence.CreateConstrainedTrajectory(this._previousWaypoint, proposedWaypoint, this._constraints, false, false, 0f, -1f);
			if (waypointTrajectorySequence.IsTrajectoryValid)
			{
				this._changeProposal = proposedWaypoint;
				this._proposedTrajectorySequence = waypointTrajectorySequence;
				this.AdoptProposedChanges();
			}
			else
			{
				this.ResetNextWaypointSequence();
			}
			this._nextWaypoint.RecalculateTrajectoryPathRecursive();
		}

		// Token: 0x06005F6E RID: 24430 RVA: 0x002C9754 File Offset: 0x002C7954
		public void ResumePreviousTargetPosition(Vector3 targetDisplacement)
		{
			this.ProposePlacement(targetDisplacement, null, false, -1f);
		}

		// Token: 0x06005F6F RID: 24431 RVA: 0x002C9768 File Offset: 0x002C7968
		public void CacheWaypointOrientation()
		{
			this._previousOrientation = new BasicWaypoint.WaypointOrientation
			{
				Position = base.Position,
				Velocity = base.Velocity,
				Rotation = base.Rotation,
				Timing = base.Timing
			};
		}

		// Token: 0x06005F70 RID: 24432 RVA: 0x002C97B8 File Offset: 0x002C79B8
		public void CacheWaypointOrientationRecursively()
		{
			this.CacheWaypointOrientation();
			this._nextWaypoint.CacheWaypointOrientationRecursively();
		}

		// Token: 0x06005F71 RID: 24433 RVA: 0x002C97CC File Offset: 0x002C79CC
		public bool ProposeTrajectory(WaypointTrajectorySequence sequence)
		{
			this._changeProposal.Position = sequence.End.Position;
			this._changeProposal.Velocity = sequence.End.Velocity;
			this._changeProposal.Timing = base.Timing;
			this._changeProposal.Rotation = sequence.End.Rotation;
			this._changeProposal.IsPositionLocked = false;
			this._changeProposal.RotationAllowed = true;
			this._proposedTrajectorySequence = sequence;
			return this.IsChangeProposalValidForNextWaypoints();
		}

		// Token: 0x06005F72 RID: 24434 RVA: 0x002C9854 File Offset: 0x002C7A54
		public void AdjustPlacement(ProposedWaypoint start, ProposedWaypoint end, Vector3 targetDisplacement)
		{
			WaypointTrajectorySequence waypointTrajectorySequence = WaypointTrajectorySequence.CreateConstrainedTrajectory(start, end, this._constraints, false, false, 0f, -1f);
			this._changeProposal.Position = waypointTrajectorySequence.PositionAt(base.Timing);
			this._changeProposal.Velocity = waypointTrajectorySequence.VelocityAt(base.Timing);
			this._changeProposal.Timing = base.Timing;
			this._changeProposal.Rotation = waypointTrajectorySequence.RotationAt(base.Timing);
			this._changeProposal.IsPositionLocked = false;
			this._changeProposal.RotationAllowed = false;
			this.GenerateConstrainedTrajectoryProposal(start, null, false, -1f);
			this.AdoptProposedChanges();
			this._nextWaypoint.AllignToTrajectoryPathRecursively(waypointTrajectorySequence, end.Timing, targetDisplacement);
		}

		// Token: 0x06005F73 RID: 24435 RVA: 0x002C9910 File Offset: 0x002C7B10
		public void AllignToTrajectoryPathRecursively(WaypointTrajectorySequence sequence, TIDateTime endTime, Vector3 targetDisplacement)
		{
			if (base.Timing < endTime)
			{
				this._changeProposal.Position = sequence.PositionAt(base.Timing);
				this._changeProposal.Velocity = sequence.VelocityAt(base.Timing);
				this._changeProposal.Timing = base.Timing;
				this._changeProposal.Rotation = sequence.RotationAt(base.Timing);
				this._changeProposal.IsPositionLocked = false;
				this._changeProposal.RotationAllowed = false;
				this.GenerateConstrainedTrajectoryProposal(this._previousWaypoint, null, false, -1f);
				this.AdoptProposedChanges();
				this._nextWaypoint.AllignToTrajectoryPathRecursively(sequence, endTime, targetDisplacement);
				return;
			}
			this.HoldRecursively();
		}

		// Token: 0x06005F74 RID: 24436 RVA: 0x002C99CC File Offset: 0x002C7BCC
		public void HoldRecursively()
		{
			this.GenerateHoldTrajectoryProposal(this._previousWaypoint);
			if (this._proposedTrajectorySequence.IsTrajectoryValid)
			{
				this._changeProposal.SetData(this._proposedTrajectorySequence.End);
				this._changeProposal.IsPositionLocked = false;
			}
			this.AdoptProposedChanges();
			this._nextWaypoint.HoldRecursively();
		}

		// Token: 0x06005F75 RID: 24437 RVA: 0x002C9A28 File Offset: 0x002C7C28
		public bool ProposeWaypoint(ProposedWaypoint proposedWaypoint, AccelerationConstraints overrideConstraints = null)
		{
			if (!this._activeTrajectorySequence.IsTrajectoryValid)
			{
				return false;
			}
			AccelerationConstraints accelerationConstraints = overrideConstraints ?? this._constraints ?? null;
			this._changeProposal.SetData(proposedWaypoint);
			this.GenerateConstrainedTrajectoryProposal(this._previousWaypoint, accelerationConstraints, false, -1f);
			this._changeProposal.Rotation = proposedWaypoint.Rotation;
			this._proposedTrajectorySequence.AdjustEndHeading(this._changeProposal, accelerationConstraints, false);
			return this.IsChangeProposalValidForNextWaypoints();
		}

		// Token: 0x06005F76 RID: 24438 RVA: 0x002C9AA0 File Offset: 0x002C7CA0
		public bool ProposePlacement(Vector3 position, AccelerationConstraints overrideConstraints = null, bool preserveRoll = false, float forceAcceleration = -1f)
		{
			this._isProposalSource = true;
			TIDateTime tidateTime = new TIDateTime(base.Timing);
			return this.ProposePlacement(position, tidateTime, overrideConstraints, preserveRoll, forceAcceleration);
		}

		// Token: 0x06005F77 RID: 24439 RVA: 0x002C9ACC File Offset: 0x002C7CCC
		public bool ProposePlacement(Vector3 position, TIDateTime timing, AccelerationConstraints overrideConstraints = null, bool preserveRoll = false, float forceAcceleration = -1f)
		{
			this._changeProposal.SetData(this);
			this._changeProposal.Position = position;
			this._changeProposal.Timing = timing;
			this._changeProposal.IsPositionLocked = false;
			this._changeProposal.RotationAllowed = true;
			this.GenerateConstrainedTrajectoryProposal(this._previousWaypoint, overrideConstraints, preserveRoll, forceAcceleration);
			if (this._proposedTrajectorySequence.IsTrajectoryValid)
			{
				this._changeProposal.Velocity = this._proposedTrajectorySequence.End.Velocity;
			}
			return this.IsChangeProposalValidForNextWaypoints();
		}

		// Token: 0x06005F78 RID: 24440 RVA: 0x002C9B54 File Offset: 0x002C7D54
		public bool ProposeHeading(Vector3 heading)
		{
			this._changeProposal.SetData(this);
			this._changeProposal.Heading = heading;
			this._changeProposal.RotationAllowed = true;
			this.GenerateConstrainedTrajectoryProposal(this._previousWaypoint, null, false, -1f);
			if (this._proposedTrajectorySequence.IsTrajectoryValid)
			{
				this._changeProposal.Velocity = this._proposedTrajectorySequence.End.Velocity;
			}
			return this.IsChangeProposalValidForNextWaypoints();
		}

		// Token: 0x06005F79 RID: 24441 RVA: 0x002C9BC8 File Offset: 0x002C7DC8
		public bool ProposeRotation(Quaternion rotation, AccelerationConstraints overrideConstraints = null)
		{
			this._changeProposal.SetData(this);
			this._changeProposal.Rotation = rotation;
			this._changeProposal.RotationAllowed = true;
			this.GenerateConstrainedTrajectoryProposal(this._previousWaypoint, overrideConstraints, false, -1f);
			if (this._proposedTrajectorySequence.IsTrajectoryValid)
			{
				this._changeProposal.Velocity = this._proposedTrajectorySequence.End.Velocity;
			}
			return this.IsChangeProposalValidForNextWaypoints();
		}

		// Token: 0x06005F7A RID: 24442 RVA: 0x002C9C3C File Offset: 0x002C7E3C
		public bool AdjustRotation(Quaternion rotation, AccelerationConstraints overrideConstraints = null)
		{
			if (!this._activeTrajectorySequence.IsTrajectoryValid)
			{
				return false;
			}
			this._changeProposal.SetData(this);
			this._proposedTrajectorySequence = this._activeTrajectorySequence;
			this._changeProposal.Rotation = rotation;
			if (overrideConstraints == null)
			{
				this._proposedTrajectorySequence.AdjustEndHeading(this._changeProposal, this._constraints, false);
			}
			else
			{
				this._proposedTrajectorySequence.AdjustEndHeading(this._changeProposal, overrideConstraints, false);
			}
			return this.IsChangeProposalValidForNextWaypoints();
		}

		// Token: 0x06005F7B RID: 24443 RVA: 0x002C9CB4 File Offset: 0x002C7EB4
		public bool IsRecursiveStartChangeViable(IWaypoint startProposal)
		{
			if (this.IsRecursivelyLocked)
			{
				this._changeProposal.SetData(this);
				this._changeProposal.IsPositionLocked = true;
				this._changeProposal.RotationAllowed = true;
				this.GenerateConstrainedTrajectoryProposal(startProposal, null, false, -1f);
				if (this._proposedTrajectorySequence.IsTrajectoryValid)
				{
					this._changeProposal.Velocity = this._proposedTrajectorySequence.End.Velocity;
				}
			}
			else
			{
				this.GenerateHoldTrajectoryProposal(startProposal);
				if (this._proposedTrajectorySequence.IsTrajectoryValid)
				{
					this._changeProposal.SetData(this._proposedTrajectorySequence.End);
					this._changeProposal.IsPositionLocked = false;
				}
			}
			return this.IsChangeProposalValidForNextWaypoints();
		}

		// Token: 0x06005F7C RID: 24444 RVA: 0x002C9D64 File Offset: 0x002C7F64
		private bool RecursiveRotationHandler(ProposedWaypoint startProposal, INextWaypoint nextWaypoint)
		{
			Quaternion quaternion = base.Rotation;
			quaternion = Quaternion.Euler(base.Rotation.eulerAngles.x, base.Rotation.eulerAngles.y + 90f, base.Rotation.eulerAngles.z);
			if (this.AdjustRotation(quaternion, null))
			{
				this._changeProposal.SetData(this);
				this._changeProposal.IsPositionLocked = true;
				this._changeProposal.RotationAllowed = true;
				this.GenerateConstrainedTrajectoryProposal(startProposal, null, false, -1f);
				if (this._proposedTrajectorySequence.IsTrajectoryValid)
				{
					this._changeProposal.Velocity = this._proposedTrajectorySequence.End.Velocity;
				}
				return this.IsChangeProposalValidForNextWaypoints(new Func<ProposedWaypoint, INextWaypoint, bool>(this.RecursiveRotationHandler));
			}
			Debug.LogError("Rotation Proposal Rejected.");
			return false;
		}

		// Token: 0x06005F7D RID: 24445 RVA: 0x002C9E41 File Offset: 0x002C8041
		private bool IsChangeProposalValidForNextWaypoints()
		{
			if (this._proposedTrajectorySequence.IsTrajectoryValid && this._nextWaypoint.IsRecursiveStartChangeViable(this._changeProposal))
			{
				this.AdoptProposedChanges();
				return true;
			}
			return false;
		}

		// Token: 0x06005F7E RID: 24446 RVA: 0x002C9E6C File Offset: 0x002C806C
		private bool IsChangeProposalValidForNextWaypoints(Func<ProposedWaypoint, INextWaypoint, bool> evaluator)
		{
			if (this._proposedTrajectorySequence.IsTrajectoryValid && evaluator(this._changeProposal, this._nextWaypoint))
			{
				this.AdoptProposedChanges();
				return true;
			}
			return false;
		}

		// Token: 0x06005F7F RID: 24447 RVA: 0x002C9E98 File Offset: 0x002C8098
		private void GenerateConstrainedTrajectoryProposal(IWaypoint start, AccelerationConstraints overrideConstraints = null, bool preserveRoll = false, float forceAcceleration = -1f)
		{
			if (overrideConstraints == null)
			{
				this._proposedTrajectorySequence = WaypointTrajectorySequence.CreateConstrainedTrajectory(start, this._changeProposal, this._constraints, preserveRoll, false, 0f, forceAcceleration);
				return;
			}
			this._proposedTrajectorySequence = WaypointTrajectorySequence.CreateConstrainedTrajectory(start, this._changeProposal, overrideConstraints, preserveRoll, false, 0f, forceAcceleration);
		}

		// Token: 0x06005F80 RID: 24448 RVA: 0x002C9EE8 File Offset: 0x002C80E8
		private void GenerateHoldTrajectoryProposal(IWaypoint start)
		{
			float num = (float)(base.Timing - start.Timing).TotalSeconds;
			this._proposedTrajectorySequence = WaypointTrajectorySequence.CreateHoldTrajectory(start, num, base.AlphaBlendValue);
		}

		// Token: 0x06005F81 RID: 24449 RVA: 0x002C9F24 File Offset: 0x002C8124
		private void AdoptProposedChanges()
		{
			this._isProposalSource = false;
			this.SetData(this._changeProposal);
			this._previousWaypoint.SetNextWaypoint(this);
			this._activeTrajectorySequence = this._proposedTrajectorySequence;
			this._proposedTrajectorySequence = WaypointTrajectorySequence.InvalidTrajectorySequence;
			base.Rotation = this._activeTrajectorySequence.End.Rotation;
			Action onPositionRotationChange = this.OnPositionRotationChange;
			if (onPositionRotationChange == null)
			{
				return;
			}
			onPositionRotationChange();
		}

		// Token: 0x06005F82 RID: 24450 RVA: 0x002C9F8D File Offset: 0x002C818D
		public void SetNextWaypoint(INextWaypoint nextWaypoint)
		{
			this._nextWaypoint = nextWaypoint ?? new AdjustableWaypoint.EndlessTrajectory(this);
		}

		// Token: 0x06005F83 RID: 24451 RVA: 0x002C9FA0 File Offset: 0x002C81A0
		public void InsertBefore(AdjustableWaypoint waypoint)
		{
			this._previousWaypoint.SetNextWaypoint(waypoint);
			waypoint.EstablishDesiredPreviousPoint(this._previousWaypoint);
			waypoint.SetNextWaypoint(this);
			this.SetPreviousWaypoint(waypoint);
			waypoint.ProposePlacement(waypoint.Position, null, false, -1f);
		}

		// Token: 0x06005F84 RID: 24452 RVA: 0x002C9FDC File Offset: 0x002C81DC
		public bool RequestRemoval()
		{
			if (!this.IsCoreWaypoint)
			{
				this.RemoveWaypoint();
				return true;
			}
			return false;
		}

		// Token: 0x06005F85 RID: 24453 RVA: 0x002C9FEF File Offset: 0x002C81EF
		private void RemoveWaypoint()
		{
			this._previousWaypoint.SetNextWaypoint(this._nextWaypoint);
			this._nextWaypoint.SetPreviousWaypoint(this._previousWaypoint);
			this._previousWaypoint.ResetNextWaypointSequence();
		}

		// Token: 0x0400435E RID: 17246
		private static int _UIDGenerator;

		// Token: 0x04004360 RID: 17248
		private int _uid;

		// Token: 0x04004361 RID: 17249
		private AccelerationConstraints _constraints;

		// Token: 0x04004362 RID: 17250
		private ProposedWaypoint _changeProposal;

		// Token: 0x04004363 RID: 17251
		private WaypointTrajectorySequence _proposedTrajectorySequence;

		// Token: 0x04004364 RID: 17252
		private WaypointTrajectorySequence _activeTrajectorySequence;

		// Token: 0x04004365 RID: 17253
		private IPreviousWaypoint _previousWaypoint;

		// Token: 0x04004366 RID: 17254
		private INextWaypoint _nextWaypoint;

		// Token: 0x04004367 RID: 17255
		private bool _isProposalSource;

		// Token: 0x0200135A RID: 4954
		private class EndlessTrajectory : HoldTrajectory, INextWaypoint, IPathDetail
		{
			// Token: 0x06009006 RID: 36870 RVA: 0x0033F722 File Offset: 0x0033D922
			public override Vector3 PositionAt(TIDateTime time)
			{
				return this.PositionAt(base.ElapsedTimeInSeconds(time));
			}

			// Token: 0x06009007 RID: 36871 RVA: 0x0033F731 File Offset: 0x0033D931
			public override Vector3 VelocityAt(TIDateTime time)
			{
				return this.VelocityAt(base.ElapsedTimeInSeconds(time));
			}

			// Token: 0x06009008 RID: 36872 RVA: 0x0033F740 File Offset: 0x0033D940
			public override float AngularVelocityAt_Rad(TIDateTime time)
			{
				return this.AngularVelocityAt(base.ElapsedTimeInSeconds(time));
			}

			// Token: 0x06009009 RID: 36873 RVA: 0x0033F74F File Offset: 0x0033D94F
			public override Vector3 HeadingAt(TIDateTime time)
			{
				return this.HeadingAt(base.ElapsedTimeInSeconds(time));
			}

			// Token: 0x0600900A RID: 36874 RVA: 0x0033F75E File Offset: 0x0033D95E
			public override Quaternion RotationAt(TIDateTime time)
			{
				return this.RotationAt(base.ElapsedTimeInSeconds(time));
			}

			// Token: 0x0600900B RID: 36875 RVA: 0x0033F76D File Offset: 0x0033D96D
			public void SetPreviousWaypoint(IPreviousWaypoint previousWaypoint)
			{
			}

			// Token: 0x0600900C RID: 36876 RVA: 0x0033F76F File Offset: 0x0033D96F
			public void RecalculateTrajectoryPathRecursive()
			{
			}

			// Token: 0x0600900D RID: 36877 RVA: 0x0033F771 File Offset: 0x0033D971
			public void ResumePreviousTargetPosition(Vector3 targetDisplacement)
			{
			}

			// Token: 0x0600900E RID: 36878 RVA: 0x0033F773 File Offset: 0x0033D973
			public void CacheWaypointOrientationRecursively()
			{
			}

			// Token: 0x0600900F RID: 36879 RVA: 0x0033F775 File Offset: 0x0033D975
			public void AllignToTrajectoryPathRecursively(WaypointTrajectorySequence sequence, TIDateTime endTime, Vector3 targetDisplacement)
			{
			}

			// Token: 0x06009010 RID: 36880 RVA: 0x0033F777 File Offset: 0x0033D977
			public void HoldRecursively()
			{
			}

			// Token: 0x06009011 RID: 36881 RVA: 0x0033F779 File Offset: 0x0033D979
			public void UpdatePathRender(TIDateTime timingStart, Camera cam, Vector3 shipPosition)
			{
			}

			// Token: 0x06009012 RID: 36882 RVA: 0x0033F77B File Offset: 0x0033D97B
			public EndlessTrajectory(IWaypoint previousWaypoint)
				: base(previousWaypoint)
			{
			}

			// Token: 0x170012B8 RID: 4792
			// (get) Token: 0x06009013 RID: 36883 RVA: 0x0033F784 File Offset: 0x0033D984
			public bool IsRecursivelyLocked
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06009014 RID: 36884 RVA: 0x0033F787 File Offset: 0x0033D987
			public bool IsRecursiveStartChangeViable(IWaypoint changeProposal)
			{
				return true;
			}

			// Token: 0x06009015 RID: 36885 RVA: 0x0033F78A File Offset: 0x0033D98A
			public void ResetLocksRecursive()
			{
			}

			// Token: 0x170012B9 RID: 4793
			// (get) Token: 0x06009016 RID: 36886 RVA: 0x0033F78C File Offset: 0x0033D98C
			public ITrajectory ValidTrajectorySequence
			{
				get
				{
					return this;
				}
			}
		}
	}
}
