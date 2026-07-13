using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000792 RID: 1938
	public class ImpulseTransferSegment : IPatchedTransferSegment
	{
		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06003E0E RID: 15886 RVA: 0x001918B2 File Offset: 0x0018FAB2
		public TIDateTime startTime
		{
			get
			{
				return this.lambert.launchTime;
			}
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06003E0F RID: 15887 RVA: 0x001918BF File Offset: 0x0018FABF
		public TIDateTime endTime
		{
			get
			{
				return this.lambert.arrivalTime;
			}
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06003E10 RID: 15888 RVA: 0x001918CC File Offset: 0x0018FACC
		// (set) Token: 0x06003E11 RID: 15889 RVA: 0x001918D4 File Offset: 0x0018FAD4
		public TINaturalSpaceObjectState barycenter { get; set; }

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06003E12 RID: 15890 RVA: 0x001918DD File Offset: 0x0018FADD
		public double DV_mps
		{
			get
			{
				return this.lambert.boost_DV_mps + this.lambert.decel_DV_mps;
			}
		}

		// Token: 0x0400266C RID: 9836
		public TwoBurnLambertTransfer lambert;
	}
}
