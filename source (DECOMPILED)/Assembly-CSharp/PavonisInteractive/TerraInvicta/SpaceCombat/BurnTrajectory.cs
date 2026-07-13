using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009E8 RID: 2536
	public sealed class BurnTrajectory : HoldTrajectory
	{
		// Token: 0x06005FED RID: 24557 RVA: 0x002CA36C File Offset: 0x002C856C
		public BurnTrajectory(IPreviousTrajectory start, IProposedWaypoint end, float requiredDisplacement, float linearAcceleration)
			: base(start)
		{
			this._pathLineColor = new Color(0.65f, 0.1529f, 0.0509f, 1f);
			this.IsValidBurnTrajectory = true;
			this._linearAcceleration = linearAcceleration;
			float num = (float)(end.Timing - start.Timing).TotalSeconds;
			float num2 = num - Mathf.Sqrt(num * num - PhysicsHelpers.TimeSquaredFromDisplacementAndAcceleration(requiredDisplacement, linearAcceleration));
			bool flag = false;
			if (float.IsNaN(num2))
			{
				num2 = num;
				flag = true;
			}
			Vector3 vector = PhysicsHelpers.DisplacementFromVelocityAndTime(start.Velocity, num2);
			Vector3 vector2 = PhysicsHelpers.DisplacementFromAccelerationAndTime(start.Heading, linearAcceleration, num2);
			Vector3 vector3 = PhysicsHelpers.VelocityFromAccelerationAndTime(start.Heading, linearAcceleration, num2);
			this.SetData(start);
			base.Timing.AddSeconds((double)num2);
			base.Position += vector + vector2;
			base.Velocity += vector3;
			base.Rotation = this._previousWaypoint.Rotation;
			if (flag)
			{
				end.Position = base.Position;
				if (end.IsPositionLocked)
				{
					this.IsValidBurnTrajectory = false;
				}
			}
			base.AlphaBlendValue = Mathf.Lerp(start.AlphaBlendValue, end.AlphaBlendValue, num2 / num);
			this._alphaRange.x = start.AlphaBlendValue;
			this._alphaRange.y = base.AlphaBlendValue;
			this._totalDuration_s = (float)(base.Timing - start.Timing).TotalSeconds;
			this._mainCamera = Camera.main;
			base.InitializePathList();
		}

		// Token: 0x06005FEE RID: 24558 RVA: 0x002CA4FB File Offset: 0x002C86FB
		public override bool IsInBurn(TIDateTime time)
		{
			if (!(time < base.Timing))
			{
				ITrajectory nextTrajectory = this._nextTrajectory;
				return nextTrajectory != null && nextTrajectory.IsInBurn(time);
			}
			return true;
		}

		// Token: 0x06005FEF RID: 24559 RVA: 0x002CA51F File Offset: 0x002C871F
		public static float TimeRequiredForDisplacement(Vector3 desiredDisplacementVector, float linearAcceleration)
		{
			return PhysicsHelpers.TimeFromDisplacementAndAcceleration(desiredDisplacementVector.magnitude, linearAcceleration);
		}

		// Token: 0x06005FF0 RID: 24560 RVA: 0x002CA530 File Offset: 0x002C8730
		protected override Vector3 PositionAt(float elapsedTime)
		{
			Vector3 vector = PhysicsHelpers.DisplacementFromVelocityAndTime(this._previousWaypoint.Velocity, elapsedTime);
			Vector3 vector2 = PhysicsHelpers.DisplacementFromAccelerationAndTime(this._previousWaypoint.Heading, this._linearAcceleration, elapsedTime);
			return this._previousWaypoint.Position + vector + vector2;
		}

		// Token: 0x06005FF1 RID: 24561 RVA: 0x002CA57E File Offset: 0x002C877E
		protected override Vector3 VelocityAt(float elapsedTime)
		{
			return this._previousWaypoint.Velocity + PhysicsHelpers.VelocityFromAccelerationAndTime(this._previousWaypoint.Heading, this._linearAcceleration, elapsedTime);
		}

		// Token: 0x06005FF2 RID: 24562 RVA: 0x002CA5A7 File Offset: 0x002C87A7
		protected override Vector3 AccelerationAt(float elapsedTime)
		{
			return this._previousWaypoint.Heading * this._linearAcceleration;
		}

		// Token: 0x06005FF3 RID: 24563 RVA: 0x002CA5C0 File Offset: 0x002C87C0
		[return: TupleElementNames(new string[] { "time", "isBurn" })]
		public override List<ValueTuple<TIDateTime, bool>> GetBurnTimings()
		{
			if (this._previousWaypoint.Timing == base.Timing)
			{
				if (this._nextTrajectory == null)
				{
					return new List<ValueTuple<TIDateTime, bool>>();
				}
				return this._nextTrajectory.GetBurnTimings();
			}
			else
			{
				if (this._nextTrajectory == null)
				{
					return new List<ValueTuple<TIDateTime, bool>>
					{
						new ValueTuple<TIDateTime, bool>(this._previousWaypoint.Timing, true),
						new ValueTuple<TIDateTime, bool>(base.Timing, false)
					};
				}
				List<ValueTuple<TIDateTime, bool>> burnTimings = this._nextTrajectory.GetBurnTimings();
				burnTimings.Insert(0, new ValueTuple<TIDateTime, bool>(this._previousWaypoint.Timing, true));
				return burnTimings;
			}
		}

		// Token: 0x0400437E RID: 17278
		private float _linearAcceleration;

		// Token: 0x0400437F RID: 17279
		public bool IsValidBurnTrajectory;
	}
}
