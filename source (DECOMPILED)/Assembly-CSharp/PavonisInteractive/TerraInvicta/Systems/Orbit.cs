using System;
using Unity.Entities;
using UnityEngine;
using Vectrosity;

namespace PavonisInteractive.TerraInvicta.Systems
{
	// Token: 0x02000985 RID: 2437
	[Serializable]
	public struct Orbit : IComponentData
	{
		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x06005C58 RID: 23640 RVA: 0x002B8504 File Offset: 0x002B6704
		// (set) Token: 0x06005C59 RID: 23641 RVA: 0x002B8555 File Offset: 0x002B6755
		public DateTime PeriapsisEpoch
		{
			get
			{
				if (this._PeriapsisEpoch != null)
				{
					return this._PeriapsisEpoch.Value;
				}
				this._PeriapsisEpoch = new DateTime?(this.PrevPeriapsisTime(TITimeState.Now().ExportTime()));
				return this._PeriapsisEpoch.Value;
			}
			set
			{
				this._PeriapsisEpoch = new DateTime?(value);
			}
		}

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x06005C5A RID: 23642 RVA: 0x002B8563 File Offset: 0x002B6763
		public bool IsElliptical
		{
			get
			{
				return this.Eccentricity < 1.0;
			}
		}

		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x06005C5B RID: 23643 RVA: 0x002B8576 File Offset: 0x002B6776
		public bool IsHyperbolic
		{
			get
			{
				return this.Eccentricity >= 1.0;
			}
		}

		// Token: 0x04004193 RID: 16787
		public double Eccentricity;

		// Token: 0x04004194 RID: 16788
		public double SemimajorAxis_m;

		// Token: 0x04004195 RID: 16789
		public double Inclination_Rad;

		// Token: 0x04004196 RID: 16790
		public double LongitudeAscendingNode_Rad;

		// Token: 0x04004197 RID: 16791
		public double ArgumentPeriapsis_Rad;

		// Token: 0x04004198 RID: 16792
		public double MeanAnomalyAtEpoch_Rad;

		// Token: 0x04004199 RID: 16793
		public Vector3d PositionAtEpoch;

		// Token: 0x0400419A RID: 16794
		public Vector3d VelocityAtEpoch;

		// Token: 0x0400419B RID: 16795
		public DateTime Epoch;

		// Token: 0x0400419C RID: 16796
		public Entity Barycenter;

		// Token: 0x0400419D RID: 16797
		private DateTime? _PeriapsisEpoch;

		// Token: 0x0400419E RID: 16798
		public double Period;

		// Token: 0x0400419F RID: 16799
		public double MeanMotion;

		// Token: 0x040041A0 RID: 16800
		public Vector3d Apoapsis;

		// Token: 0x040041A1 RID: 16801
		public Vector3d Periapsis;

		// Token: 0x040041A2 RID: 16802
		public Vector3d Normal;

		// Token: 0x040041A3 RID: 16803
		public VectorLine OrbitTrail;

		// Token: 0x040041A4 RID: 16804
		public Vector3d[] WorldPoints;

		// Token: 0x040041A5 RID: 16805
		public Vector3[] ScaledPoints;

		// Token: 0x040041A6 RID: 16806
		public double[] TimeAtPoint_s;
	}
}
