using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009E9 RID: 2537
	public sealed class DriftTrajectory : HoldTrajectory
	{
		// Token: 0x06005FF4 RID: 24564 RVA: 0x002CA65C File Offset: 0x002C885C
		public DriftTrajectory(IPreviousTrajectory start, IProposedWaypoint end, float linearAcceleration, bool includeCounterBurn = false)
			: base(start)
		{
			this._pathLineColor = new Color(0f, 0.5f, 0.5f, 1f);
			float num = (float)(end.Timing - start.Timing).TotalSeconds;
			this._totalDuration_s = num;
			this._timeToComplete = num;
			Vector3 vector = PhysicsHelpers.PositionFromVelocityAndTime(start.Position, start.Velocity, this._timeToComplete);
			this._desiredDisplacementVector = end.Position - vector;
			this._timeToComplete -= Mathf.Sqrt(this._timeToComplete * this._timeToComplete - PhysicsHelpers.TimeSquaredFromDisplacementAndAcceleration(this._desiredDisplacementVector.magnitude, this._linearAcceleration));
			this._linearAcceleration = linearAcceleration;
			this._mainCamera = Camera.main;
			this.InitializeDriftTrajectory(start, end, num, includeCounterBurn);
		}

		// Token: 0x06005FF5 RID: 24565 RVA: 0x002CA73C File Offset: 0x002C893C
		public DriftTrajectory(IPreviousTrajectory start, IProposedWaypoint end, float availableTime, float linearAcceleration, bool includeCounterBurn = false)
			: base(start)
		{
			this._pathLineColor = new Color(0f, 0.5f, 0.5f, 1f);
			this._timeToComplete = availableTime;
			this._totalDuration_s = availableTime;
			Vector3 vector = PhysicsHelpers.PositionFromVelocityAndTime(start.Position, start.Velocity, availableTime);
			this._desiredDisplacementVector = end.Position - vector;
			this._timeToComplete -= Mathf.Sqrt(this._timeToComplete * this._timeToComplete - PhysicsHelpers.TimeSquaredFromDisplacementAndAcceleration(this._desiredDisplacementVector.magnitude, this._linearAcceleration));
			this._linearAcceleration = linearAcceleration;
			this._mainCamera = Camera.main;
			this.InitializeDriftTrajectory(start, end, availableTime, includeCounterBurn);
		}

		// Token: 0x06005FF6 RID: 24566 RVA: 0x002CA7FC File Offset: 0x002C89FC
		private void InitializeDriftTrajectory(IPreviousTrajectory start, IProposedWaypoint end, float availableTime, bool includeCounterBurn)
		{
			this._includeCounterBurn = includeCounterBurn;
			bool flag = false;
			if (float.IsNaN(this._timeToComplete))
			{
				this._timeToComplete = availableTime;
				flag = true;
			}
			this.SetData(start);
			base.Rotation = start.Rotation;
			Vector3 vector = PhysicsHelpers.DisplacementFromVelocityAndTime(start.Velocity, this._timeToComplete);
			Vector3 vector2 = PhysicsHelpers.DisplacementFromAccelerationAndTime(this._desiredDisplacementVector.normalized, this._linearAcceleration, this._timeToComplete);
			Vector3 vector3 = PhysicsHelpers.VelocityFromAccelerationAndTime(this._desiredDisplacementVector.normalized, this._linearAcceleration, this._timeToComplete);
			base.Timing.AddSeconds((double)this._timeToComplete);
			base.Position += vector + vector2;
			base.Velocity = start.Velocity + vector3;
			if (this._includeCounterBurn)
			{
				vector += PhysicsHelpers.DisplacementFromVelocityAndTime(vector3, this._timeToComplete);
				Vector3 vector4 = PhysicsHelpers.DisplacementFromAccelerationAndTime(this._desiredDisplacementVector.normalized, -this._linearAcceleration, this._timeToComplete);
				Vector3 vector5 = PhysicsHelpers.VelocityFromAccelerationAndTime(this._desiredDisplacementVector.normalized, -this._linearAcceleration, this._timeToComplete);
				base.Timing.AddSeconds((double)this._timeToComplete);
				base.Position += vector + vector4;
				base.Velocity += vector5;
			}
			if (flag)
			{
				end.Position = base.Position;
			}
			end.Velocity = base.Velocity;
			end.Rotation = base.Rotation;
			base.InitializePathList();
		}

		// Token: 0x06005FF7 RID: 24567 RVA: 0x002CA99B File Offset: 0x002C8B9B
		private bool IsUsingRightThruster(TIDateTime time)
		{
			return this.IsAcceleratingInRelativeDirection(time, new Vector3(1f, 0f, 0f));
		}

		// Token: 0x06005FF8 RID: 24568 RVA: 0x002CA9B8 File Offset: 0x002C8BB8
		private bool IsUsingLeftThruster(TIDateTime time)
		{
			return this.IsAcceleratingInRelativeDirection(time, new Vector3(-1f, 0f, 0f));
		}

		// Token: 0x06005FF9 RID: 24569 RVA: 0x002CA9D5 File Offset: 0x002C8BD5
		private bool IsUsingUpThruster(TIDateTime time)
		{
			return this.IsAcceleratingInRelativeDirection(time, new Vector3(0f, -1f, 0f));
		}

		// Token: 0x06005FFA RID: 24570 RVA: 0x002CA9F2 File Offset: 0x002C8BF2
		private bool IsUsingDownThruster(TIDateTime time)
		{
			return this.IsAcceleratingInRelativeDirection(time, new Vector3(0f, 1f, 0f));
		}

		// Token: 0x06005FFB RID: 24571 RVA: 0x002CAA0F File Offset: 0x002C8C0F
		private bool IsAcceleratingInRelativeDirection(TIDateTime time, Vector3 direction)
		{
			return (this.RotationAt(time) * direction).Dot(this.AccelerationAt(time)) > 0f;
		}

		// Token: 0x06005FFC RID: 24572 RVA: 0x002CAA31 File Offset: 0x002C8C31
		public override bool IsAcceleratingRight(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.IsUsingLeftThruster(time);
			}
			ITrajectory nextTrajectory = this._nextTrajectory;
			if (nextTrajectory == null)
			{
				return this.IsUsingLeftThruster(time);
			}
			return nextTrajectory.IsAcceleratingLeft(time);
		}

		// Token: 0x06005FFD RID: 24573 RVA: 0x002CAA61 File Offset: 0x002C8C61
		public override bool IsAcceleratingLeft(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.IsUsingRightThruster(time);
			}
			ITrajectory nextTrajectory = this._nextTrajectory;
			if (nextTrajectory == null)
			{
				return this.IsUsingRightThruster(time);
			}
			return nextTrajectory.IsAcceleratingRight(time);
		}

		// Token: 0x06005FFE RID: 24574 RVA: 0x002CAA91 File Offset: 0x002C8C91
		public override bool IsAcceleratingUp(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.IsUsingDownThruster(time);
			}
			ITrajectory nextTrajectory = this._nextTrajectory;
			if (nextTrajectory == null)
			{
				return this.IsUsingDownThruster(time);
			}
			return nextTrajectory.IsAcceleratingDown(time);
		}

		// Token: 0x06005FFF RID: 24575 RVA: 0x002CAAC1 File Offset: 0x002C8CC1
		public override bool IsAcceleratingDown(TIDateTime time)
		{
			if (time < base.Timing)
			{
				return this.IsUsingUpThruster(time);
			}
			ITrajectory nextTrajectory = this._nextTrajectory;
			if (nextTrajectory == null)
			{
				return this.IsUsingUpThruster(time);
			}
			return nextTrajectory.IsAcceleratingUp(time);
		}

		// Token: 0x06006000 RID: 24576 RVA: 0x002CAAF1 File Offset: 0x002C8CF1
		public static float TimeRequiredForDisplacement(Vector3 desiredDisplacementVector, float linearAcceleration, bool includeCounterBurn = false)
		{
			if (includeCounterBurn)
			{
				return PhysicsHelpers.TimeFromDisplacementAndAcceleration(desiredDisplacementVector.magnitude * 0.5f, linearAcceleration) * 2f;
			}
			return PhysicsHelpers.TimeFromDisplacementAndAcceleration(desiredDisplacementVector.magnitude, linearAcceleration);
		}

		// Token: 0x06006001 RID: 24577 RVA: 0x002CAB20 File Offset: 0x002C8D20
		protected override Vector3 PositionAt(float elapsedTime)
		{
			float num = Mathf.Clamp(elapsedTime, 0f, this._timeToComplete);
			Vector3 vector = PhysicsHelpers.DisplacementFromVelocityAndTime(this._previousWaypoint.Velocity, num);
			Vector3 vector2 = PhysicsHelpers.DisplacementFromAccelerationAndTime(this._desiredDisplacementVector.normalized, this._linearAcceleration, num);
			if (this._includeCounterBurn)
			{
				float num2 = Mathf.Clamp(elapsedTime - this._timeToComplete, 0f, this._timeToComplete);
				float num3 = PhysicsHelpers.VelocityFromAccelerationAndTime(this._linearAcceleration, num);
				vector += PhysicsHelpers.DisplacementFromVelocityAndTime(vector2.normalized * num3, num2);
				vector2 -= PhysicsHelpers.DisplacementFromAccelerationAndTime(this._desiredDisplacementVector.normalized, this._linearAcceleration, num2);
			}
			return this._previousWaypoint.Position + vector + vector2;
		}

		// Token: 0x06006002 RID: 24578 RVA: 0x002CABF4 File Offset: 0x002C8DF4
		protected override Vector3 VelocityAt(float elapsedTime)
		{
			float num = Mathf.Clamp(elapsedTime, 0f, this._timeToComplete);
			Vector3 vector = this._previousWaypoint.Velocity + PhysicsHelpers.VelocityFromAccelerationAndTime(this._desiredDisplacementVector.normalized, this._linearAcceleration, num);
			if (this._includeCounterBurn)
			{
				float num2 = Mathf.Clamp(elapsedTime - this._timeToComplete, 0f, this._timeToComplete);
				vector += PhysicsHelpers.VelocityFromAccelerationAndTime(this._desiredDisplacementVector.normalized, -this._linearAcceleration, num2);
			}
			return vector;
		}

		// Token: 0x06006003 RID: 24579 RVA: 0x002CAC84 File Offset: 0x002C8E84
		protected override Vector3 AccelerationAt(float elapsedTime)
		{
			if (this._includeCounterBurn && elapsedTime > this._timeToComplete)
			{
				return this._desiredDisplacementVector.normalized * -this._linearAcceleration;
			}
			return this._desiredDisplacementVector.normalized * this._linearAcceleration;
		}

		// Token: 0x06006004 RID: 24580 RVA: 0x002CACD8 File Offset: 0x002C8ED8
		[return: TupleElementNames(new string[] { "time", "isBurn" })]
		public override List<ValueTuple<TIDateTime, bool>> GetBurnTimings()
		{
			if (this._nextTrajectory != null)
			{
				List<ValueTuple<TIDateTime, bool>> burnTimings = this._nextTrajectory.GetBurnTimings();
				if (this._includeCounterBurn)
				{
					burnTimings.Insert(0, new ValueTuple<TIDateTime, bool>(new TIDateTime(this._previousWaypoint.Timing, (double)this._timeToComplete), true));
				}
				burnTimings.Insert(0, new ValueTuple<TIDateTime, bool>(this._previousWaypoint.Timing, true));
				return burnTimings;
			}
			if (this._includeCounterBurn)
			{
				return new List<ValueTuple<TIDateTime, bool>>
				{
					new ValueTuple<TIDateTime, bool>(this._previousWaypoint.Timing, true),
					new ValueTuple<TIDateTime, bool>(new TIDateTime(this._previousWaypoint.Timing, (double)this._timeToComplete), true),
					new ValueTuple<TIDateTime, bool>(base.Timing, false)
				};
			}
			return new List<ValueTuple<TIDateTime, bool>>
			{
				new ValueTuple<TIDateTime, bool>(this._previousWaypoint.Timing, true),
				new ValueTuple<TIDateTime, bool>(base.Timing, false)
			};
		}

		// Token: 0x04004380 RID: 17280
		private readonly Vector3 _desiredDisplacementVector;

		// Token: 0x04004381 RID: 17281
		private readonly float _linearAcceleration;

		// Token: 0x04004382 RID: 17282
		private float _timeToComplete;

		// Token: 0x04004383 RID: 17283
		private bool _includeCounterBurn;
	}
}
