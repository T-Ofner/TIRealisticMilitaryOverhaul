using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x020009BB RID: 2491
	[ComVisible(true)]
	[Serializable]
	public class CaseInsensitiveComparer : IComparer
	{
		// Token: 0x06005C11 RID: 23569 RVA: 0x00130F30 File Offset: 0x0012F130
		public CaseInsensitiveComparer()
		{
			this.m_compareInfo = CultureInfo.CurrentCulture.CompareInfo;
		}

		// Token: 0x06005C12 RID: 23570 RVA: 0x00130F48 File Offset: 0x0012F148
		public CaseInsensitiveComparer(CultureInfo culture)
		{
			if (culture == null)
			{
				throw new ArgumentNullException("culture");
			}
			this.m_compareInfo = culture.CompareInfo;
		}

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x06005C13 RID: 23571 RVA: 0x00130F6A File Offset: 0x0012F16A
		public static CaseInsensitiveComparer Default
		{
			get
			{
				return new CaseInsensitiveComparer(CultureInfo.CurrentCulture);
			}
		}

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x06005C14 RID: 23572 RVA: 0x00130F76 File Offset: 0x0012F176
		public static CaseInsensitiveComparer DefaultInvariant
		{
			get
			{
				if (CaseInsensitiveComparer.m_InvariantCaseInsensitiveComparer == null)
				{
					CaseInsensitiveComparer.m_InvariantCaseInsensitiveComparer = new CaseInsensitiveComparer(CultureInfo.InvariantCulture);
				}
				return CaseInsensitiveComparer.m_InvariantCaseInsensitiveComparer;
			}
		}

		// Token: 0x06005C15 RID: 23573 RVA: 0x00130F9C File Offset: 0x0012F19C
		public int Compare(object a, object b)
		{
			string text = a as string;
			string text2 = b as string;
			if (text != null && text2 != null)
			{
				return this.m_compareInfo.Compare(text, text2, CompareOptions.IgnoreCase);
			}
			return Comparer.Default.Compare(a, b);
		}

		// Token: 0x04002F33 RID: 12083
		private CompareInfo m_compareInfo;

		// Token: 0x04002F34 RID: 12084
		private static volatile CaseInsensitiveComparer m_InvariantCaseInsensitiveComparer;
	}
}
