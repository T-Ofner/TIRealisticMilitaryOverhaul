using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using PavonisInteractive.TerraInvicta.TIVirtualFleetState;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007C0 RID: 1984
	public class Trajectory_Torch : Trajectory
	{
		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06004708 RID: 18184 RVA: 0x001CEDDF File Offset: 0x001CCFDF
		public Vector3d accelerationVector_normal
		{
			get
			{
				return this.accelerationVector_mps2.normalized;
			}
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06004709 RID: 18185 RVA: 0x001CEDEC File Offset: 0x001CCFEC
		public Vector3d decelerationVector_normal
		{
			get
			{
				return this.decelerationVector_mps2.normalized;
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x0600470A RID: 18186 RVA: 0x001CEDF9 File Offset: 0x001CCFF9
		// (set) Token: 0x0600470B RID: 18187 RVA: 0x001CEE08 File Offset: 0x001CD008
		public override double boostDV_mps
		{
			get
			{
				return base.fleetCruiseAcceleration_mps2 * this.boostDuration_s;
			}
			protected set
			{
				this.boostDuration_s = value / base.fleetCruiseAcceleration_mps2;
			}
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x0600470C RID: 18188 RVA: 0x001CEE18 File Offset: 0x001CD018
		// (set) Token: 0x0600470D RID: 18189 RVA: 0x001CEE27 File Offset: 0x001CD027
		public override double decelDV_mps
		{
			get
			{
				return base.fleetCruiseAcceleration_mps2 * this.decelDuration_s;
			}
			protected set
			{
				this.decelDuration_s = value / base.fleetCruiseAcceleration_mps2;
			}
		}

		// Token: 0x0600470E RID: 18190 RVA: 0x001CEE37 File Offset: 0x001CD037
		[return: TupleElementNames(new string[] { "start", "domain" })]
		public override List<ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>> GetTrajectoryDomainsOverTime()
		{
			return new List<ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>>
			{
				new ValueTuple<TIDateTime, Trajectory.TrajectoryDomain>(base.launchTime, Trajectory.TrajectoryDomain.Torch)
			};
		}

		// Token: 0x0600470F RID: 18191 RVA: 0x001CEE50 File Offset: 0x001CD050
		public override bool CantManeuver(TIDateTime time = null)
		{
			if (time == null)
			{
				time = TITimeState.Now();
			}
			if (time < base.launchTime || time > base.arrivalTime)
			{
				return false;
			}
			double num;
			double num2;
			switch (base.GetTrajectoryPhase(base.assignedTime, base.launchTime, time, false, out num, out num2))
			{
			case TrajectoryPhase.Loiter:
				return false;
			case TrajectoryPhase.Deceleration:
				return true;
			case TrajectoryPhase.Capture:
			case TrajectoryPhase.Arrive:
				return false;
			}
			return false;
		}

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06004710 RID: 18192 RVA: 0x001CEECF File Offset: 0x001CD0CF
		public override TrajectoryModel GetTrajectoryModel
		{
			get
			{
				return TrajectoryModel.Torch;
			}
		}

		// Token: 0x06004711 RID: 18193 RVA: 0x001CEED2 File Offset: 0x001CD0D2
		public override string GetDisplayName()
		{
			return Loc.T("UI.Operations.Torch");
		}

		// Token: 0x06004712 RID: 18194 RVA: 0x001CEEE0 File Offset: 0x001CD0E0
		public override void BuildSingleTrajectory(IMobileAsset fleet, TISpaceGameState destination, ITransferTarget originValue, ITransferTarget destinationValue, TINaturalSpaceObjectState commonBarycenter, TrajectorySolver solver, double fleetCruiseAcceleration_mps2)
		{
			TorchTransfer torchTransfer = solver as TorchTransfer;
			base.fleetCruiseAcceleration_mps2 = fleetCruiseAcceleration_mps2;
			base.BuildSingleTrajectory_Common(fleet, destination, commonBarycenter, torchTransfer.launchTime, torchTransfer.transitDuration_s, false);
			this.boostDV_mps = torchTransfer.boost_DV_mps;
			this.decelDV_mps = torchTransfer.decel_DV_mps;
			this.boostDuration_s = torchTransfer.accelDuration_s;
			this.decelDuration_s = torchTransfer.decelDuration_s;
			this.coastDuration_s = torchTransfer.arrivalTime.DifferenceInSeconds(torchTransfer.launchTime) - this.boostDuration_s - this.decelDuration_s;
			if (this.coastDuration_s < 0.0)
			{
				string[] array = new string[10];
				array[0] = "Torch trajectory coast duration is negative.  Launch = ";
				int num = 1;
				TIDateTime launchTime = torchTransfer.launchTime;
				array[num] = ((launchTime != null) ? launchTime.ToString() : null);
				array[2] = ", Arrive = ";
				int num2 = 3;
				TIDateTime arrivalTime = torchTransfer.arrivalTime;
				array[num2] = ((arrivalTime != null) ? arrivalTime.ToString() : null);
				array[4] = ", accel duration = ";
				array[5] = torchTransfer.accelDuration_s.ToString();
				array[6] = ", coast duration = ";
				array[7] = this.coastDuration_s.ToString();
				array[8] = ", decel duration =";
				array[9] = torchTransfer.decelDuration_s.ToString();
				Debug.LogError(string.Concat(array));
			}
			this.accelerationVector_mps2 = torchTransfer.accelerationVector_mps2;
			this.decelerationVector_mps2 = torchTransfer.decelerationVector_mps2;
			this.initialVelocityVector_mps = torchTransfer.initialVelocityVector_mps;
			this.arrivalVelocityVector_mps = torchTransfer.arrivalVelocityVector_mps;
			this.coastVelocityVector_mps = this.initialVelocityVector_mps + this.accelerationVector_mps2 * this.boostDuration_s;
			base.duration = base.BuildSingleTrajectory_SetDuration(base.duration_s);
		}

		// Token: 0x06004713 RID: 18195 RVA: 0x001CF078 File Offset: 0x001CD278
		public override bool isPlausible()
		{
			if ((double)base.fleet.cruiseAcceleration_mps2 * 2.0 < this.accelerationVector_mps2.magnitude)
			{
				Log.Error(string.Concat(new string[]
				{
					"Torch trajectory implausible: require boost acceleration of ",
					this.accelerationVector_mps2.magnitude.ToString(),
					"m/s2 when the fleet can only achieve ",
					base.fleet.cruiseAcceleration_mps2.ToString(),
					"m/s2."
				}), Array.Empty<object>());
				return false;
			}
			if ((double)base.fleet.cruiseAcceleration_mps2 * 2.0 < this.decelerationVector_mps2.magnitude)
			{
				Log.Error(string.Concat(new string[]
				{
					"Torch trajectory implausible: requires decel acceleration of ",
					this.decelerationVector_mps2.magnitude.ToString(),
					"m/s2 when the fleet can only achieve ",
					base.fleet.cruiseAcceleration_mps2.ToString(),
					"m/s2."
				}), Array.Empty<object>());
				return false;
			}
			return true;
		}

		// Token: 0x06004714 RID: 18196 RVA: 0x001CF184 File Offset: 0x001CD384
		public override CartesianState ToGlobalCartesianStateAtTime(TIDateTime timeToCheck)
		{
			double num;
			double num2;
			Vector3d vector3d;
			switch (base.GetTrajectoryPhase(base.assignedTime, base.launchTime, timeToCheck, false, out num, out num2))
			{
			case TrajectoryPhase.Loiter:
				vector3d = this.initialVelocityVector_mps;
				break;
			case TrajectoryPhase.Preposition:
			case TrajectoryPhase.Boost:
			{
				double num3 = num2;
				vector3d = this.initialVelocityVector_mps + this.accelerationVector_mps2 * num3;
				break;
			}
			case TrajectoryPhase.Coast:
				vector3d = this.coastVelocityVector_mps;
				break;
			case TrajectoryPhase.Deceleration:
			case TrajectoryPhase.Capture:
			{
				double num4 = num2 - this.coastDuration_s - this.boostDuration_s;
				vector3d = this.coastVelocityVector_mps + this.decelerationVector_mps2 * num4;
				break;
			}
			case TrajectoryPhase.Arrive:
				return base.DestinationCartesianStateAtTime(timeToCheck);
			default:
				vector3d = default(Vector3d);
				break;
			}
			bool flag;
			return new CartesianState(this.PositionAtTime(timeToCheck, false, out flag), vector3d);
		}

		// Token: 0x06004715 RID: 18197 RVA: 0x001CF24C File Offset: 0x001CD44C
		public override OrbitalElementsState GetOrbitalElementsAtTime(TIDateTime time, TISpaceAssetState.MeanAnomalyPrecision precision)
		{
			if ((time < base.launchTime && base.fleet.ref_orbit != null) || time > base.arrivalTime)
			{
				return base.GetOrbitalElementsAtTime(time, precision);
			}
			TINaturalSpaceObjectState barycenterAtTime = this.GetBarycenterAtTime(time);
			CartesianState xzy = (this.ToGlobalCartesianStateAtTime(time) - barycenterAtTime.ToGlobalCartesianStateAtTime(time)).xzy;
			return (Quaterniond.Inverse(barycenterAtTime.SpatialRotation) * xzy).ToOrbitalElementsState(barycenterAtTime.mu, new DateTime?(time.ExportTime()));
		}

		// Token: 0x06004716 RID: 18198 RVA: 0x001CF2E0 File Offset: 0x001CD4E0
		public override double getDistFromBarycenterAtTime_m(TIDateTime timeToCheck, out TINaturalSpaceObjectState barycenter)
		{
			if (timeToCheck < base.launchTime || timeToCheck > base.arrivalTime)
			{
				return base.getDistFromBarycenterAtTime_m(timeToCheck, out barycenter);
			}
			barycenter = this.GetBarycenterAtTime(timeToCheck);
			return (this.ToGlobalCartesianStateAtTime(timeToCheck) - barycenter.ToGlobalCartesianStateAtTime(timeToCheck)).position.magnitude;
		}

		// Token: 0x06004717 RID: 18199 RVA: 0x001CF33C File Offset: 0x001CD53C
		public override Vector3d PositionAtTime(TIDateTime timeToCheck, bool setPosition, out bool arrived)
		{
			double num = 0.0;
			double num2;
			double num3;
			TrajectoryPhase trajectoryPhase = base.GetTrajectoryPhase(base.assignedTime, base.launchTime, timeToCheck, setPosition, out num2, out num3);
			Vector3d vector3d = Vector3d.zero;
			switch (trajectoryPhase)
			{
			case TrajectoryPhase.Loiter:
				if (setPosition)
				{
					base.fleet.SetAccelerationPhaseStatus(false, false, false);
					base.fleet.SetDecelerationPhaseStatus(false, false, false);
				}
				arrived = false;
				return base.fleet.GetGlobalPositionAtTime(timeToCheck);
			case TrajectoryPhase.Preposition:
			case TrajectoryPhase.Boost:
			{
				if (setPosition)
				{
					base.fleet.SetDecelerationPhaseStatus(false, false, false);
					base.fleet.SetAccelerationPhaseStatus(true, false, false);
				}
				double num4 = num3;
				num = num4 * base.fleetCruiseAcceleration_mps2;
				vector3d = this.initialVelocityVector_mps * num3 + 0.5 * this.accelerationVector_mps2 * num4 * num4;
				break;
			}
			case TrajectoryPhase.Coast:
			{
				double num5 = num3 - this.boostDuration_s;
				if (setPosition)
				{
					base.fleet.SetAccelerationPhaseStatus(false, false, false);
					base.fleet.SetDecelerationPhaseStatus(false, false, false);
				}
				num = this.boostDuration_s * base.fleetCruiseAcceleration_mps2;
				vector3d = this.initialVelocityVector_mps * num3 + 0.5 * this.accelerationVector_mps2 * this.boostDuration_s * this.boostDuration_s + this.coastVelocityVector_mps * num5;
				break;
			}
			case TrajectoryPhase.Deceleration:
			case TrajectoryPhase.Capture:
			{
				double num6 = num3 - this.coastDuration_s - this.boostDuration_s;
				if (setPosition)
				{
					base.fleet.SetAccelerationPhaseStatus(false, false, false);
					base.fleet.SetDecelerationPhaseStatus(true, false, false);
				}
				num = this.boostDuration_s * base.fleetCruiseAcceleration_mps2 + num6 * base.fleetCruiseAcceleration_mps2;
				vector3d = this.initialVelocityVector_mps * num3 + 0.5 * this.accelerationVector_mps2 * this.boostDuration_s * this.boostDuration_s + this.coastVelocityVector_mps * this.coastDuration_s + 0.5 * this.decelerationVector_mps2 * num6 * num6;
				break;
			}
			case TrajectoryPhase.Arrive:
				if (setPosition)
				{
					base.fleet.SetAccelerationPhaseStatus(false, false, false);
					base.fleet.SetDecelerationPhaseStatus(false, false, false);
					num = this.DV_mps;
				}
				vector3d = this.initialVelocityVector_mps * num3 + 0.5 * this.accelerationVector_mps2 * this.boostDuration_s * this.boostDuration_s + this.coastVelocityVector_mps * this.coastDuration_s + 0.5 * this.decelerationVector_mps2 * this.decelDuration_s * this.decelDuration_s;
				break;
			}
			if (setPosition && trajectoryPhase > TrajectoryPhase.Loiter)
			{
				double num7 = base.fleet.fleetTrajectoryData.initialDeltaV_mps - (double)base.fleet.currentDeltaV_mps;
				double DVToConsume_mps = num - num7;
				if (DVToConsume_mps > 0.0)
				{
					base.fleet.ships.ForEach(delegate(TISpaceShipState x)
					{
						x.ConsumeDeltaV((float)(DVToConsume_mps / 1000.0), false);
					});
				}
			}
			double num8 = Mathd.Clamp01(num2 / base.duration_s);
			arrived = setPosition && num8 >= 1.0;
			return base.launchPosition + vector3d;
		}

		// Token: 0x06004718 RID: 18200 RVA: 0x001CF6C4 File Offset: 0x001CD8C4
		public override string deepDump()
		{
			string text = "   Trajectory_Torch:\n";
			base.appendCommonDeepDump(ref text);
			text = string.Concat(new string[]
			{
				text,
				"    initialVelocityVector_mps = ",
				this.initialVelocityVector_mps.ToString(),
				"m/s\n    arrivalVelocityVector_mps = ",
				this.arrivalVelocityVector_mps.ToString(),
				"m/s\n    coastVelocityVector_mps   = ",
				this.coastVelocityVector_mps.ToString(),
				"m/s\n    accelerationVector_mps2   = ",
				this.accelerationVector_mps2.ToString(),
				"m/s2\n    decelerationVector_mps2   = ",
				this.decelerationVector_mps2.ToString(),
				"m/s2\n    boostDuration_s           = ",
				this.boostDuration_s.ToString(),
				"s\n    decelDuration_s           = ",
				this.decelDuration_s.ToString(),
				"s\n"
			});
			base.appendCommonDeepDumpPostscript(ref text);
			return text;
		}

		// Token: 0x040028EC RID: 10476
		public Vector3d initialVelocityVector_mps;

		// Token: 0x040028ED RID: 10477
		public Vector3d arrivalVelocityVector_mps;

		// Token: 0x040028EE RID: 10478
		public Vector3d coastVelocityVector_mps;

		// Token: 0x040028EF RID: 10479
		public Vector3d accelerationVector_mps2;

		// Token: 0x040028F0 RID: 10480
		public Vector3d decelerationVector_mps2;
	}
}
