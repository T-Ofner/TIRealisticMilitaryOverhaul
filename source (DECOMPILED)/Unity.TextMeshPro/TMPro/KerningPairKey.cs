using System;

namespace TMPro
{
	// Token: 0x02000029 RID: 41
	public struct KerningPairKey
	{
		// Token: 0x0600016B RID: 363 RVA: 0x00008A96 File Offset: 0x00006C96
		public KerningPairKey(uint ascii_left, uint ascii_right)
		{
			this.ascii_Left = ascii_left;
			this.ascii_Right = ascii_right;
			this.key = (ascii_right << 16) + ascii_left;
		}

		// Token: 0x04000114 RID: 276
		public uint ascii_Left;

		// Token: 0x04000115 RID: 277
		public uint ascii_Right;

		// Token: 0x04000116 RID: 278
		public uint key;
	}
}
