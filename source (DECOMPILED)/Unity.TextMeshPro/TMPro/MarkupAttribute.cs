using System;

namespace TMPro
{
	// Token: 0x02000065 RID: 101
	internal struct MarkupAttribute
	{
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00023459 File Offset: 0x00021659
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x00023461 File Offset: 0x00021661
		public int NameHashCode
		{
			get
			{
				return this.m_NameHashCode;
			}
			set
			{
				this.m_NameHashCode = value;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x0002346A File Offset: 0x0002166A
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x00023472 File Offset: 0x00021672
		public int ValueHashCode
		{
			get
			{
				return this.m_ValueHashCode;
			}
			set
			{
				this.m_ValueHashCode = value;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0002347B File Offset: 0x0002167B
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x00023483 File Offset: 0x00021683
		public int ValueStartIndex
		{
			get
			{
				return this.m_ValueStartIndex;
			}
			set
			{
				this.m_ValueStartIndex = value;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0002348C File Offset: 0x0002168C
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x00023494 File Offset: 0x00021694
		public int ValueLength
		{
			get
			{
				return this.m_ValueLength;
			}
			set
			{
				this.m_ValueLength = value;
			}
		}

		// Token: 0x040004B2 RID: 1202
		private int m_NameHashCode;

		// Token: 0x040004B3 RID: 1203
		private int m_ValueHashCode;

		// Token: 0x040004B4 RID: 1204
		private int m_ValueStartIndex;

		// Token: 0x040004B5 RID: 1205
		private int m_ValueLength;
	}
}
