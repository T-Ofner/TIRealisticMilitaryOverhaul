using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200078A RID: 1930
	public class MicrothrustSphere
	{
		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06003DB5 RID: 15797 RVA: 0x0018C58A File Offset: 0x0018A78A
		public double Radius_m { get; }

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06003DB6 RID: 15798 RVA: 0x0018C592 File Offset: 0x0018A792
		public double OrbitalVelocityAtSphere_mps { get; }

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06003DB7 RID: 15799 RVA: 0x0018C59A File Offset: 0x0018A79A
		public double Mu { get; }

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06003DB8 RID: 15800 RVA: 0x0018C5A2 File Offset: 0x0018A7A2
		public bool IsLimitedBySphereOfInfluence { get; }

		// Token: 0x06003DB9 RID: 15801 RVA: 0x0018C5AC File Offset: 0x0018A7AC
		public MicrothrustSphere(double fleetAcceleration_mps2, double mu, double sphereOfInfluence_m)
		{
			this.FleetAcceleration_mps2 = fleetAcceleration_mps2;
			this.Mu = mu;
			double num = Mathd.Sqrt(mu / (this.FleetAcceleration_mps2 * 2.0));
			this.IsLimitedBySphereOfInfluence = num > sphereOfInfluence_m;
			this.Radius_m = (this.IsLimitedBySphereOfInfluence ? sphereOfInfluence_m : num);
			this.OrbitalVelocityAtSphere_mps = Mathd.Sqrt(mu / this.Radius_m);
		}

		// Token: 0x06003DBA RID: 15802 RVA: 0x0018C614 File Offset: 0x0018A814
		public double GetDuration_s(double velocity_mps)
		{
			return Mathd.Max(velocity_mps - this.OrbitalVelocityAtSphere_mps, 0.0) / this.FleetAcceleration_mps2;
		}

		// Token: 0x06003DBB RID: 15803 RVA: 0x0018C634 File Offset: 0x0018A834
		public double GetAnomalyDelta_Rad(double velocity_mps)
		{
			if (velocity_mps < this.OrbitalVelocityAtSphere_mps)
			{
				return 0.0;
			}
			double num = Mathd.Abs(this.FourthPower(velocity_mps) - this.FourthPower(this.OrbitalVelocityAtSphere_mps)) / (4.0 * this.FleetAcceleration_mps2 * this.Mu);
			num %= 6.283185307179586;
			if (num < 0.0)
			{
				num += 6.283185307179586;
			}
			return num;
		}

		// Token: 0x06003DBC RID: 15804 RVA: 0x0018C6AB File Offset: 0x0018A8AB
		public double GetDeltaV_mps(double velocity_mps)
		{
			return Mathd.Abs(velocity_mps - this.OrbitalVelocityAtSphere_mps);
		}

		// Token: 0x06003DBD RID: 15805 RVA: 0x0018C6BA File Offset: 0x0018A8BA
		private double FourthPower(double x)
		{
			return x * x * x * x;
		}

		// Token: 0x0400263A RID: 9786
		public const double ACCELERATION_MULTIPLIER = 2.0;

		// Token: 0x0400263D RID: 9789
		public double FleetAcceleration_mps2;
	}
}
