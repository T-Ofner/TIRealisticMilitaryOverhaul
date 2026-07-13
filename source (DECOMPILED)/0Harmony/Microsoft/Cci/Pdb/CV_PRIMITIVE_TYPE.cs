using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000358 RID: 856
	internal struct CV_PRIMITIVE_TYPE
	{
		// Token: 0x04000B0D RID: 2829
		private const uint CV_MMASK = 1792U;

		// Token: 0x04000B0E RID: 2830
		private const uint CV_TMASK = 240U;

		// Token: 0x04000B0F RID: 2831
		private const uint CV_SMASK = 15U;

		// Token: 0x04000B10 RID: 2832
		private const int CV_MSHIFT = 8;

		// Token: 0x04000B11 RID: 2833
		private const int CV_TSHIFT = 4;

		// Token: 0x04000B12 RID: 2834
		private const int CV_SSHIFT = 0;

		// Token: 0x04000B13 RID: 2835
		private const uint CV_FIRST_NONPRIM = 4096U;
	}
}
