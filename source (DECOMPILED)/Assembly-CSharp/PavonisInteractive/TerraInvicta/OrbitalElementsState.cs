using System;
using PavonisInteractive.TerraInvicta.Systems;
using PavonisInteractive.TerraInvicta.TIVirtualFleetState;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007E7 RID: 2023
	public struct OrbitalElementsState
	{
		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x0600488D RID: 18573 RVA: 0x001DC574 File Offset: 0x001DA774
		public Vector3d normalVector
		{
			get
			{
				return this.GetOrbitNormalVector();
			}
		}

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x0600488E RID: 18574 RVA: 0x001DC57C File Offset: 0x001DA77C
		public Vector3d ascendingNodeVector
		{
			get
			{
				return this.AscendingNodeDirection();
			}
		}

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x0600488F RID: 18575 RVA: 0x001DC584 File Offset: 0x001DA784
		public Vector3d periapsisVector
		{
			get
			{
				return this.PeriapsisPosition();
			}
		}

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06004890 RID: 18576 RVA: 0x001DC58C File Offset: 0x001DA78C
		public Vector3d eccentricVector
		{
			get
			{
				return this.periapsisVector.normalized * this.eccentricity;
			}
		}

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x06004891 RID: 18577 RVA: 0x001DC5B2 File Offset: 0x001DA7B2
		public double periapsis_m
		{
			get
			{
				return this.semiMajorAxis_m * (1.0 - this.eccentricity);
			}
		}

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x06004892 RID: 18578 RVA: 0x001DC5CB File Offset: 0x001DA7CB
		public double apoapsis_m
		{
			get
			{
				return this.semiMajorAxis_m * (1.0 + this.eccentricity);
			}
		}

		// Token: 0x06004893 RID: 18579 RVA: 0x001DC5E4 File Offset: 0x001DA7E4
		public OrbitalElementsState(double longAscendingNode_Rad, double argPeriapsis_Rad, double inclination_Rad, double semiMajorAxis_m, double ecc, double meanAnomalyAtEpoch_Rad, DateTime epoch)
		{
			this = default(OrbitalElementsState);
			this.longAscendingNode_Rad = longAscendingNode_Rad;
			this.argPeriapsis_Rad = argPeriapsis_Rad;
			this.inclination_Rad = inclination_Rad;
			this.semiMajorAxis_m = semiMajorAxis_m;
			this.eccentricity = ecc;
			this.meanAnomalyAtEpoch_Rad = meanAnomalyAtEpoch_Rad;
			this.epoch = epoch;
		}

		// Token: 0x06004894 RID: 18580 RVA: 0x001DC622 File Offset: 0x001DA822
		public OrbitalElementsState(double longAscendingNode_Rad, double argPeriapsis_Rad, double inclination_Rad, double semiMajorAxis_m, double ecc, double meanAnomalyAtEpoch_Rad, TIDateTime epoch)
		{
			this = new OrbitalElementsState(longAscendingNode_Rad, argPeriapsis_Rad, inclination_Rad, semiMajorAxis_m, ecc, meanAnomalyAtEpoch_Rad, epoch.ExportTime());
		}

		// Token: 0x06004895 RID: 18581 RVA: 0x001DC63A File Offset: 0x001DA83A
		public OrbitalElementsState(OrbitalElementsState orbit)
		{
			this = new OrbitalElementsState(orbit.longAscendingNode_Rad, orbit.argPeriapsis_Rad, orbit.inclination_Rad, orbit.semiMajorAxis_m, orbit.eccentricity, orbit.meanAnomalyAtEpoch_Rad, orbit.epoch);
		}

		// Token: 0x06004896 RID: 18582 RVA: 0x001DC66C File Offset: 0x001DA86C
		public OrbitalElementsState(OrbitalElementsState orbit, double meanAnomalyAtEpoch_Rad, TIDateTime epoch)
		{
			this = new OrbitalElementsState(orbit);
			this.meanAnomalyAtEpoch_Rad = meanAnomalyAtEpoch_Rad;
			this.epoch = epoch.ExportTime();
		}

		// Token: 0x06004897 RID: 18583 RVA: 0x001DC688 File Offset: 0x001DA888
		public OrbitalElementsState(Orbit orbit)
		{
			this = new OrbitalElementsState(orbit.LongitudeAscendingNode_Rad, orbit.ArgumentPeriapsis_Rad, orbit.Inclination_Rad, orbit.SemimajorAxis_m, orbit.Eccentricity, orbit.MeanAnomalyAtEpoch_Rad, orbit.Epoch);
		}

		// Token: 0x06004898 RID: 18584 RVA: 0x001DC6BA File Offset: 0x001DA8BA
		public OrbitalElementsState(ITransferTarget target, double meanAnomalyAtEpoch_Rad, TIDateTime epoch)
		{
			this = new OrbitalElementsState(target.Ω_rad(), target.ω_rad(), target.i_rad(), target.a_m(), target.e(), meanAnomalyAtEpoch_Rad, epoch);
		}

		// Token: 0x06004899 RID: 18585 RVA: 0x001DC6E2 File Offset: 0x001DA8E2
		public OrbitalElementsState(TIOrbitState orbit, double meanAnomalyAtEpoch_Rad, DateTime epoch)
		{
			this = new OrbitalElementsState(orbit.longitudeAscendingNode_Rad, orbit.argPeriapsis_Rad, orbit.inclination_Rad, orbit.semiMajorAxis_m, orbit.eccentricity, meanAnomalyAtEpoch_Rad, epoch);
		}

		// Token: 0x0600489A RID: 18586 RVA: 0x001DC70A File Offset: 0x001DA90A
		public OrbitalElementsState(TISpaceObjectState spaceObject)
		{
			this = new OrbitalElementsState(spaceObject.longAscendingNode_Rad, spaceObject.argPeriapsis_Rad, spaceObject.inclination_Rad, spaceObject.semiMajorAxis_m, spaceObject.ecc, spaceObject.meanAnomalyAtEpoch_Rad, spaceObject.epoch_DateTime.ExportTime());
		}

		// Token: 0x0600489B RID: 18587 RVA: 0x001DC741 File Offset: 0x001DA941
		public OrbitalElementsState(TISpaceFleetState fleet)
		{
			this = new OrbitalElementsState(fleet);
		}

		// Token: 0x0600489C RID: 18588 RVA: 0x001DC74C File Offset: 0x001DA94C
		public OrbitalElementsState(IMobileAsset fleet)
		{
			this = new OrbitalElementsState(fleet.Ω_rad(), fleet.ω_rad(), fleet.i_rad(), fleet.a_m(), fleet.e(), fleet.M0_rad(), new TIDateTime().SetTime(fleet.common_t0_jy(fleet.barycenter())));
		}

		// Token: 0x0600489D RID: 18589 RVA: 0x001DC79C File Offset: 0x001DA99C
		public double MeanAnomalyAtTime_Rad(DateTime time, double barycenterMass_kg)
		{
			double totalSeconds = (time - this.epoch).TotalSeconds;
			if (this.eccentricity < 1.0)
			{
				return Mathd.Normalize_Rad(this.meanAnomalyAtEpoch_Rad + 6.283185307179586 * (totalSeconds / this.OrbitalPeriod(barycenterMass_kg)));
			}
			double num = 6.67384E-11 * barycenterMass_kg;
			return totalSeconds * Mathd.Sqrt(num / (-this.semiMajorAxis_m * this.semiMajorAxis_m * this.semiMajorAxis_m));
		}

		// Token: 0x0600489E RID: 18590 RVA: 0x001DC819 File Offset: 0x001DAA19
		public double MeanLongitudeAtTime_Rad(DateTime time, double barycenterMass_kg)
		{
			return this.longAscendingNode_Rad + this.argPeriapsis_Rad + this.MeanAnomalyAtTime_Rad(time, barycenterMass_kg);
		}

		// Token: 0x0600489F RID: 18591 RVA: 0x001DC834 File Offset: 0x001DAA34
		public double TrueAnomalyAtTime_Rad(DateTime time, double barycenterMass_kg)
		{
			double num = this.MeanAnomalyAtTime_Rad(time, barycenterMass_kg);
			double num3;
			int num4;
			double num6;
			if (this.eccentricity < 1.0)
			{
				double num2 = Mathd.Min(this.eccentricity, 0.9);
				num3 = num;
				num4 = 0;
				double num5;
				do
				{
					num5 = num3;
					num3 = num5 - (num5 - this.eccentricity * Mathd.Sin(num5) - num) / (1.0 - num2 * Mathd.Cos(num5));
				}
				while (Mathd.Abs(num3 - num5) >= 1E-06 && num4++ < 1000);
				num6 = 2.0 * Mathd.Atan2(Mathd.Sqrt(1.0 + this.eccentricity) * Mathd.Sin(num3 / 2.0), Mathd.Sqrt(1.0 - this.eccentricity) * Mathd.Cos(num3 / 2.0));
				return Mathd.Normalize_Rad(num6);
			}
			if (num > 10.0)
			{
				num3 = Mathd.Log(num / this.eccentricity);
			}
			else if (num < -10.0)
			{
				num3 = -Mathd.Log(-num / this.eccentricity);
			}
			else
			{
				num3 = num;
			}
			num4 = 0;
			double num7;
			do
			{
				num7 = num3;
				num3 = num7 - (this.eccentricity * Mathd.Sinh(num7) - num7 - num) / (this.eccentricity * Mathd.Cosh(num7) - 1.0);
			}
			while (Mathd.Abs(num3 - num7) >= 1E-06 && num4++ < 1000);
			num6 = Mathd.Acos((Mathd.Cosh(num3) - this.eccentricity) / (1.0 - this.eccentricity * Mathd.Cosh(num3)));
			if (num3 == 0.0)
			{
				num6 = 0.0;
			}
			if (num3 < 0.0)
			{
				num6 = -num6;
			}
			return num6;
		}

		// Token: 0x060048A0 RID: 18592 RVA: 0x001DCA10 File Offset: 0x001DAC10
		public DateTime NextTimeAtMeanAnomaly(double meanAnomaly_rad, DateTime earliestTime, double barycenterMass_kg)
		{
			if (this.semiMajorAxis_m == 0.0)
			{
				Log.Error("NextTimeAtMeanAnomaly: semi major axis was " + this.semiMajorAxis_m.ToString() + " meters", Array.Empty<object>());
			}
			if (double.IsInfinity(barycenterMass_kg) || double.IsNaN(barycenterMass_kg))
			{
				Log.Error("NextTimeAtMeanAnomaly: barycenter mass was " + barycenterMass_kg.ToString() + " kg", Array.Empty<object>());
				barycenterMass_kg = 1.891E+30;
			}
			if (double.IsInfinity(meanAnomaly_rad) || double.IsNaN(meanAnomaly_rad))
			{
				Log.Error("NextTimeAtMeanAnomaly: target mean anomaly was " + meanAnomaly_rad.ToString() + " radians", Array.Empty<object>());
				meanAnomaly_rad = 0.0;
			}
			double totalSeconds = (earliestTime - this.epoch).TotalSeconds;
			if (this.eccentricity < 1.0)
			{
				double num = Mathd.Clamp(this.OrbitalPeriod(barycenterMass_kg), 1.0, 315569240.0);
				int num2 = Mathd.FloorToInt(totalSeconds / num);
				double num3 = Mathd.ClampRadiansTwoPI(meanAnomaly_rad - this.meanAnomalyAtEpoch_Rad) * num / 6.283185307179586;
				DateTime dateTime = this.epoch.AddSeconds((double)num2 * num + num3);
				if (dateTime < earliestTime)
				{
					dateTime = dateTime.AddSeconds(num);
				}
				return dateTime;
			}
			return this.TimeAtMeanAnomaly_Hyperbola(meanAnomaly_rad, barycenterMass_kg);
		}

		// Token: 0x060048A1 RID: 18593 RVA: 0x001DCB64 File Offset: 0x001DAD64
		public DateTime PreviousTimeAtMeanAnomaly(double meanAnomaly_rad, DateTime latestTime, double barycenterMass_kg)
		{
			if (this.eccentricity < 1.0)
			{
				return this.NextTimeAtMeanAnomaly(meanAnomaly_rad, latestTime, barycenterMass_kg).AddSeconds(-this.OrbitalPeriod(barycenterMass_kg));
			}
			return this.TimeAtMeanAnomaly_Hyperbola(meanAnomaly_rad, barycenterMass_kg);
		}

		// Token: 0x060048A2 RID: 18594 RVA: 0x001DCBA4 File Offset: 0x001DADA4
		private DateTime TimeAtMeanAnomaly_Hyperbola(double meanAnomaly_rad, double barycenterMass_kg)
		{
			if (this.semiMajorAxis_m >= 0.0)
			{
				Log.Error("TimeAtMeanAnomaly_Hyperbola: semi-major axis was positive: " + this.semiMajorAxis_m.ToString(), Array.Empty<object>());
				this.semiMajorAxis_m = -this.semiMajorAxis_m;
			}
			double num = 6.67384E-11 * barycenterMass_kg;
			double num2 = Mathd.Sqrt(-this.semiMajorAxis_m * this.semiMajorAxis_m * this.semiMajorAxis_m / num);
			double num3 = this.meanAnomalyAtEpoch_Rad * num2;
			if (num3 > 200000000000.0 || num3 < -200000000000.0 || double.IsNaN(num3))
			{
				Log.Error("TimeAtMeanAnomaly_Hyperbola: time since epoch was more than 6 thousand years: " + num3.ToString() + " seconds.", Array.Empty<object>());
				if (num3 < 0.0)
				{
					num3 = -200000000000.0;
				}
				else
				{
					num3 = 200000000000.0;
				}
			}
			DateTime dateTime = this.epoch.AddSeconds(-num3);
			double num4 = meanAnomaly_rad * num2;
			if (num4 > 200000000000.0 || num4 < -200000000000.0 || double.IsNaN(num4))
			{
				Log.Error("TimeAtMeanAnomaly_Hyperbola: time since periapsis was more than 6 thousand years: " + num4.ToString() + " seconds.", Array.Empty<object>());
				if (num4 < 0.0)
				{
					num4 = -200000000000.0;
				}
				else
				{
					num4 = 200000000000.0;
				}
			}
			return dateTime.AddSeconds(num4);
		}

		// Token: 0x060048A3 RID: 18595 RVA: 0x001DCD08 File Offset: 0x001DAF08
		public CartesianState ToCartesianStateAtTime(DateTime time, double barycenterMass_kg)
		{
			double num = this.semiMajorAxis_m;
			double num2 = this.eccentricity;
			double num3 = this.meanAnomalyAtEpoch_Rad;
			Vector3d zero = Vector3d.zero;
			Vector3d zero2 = Vector3d.zero;
			double totalSeconds = (time - this.epoch).TotalSeconds;
			if (num2 < 1.0)
			{
				num3 += 6.283185307179586 * (totalSeconds / this.OrbitalPeriod(barycenterMass_kg));
				num3 = Mathd.Normalize_Rad(num3);
			}
			else
			{
				double num4 = Mathd.Sqrt(6.67384E-11 * barycenterMass_kg / Mathd.Pow(-num, 3.0));
				num3 += num4 * totalSeconds;
			}
			return this.ToCartesianStateAtMeanAnomaly(num3, barycenterMass_kg);
		}

		// Token: 0x060048A4 RID: 18596 RVA: 0x001DCDA8 File Offset: 0x001DAFA8
		public CartesianState ToCartesianStateAtMeanAnomaly(double meanAnomaly_Rad, double barycenterMass_kg)
		{
			double num = this.longAscendingNode_Rad;
			double num2 = this.argPeriapsis_Rad;
			double num3 = this.inclination_Rad;
			double num4 = this.semiMajorAxis_m;
			double num5 = this.eccentricity;
			Vector3d vector3d = Vector3d.zero;
			Vector3d vector3d2 = Vector3d.zero;
			if (num5 < 1.0)
			{
				double num6 = this.GetEccentricAnomalyFromMeanAnomaly(meanAnomaly_Rad);
				double num7 = this.GetTrueAnomalyFromEccentricAnomaly(num6);
				double num8 = num4 * (1.0 - Mathd.Pow(num5, 2.0)) / (1.0 + num5 * Mathd.Cos(num7));
				double num9 = num7 + num2;
				num9 = Mathd.Normalize_Rad(num9);
				Vector3d vector3d3;
				Vector3d vector3d4;
				this.AnglesToCartesianState(num, num9, num3, out vector3d3, out vector3d4);
				vector3d = vector3d3 * num8;
				if (barycenterMass_kg != 0.0)
				{
					double num10 = Mathd.Atan(num5 * Mathd.Sin(num7) / (1.0 + num5 * Mathd.Cos(num7)));
					Vector3d vector3d5 = vector3d4 * Mathd.Cos(num10) + Vector3d.Scale(vector3d3 * Mathd.Sin(num10), new Vector3d(-1.0, -1.0, 1.0));
					double num11 = Mathd.Sqrt(6.67384E-11 * barycenterMass_kg * (2.0 / vector3d.magnitude - 1.0 / num4));
					vector3d2 = Vector3d.Scale(vector3d5 * num11, new Vector3d(-1.0, -1.0, 1.0));
				}
			}
			else
			{
				double num6 = this.GetEccentricAnomalyFromMeanAnomaly(meanAnomaly_Rad);
				double num7 = this.GetTrueAnomalyFromEccentricAnomaly(num6);
				double num8 = num4 * (1.0 - num5 * num5) / (1.0 + num5 * Mathd.Cos(num7));
				double num9 = num7 + num2;
				num9 = Mathd.Normalize_Rad(num9);
				Vector3d vector3d6;
				Vector3d vector3d7;
				this.AnglesToCartesianState(num, num9, num3, out vector3d6, out vector3d7);
				vector3d = vector3d6 * num8;
				if (barycenterMass_kg != 0.0)
				{
					double num12 = Mathd.Atan(num5 * Mathd.Sin(num7) / (1.0 + num5 * Mathd.Cos(num7)));
					Vector3d vector3d8 = vector3d7 * Mathd.Cos(num12) + Vector3d.Scale(vector3d6 * Mathd.Sin(num12), new Vector3d(-1.0, -1.0, 1.0));
					double num13 = Mathd.Sqrt(6.67384E-11 * barycenterMass_kg * (2.0 / vector3d.magnitude - 1.0 / num4));
					vector3d2 = Vector3d.Scale(vector3d8 * num13, new Vector3d(-1.0, -1.0, 1.0));
				}
			}
			return new CartesianState(vector3d, vector3d2);
		}

		// Token: 0x060048A5 RID: 18597 RVA: 0x001DD07C File Offset: 0x001DB27C
		public double GetTrueAnomalyFromEccentricAnomaly(double eccentricAnomaly_Rad)
		{
			if (eccentricAnomaly_Rad == 0.0)
			{
				return 0.0;
			}
			double num;
			if (this.eccentricity < 1.0)
			{
				num = 2.0 * Mathd.Atan2(Mathd.Sqrt(1.0 + this.eccentricity) * Mathd.Sin(eccentricAnomaly_Rad / 2.0), Mathd.Sqrt(1.0 - this.eccentricity) * Mathd.Cos(eccentricAnomaly_Rad / 2.0));
				return Mathd.ClampRadiansTwoPI(num);
			}
			num = Mathd.Acos((Mathd.Cosh(eccentricAnomaly_Rad) - this.eccentricity) / (1.0 - this.eccentricity * Mathd.Cosh(eccentricAnomaly_Rad)));
			if (eccentricAnomaly_Rad < 0.0)
			{
				num = -num;
			}
			return num;
		}

		// Token: 0x060048A6 RID: 18598 RVA: 0x001DD150 File Offset: 0x001DB350
		public double GetEccentricAnomalyFromTrueAnomaly(double trueAnomaly_Rad)
		{
			if (trueAnomaly_Rad == 0.0)
			{
				return 0.0;
			}
			if (this.eccentricity < 1.0)
			{
				return 2.0 * Mathd.Atan2(Mathd.Sqrt(1.0 - this.eccentricity) * Mathd.Sin(trueAnomaly_Rad / 2.0), Mathd.Sqrt(1.0 + this.eccentricity) * Mathd.Cos(trueAnomaly_Rad / 2.0));
			}
			double num = Mathd.ACosh((Mathd.Cos(trueAnomaly_Rad) - 1.0) / (this.eccentricity * (Mathd.Cos(trueAnomaly_Rad) - 1.0)));
			if (trueAnomaly_Rad < 0.0)
			{
				num = -num;
			}
			return num;
		}

		// Token: 0x060048A7 RID: 18599 RVA: 0x001DD220 File Offset: 0x001DB420
		public double GetEccentricAnomalyFromMeanAnomaly(double meanAnomaly_Rad)
		{
			double num2;
			if (this.eccentricity < 1.0)
			{
				double num = Mathd.Min(this.eccentricity, 0.9);
				num2 = meanAnomaly_Rad;
				int num3 = 0;
				do
				{
					double num4 = num2;
					num2 = num4 - (num4 - this.eccentricity * Mathd.Sin(num4) - meanAnomaly_Rad) / (1.0 - num * Mathd.Cos(num4));
					if (Mathd.Abs(num2 - num4) < 1E-06)
					{
						break;
					}
				}
				while (num3++ < 1000);
			}
			else
			{
				if (meanAnomaly_Rad > 10.0)
				{
					num2 = Mathd.Log(meanAnomaly_Rad / this.eccentricity);
				}
				else if (meanAnomaly_Rad < -10.0)
				{
					num2 = -Mathd.Log(-meanAnomaly_Rad / this.eccentricity);
				}
				else
				{
					num2 = meanAnomaly_Rad;
				}
				int num5 = 0;
				double num6;
				do
				{
					num6 = num2;
					num2 = num6 - (this.eccentricity * Mathd.Sinh(num6) - num6 - meanAnomaly_Rad) / (this.eccentricity * Mathd.Cosh(num6) - 1.0);
				}
				while (Mathd.Abs(num2 - num6) >= 1E-06 && num5++ < 1000);
			}
			return num2;
		}

		// Token: 0x060048A8 RID: 18600 RVA: 0x001DD339 File Offset: 0x001DB539
		public double OrbitalPeriod(double barycenterMass_kg)
		{
			return 6.283185307179586 * Mathd.Sqrt(this.semiMajorAxis_m * this.semiMajorAxis_m * this.semiMajorAxis_m / (6.67384E-11 * barycenterMass_kg));
		}

		// Token: 0x060048A9 RID: 18601 RVA: 0x001DD36C File Offset: 0x001DB56C
		private void AnglesToCartesianState(double omega, double u, double i, out Vector3d position, out Vector3d velocity)
		{
			double num = Mathd.Sin(u);
			double num2 = Mathd.Cos(u);
			double num3 = Mathd.Sin(i);
			double num4 = Mathd.Cos(i);
			double num5 = Mathd.Sin(omega);
			double num6 = Mathd.Cos(omega);
			double num7 = num * num4;
			double num8 = num6 * num2 - num5 * num7;
			double num9 = num5 * num2 + num6 * num7;
			double num10 = num * num3;
			position = new Vector3d(num8, num9, num10);
			double num11 = num2 * num4;
			double num12 = num6 * num + num5 * num11;
			double num13 = num5 * num - num6 * num11;
			double num14 = num2 * num3;
			velocity = new Vector3d(num12, num13, num14);
		}

		// Token: 0x060048AA RID: 18602 RVA: 0x001DD410 File Offset: 0x001DB610
		private Vector3d GetOrbitNormalVector()
		{
			Vector3d vector3d = this.AscendingNodeDirection();
			double num = Mathd.Cos(this.inclination_Rad);
			double num2 = Mathd.Sin(this.inclination_Rad);
			return new Vector3d(vector3d.y * num2, -vector3d.x * num2, num);
		}

		// Token: 0x060048AB RID: 18603 RVA: 0x001DD453 File Offset: 0x001DB653
		private Vector3d AscendingNodeDirection()
		{
			return new Vector3d(Mathd.Cos(this.longAscendingNode_Rad), Mathd.Sin(this.longAscendingNode_Rad), 0.0);
		}

		// Token: 0x060048AC RID: 18604 RVA: 0x001DD47C File Offset: 0x001DB67C
		private Vector3d PeriapsisPosition()
		{
			double num = this.semiMajorAxis_m - this.semiMajorAxis_m * this.eccentricity;
			return this.PeriapsisDirection() * num;
		}

		// Token: 0x060048AD RID: 18605 RVA: 0x001DD4AC File Offset: 0x001DB6AC
		public Vector3d PeriapsisDirection()
		{
			Vector3d vector3d = this.AscendingNodeDirection();
			Vector3d orbitNormalVector = this.GetOrbitNormalVector();
			return vector3d * Mathd.Cos(this.argPeriapsis_Rad) + Vector3d.Cross(orbitNormalVector, vector3d) * Mathd.Sin(this.argPeriapsis_Rad);
		}

		// Token: 0x060048AE RID: 18606 RVA: 0x001DD4F4 File Offset: 0x001DB6F4
		public ValueTuple<double, double>? GetMeanAnomalyWhenAtRadius(double radius_m, TINaturalSpaceObjectState barycenter)
		{
			if (this.eccentricity < 1.0)
			{
				if (this.periapsis_m > radius_m || this.apoapsis_m < radius_m)
				{
					return null;
				}
				if (this.periapsis_m == radius_m)
				{
					return new ValueTuple<double, double>?(new ValueTuple<double, double>(0.0, 0.0));
				}
				if (this.apoapsis_m == radius_m)
				{
					return new ValueTuple<double, double>?(new ValueTuple<double, double>(3.141592653589793, 3.141592653589793));
				}
				double num = Mathd.Acos((this.semiMajorAxis_m - this.semiMajorAxis_m * this.eccentricity * this.eccentricity - radius_m) / (this.eccentricity * radius_m));
				double num2 = 2.0 * Mathd.Atan(Mathd.Sqrt((1.0 - this.eccentricity) / (1.0 + this.eccentricity)) * Mathd.Tan(num / 2.0));
				double num3 = num2 - this.eccentricity * Mathd.Sin(num2);
				return new ValueTuple<double, double>?(new ValueTuple<double, double>(num3, -num3));
			}
			else
			{
				double num4 = Mathd.Acos(this.semiMajorAxis_m * (1.0 - this.eccentricity * this.eccentricity) / (this.eccentricity * radius_m) - 1.0 / this.eccentricity);
				if (double.IsNaN(num4))
				{
					return null;
				}
				double num5 = 2.0 * Mathd.Atanh(Mathd.Sqrt((this.eccentricity - 1.0) / (this.eccentricity + 1.0)) * Mathd.Tan(num4 / 2.0));
				double num6 = this.eccentricity * Mathd.Sinh(num5) - num5;
				return new ValueTuple<double, double>?(new ValueTuple<double, double>(num6, -num6));
			}
		}

		// Token: 0x060048AF RID: 18607 RVA: 0x001DD6C4 File Offset: 0x001DB8C4
		public bool Approximately(OrbitalElementsState b, double barycenterMass_kg = 0.0)
		{
			if (!Mathd.Approximately(this.semiMajorAxis_m, b.semiMajorAxis_m))
			{
				return false;
			}
			if (Mathd.Abs(this.eccentricity - b.eccentricity) > 1E-05)
			{
				return false;
			}
			if (!Mathd.Approximately(this.inclination_Rad, b.inclination_Rad))
			{
				return false;
			}
			if (!Mathd.Approximately(this.inclination_Rad, 0.0))
			{
				if (!Mathd.Approximately(this.longAscendingNode_Rad, b.longAscendingNode_Rad))
				{
					return false;
				}
				if (!Mathd.Approximately(this.eccentricity, 0.0) && !Mathd.Approximately(this.argPeriapsis_Rad, b.argPeriapsis_Rad))
				{
					return false;
				}
			}
			else if (this.eccentricity < 0.0 && !Mathd.Approximately(this.longAscendingNode_Rad, b.longAscendingNode_Rad))
			{
				return false;
			}
			return true;
		}

		// Token: 0x060048B0 RID: 18608 RVA: 0x001DD798 File Offset: 0x001DB998
		public double MeanAnomalyWhenClosestToVelocity_Rad(Vector3d localVelocity_mps)
		{
			if (this.eccentricity >= 1.0)
			{
				Log.Error("Cannot find mean anomaly when closest to velocity in hyperbolic case.  ecc = " + this.eccentricity.ToString(), Array.Empty<object>());
				return 0.0;
			}
			Vector3d normalVector = this.normalVector;
			Vector3d vector3d = this.PeriapsisDirection();
			Vector3d vector3d2 = Vector3d.Cross(normalVector, vector3d);
			double num = Vector3d.Dot(in localVelocity_mps, in vector3d);
			double num2 = Mathd.Atan2(Vector3d.Dot(in localVelocity_mps, in vector3d2) / Mathd.Sqrt(1.0 - this.eccentricity * this.eccentricity), num) - 1.5707963267948966;
			double meanAnomalyFromEccentricAnomaly = this.GetMeanAnomalyFromEccentricAnomaly(num2);
			if (double.IsNaN(meanAnomalyFromEccentricAnomaly) || double.IsInfinity(meanAnomalyFromEccentricAnomaly))
			{
				Log.Error(string.Concat(new string[]
				{
					"MeanAnomalyWhenClosestToVelocity_Rad: calculated mean anomaly was ",
					meanAnomalyFromEccentricAnomaly.ToString(),
					" radians\nlocalVelocity_mps = ",
					localVelocity_mps.ToString(),
					" m/s\nnormalDirection = ",
					normalVector.ToString(),
					"\nperiapsisDireciton = ",
					vector3d.ToString(),
					"\neccentricity = ",
					this.eccentricity.ToString()
				}), Array.Empty<object>());
				return 0.0;
			}
			return meanAnomalyFromEccentricAnomaly;
		}

		// Token: 0x060048B1 RID: 18609 RVA: 0x001DD8EC File Offset: 0x001DBAEC
		public double MeanAnomalyWhenClosestToPosition_Rad(Vector3d localPosition_m)
		{
			if (this.eccentricity >= 1.0)
			{
				Log.Error("Cannot find mean anomaly when closest to velocity in hyperbolic case.  ecc = " + this.eccentricity.ToString(), Array.Empty<object>());
				return 0.0;
			}
			Vector3d normalVector = this.normalVector;
			Vector3d vector3d = this.PeriapsisDirection();
			Vector3d vector3d2 = Vector3d.Cross(normalVector, vector3d);
			double num = Vector3d.Dot(in localPosition_m, in vector3d);
			double num2 = Mathd.Atan2(Vector3d.Dot(in localPosition_m, in vector3d2) / Mathd.Sqrt(1.0 - this.eccentricity * this.eccentricity), num);
			double meanAnomalyFromEccentricAnomaly = this.GetMeanAnomalyFromEccentricAnomaly(num2);
			if (double.IsNaN(meanAnomalyFromEccentricAnomaly) || double.IsInfinity(meanAnomalyFromEccentricAnomaly))
			{
				Log.Error(string.Concat(new string[]
				{
					"MeanAnomalyWhenClosestToPosition_Rad: calculated mean anomaly was ",
					meanAnomalyFromEccentricAnomaly.ToString(),
					" radians\nlocalPosition_mps = ",
					localPosition_m.ToString(),
					" m\nnormalDirection = ",
					normalVector.ToString(),
					"\nperiapsisDireciton = ",
					vector3d.ToString(),
					"\neccentricity = ",
					this.eccentricity.ToString()
				}), Array.Empty<object>());
				return 0.0;
			}
			return meanAnomalyFromEccentricAnomaly;
		}

		// Token: 0x060048B2 RID: 18610 RVA: 0x001DDA33 File Offset: 0x001DBC33
		public double GetMeanAnomalyFromEccentricAnomaly(double eccentricAnomaly_Rad)
		{
			return eccentricAnomaly_Rad - this.eccentricity * Mathd.Sin(eccentricAnomaly_Rad);
		}

		// Token: 0x04002A49 RID: 10825
		public DateTime epoch;

		// Token: 0x04002A4A RID: 10826
		public double longAscendingNode_Rad;

		// Token: 0x04002A4B RID: 10827
		public double argPeriapsis_Rad;

		// Token: 0x04002A4C RID: 10828
		public double inclination_Rad;

		// Token: 0x04002A4D RID: 10829
		public double semiMajorAxis_m;

		// Token: 0x04002A4E RID: 10830
		public double eccentricity;

		// Token: 0x04002A4F RID: 10831
		public double meanAnomalyAtEpoch_Rad;
	}
}
