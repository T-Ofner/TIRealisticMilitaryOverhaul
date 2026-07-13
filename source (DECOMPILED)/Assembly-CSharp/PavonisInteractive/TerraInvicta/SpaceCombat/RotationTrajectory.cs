using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009EB RID: 2539
	public sealed class RotationTrajectory : HoldTrajectory
	{
		// Token: 0x06006022 RID: 24610 RVA: 0x002CB604 File Offset: 0x002C9804
		public RotationTrajectory(IPreviousTrajectory start, IWaypoint end, float angularAcceleration, float maxAngularVelocity)
			: this(start, end, (float)(end.Timing - start.Timing).TotalSeconds, angularAcceleration, maxAngularVelocity)
		{
			this._mainCamera = Camera.main;
		}

		// Token: 0x06006023 RID: 24611 RVA: 0x002CB644 File Offset: 0x002C9844
		public RotationTrajectory(IPreviousTrajectory start, IWaypoint end, float availableTime, float angularAcceleration, float maxAngularVelocity)
			: base(start)
		{
			this._pathLineColor = new Color(0.65f, 0.598f, 0.0104f, 1f);
			this._angularAcceleration = angularAcceleration;
			this._maxAngularAcceleration = maxAngularVelocity;
			float num = RotationTrajectory.TopAngularVelocityForHeadingRotationLimitedByTime(start.Rotation, end.Rotation, angularAcceleration, maxAngularVelocity, availableTime);
			float num2 = RotationTrajectory.TimeRequiredForHeadingRotationLimitedByTime(start.Rotation, end.Rotation, angularAcceleration, maxAngularVelocity, availableTime);
			this._accelerationTime = num / angularAcceleration * 2f;
			this._idleTime = Mathf.Max(num2 - this._accelerationTime, 0f);
			this._totalDuration_s = this._accelerationTime + this._idleTime;
			this._totalDuration_s = Mathf.Min(availableTime, this._totalDuration_s);
			this._targetRotation = end.Rotation;
			this.SetData(start);
			base.Position = PhysicsHelpers.PositionFromVelocityAndTime(start.Position, start.Velocity, this._totalDuration_s);
			base.Rotation = this.RotationAt(this._totalDuration_s);
			base.Timing.AddSeconds((double)this._totalDuration_s);
			end.Rotation = base.Rotation;
			Quaternion quaternion = Quaternion.Inverse(this._previousWaypoint.Rotation) * base.Rotation;
			this._rotationAxis = new Vector3(quaternion.x, quaternion.y, quaternion.z).normalized;
			base.AlphaBlendValue = Mathf.Lerp(start.AlphaBlendValue, end.AlphaBlendValue, this._totalDuration_s / availableTime);
			this._alphaRange.x = start.AlphaBlendValue;
			this._alphaRange.y = base.AlphaBlendValue;
			this._mainCamera = Camera.main;
			base.InitializePathList();
		}

		// Token: 0x06006024 RID: 24612 RVA: 0x002CB7FC File Offset: 0x002C99FC
		public static float TimeRequiredForHeadingRotation(Quaternion currentRotation, Quaternion requiredRotation, float angularAcceleration, float maxAngularVelocity)
		{
			if (maxAngularVelocity <= 1E-45f || angularAcceleration <= 1E-45f)
			{
				return float.MaxValue;
			}
			float num = Quaternion.Angle(currentRotation, requiredRotation) * 0.017453292f;
			if (num == 0f)
			{
				return 0f;
			}
			float num2 = PhysicsHelpers.TimeFromDisplacementAndAcceleration(num * 0.5f, angularAcceleration);
			float num3 = Mathf.Min(maxAngularVelocity, PhysicsHelpers.VelocityFromAccelerationAndTime(angularAcceleration, num2));
			return num / num3 + num3 / angularAcceleration;
		}

		// Token: 0x06006025 RID: 24613 RVA: 0x002CB860 File Offset: 0x002C9A60
		public static float TimeRequiredForHeadingRotationLimitedByTime(Quaternion currentRotation, Quaternion requiredRotation, float angularAcceleration, float maxAngularVelocity, float availableTime)
		{
			if (maxAngularVelocity <= 1E-45f || angularAcceleration <= 1E-45f)
			{
				return float.MaxValue;
			}
			float num = Quaternion.Angle(currentRotation, requiredRotation) * 0.017453292f;
			if (num == 0f)
			{
				return 0f;
			}
			float num2 = Mathf.Min(PhysicsHelpers.TimeFromDisplacementAndAcceleration(num * 0.5f, angularAcceleration), availableTime / 2f);
			float num3 = Mathf.Min(maxAngularVelocity, PhysicsHelpers.VelocityFromAccelerationAndTime(angularAcceleration, num2));
			return Mathf.Min(num / num3 + num3 / angularAcceleration, availableTime);
		}

		// Token: 0x06006026 RID: 24614 RVA: 0x002CB8D8 File Offset: 0x002C9AD8
		public static float TopAngularVelocityForHeadingRotationLimitedByTime(Quaternion currentRotation, Quaternion requiredRotation, float angularAcceleration, float maxAngularVelocity, float availableTime)
		{
			float num = Quaternion.Angle(currentRotation, requiredRotation) * 0.017453292f;
			if (num == 0f)
			{
				return 0f;
			}
			float num2 = Mathf.Min(PhysicsHelpers.TimeFromDisplacementAndAcceleration(num * 0.5f, angularAcceleration), availableTime / 2f);
			return Mathf.Min(maxAngularVelocity, PhysicsHelpers.VelocityFromAccelerationAndTime(angularAcceleration, num2));
		}

		// Token: 0x06006027 RID: 24615 RVA: 0x002CB92C File Offset: 0x002C9B2C
		private bool IsUsingRightThruster(TIDateTime time)
		{
			float num = (float)(time - this._previousWaypoint.Timing).TotalSeconds;
			float y = this._rotationAxis.y;
			return (num < this._accelerationTime * 0.5f && y < -0.17f) || (num > this._accelerationTime * 0.5f + this._idleTime && y > 0.17f);
		}

		// Token: 0x06006028 RID: 24616 RVA: 0x002CB998 File Offset: 0x002C9B98
		private bool IsUsingLeftThruster(TIDateTime time)
		{
			float num = (float)(time - this._previousWaypoint.Timing).TotalSeconds;
			float y = this._rotationAxis.y;
			return (num > this._accelerationTime * 0.5f + this._idleTime && y < -0.17f) || (num < this._accelerationTime * 0.5f && y > 0.17f);
		}

		// Token: 0x06006029 RID: 24617 RVA: 0x002CBA04 File Offset: 0x002C9C04
		private bool IsUsingUpThruster(TIDateTime time)
		{
			float num = (float)(time - this._previousWaypoint.Timing).TotalSeconds;
			float x = this._rotationAxis.x;
			return (num < this._accelerationTime * 0.5f && x < -0.17f) || (num > this._accelerationTime * 0.5f + this._idleTime && x > 0.17f);
		}

		// Token: 0x0600602A RID: 24618 RVA: 0x002CBA70 File Offset: 0x002C9C70
		private bool IsUsingDownThruster(TIDateTime time)
		{
			float num = (float)(time - this._previousWaypoint.Timing).TotalSeconds;
			float x = this._rotationAxis.x;
			return (num > this._accelerationTime * 0.5f + this._idleTime && x < -0.17f) || (num < this._accelerationTime * 0.5f && x > 0.17f);
		}

		// Token: 0x0600602B RID: 24619 RVA: 0x002CBADC File Offset: 0x002C9CDC
		private bool IsUsingRollRightThruster(TIDateTime time)
		{
			float num = (float)(time - this._previousWaypoint.Timing).TotalSeconds;
			float z = this._rotationAxis.z;
			return (num < this._accelerationTime * 0.5f && z > 0.17f) || (num > this._accelerationTime * 0.5f + this._idleTime && z < -0.17f);
		}

		// Token: 0x0600602C RID: 24620 RVA: 0x002CBB48 File Offset: 0x002C9D48
		private bool IsUsingRollLeftThruster(TIDateTime time)
		{
			float num = (float)(time - this._previousWaypoint.Timing).TotalSeconds;
			float z = this._rotationAxis.z;
			return (num > this._accelerationTime * 0.5f + this._idleTime && z > 0.17f) || (num < this._accelerationTime * 0.5f && z < -0.17f);
		}

		// Token: 0x0600602D RID: 24621 RVA: 0x002CBBB4 File Offset: 0x002C9DB4
		public override bool IsAcceleratingRight(TIDateTime time)
		{
			if (!(time < base.Timing))
			{
				ITrajectory nextTrajectory = this._nextTrajectory;
				return nextTrajectory != null && nextTrajectory.IsAcceleratingRight(time);
			}
			return this.IsUsingRightThruster(time);
		}

		// Token: 0x0600602E RID: 24622 RVA: 0x002CBBDE File Offset: 0x002C9DDE
		public override bool IsAcceleratingLeft(TIDateTime time)
		{
			if (!(time < base.Timing))
			{
				ITrajectory nextTrajectory = this._nextTrajectory;
				return nextTrajectory != null && nextTrajectory.IsAcceleratingLeft(time);
			}
			return this.IsUsingLeftThruster(time);
		}

		// Token: 0x0600602F RID: 24623 RVA: 0x002CBC08 File Offset: 0x002C9E08
		public override bool IsAcceleratingUp(TIDateTime time)
		{
			if (!(time < base.Timing))
			{
				ITrajectory nextTrajectory = this._nextTrajectory;
				return nextTrajectory != null && nextTrajectory.IsAcceleratingUp(time);
			}
			return this.IsUsingUpThruster(time);
		}

		// Token: 0x06006030 RID: 24624 RVA: 0x002CBC32 File Offset: 0x002C9E32
		public override bool IsAcceleratingDown(TIDateTime time)
		{
			if (!(time < base.Timing))
			{
				ITrajectory nextTrajectory = this._nextTrajectory;
				return nextTrajectory != null && nextTrajectory.IsAcceleratingDown(time);
			}
			return this.IsUsingDownThruster(time);
		}

		// Token: 0x06006031 RID: 24625 RVA: 0x002CBC5C File Offset: 0x002C9E5C
		public override bool IsAcceleratingRollRight(TIDateTime time)
		{
			if (!(time < base.Timing))
			{
				ITrajectory nextTrajectory = this._nextTrajectory;
				return nextTrajectory != null && nextTrajectory.IsAcceleratingRollRight(time);
			}
			return this.IsUsingRollRightThruster(time);
		}

		// Token: 0x06006032 RID: 24626 RVA: 0x002CBC86 File Offset: 0x002C9E86
		public override bool IsAcceleratingRollLeft(TIDateTime time)
		{
			if (!(time < base.Timing))
			{
				ITrajectory nextTrajectory = this._nextTrajectory;
				return nextTrajectory != null && nextTrajectory.IsAcceleratingRollLeft(time);
			}
			return this.IsUsingRollLeftThruster(time);
		}

		// Token: 0x06006033 RID: 24627 RVA: 0x002CBCB0 File Offset: 0x002C9EB0
		protected override Quaternion RotationAt(float elapsedTime)
		{
			float num = this.TotalAngularDisplacementInDegreesAtTime(elapsedTime);
			return Quaternion.RotateTowards(this._previousWaypoint.Rotation, this._targetRotation, num);
		}

		// Token: 0x06006034 RID: 24628 RVA: 0x002CBCDC File Offset: 0x002C9EDC
		protected override Vector3 HeadingAt(float elapsedTime)
		{
			return this.RotationAt(elapsedTime) * Vector3.forward;
		}

		// Token: 0x06006035 RID: 24629 RVA: 0x002CBCF0 File Offset: 0x002C9EF0
		protected override float AngularVelocityAt(float elapsedTime)
		{
			Quaternion rotation = this._previousWaypoint.Rotation;
			Quaternion rotation2 = base.Rotation;
			float num = Quaternion.Angle(rotation, rotation2) * 0.017453292f;
			if (num == 0f)
			{
				return 0f;
			}
			if (this.TotalAngularDisplacementInDegreesAtTime(elapsedTime) * 0.017453292f == 0f)
			{
				return 0f;
			}
			float num2 = PhysicsHelpers.TimeFromDisplacementAndAcceleration(num * 0.5f, this._angularAcceleration);
			float num3 = elapsedTime;
			if (elapsedTime > num2)
			{
				num3 = num2 * 2f - elapsedTime;
			}
			return Mathf.Min(this._maxAngularAcceleration, PhysicsHelpers.VelocityFromAccelerationAndTime(this._angularAcceleration, num3));
		}

		// Token: 0x06006036 RID: 24630 RVA: 0x002CBD80 File Offset: 0x002C9F80
		private float TotalAngularDisplacementInDegreesAtTime(float elapsedTime)
		{
			float num = Mathf.Clamp(elapsedTime, 0f, this._accelerationTime * 0.5f);
			float num2 = Mathf.Clamp(elapsedTime - num * 0.5f, 0f, this._idleTime);
			float num3 = Mathf.Clamp(elapsedTime - num * 0.5f - this._idleTime, 0f, this._accelerationTime * 0.5f);
			float num4 = PhysicsHelpers.VelocityFromAccelerationAndTime(this._angularAcceleration, num);
			float num5 = PhysicsHelpers.DisplacementFromVelocityAccelerationAndTime(0f, this._angularAcceleration, num);
			float num6 = PhysicsHelpers.DisplacementFromVelocityAccelerationAndTime(num4, 0f, num2);
			float num7 = PhysicsHelpers.DisplacementFromVelocityAccelerationAndTime(num4, -this._angularAcceleration, num3);
			return (num5 + num6 + num7) * 57.29578f;
		}

		// Token: 0x06006037 RID: 24631 RVA: 0x002CBE30 File Offset: 0x002CA030
		[return: TupleElementNames(new string[] { "time", "isBurn" })]
		public override List<ValueTuple<TIDateTime, bool>> GetBurnTimings()
		{
			if (this._nextTrajectory == null)
			{
				return new List<ValueTuple<TIDateTime, bool>>
				{
					new ValueTuple<TIDateTime, bool>(this._previousWaypoint.Timing, false)
				};
			}
			List<ValueTuple<TIDateTime, bool>> burnTimings = this._nextTrajectory.GetBurnTimings();
			burnTimings.Insert(0, new ValueTuple<TIDateTime, bool>(this._previousWaypoint.Timing, false));
			return burnTimings;
		}

		// Token: 0x0400438C RID: 17292
		private const float MIN_ANGLE_FOR_THRUSTER_ACTIVATION = 0.17f;

		// Token: 0x0400438D RID: 17293
		private readonly float _angularAcceleration;

		// Token: 0x0400438E RID: 17294
		private readonly float _maxAngularAcceleration;

		// Token: 0x0400438F RID: 17295
		private readonly float _idleTime;

		// Token: 0x04004390 RID: 17296
		private readonly float _accelerationTime;

		// Token: 0x04004391 RID: 17297
		private readonly Vector3 _rotationAxis;

		// Token: 0x04004392 RID: 17298
		private readonly Quaternion _targetRotation;
	}
}
