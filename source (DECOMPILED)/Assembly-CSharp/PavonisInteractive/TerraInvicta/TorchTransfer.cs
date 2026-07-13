using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007BE RID: 1982
	public class TorchTransfer : TrajectorySolver
	{
		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06004682 RID: 18050 RVA: 0x001CC1CF File Offset: 0x001CA3CF
		// (set) Token: 0x06004683 RID: 18051 RVA: 0x001CC1D7 File Offset: 0x001CA3D7
		public double accelDuration_s { get; private set; }

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06004684 RID: 18052 RVA: 0x001CC1E0 File Offset: 0x001CA3E0
		// (set) Token: 0x06004685 RID: 18053 RVA: 0x001CC1E8 File Offset: 0x001CA3E8
		public double decelDuration_s { get; private set; }

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x06004686 RID: 18054 RVA: 0x001CC1F1 File Offset: 0x001CA3F1
		// (set) Token: 0x06004687 RID: 18055 RVA: 0x001CC1F9 File Offset: 0x001CA3F9
		public Vector3d accelerationVector_mps2 { get; private set; }

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06004688 RID: 18056 RVA: 0x001CC202 File Offset: 0x001CA402
		// (set) Token: 0x06004689 RID: 18057 RVA: 0x001CC20A File Offset: 0x001CA40A
		public Vector3d decelerationVector_mps2 { get; private set; }

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x0600468A RID: 18058 RVA: 0x001CC213 File Offset: 0x001CA413
		public double coastDuration_s
		{
			get
			{
				return this.transitDuration_s - this.accelDuration_s - this.decelDuration_s;
			}
		}

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x0600468B RID: 18059 RVA: 0x001CC229 File Offset: 0x001CA429
		public Vector3d coastVelocity_mps
		{
			get
			{
				return this.initialVelocityVector_mps + this.accelDuration_s * this.accelerationVector_mps2;
			}
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x0600468C RID: 18060 RVA: 0x001CC247 File Offset: 0x001CA447
		// (set) Token: 0x0600468D RID: 18061 RVA: 0x001CC24F File Offset: 0x001CA44F
		public Vector3d initialVelocityVector_mps { get; private set; }

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x0600468E RID: 18062 RVA: 0x001CC258 File Offset: 0x001CA458
		// (set) Token: 0x0600468F RID: 18063 RVA: 0x001CC260 File Offset: 0x001CA460
		public Vector3d arrivalVelocityVector_mps { get; private set; }

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06004690 RID: 18064 RVA: 0x001CC269 File Offset: 0x001CA469
		// (set) Token: 0x06004691 RID: 18065 RVA: 0x001CC271 File Offset: 0x001CA471
		public CartesianState initialState { get; private set; }

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06004692 RID: 18066 RVA: 0x001CC27A File Offset: 0x001CA47A
		// (set) Token: 0x06004693 RID: 18067 RVA: 0x001CC282 File Offset: 0x001CA482
		public CartesianState finalState { get; private set; }

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06004694 RID: 18068 RVA: 0x001CC28B File Offset: 0x001CA48B
		// (set) Token: 0x06004695 RID: 18069 RVA: 0x001CC293 File Offset: 0x001CA493
		public TINaturalSpaceObjectState barycenter { get; private set; }

		// Token: 0x06004696 RID: 18070 RVA: 0x001CC29C File Offset: 0x001CA49C
		public double MinDistanceToTrajectory_m(Vector3d v, Vector3d s, Vector3d p)
		{
			double num = (v.x * p.x + v.y * p.y + v.z * p.z - v.x * s.x - v.y * s.y - v.z - s.z) / (v.x * v.x + v.y * v.y + v.z * v.z);
			return new Vector3d(s.x + num * v.x - p.x, s.y + num * v.y - p.y, s.z + num * v.z - p.z).magnitude;
		}

		// Token: 0x06004697 RID: 18071 RVA: 0x001CC378 File Offset: 0x001CA578
		public TransferResult Solve(TIDateTime startTime, double transitDuration_s, double fleetInitialAcceleration_mps2, ITransferTarget iOrigin, ITransferTarget iDestination, TINaturalSpaceObjectState transferBarycenter, double fleetDV_mps, out bool possible)
		{
			CartesianState cartesianState = iOrigin.relevantGlobalCartesianState(transferBarycenter, startTime);
			CartesianState cartesianState2 = iDestination.relevantGlobalCartesianState(transferBarycenter, new TIDateTime(startTime, transitDuration_s));
			return this.Solve(startTime, transitDuration_s, fleetInitialAcceleration_mps2, cartesianState, cartesianState2, transferBarycenter, fleetDV_mps, out possible, false);
		}

		// Token: 0x06004698 RID: 18072 RVA: 0x001CC3B4 File Offset: 0x001CA5B4
		public TransferResult Solve(TIDateTime startTime, double transitDuration_s, double fleetInitialAcceleration_mps2, CartesianState originGlobalState, CartesianState destinationGlobalState, TINaturalSpaceObjectState transferBarycenter, double fleetDV_mps, out bool possible, bool allowImpossibleTrajectories = false)
		{
			this.launchTime = new TIDateTime(startTime);
			this.arrivalTime = new TIDateTime(startTime);
			this.arrivalTime.AddSeconds(transitDuration_s);
			this.transitDuration_s = transitDuration_s;
			CartesianState cartesianState;
			CartesianState cartesianState2;
			if (transferBarycenter.isSun)
			{
				cartesianState = new CartesianState(originGlobalState);
				cartesianState2 = new CartesianState(destinationGlobalState);
			}
			else
			{
				cartesianState = originGlobalState - transferBarycenter.ToGlobalCartesianStateAtTime(this.launchTime);
				cartesianState = (transferBarycenter.SpatialRotation * cartesianState.xzy).xzy;
				cartesianState2 = destinationGlobalState - transferBarycenter.ToGlobalCartesianStateAtTime(this.arrivalTime);
				cartesianState2 = (transferBarycenter.SpatialRotation * cartesianState2.xzy).xzy;
			}
			this.initialVelocityVector_mps = cartesianState.velocity;
			this.arrivalVelocityVector_mps = cartesianState2.velocity;
			Vector3d vector3d = (cartesianState.velocity + cartesianState2.velocity) / 2.0;
			CartesianState cartesianState3 = new CartesianState(cartesianState.position, cartesianState.velocity - vector3d);
			CartesianState cartesianState4 = new CartesianState(cartesianState2.position - vector3d * transitDuration_s, cartesianState2.velocity - vector3d);
			if (!Mathd.Approximately(cartesianState3.velocity.x, -cartesianState4.velocity.x) || !Mathd.Approximately(cartesianState3.velocity.y, -cartesianState4.velocity.y) || !Mathd.Approximately(cartesianState3.velocity.z, -cartesianState4.velocity.z))
			{
				Debug.LogError("TorchTransfer.Solve(): the initial and final velocities must be equal and opposite in the moving reference frame.  Initial = " + cartesianState3.velocity.ToString() + ", Final = " + cartesianState4.velocity.ToString());
			}
			Vector3d vector3d2 = cartesianState4.position - cartesianState3.position;
			Vector3d normalized = vector3d2.normalized;
			float num = (float)vector3d2.magnitude;
			float num2 = (float)Vector3d.Dot(in cartesianState3.velocity, in normalized);
			Vector3d vector3d3 = normalized * (double)num2;
			Vector3d vector3d4 = cartesianState3.velocity - vector3d3;
			float num3 = (float)vector3d4.magnitude;
			Vector3d normalized2 = vector3d4.normalized;
			float num4 = (float)fleetInitialAcceleration_mps2;
			float num5 = 1f / num4;
			float num6 = (float)transitDuration_s;
			float num7 = -num3;
			float num8 = -num3;
			float num9 = num2 - 0.5f * num6 * num4;
			float num10;
			bool flag;
			if (num9 * num9 + num2 * num6 * num4 - 2f * num2 * num2 - num * num4 >= 0f)
			{
				num10 = 0.5f * num6 * num4 - Mathf.Sqrt(num9 * num9 + num2 * num6 * num4 - 2f * num2 * num2 - num * num4);
				flag = true;
			}
			else
			{
				float num11 = num4 * num6 + 2f * num2;
				float num12 = num11 * num11 - 4f * num4 * num2 * num6 - 8f * num2 * num2 + 4f * num4 * num;
				if (num12 >= 0f)
				{
					num10 = -0.5f * (num11 + Mathf.Sqrt(num12));
					flag = true;
				}
				else
				{
					num10 = -num2;
					flag = false;
				}
			}
			float num13 = -2f * num2 - num10;
			float num14 = num10;
			float num15 = num7;
			float num16 = num13;
			float num17 = num8;
			int num18 = 20;
			float num19 = 1E-11f;
			float num20 = float.PositiveInfinity;
			float num21 = float.PositiveInfinity;
			for (int i = 0; i < num18; i++)
			{
				float num22 = num10 * num10 + num7 * num7;
				float num23 = Mathf.Sqrt(num22);
				float num24 = Mathf.Sqrt(num13 * num13 + num8 * num8);
				float num25 = num7 + num8 + 2f * num3;
				float num26 = num10 + num13 + 2f * num2;
				float num27 = num3 * num6 + num7 * (num6 - 0.5f * num23 * num5) + 0.5f * num8 * num24 * num5;
				float num28 = num2 * num6 + num10 * (num6 - 0.5f * num23 * num5) + 0.5f * num13 * num24 * num5 - num;
				float num29 = num21;
				num21 = num25 * num25 + num26 * num26 + num27 * num27 + num28 * num28;
				if (i == 0)
				{
					num20 = num21;
				}
				if (num21 < num19 || num29 == num21 || float.IsNaN(num21))
				{
					break;
				}
				Matrix4x4 matrix4x = new Matrix4x4(new Vector4(0f, 1f, -num10 * num7 / (2f * num4 * num23), num6 - (2f * num10 * num10 + num7 * num7) / (2f * num4 * num23)), new Vector4(1f, 0f, num6 - num22 / (2f * num4 * num23), -num10 * num7 / (2f * num4 * num23)), new Vector4(0f, 1f, num13 * num8 / (2f * num4 * num24), (2f * num13 * num13 + num8 * num8) / (2f * num4 * num24)), new Vector4(1f, 0f, (num13 * num13 + 2f * num8 * num8) / (2f * num4 * num24), num13 * num8 / (2f * num4 * num24)));
				Vector4 vector = new Vector4(num10, num7, num13, num8) - matrix4x.inverse * new Vector4(num25, num26, num27, num28);
				num10 = vector.x;
				num7 = vector.y;
				num13 = vector.z;
				num8 = vector.w;
			}
			if (num21 > num20 || float.IsInfinity(num21) || float.IsNaN(num21))
			{
				if (!flag)
				{
					possible = false;
					return new TransferResult(TransferResult.Outcome.Fail_CodePathNotImplemented, 0.0, 0.0);
				}
				num10 = num14;
				num7 = num15;
				num13 = num16;
				num8 = num17;
			}
			Vector3d vector3d5 = normalized * (double)num10 + normalized2 * (double)num7;
			Vector3d vector3d6 = normalized * (double)num13 + normalized2 * (double)num8;
			base.boost_DV_mps = vector3d5.magnitude;
			base.decel_DV_mps = vector3d6.magnitude;
			this.accelDuration_s = base.boost_DV_mps * (double)num5;
			this.decelDuration_s = base.decel_DV_mps * (double)num5;
			base.DV_mps = base.boost_DV_mps + base.decel_DV_mps;
			this.accelerationVector_mps2 = fleetInitialAcceleration_mps2 * vector3d5.normalized;
			this.decelerationVector_mps2 = fleetInitialAcceleration_mps2 * vector3d6.normalized;
			if (double.IsNaN(this.accelDuration_s) || double.IsNaN(this.decelDuration_s))
			{
				possible = false;
				Debug.LogError("TorchTransfer failed -- produced NaN burn durations.");
				return new TransferResult(TransferResult.Outcome.Fail_CodePathNotImplemented, 0.0, 0.0);
			}
			if (this.accelDuration_s + this.decelDuration_s > (double)num6)
			{
				possible = false;
				return new TransferResult(TransferResult.Outcome.Fail_BurnLongerThanTransfer, this.accelDuration_s + this.decelDuration_s, (double)num6);
			}
			if (base.DV_mps > fleetDV_mps)
			{
				possible = false;
				return new TransferResult(TransferResult.Outcome.Fail_InsufficientDV, base.DV_mps, 0.0);
			}
			possible = true;
			return new TransferResult(TransferResult.Outcome.Success, 0.0, 0.0);
		}
	}
}
