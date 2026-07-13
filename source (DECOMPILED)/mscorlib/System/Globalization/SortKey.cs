using System;
using System.Runtime.InteropServices;
using Unity;

namespace System.Globalization
{
	// Token: 0x0200043B RID: 1083
	[ComVisible(true)]
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public class SortKey
	{
		// Token: 0x060033CE RID: 13262 RVA: 0x000BB370 File Offset: 0x000B9570
		public static int Compare(SortKey sortkey1, SortKey sortkey2)
		{
			if (sortkey1 == null)
			{
				throw new ArgumentNullException("sortkey1");
			}
			if (sortkey2 == null)
			{
				throw new ArgumentNullException("sortkey2");
			}
			if (sortkey1 == sortkey2 || sortkey1.OriginalString == sortkey2.OriginalString)
			{
				return 0;
			}
			byte[] keyData = sortkey1.KeyData;
			byte[] keyData2 = sortkey2.KeyData;
			int num = ((keyData.Length > keyData2.Length) ? keyData2.Length : keyData.Length);
			int i = 0;
			while (i < num)
			{
				if (keyData[i] != keyData2[i])
				{
					if (keyData[i] >= keyData2[i])
					{
						return 1;
					}
					return -1;
				}
				else
				{
					i++;
				}
			}
			if (keyData.Length == keyData2.Length)
			{
				return 0;
			}
			if (keyData.Length >= keyData2.Length)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x060033CF RID: 13263 RVA: 0x000BB401 File Offset: 0x000B9601
		internal SortKey(int lcid, string source, CompareOptions opt)
		{
			this.lcid = lcid;
			this.source = source;
			this.options = opt;
		}

		// Token: 0x060033D0 RID: 13264 RVA: 0x000BB41E File Offset: 0x000B961E
		internal SortKey(int lcid, string source, byte[] buffer, CompareOptions opt, int lv1Length, int lv2Length, int lv3Length, int kanaSmallLength, int markTypeLength, int katakanaLength, int kanaWidthLength, int identLength)
		{
			this.lcid = lcid;
			this.source = source;
			this.key = buffer;
			this.options = opt;
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x060033D1 RID: 13265 RVA: 0x000BB443 File Offset: 0x000B9643
		public virtual string OriginalString
		{
			get
			{
				return this.source;
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x060033D2 RID: 13266 RVA: 0x000BB44B File Offset: 0x000B964B
		public virtual byte[] KeyData
		{
			get
			{
				return this.key;
			}
		}

		// Token: 0x060033D3 RID: 13267 RVA: 0x000BB454 File Offset: 0x000B9654
		public override bool Equals(object value)
		{
			SortKey sortKey = value as SortKey;
			return sortKey != null && this.lcid == sortKey.lcid && this.options == sortKey.options && SortKey.Compare(this, sortKey) == 0;
		}

		// Token: 0x060033D4 RID: 13268 RVA: 0x000BB494 File Offset: 0x000B9694
		public override int GetHashCode()
		{
			if (this.key.Length == 0)
			{
				return 0;
			}
			int num = (int)this.key[0];
			for (int i = 1; i < this.key.Length; i++)
			{
				num ^= (int)this.key[i] << (i & 3);
			}
			return num;
		}

		// Token: 0x060033D5 RID: 13269 RVA: 0x000BB4DC File Offset: 0x000B96DC
		public override string ToString()
		{
			return string.Concat(new object[] { "SortKey - ", this.lcid, ", ", this.options, ", ", this.source });
		}

		// Token: 0x060033D6 RID: 13270 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal SortKey()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001B97 RID: 7063
		private readonly string source;

		// Token: 0x04001B98 RID: 7064
		private readonly byte[] key;

		// Token: 0x04001B99 RID: 7065
		private readonly CompareOptions options;

		// Token: 0x04001B9A RID: 7066
		private readonly int lcid;
	}
}
