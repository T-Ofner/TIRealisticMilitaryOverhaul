using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200067B RID: 1659
	[ComVisible(true)]
	[Serializable]
	public struct RSAParameters
	{
		// Token: 0x04002496 RID: 9366
		public byte[] Exponent;

		// Token: 0x04002497 RID: 9367
		public byte[] Modulus;

		// Token: 0x04002498 RID: 9368
		[NonSerialized]
		public byte[] P;

		// Token: 0x04002499 RID: 9369
		[NonSerialized]
		public byte[] Q;

		// Token: 0x0400249A RID: 9370
		[NonSerialized]
		public byte[] DP;

		// Token: 0x0400249B RID: 9371
		[NonSerialized]
		public byte[] DQ;

		// Token: 0x0400249C RID: 9372
		[NonSerialized]
		public byte[] InverseQ;

		// Token: 0x0400249D RID: 9373
		[NonSerialized]
		public byte[] D;
	}
}
