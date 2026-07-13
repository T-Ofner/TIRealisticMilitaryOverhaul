using System;
using Unity;

namespace System.Text
{
	// Token: 0x02000281 RID: 641
	[Serializable]
	public sealed class EncodingInfo
	{
		// Token: 0x06001D81 RID: 7553 RVA: 0x0006E8ED File Offset: 0x0006CAED
		internal EncodingInfo(int codePage, string name, string displayName)
		{
			this.iCodePage = codePage;
			this.strEncodingName = name;
			this.strDisplayName = displayName;
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06001D82 RID: 7554 RVA: 0x0006E90A File Offset: 0x0006CB0A
		public int CodePage
		{
			get
			{
				return this.iCodePage;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06001D83 RID: 7555 RVA: 0x0006E912 File Offset: 0x0006CB12
		public string Name
		{
			get
			{
				return this.strEncodingName;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06001D84 RID: 7556 RVA: 0x0006E91A File Offset: 0x0006CB1A
		public string DisplayName
		{
			get
			{
				return this.strDisplayName;
			}
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x0006E922 File Offset: 0x0006CB22
		public Encoding GetEncoding()
		{
			return Encoding.GetEncoding(this.iCodePage);
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x0006E930 File Offset: 0x0006CB30
		public override bool Equals(object value)
		{
			EncodingInfo encodingInfo = value as EncodingInfo;
			return encodingInfo != null && this.CodePage == encodingInfo.CodePage;
		}

		// Token: 0x06001D87 RID: 7559 RVA: 0x0006E957 File Offset: 0x0006CB57
		public override int GetHashCode()
		{
			return this.CodePage;
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal EncodingInfo()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001053 RID: 4179
		private int iCodePage;

		// Token: 0x04001054 RID: 4180
		private string strEncodingName;

		// Token: 0x04001055 RID: 4181
		private string strDisplayName;
	}
}
