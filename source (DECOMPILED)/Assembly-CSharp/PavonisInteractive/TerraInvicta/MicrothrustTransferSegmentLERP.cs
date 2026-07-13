using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000791 RID: 1937
	public class MicrothrustTransferSegmentLERP : IPatchedTransferSegment
	{
		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06003E04 RID: 15876 RVA: 0x0019176D File Offset: 0x0018F96D
		// (set) Token: 0x06003E05 RID: 15877 RVA: 0x00191775 File Offset: 0x0018F975
		public TIDateTime startTime { get; set; }

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06003E06 RID: 15878 RVA: 0x0019177E File Offset: 0x0018F97E
		// (set) Token: 0x06003E07 RID: 15879 RVA: 0x00191786 File Offset: 0x0018F986
		public TIDateTime endTime { get; set; }

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06003E08 RID: 15880 RVA: 0x0019178F File Offset: 0x0018F98F
		// (set) Token: 0x06003E09 RID: 15881 RVA: 0x00191797 File Offset: 0x0018F997
		public TINaturalSpaceObjectState barycenter { get; set; }

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06003E0A RID: 15882 RVA: 0x001917A0 File Offset: 0x0018F9A0
		public double DV_mps
		{
			get
			{
				if (this.effectiveFleetAcceleration_mps2 == 0.0)
				{
					return Mathd.Abs(Mathd.Sqrt(this.barycenter.mu / this.start.radius_m) - Mathd.Sqrt(this.barycenter.mu / this.end.radius_m));
				}
				return this.endTime.DifferenceInSeconds(this.startTime) * this.trueFleetAcceleration_mps2;
			}
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06003E0B RID: 15883 RVA: 0x00191815 File Offset: 0x0018FA15
		public double anomalyDelta_Rad
		{
			get
			{
				return this.end.meanAnomaly_Rad - this.start.meanAnomaly_Rad;
			}
		}

		// Token: 0x06003E0C RID: 15884 RVA: 0x00191830 File Offset: 0x0018FA30
		public MicrothrustTransferSegmentLERP Copy()
		{
			return new MicrothrustTransferSegmentLERP
			{
				startTime = new TIDateTime(this.startTime),
				endTime = new TIDateTime(this.endTime),
				barycenter = this.barycenter,
				start = this.start.Clone(),
				end = this.end.Clone(),
				effectiveFleetAcceleration_mps2 = this.effectiveFleetAcceleration_mps2,
				trueFleetAcceleration_mps2 = this.trueFleetAcceleration_mps2
			};
		}

		// Token: 0x04002667 RID: 9831
		public MicrothrustTransferLERPvalues start;

		// Token: 0x04002668 RID: 9832
		public MicrothrustTransferLERPvalues end;

		// Token: 0x04002669 RID: 9833
		public double effectiveFleetAcceleration_mps2;

		// Token: 0x0400266A RID: 9834
		public double trueFleetAcceleration_mps2;
	}
}
