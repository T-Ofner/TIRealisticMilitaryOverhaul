using System;

namespace System.Resources
{
	// Token: 0x020002BC RID: 700
	internal class ICONDIRENTRY
	{
		// Token: 0x06001FEA RID: 8170 RVA: 0x0007DB90 File Offset: 0x0007BD90
		public override string ToString()
		{
			return string.Concat(new object[] { "ICONDIRENTRY (", this.bWidth, "x", this.bHeight, " ", this.wBitCount, " bpp)" });
		}

		// Token: 0x04001159 RID: 4441
		public byte bWidth;

		// Token: 0x0400115A RID: 4442
		public byte bHeight;

		// Token: 0x0400115B RID: 4443
		public byte bColorCount;

		// Token: 0x0400115C RID: 4444
		public byte bReserved;

		// Token: 0x0400115D RID: 4445
		public short wPlanes;

		// Token: 0x0400115E RID: 4446
		public short wBitCount;

		// Token: 0x0400115F RID: 4447
		public int dwBytesInRes;

		// Token: 0x04001160 RID: 4448
		public int dwImageOffset;

		// Token: 0x04001161 RID: 4449
		public byte[] image;
	}
}
