using System;
using PavonisInteractive.TerraInvicta.TIVirtualFleetState;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200078B RID: 1931
	internal class MicrothrustTransfer : TrajectorySolver
	{
		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06003DBE RID: 15806 RVA: 0x0018C6C3 File Offset: 0x0018A8C3
		// (set) Token: 0x06003DBF RID: 15807 RVA: 0x0018C6CB File Offset: 0x0018A8CB
		public double initialOrbit_m { get; private set; }

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06003DC0 RID: 15808 RVA: 0x0018C6D4 File Offset: 0x0018A8D4
		// (set) Token: 0x06003DC1 RID: 15809 RVA: 0x0018C6DC File Offset: 0x0018A8DC
		public double destinationOrbit_m { get; private set; }

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06003DC2 RID: 15810 RVA: 0x0018C6E5 File Offset: 0x0018A8E5
		// (set) Token: 0x06003DC3 RID: 15811 RVA: 0x0018C6ED File Offset: 0x0018A8ED
		public double initialInclination_rad { get; private set; }

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06003DC4 RID: 15812 RVA: 0x0018C6F6 File Offset: 0x0018A8F6
		// (set) Token: 0x06003DC5 RID: 15813 RVA: 0x0018C6FE File Offset: 0x0018A8FE
		public double destinationInclination_rad { get; private set; }

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06003DC6 RID: 15814 RVA: 0x0018C707 File Offset: 0x0018A907
		// (set) Token: 0x06003DC7 RID: 15815 RVA: 0x0018C70F File Offset: 0x0018A90F
		public bool ascending { get; private set; }

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06003DC8 RID: 15816 RVA: 0x0018C718 File Offset: 0x0018A918
		// (set) Token: 0x06003DC9 RID: 15817 RVA: 0x0018C720 File Offset: 0x0018A920
		public double initialVelocity_mps { get; private set; }

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06003DCA RID: 15818 RVA: 0x0018C729 File Offset: 0x0018A929
		// (set) Token: 0x06003DCB RID: 15819 RVA: 0x0018C731 File Offset: 0x0018A931
		public double boostDuration_s { get; private set; }

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06003DCC RID: 15820 RVA: 0x0018C73A File Offset: 0x0018A93A
		// (set) Token: 0x06003DCD RID: 15821 RVA: 0x0018C742 File Offset: 0x0018A942
		public double decelDuration_s { get; private set; }

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06003DCE RID: 15822 RVA: 0x0018C74B File Offset: 0x0018A94B
		// (set) Token: 0x06003DCF RID: 15823 RVA: 0x0018C753 File Offset: 0x0018A953
		public TINaturalSpaceObjectState commonBarycenter { get; private set; }

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06003DD0 RID: 15824 RVA: 0x0018C75C File Offset: 0x0018A95C
		public override TIDateTime arrivalTime
		{
			get
			{
				return new TIDateTime(this.launchTime, this.transitDuration_s);
			}
		}

		// Token: 0x06003DD1 RID: 15825 RVA: 0x0018C770 File Offset: 0x0018A970
		public void Solve(TIDateTime launchTime, ITransferTarget originValue, OrbitalElementsState destinationOrbit, TINaturalSpaceObjectState commonBarycenter, double fleetAcceleration_mps2)
		{
			this.Solve(launchTime, originValue, destinationOrbit, null, commonBarycenter, fleetAcceleration_mps2, TITimeState.Now());
		}

		// Token: 0x06003DD2 RID: 15826 RVA: 0x0018C798 File Offset: 0x0018A998
		public void Solve(TIDateTime launchTime, ITransferTarget originValue, ITransferTarget destinationValue, TINaturalSpaceObjectState commonBarycenter, double fleetAcceleration_mps2, TIDateTime earliestArrivalTime)
		{
			if (earliestArrivalTime == null)
			{
				earliestArrivalTime = TITimeState.Now();
			}
			double? num;
			if (destinationValue is TIOrbitState)
			{
				num = null;
			}
			else
			{
				num = new double?(destinationValue.common_M_rad(commonBarycenter, earliestArrivalTime));
			}
			TIDateTime tidateTime = earliestArrivalTime;
			IMobileAsset mobileAsset = originValue as IMobileAsset;
			if (!MasterTransferPlanner.DoWeKnowThatFleetIsTransfering(destinationValue as TISpaceFleetState, (mobileAsset != null) ? mobileAsset.faction : null))
			{
				tidateTime = TITimeState.Now();
			}
			OrbitalElementsState orbitalElementsState;
			TINaturalSpaceObjectState tinaturalSpaceObjectState;
			bool flag;
			destinationValue.getOrbitalElementsState(tidateTime, out orbitalElementsState, out tinaturalSpaceObjectState, out flag);
			if (tinaturalSpaceObjectState != commonBarycenter)
			{
				if (tinaturalSpaceObjectState.barycenter == commonBarycenter)
				{
					orbitalElementsState = new OrbitalElementsState(tinaturalSpaceObjectState);
				}
				else
				{
					TINaturalSpaceObjectState barycenter = tinaturalSpaceObjectState.barycenter;
					if (((barycenter != null) ? barycenter.barycenter : null) == commonBarycenter)
					{
						orbitalElementsState = new OrbitalElementsState(tinaturalSpaceObjectState.barycenter);
					}
					else
					{
						Log.Error("commonBarycenter is not common to destination barycenter.", Array.Empty<object>());
					}
				}
			}
			this.Solve(launchTime, originValue, orbitalElementsState, num, commonBarycenter, fleetAcceleration_mps2, earliestArrivalTime);
		}

		// Token: 0x06003DD3 RID: 15827 RVA: 0x0018C880 File Offset: 0x0018AA80
		public void Solve(TIDateTime launchTime, ITransferTarget originValue, OrbitalElementsState destinationOrbit, double? destinationMeanAnomalyAtEarliestArrivalTime_rad, TINaturalSpaceObjectState commonBarycenter, double fleetAcceleration_mps2, TIDateTime earliestArrivalTime)
		{
			if (destinationOrbit.eccentricity >= 1.0 || destinationOrbit.semiMajorAxis_m <= 0.0)
			{
				Log.Error("Microthrust spiral destination is hyperbolic -- this cannot be solved.", Array.Empty<object>());
			}
			this.launchTime = launchTime;
			this.initialOrbit_m = originValue.common_a_m(commonBarycenter);
			this.initialInclination_rad = originValue.common_i_rad(commonBarycenter);
			this.initialVelocity_mps = Mathd.Sqrt(commonBarycenter.mu / this.initialOrbit_m);
			this.destinationOrbit_m = destinationOrbit.semiMajorAxis_m;
			this.destinationInclination_rad = destinationOrbit.inclination_Rad;
			double num = Mathd.Sqrt(commonBarycenter.mu / this.destinationOrbit_m);
			double num2 = num - this.initialVelocity_mps;
			double num3 = Mathd.Abs(this.destinationInclination_rad - this.initialInclination_rad);
			if (this.destinationOrbit_m > this.initialOrbit_m)
			{
				this.ascending = true;
				base.decel_DV_mps = Mathd.Abs(num2) + 2.0 * num * Mathd.Sin(num3 / 2.0);
				this.decelDuration_s = base.decel_DV_mps / fleetAcceleration_mps2;
				this.transitDuration_s = this.decelDuration_s;
				base.DV_mps = base.decel_DV_mps;
			}
			else
			{
				this.ascending = false;
				base.boost_DV_mps = Mathd.Abs(num2) + 2.0 * this.initialVelocity_mps * Mathd.Sin(num3 / 2.0);
				this.boostDuration_s = base.boost_DV_mps / fleetAcceleration_mps2;
				this.transitDuration_s = this.boostDuration_s;
				base.DV_mps = base.boost_DV_mps;
			}
			if (destinationMeanAnomalyAtEarliestArrivalTime_rad == null)
			{
				return;
			}
			double num4 = destinationMeanAnomalyAtEarliestArrivalTime_rad.Value;
			double num5 = Mathd.Sqrt(commonBarycenter.mu / (this.initialOrbit_m * this.initialOrbit_m * this.initialOrbit_m));
			double num6 = Mathd.Sqrt(commonBarycenter.mu / (this.destinationOrbit_m * this.destinationOrbit_m * this.destinationOrbit_m));
			TIDateTime tidateTime = launchTime;
			launchTime = new TIDateTime(earliestArrivalTime, -this.transitDuration_s);
			if (launchTime < tidateTime)
			{
				launchTime = tidateTime;
				TIDateTime tidateTime2 = earliestArrivalTime;
				earliestArrivalTime = new TIDateTime(launchTime, this.transitDuration_s);
				num4 += num6 * earliestArrivalTime.DifferenceInSeconds(tidateTime2);
			}
			num4 = Mathd.ClampRadiansTwoPI(num4);
			double num7 = Mathd.ClampRadiansTwoPI(originValue.common_M_rad(commonBarycenter, launchTime));
			double num8 = destinationOrbit.longAscendingNode_Rad - originValue.common_Ω_rad(commonBarycenter) + destinationOrbit.argPeriapsis_Rad - originValue.common_ω_rad(commonBarycenter);
			MicrothrustSphere microthrustSphere = new MicrothrustSphere(fleetAcceleration_mps2, commonBarycenter.mu, commonBarycenter.sphereOfInfluence_m);
			double num9 = microthrustSphere.GetAnomalyDelta_Rad(num) - microthrustSphere.GetAnomalyDelta_Rad(this.initialVelocity_mps);
			double num10 = Mathd.ClampRadiansTwoPI(num7 + num8 + num9);
			double num11 = Mathd.ClampRadiansTwoPI(num4 - num10);
			double num12 = num6 - num5;
			if (num12 < 0.0)
			{
				num11 -= 6.283185307179586;
			}
			double num13 = num11 / num12;
			if (double.IsNaN(num13) || double.IsInfinity(num13) || num13 > 31556924.0)
			{
				Log.Error("We're using a pure microthrust spiral to reach an asset and the synodic period is so long that we can't synch with its mean anomaly.", Array.Empty<object>());
				return;
			}
			this.launchTime = new TIDateTime(launchTime, num13);
		}
	}
}
