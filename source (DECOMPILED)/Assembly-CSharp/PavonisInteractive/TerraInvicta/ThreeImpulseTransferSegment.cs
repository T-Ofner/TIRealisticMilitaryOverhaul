using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000794 RID: 1940
	public class ThreeImpulseTransferSegment : IPatchedTransferSegment
	{
		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06003E1E RID: 15902 RVA: 0x00191983 File Offset: 0x0018FB83
		public TIDateTime startTime
		{
			get
			{
				return this.burn0_startTime;
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06003E1F RID: 15903 RVA: 0x0019198B File Offset: 0x0018FB8B
		public TIDateTime endTime
		{
			get
			{
				return this.burn2_endTime;
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06003E20 RID: 15904 RVA: 0x00191993 File Offset: 0x0018FB93
		// (set) Token: 0x06003E21 RID: 15905 RVA: 0x0019199B File Offset: 0x0018FB9B
		public TINaturalSpaceObjectState barycenter { get; set; }

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06003E22 RID: 15906 RVA: 0x001919A4 File Offset: 0x0018FBA4
		public double DV_mps
		{
			get
			{
				return this.burn0_DV_mps + this.burn1_DV_mps + this.burn2_DV_mps;
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06003E23 RID: 15907 RVA: 0x001919BA File Offset: 0x0018FBBA
		public double burn0_duration_s
		{
			get
			{
				return this.burn0_DV_mps / this.fleetAcceleration_mps2;
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06003E24 RID: 15908 RVA: 0x001919C9 File Offset: 0x0018FBC9
		public double burn1_duration_s
		{
			get
			{
				return this.burn1_DV_mps / this.fleetAcceleration_mps2;
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06003E25 RID: 15909 RVA: 0x001919D8 File Offset: 0x0018FBD8
		public double burn2_duration_s
		{
			get
			{
				return this.burn2_DV_mps / this.fleetAcceleration_mps2;
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06003E26 RID: 15910 RVA: 0x001919E7 File Offset: 0x0018FBE7
		public TIDateTime burn0_startTime
		{
			get
			{
				return new TIDateTime(this.burn0_midTime, -this.burn0_duration_s * 0.5);
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06003E27 RID: 15911 RVA: 0x00191A05 File Offset: 0x0018FC05
		public TIDateTime burn1_startTime
		{
			get
			{
				return new TIDateTime(this.burn1_midTime, -this.burn1_duration_s * 0.5);
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06003E28 RID: 15912 RVA: 0x00191A23 File Offset: 0x0018FC23
		public TIDateTime burn2_startTime
		{
			get
			{
				return new TIDateTime(this.burn2_midTime, -this.burn2_duration_s * 0.5);
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06003E29 RID: 15913 RVA: 0x00191A41 File Offset: 0x0018FC41
		public TIDateTime burn0_endTime
		{
			get
			{
				return new TIDateTime(this.burn0_midTime, this.burn0_duration_s * 0.5);
			}
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06003E2A RID: 15914 RVA: 0x00191A5E File Offset: 0x0018FC5E
		public TIDateTime burn1_endTime
		{
			get
			{
				return new TIDateTime(this.burn1_midTime, this.burn1_duration_s * 0.5);
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06003E2B RID: 15915 RVA: 0x00191A7B File Offset: 0x0018FC7B
		public TIDateTime burn2_endTime
		{
			get
			{
				return new TIDateTime(this.burn2_midTime, this.burn2_duration_s * 0.5);
			}
		}

		// Token: 0x04002672 RID: 9842
		public double fleetAcceleration_mps2;

		// Token: 0x04002673 RID: 9843
		public double burn0_DV_mps;

		// Token: 0x04002674 RID: 9844
		public double burn1_DV_mps;

		// Token: 0x04002675 RID: 9845
		public double burn2_DV_mps;

		// Token: 0x04002676 RID: 9846
		public TIDateTime burn0_midTime;

		// Token: 0x04002677 RID: 9847
		public TIDateTime burn1_midTime;

		// Token: 0x04002678 RID: 9848
		public TIDateTime burn2_midTime;

		// Token: 0x04002679 RID: 9849
		public OrbitalElementsState orbit01;

		// Token: 0x0400267A RID: 9850
		public OrbitalElementsState orbit12;
	}
}
