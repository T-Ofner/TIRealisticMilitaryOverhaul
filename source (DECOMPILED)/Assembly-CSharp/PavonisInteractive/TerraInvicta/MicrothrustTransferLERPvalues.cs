using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000790 RID: 1936
	public class MicrothrustTransferLERPvalues
	{
		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06003E00 RID: 15872 RVA: 0x0019163A File Offset: 0x0018F83A
		// (set) Token: 0x06003E01 RID: 15873 RVA: 0x00191642 File Offset: 0x0018F842
		public double eccentricity
		{
			get
			{
				return this._eccentricity;
			}
			set
			{
				if (value >= 1.0)
				{
					Debug.LogError("Attempted to create a hyperbolic microthrust.  Forcing to circular to avoid crashes.");
					this._eccentricity = 0.0;
					return;
				}
				this._eccentricity = value;
			}
		}

		// Token: 0x06003E02 RID: 15874 RVA: 0x00191674 File Offset: 0x0018F874
		public MicrothrustTransferLERPvalues(double radius_m, double meanAnomaly_Rad, double eccentricity, double ascendingNode_Rad, double inclination_Rad, double argPeriapsis_Rad, double meanAnomalyCorrection_Rad, double radiusCorrection_m, double meanAnomalySpeedCorrection_RadPerSec)
		{
			if (eccentricity < 0.0 || eccentricity >= 1.0)
			{
				Log.Warn("Attempting to make hyperbolic microthrust spiral (LERPed).  Forcing circular.", Array.Empty<object>());
				eccentricity = 0.0;
				radius_m = Mathd.Abs(radius_m);
			}
			if (radius_m <= 0.0)
			{
				Log.Warn("Attempted to create a MicrothrustTransferLerp with a negative radius.  Forcing positive.", Array.Empty<object>());
				radius_m = Mathd.Max(Mathd.Abs(radius_m), 1000.0);
			}
			if (radius_m + radiusCorrection_m <= 0.0)
			{
				Log.Warn("Attempted to create a MicrothrustTransferLERP with negative radius after correction.  Discarding radius correction.", Array.Empty<object>());
				radiusCorrection_m = 0.0;
			}
			this.radius_m = radius_m;
			this.meanAnomaly_Rad = meanAnomaly_Rad;
			this.eccentricity = eccentricity;
			this.ascendingNode_Rad = ascendingNode_Rad;
			this.inclination_Rad = inclination_Rad;
			this.argPeriapsis_Rad = argPeriapsis_Rad;
			this.meanAnomalyCorrection_Rad = meanAnomalyCorrection_Rad;
			this.radiusCorrection_m = radiusCorrection_m;
			this.meanAnomalySpeedCorrection_RadPerSec = meanAnomalySpeedCorrection_RadPerSec;
		}

		// Token: 0x06003E03 RID: 15875 RVA: 0x00191760 File Offset: 0x0018F960
		public MicrothrustTransferLERPvalues Clone()
		{
			return (MicrothrustTransferLERPvalues)base.MemberwiseClone();
		}

		// Token: 0x0400265B RID: 9819
		public double radius_m;

		// Token: 0x0400265C RID: 9820
		public double meanAnomaly_Rad;

		// Token: 0x0400265D RID: 9821
		private double _eccentricity;

		// Token: 0x0400265E RID: 9822
		public double ascendingNode_Rad;

		// Token: 0x0400265F RID: 9823
		public double inclination_Rad;

		// Token: 0x04002660 RID: 9824
		public double argPeriapsis_Rad;

		// Token: 0x04002661 RID: 9825
		public double meanAnomalyCorrection_Rad;

		// Token: 0x04002662 RID: 9826
		public double radiusCorrection_m;

		// Token: 0x04002663 RID: 9827
		public double meanAnomalySpeedCorrection_RadPerSec;
	}
}
