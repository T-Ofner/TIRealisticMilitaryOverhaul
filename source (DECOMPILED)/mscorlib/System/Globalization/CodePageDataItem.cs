using System;
using System.Security;

namespace System.Globalization
{
	// Token: 0x0200043D RID: 1085
	[Serializable]
	internal class CodePageDataItem
	{
		// Token: 0x0600340D RID: 13325 RVA: 0x000BBB45 File Offset: 0x000B9D45
		[SecurityCritical]
		internal CodePageDataItem(int dataIndex)
		{
			this.m_dataIndex = dataIndex;
			this.m_uiFamilyCodePage = (int)EncodingTable.codePageDataPtr[dataIndex].uiFamilyCodePage;
			this.m_flags = EncodingTable.codePageDataPtr[dataIndex].flags;
		}

		// Token: 0x0600340E RID: 13326 RVA: 0x000BBB80 File Offset: 0x000B9D80
		[SecurityCritical]
		internal static string CreateString(string pStrings, uint index)
		{
			if (pStrings[0] == '|')
			{
				return pStrings.Split(CodePageDataItem.sep, StringSplitOptions.RemoveEmptyEntries)[(int)index];
			}
			return pStrings;
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x0600340F RID: 13327 RVA: 0x000BBB9D File Offset: 0x000B9D9D
		public string WebName
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_webName == null)
				{
					this.m_webName = CodePageDataItem.CreateString(EncodingTable.codePageDataPtr[this.m_dataIndex].Names, 0U);
				}
				return this.m_webName;
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06003410 RID: 13328 RVA: 0x000BBBCE File Offset: 0x000B9DCE
		public virtual int UIFamilyCodePage
		{
			get
			{
				return this.m_uiFamilyCodePage;
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06003411 RID: 13329 RVA: 0x000BBBD6 File Offset: 0x000B9DD6
		public string HeaderName
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_headerName == null)
				{
					this.m_headerName = CodePageDataItem.CreateString(EncodingTable.codePageDataPtr[this.m_dataIndex].Names, 1U);
				}
				return this.m_headerName;
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06003412 RID: 13330 RVA: 0x000BBC07 File Offset: 0x000B9E07
		public string BodyName
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_bodyName == null)
				{
					this.m_bodyName = CodePageDataItem.CreateString(EncodingTable.codePageDataPtr[this.m_dataIndex].Names, 2U);
				}
				return this.m_bodyName;
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06003413 RID: 13331 RVA: 0x000BBC38 File Offset: 0x000B9E38
		public uint Flags
		{
			get
			{
				return this.m_flags;
			}
		}

		// Token: 0x04001BB0 RID: 7088
		internal int m_dataIndex;

		// Token: 0x04001BB1 RID: 7089
		internal int m_uiFamilyCodePage;

		// Token: 0x04001BB2 RID: 7090
		internal string m_webName;

		// Token: 0x04001BB3 RID: 7091
		internal string m_headerName;

		// Token: 0x04001BB4 RID: 7092
		internal string m_bodyName;

		// Token: 0x04001BB5 RID: 7093
		internal uint m_flags;

		// Token: 0x04001BB6 RID: 7094
		private static readonly char[] sep = new char[] { '|' };
	}
}
