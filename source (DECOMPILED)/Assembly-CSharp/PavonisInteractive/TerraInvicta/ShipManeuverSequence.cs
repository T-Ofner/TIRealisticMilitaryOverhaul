using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000702 RID: 1794
	public class ShipManeuverSequence
	{
		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06002A89 RID: 10889 RVA: 0x000E6C4F File Offset: 0x000E4E4F
		// (set) Token: 0x06002A8A RID: 10890 RVA: 0x000E6C57 File Offset: 0x000E4E57
		public bool ValidSequence { get; private set; }

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06002A8B RID: 10891 RVA: 0x000E6C60 File Offset: 0x000E4E60
		// (set) Token: 0x06002A8C RID: 10892 RVA: 0x000E6C68 File Offset: 0x000E4E68
		public IPreviousTrajectory Start { get; private set; }

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06002A8D RID: 10893 RVA: 0x000E6C71 File Offset: 0x000E4E71
		// (set) Token: 0x06002A8E RID: 10894 RVA: 0x000E6C79 File Offset: 0x000E4E79
		public IPreviousTrajectory End { get; private set; }

		// Token: 0x06002A8F RID: 10895 RVA: 0x000E6C82 File Offset: 0x000E4E82
		private ShipManeuverSequence()
		{
		}

		// Token: 0x06002A90 RID: 10896 RVA: 0x000E6C8A File Offset: 0x000E4E8A
		public ShipManeuverSequence(float linearAcceleration, float cruiseAcceleration, float angularAcceleration, float maxAngualarAcceleration)
		{
			this._constraints = new AccelerationConstraints(linearAcceleration, cruiseAcceleration, angularAcceleration, maxAngualarAcceleration);
		}

		// Token: 0x06002A91 RID: 10897 RVA: 0x000E6CA4 File Offset: 0x000E4EA4
		public void CreateManeuverSequence(IProposedWaypoint start, Vector3 driftTarget, Vector3 burnTarget, IProposedWaypoint end)
		{
			this.Start = new AnchorTrajectory(start);
			IPreviousTrajectory previousTrajectory = this.Start;
			ProposedWaypoint proposedWaypoint = new ProposedWaypoint();
			proposedWaypoint.SetData(previousTrajectory);
			proposedWaypoint.Position = driftTarget;
			proposedWaypoint.Rotation = start.Rotation;
			float num = ShipManeuverSequence.TimeRequiredForDrift((proposedWaypoint.Position - previousTrajectory.Position) * 0.5f, this._constraints.LinearAcceleration);
			proposedWaypoint.Timing.AddSeconds((double)num);
			previousTrajectory = this.HandlePreBurnDriftManeuver(previousTrajectory, proposedWaypoint, num, this._constraints.LinearAcceleration);
			ProposedWaypoint proposedWaypoint2 = new ProposedWaypoint();
			proposedWaypoint2.SetData(previousTrajectory);
			proposedWaypoint2.Rotation = Quaternion.LookRotation((burnTarget - previousTrajectory.Position).normalized);
			float num2 = ShipManeuverSequence.TimeRequiredForHeadingRotation(previousTrajectory.Rotation, proposedWaypoint2.Rotation, this._constraints.AngularAcceleration, this._constraints.MaxAngularVelocity);
			proposedWaypoint2.Timing.AddSeconds((double)num2);
			previousTrajectory = this.HandlePreBurnRotationManeuver(previousTrajectory, proposedWaypoint2, num2, this._constraints.AngularAcceleration, this._constraints.MaxAngularVelocity);
			float magnitude = (burnTarget - previousTrajectory.Position).magnitude;
			num2 = ShipManeuverSequence.TimeRequiredForHeadingRotation(previousTrajectory.Rotation, previousTrajectory.Rotation * previousTrajectory.Rotation, this._constraints.AngularAcceleration, this._constraints.MaxAngularVelocity);
			float num3 = PhysicsHelpers.TimeFromDisplacementAndAcceleration(magnitude * 0.25f, this._constraints.LinearAcceleration);
			Vector3 vector = PhysicsHelpers.DisplacementFromAccelerationAndTime(previousTrajectory.Heading, this._constraints.LinearAcceleration, num3);
			ProposedWaypoint proposedWaypoint3 = new ProposedWaypoint();
			proposedWaypoint3.SetData(previousTrajectory);
			proposedWaypoint3.Position = previousTrajectory.Position + vector;
			proposedWaypoint3.Rotation = previousTrajectory.Rotation;
			proposedWaypoint3.Velocity = this._constraints.LinearAcceleration * this._constraints.LinearAcceleration * previousTrajectory.Heading;
			proposedWaypoint3.Timing.AddSeconds((double)num3);
			previousTrajectory = this.HandleBurn(previousTrajectory, proposedWaypoint3, vector.magnitude, this._constraints.LinearAcceleration);
			if (num2 > 0f)
			{
				ProposedWaypoint proposedWaypoint4 = new ProposedWaypoint();
				proposedWaypoint4.SetData(previousTrajectory);
				proposedWaypoint4.Rotation = Quaternion.LookRotation(-previousTrajectory.Heading);
				proposedWaypoint4.Timing.AddSeconds((double)num2);
				previousTrajectory = this.HandleMidBurnRotationManeuver(previousTrajectory, proposedWaypoint4, num2, this._constraints.AngularAcceleration, this._constraints.MaxAngularVelocity);
			}
			float magnitude2 = (burnTarget - previousTrajectory.Position).magnitude;
			float num4 = PhysicsHelpers.DisplacementFromAccelerationAndTime(this._constraints.LinearAcceleration, num3);
			float num5 = (magnitude2 - num4) / previousTrajectory.Velocity.magnitude;
			num5 = Mathf.Max(num5, 0f);
			ProposedWaypoint proposedWaypoint5 = new ProposedWaypoint();
			proposedWaypoint5.SetData(previousTrajectory);
			proposedWaypoint5.Timing.AddSeconds((double)num5);
			previousTrajectory = this.HandlePostBurnHold(previousTrajectory, proposedWaypoint5);
			ProposedWaypoint proposedWaypoint6 = new ProposedWaypoint();
			proposedWaypoint6.SetData(previousTrajectory);
			proposedWaypoint6.Position = burnTarget;
			proposedWaypoint6.Velocity = Vector3.zero;
			proposedWaypoint6.Timing.AddSeconds((double)num3);
			previousTrajectory = this.HandleCounterBurn(previousTrajectory, proposedWaypoint6, vector.magnitude, this._constraints.LinearAcceleration);
			ProposedWaypoint proposedWaypoint7 = new ProposedWaypoint();
			proposedWaypoint7.SetData(previousTrajectory);
			proposedWaypoint7.Position = burnTarget;
			proposedWaypoint7.Velocity = Vector3.zero;
			proposedWaypoint7.Rotation = end.Rotation;
			if (!Mathf.Approximately(Quaternion.Angle(previousTrajectory.Rotation, proposedWaypoint7.Rotation), 0f))
			{
				num2 = ShipManeuverSequence.TimeRequiredForHeadingRotation(previousTrajectory.Rotation, proposedWaypoint7.Rotation, this._constraints.AngularAcceleration, this._constraints.MaxAngularVelocity);
				proposedWaypoint7.Timing = new TIDateTime(previousTrajectory.Timing);
				proposedWaypoint7.Timing.AddSeconds((double)num2);
				previousTrajectory = this.HandlePostBurnRotationManeuver(previousTrajectory, proposedWaypoint7, num2, this._constraints.AngularAcceleration, this._constraints.MaxAngularVelocity);
			}
			ProposedWaypoint proposedWaypoint8 = new ProposedWaypoint();
			proposedWaypoint8.SetData(previousTrajectory);
			proposedWaypoint8.Position = end.Position;
			proposedWaypoint8.Rotation = end.Rotation;
			num = ShipManeuverSequence.TimeRequiredForDrift((proposedWaypoint8.Position - previousTrajectory.Position) * 0.5f, this._constraints.LinearAcceleration);
			proposedWaypoint8.Timing.AddSeconds((double)num);
			previousTrajectory = this.HandlePostBurnDriftManeuver(previousTrajectory, proposedWaypoint8, this._constraints.LinearAcceleration);
			this.End = previousTrajectory;
			this.ValidSequence = true;
		}

		// Token: 0x06002A92 RID: 10898 RVA: 0x000E711D File Offset: 0x000E531D
		private IPreviousTrajectory HandlePreBurnDriftManeuver(IPreviousTrajectory start, IProposedWaypoint target, float availableTime, float linearAcceleration)
		{
			this._preBurnDrift = new DriftTrajectory(start, target, availableTime, linearAcceleration, true);
			return this._preBurnDrift;
		}

		// Token: 0x06002A93 RID: 10899 RVA: 0x000E7136 File Offset: 0x000E5336
		private IPreviousTrajectory HandlePostBurnDriftManeuver(IPreviousTrajectory start, IProposedWaypoint target, float linearAcceleration)
		{
			this._postBurnDrift = new DriftTrajectory(start, target, linearAcceleration, true);
			return this._postBurnDrift;
		}

		// Token: 0x06002A94 RID: 10900 RVA: 0x000E714D File Offset: 0x000E534D
		private IPreviousTrajectory HandlePreBurnRotationManeuver(IPreviousTrajectory start, IProposedWaypoint target, float availableTime, float angularAcceleration, float maxAngularVelocity)
		{
			this._preBurnRotation = new RotationTrajectory(start, target, availableTime, angularAcceleration, maxAngularVelocity);
			return this._preBurnRotation;
		}

		// Token: 0x06002A95 RID: 10901 RVA: 0x000E7167 File Offset: 0x000E5367
		private IPreviousTrajectory HandleMidBurnRotationManeuver(IPreviousTrajectory start, IProposedWaypoint target, float availableTime, float angularAcceleration, float maxAngularVelocity)
		{
			this._midBurnRotation = new RotationTrajectory(start, target, availableTime, angularAcceleration, maxAngularVelocity);
			return this._midBurnRotation;
		}

		// Token: 0x06002A96 RID: 10902 RVA: 0x000E7181 File Offset: 0x000E5381
		private IPreviousTrajectory HandlePostBurnRotationManeuver(IPreviousTrajectory start, IProposedWaypoint target, float availableTime, float angularAcceleration, float maxAngularVelocity)
		{
			this._postBurnRotation = new RotationTrajectory(start, target, availableTime, angularAcceleration, maxAngularVelocity);
			return this._postBurnRotation;
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x000E719B File Offset: 0x000E539B
		private IPreviousTrajectory HandleBurn(IPreviousTrajectory current, IProposedWaypoint target, float desiredDisplacement, float linearAcceleration)
		{
			this._burn = new BurnTrajectory(current, target, desiredDisplacement, linearAcceleration);
			return this._burn;
		}

		// Token: 0x06002A98 RID: 10904 RVA: 0x000E71B3 File Offset: 0x000E53B3
		private IPreviousTrajectory HandleCounterBurn(IPreviousTrajectory current, IProposedWaypoint target, float desiredDisplacement, float linearAcceleration)
		{
			this._counterBurn = new BurnTrajectory(current, target, desiredDisplacement, linearAcceleration);
			return this._counterBurn;
		}

		// Token: 0x06002A99 RID: 10905 RVA: 0x000E71CB File Offset: 0x000E53CB
		private IPreviousTrajectory HandlePostBurnHold(IPreviousTrajectory current, IProposedWaypoint target)
		{
			this._postBurnHold = new HoldTrajectory(current, target);
			return this._postBurnHold;
		}

		// Token: 0x06002A9A RID: 10906 RVA: 0x000E71E0 File Offset: 0x000E53E0
		private static float TimeRequiredForDrift(Vector3 desiredDisplacementVector, float linearAcceleration)
		{
			return DriftTrajectory.TimeRequiredForDisplacement(desiredDisplacementVector, linearAcceleration, false);
		}

		// Token: 0x06002A9B RID: 10907 RVA: 0x000E71EA File Offset: 0x000E53EA
		private static float TimeRequiredForHeadingRotation(Quaternion currentRotation, Quaternion requiredRotation, float angularAcceleration, float maxAngularVelocity)
		{
			return RotationTrajectory.TimeRequiredForHeadingRotation(currentRotation, requiredRotation, angularAcceleration, maxAngularVelocity);
		}

		// Token: 0x06002A9C RID: 10908 RVA: 0x000E71F5 File Offset: 0x000E53F5
		public ITrajectory TrajectoryAt(TIDateTime time)
		{
			return this.Start.TrajectoryAt(time);
		}

		// Token: 0x06002A9D RID: 10909 RVA: 0x000E7203 File Offset: 0x000E5403
		public void PositionAt(TIDateTime time, out Vector3 position)
		{
			if (this.Start == null)
			{
				position = Vector3.zero;
				return;
			}
			position = this.Start.PositionAt(time);
		}

		// Token: 0x06002A9E RID: 10910 RVA: 0x000E722B File Offset: 0x000E542B
		public void RotationAt(TIDateTime time, out Quaternion rotation)
		{
			if (this.Start == null)
			{
				rotation = Quaternion.identity;
				return;
			}
			rotation = this.Start.RotationAt(time);
		}

		// Token: 0x06002A9F RID: 10911 RVA: 0x000E7254 File Offset: 0x000E5454
		public void PositionAndRotationAt(TIDateTime time, out Vector3 position, out Quaternion rotation)
		{
			if (this.Start == null)
			{
				position = Vector3.zero;
				rotation = Quaternion.identity;
				return;
			}
			ITrajectory trajectory = this.Start.TrajectoryAt(time);
			position = trajectory.PositionAt(time);
			rotation = trajectory.RotationAt(time);
		}

		// Token: 0x06002AA0 RID: 10912 RVA: 0x000E72A7 File Offset: 0x000E54A7
		public bool IsInBurn(TIDateTime time)
		{
			return this.Start.IsInBurn(time);
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x000E72B5 File Offset: 0x000E54B5
		public bool IsAcceleratingRight(TIDateTime time)
		{
			return this.Start.IsAcceleratingRight(time);
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x000E72C3 File Offset: 0x000E54C3
		public bool IsAcceleratingLeft(TIDateTime time)
		{
			return this.Start.IsAcceleratingLeft(time);
		}

		// Token: 0x06002AA3 RID: 10915 RVA: 0x000E72D1 File Offset: 0x000E54D1
		public bool IsAcceleratingUp(TIDateTime time)
		{
			return this.Start.IsAcceleratingUp(time);
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x000E72DF File Offset: 0x000E54DF
		public bool IsAcceleratingDown(TIDateTime time)
		{
			return this.Start.IsAcceleratingDown(time);
		}

		// Token: 0x0400204A RID: 8266
		private AccelerationConstraints _constraints;

		// Token: 0x0400204B RID: 8267
		private DriftTrajectory _preBurnDrift;

		// Token: 0x0400204C RID: 8268
		private RotationTrajectory _preBurnRotation;

		// Token: 0x0400204D RID: 8269
		private BurnTrajectory _burn;

		// Token: 0x0400204E RID: 8270
		private RotationTrajectory _midBurnRotation;

		// Token: 0x0400204F RID: 8271
		private HoldTrajectory _postBurnHold;

		// Token: 0x04002050 RID: 8272
		private BurnTrajectory _counterBurn;

		// Token: 0x04002051 RID: 8273
		private RotationTrajectory _postBurnRotation;

		// Token: 0x04002052 RID: 8274
		private DriftTrajectory _postBurnDrift;
	}
}
