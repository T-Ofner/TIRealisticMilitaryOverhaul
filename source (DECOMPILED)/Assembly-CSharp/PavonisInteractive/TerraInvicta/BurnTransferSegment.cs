using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000793 RID: 1939
	public class BurnTransferSegment : IPatchedTransferSegment
	{
		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06003E14 RID: 15892 RVA: 0x001918FE File Offset: 0x0018FAFE
		public TIDateTime startTime
		{
			get
			{
				return new TIDateTime(this.midpointTime, -this.duration_s * 0.5);
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06003E15 RID: 15893 RVA: 0x0019191C File Offset: 0x0018FB1C
		public TIDateTime endTime
		{
			get
			{
				return new TIDateTime(this.midpointTime, this.duration_s * 0.5);
			}
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06003E16 RID: 15894 RVA: 0x00191939 File Offset: 0x0018FB39
		// (set) Token: 0x06003E17 RID: 15895 RVA: 0x00191941 File Offset: 0x0018FB41
		public TIDateTime midpointTime { get; set; }

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06003E18 RID: 15896 RVA: 0x0019194A File Offset: 0x0018FB4A
		// (set) Token: 0x06003E19 RID: 15897 RVA: 0x00191952 File Offset: 0x0018FB52
		public TINaturalSpaceObjectState barycenter { get; set; }

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06003E1A RID: 15898 RVA: 0x0019195B File Offset: 0x0018FB5B
		// (set) Token: 0x06003E1B RID: 15899 RVA: 0x00191963 File Offset: 0x0018FB63
		public double DV_mps { get; set; }

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06003E1C RID: 15900 RVA: 0x0019196C File Offset: 0x0018FB6C
		public double duration_s
		{
			get
			{
				return this.DV_mps / this.fleetAcceleration_mps2;
			}
		}

		// Token: 0x0400266F RID: 9839
		public double fleetAcceleration_mps2;
	}
}
