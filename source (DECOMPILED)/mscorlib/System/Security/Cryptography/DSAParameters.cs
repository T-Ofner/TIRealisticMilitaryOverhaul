using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200065A RID: 1626
	[ComVisible(true)]
	[Serializable]
	public struct DSAParameters
	{
		// Token: 0x0400242A RID: 9258
		public byte[] P;

		// Token: 0x0400242B RID: 9259
		public byte[] Q;

		// Token: 0x0400242C RID: 9260
		public byte[] G;

		// Token: 0x0400242D RID: 9261
		public byte[] Y;

		// Token: 0x0400242E RID: 9262
		public byte[] J;

		// Token: 0x0400242F RID: 9263
		[NonSerialized]
		public byte[] X;

		// Token: 0x04002430 RID: 9264
		public byte[] Seed;

		// Token: 0x04002431 RID: 9265
		public int Counter;
	}
}
