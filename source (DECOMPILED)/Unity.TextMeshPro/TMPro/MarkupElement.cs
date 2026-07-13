using System;

namespace TMPro
{
	// Token: 0x02000066 RID: 102
	internal struct MarkupElement
	{
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x0002349D File Offset: 0x0002169D
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x000234BA File Offset: 0x000216BA
		public int NameHashCode
		{
			get
			{
				if (this.m_Attributes != null)
				{
					return this.m_Attributes[0].NameHashCode;
				}
				return 0;
			}
			set
			{
				if (this.m_Attributes == null)
				{
					this.m_Attributes = new MarkupAttribute[8];
				}
				this.m_Attributes[0].NameHashCode = value;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x000234E2 File Offset: 0x000216E2
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x000234FF File Offset: 0x000216FF
		public int ValueHashCode
		{
			get
			{
				if (this.m_Attributes != null)
				{
					return this.m_Attributes[0].ValueHashCode;
				}
				return 0;
			}
			set
			{
				this.m_Attributes[0].ValueHashCode = value;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x00023513 File Offset: 0x00021713
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x00023530 File Offset: 0x00021730
		public int ValueStartIndex
		{
			get
			{
				if (this.m_Attributes != null)
				{
					return this.m_Attributes[0].ValueStartIndex;
				}
				return 0;
			}
			set
			{
				this.m_Attributes[0].ValueStartIndex = value;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x00023544 File Offset: 0x00021744
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x00023561 File Offset: 0x00021761
		public int ValueLength
		{
			get
			{
				if (this.m_Attributes != null)
				{
					return this.m_Attributes[0].ValueLength;
				}
				return 0;
			}
			set
			{
				this.m_Attributes[0].ValueLength = value;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x00023575 File Offset: 0x00021775
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x0002357D File Offset: 0x0002177D
		public MarkupAttribute[] Attributes
		{
			get
			{
				return this.m_Attributes;
			}
			set
			{
				this.m_Attributes = value;
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00023588 File Offset: 0x00021788
		public MarkupElement(int nameHashCode, int startIndex, int length)
		{
			this.m_Attributes = new MarkupAttribute[8];
			this.m_Attributes[0].NameHashCode = nameHashCode;
			this.m_Attributes[0].ValueStartIndex = startIndex;
			this.m_Attributes[0].ValueLength = length;
		}

		// Token: 0x040004B6 RID: 1206
		private MarkupAttribute[] m_Attributes;
	}
}
