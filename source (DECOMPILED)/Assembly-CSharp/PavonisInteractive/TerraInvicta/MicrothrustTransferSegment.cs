using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200078F RID: 1935
	public class MicrothrustTransferSegment : IPatchedTransferSegment
	{
		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06003DF7 RID: 15863 RVA: 0x001915BA File Offset: 0x0018F7BA
		// (set) Token: 0x06003DF8 RID: 15864 RVA: 0x001915C2 File Offset: 0x0018F7C2
		public TIDateTime startTime { get; set; }

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06003DF9 RID: 15865 RVA: 0x001915CB File Offset: 0x0018F7CB
		// (set) Token: 0x06003DFA RID: 15866 RVA: 0x001915D3 File Offset: 0x0018F7D3
		public TIDateTime endTime { get; set; }

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06003DFB RID: 15867 RVA: 0x001915DC File Offset: 0x0018F7DC
		// (set) Token: 0x06003DFC RID: 15868 RVA: 0x001915E4 File Offset: 0x0018F7E4
		public TINaturalSpaceObjectState barycenter { get; set; }

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06003DFD RID: 15869 RVA: 0x001915ED File Offset: 0x0018F7ED
		public double endAnomaly
		{
			get
			{
				return this.startAnomaly_Rad + this.anomalyDelta_Rad;
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06003DFE RID: 15870 RVA: 0x001915FC File Offset: 0x0018F7FC
		public double DV_mps
		{
			get
			{
				return Mathd.Abs(Mathd.Sqrt(this.barycenter.mu / this.startRadius_m) - Mathd.Sqrt(this.barycenter.mu / this.endRadius_m));
			}
		}

		// Token: 0x04002653 RID: 9811
		public double startAnomaly_Rad;

		// Token: 0x04002654 RID: 9812
		public double anomalyDelta_Rad;

		// Token: 0x04002655 RID: 9813
		public double startRadius_m;

		// Token: 0x04002656 RID: 9814
		public double endRadius_m;

		// Token: 0x04002657 RID: 9815
		public double eccentricity;

		// Token: 0x04002658 RID: 9816
		public double ascendingNode_rad;

		// Token: 0x04002659 RID: 9817
		public double inclination_rad;

		// Token: 0x0400265A RID: 9818
		public double argP_rad;
	}
}
