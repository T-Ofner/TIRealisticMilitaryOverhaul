using System;

namespace Mono.Cecil
{
	// Token: 0x020001C6 RID: 454
	internal struct ArrayDimension
	{
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x0001B6CF File Offset: 0x000198CF
		// (set) Token: 0x0600083C RID: 2108 RVA: 0x0001B6D7 File Offset: 0x000198D7
		public int? LowerBound
		{
			get
			{
				return this.lower_bound;
			}
			set
			{
				this.lower_bound = value;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x0001B6E0 File Offset: 0x000198E0
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x0001B6E8 File Offset: 0x000198E8
		public int? UpperBound
		{
			get
			{
				return this.upper_bound;
			}
			set
			{
				this.upper_bound = value;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x0001B6F1 File Offset: 0x000198F1
		public bool IsSized
		{
			get
			{
				return this.lower_bound != null || this.upper_bound != null;
			}
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0001B70D File Offset: 0x0001990D
		public ArrayDimension(int? lowerBound, int? upperBound)
		{
			this.lower_bound = lowerBound;
			this.upper_bound = upperBound;
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0001B720 File Offset: 0x00019920
		public override string ToString()
		{
			if (this.IsSized)
			{
				int? num = this.lower_bound;
				string text = num.ToString();
				string text2 = "...";
				num = this.upper_bound;
				return text + text2 + num.ToString();
			}
			return string.Empty;
		}

		// Token: 0x04000284 RID: 644
		private int? lower_bound;

		// Token: 0x04000285 RID: 645
		private int? upper_bound;
	}
}
