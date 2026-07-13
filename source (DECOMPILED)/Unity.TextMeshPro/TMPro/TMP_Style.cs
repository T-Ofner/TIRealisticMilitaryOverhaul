using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200004C RID: 76
	[Serializable]
	public class TMP_Style
	{
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600034F RID: 847 RVA: 0x00013CB8 File Offset: 0x00011EB8
		public static TMP_Style NormalStyle
		{
			get
			{
				if (TMP_Style.k_NormalStyle == null)
				{
					TMP_Style.k_NormalStyle = new TMP_Style("Normal", string.Empty, string.Empty);
				}
				return TMP_Style.k_NormalStyle;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00013CDF File Offset: 0x00011EDF
		// (set) Token: 0x06000351 RID: 849 RVA: 0x00013CE7 File Offset: 0x00011EE7
		public string name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				if (value != this.m_Name)
				{
					this.m_Name = value;
				}
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00013CFE File Offset: 0x00011EFE
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00013D06 File Offset: 0x00011F06
		public int hashCode
		{
			get
			{
				return this.m_HashCode;
			}
			set
			{
				if (value != this.m_HashCode)
				{
					this.m_HashCode = value;
				}
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00013D18 File Offset: 0x00011F18
		public string styleOpeningDefinition
		{
			get
			{
				return this.m_OpeningDefinition;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000355 RID: 853 RVA: 0x00013D20 File Offset: 0x00011F20
		public string styleClosingDefinition
		{
			get
			{
				return this.m_ClosingDefinition;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00013D28 File Offset: 0x00011F28
		public uint[] styleOpeningTagArray
		{
			get
			{
				return this.m_OpeningTagArray;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000357 RID: 855 RVA: 0x00013D30 File Offset: 0x00011F30
		public uint[] styleClosingTagArray
		{
			get
			{
				return this.m_ClosingTagArray;
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00013D38 File Offset: 0x00011F38
		internal TMP_Style(string styleName, string styleOpeningDefinition, string styleClosingDefinition)
		{
			this.m_Name = styleName;
			this.m_HashCode = TMP_TextParsingUtilities.GetHashCode(styleName);
			this.m_OpeningDefinition = styleOpeningDefinition;
			this.m_ClosingDefinition = styleClosingDefinition;
			this.RefreshStyle();
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00013D68 File Offset: 0x00011F68
		public void RefreshStyle()
		{
			this.m_HashCode = TMP_TextParsingUtilities.GetHashCode(this.m_Name);
			int length = this.m_OpeningDefinition.Length;
			this.m_OpeningTagArray = new uint[length];
			for (int i = 0; i < length; i++)
			{
				this.m_OpeningTagArray[i] = (uint)this.m_OpeningDefinition[i];
			}
			int length2 = this.m_ClosingDefinition.Length;
			this.m_ClosingTagArray = new uint[length2];
			for (int j = 0; j < length2; j++)
			{
				this.m_ClosingTagArray[j] = (uint)this.m_ClosingDefinition[j];
			}
		}

		// Token: 0x0400030C RID: 780
		internal static TMP_Style k_NormalStyle;

		// Token: 0x0400030D RID: 781
		[SerializeField]
		private string m_Name;

		// Token: 0x0400030E RID: 782
		[SerializeField]
		private int m_HashCode;

		// Token: 0x0400030F RID: 783
		[SerializeField]
		private string m_OpeningDefinition;

		// Token: 0x04000310 RID: 784
		[SerializeField]
		private string m_ClosingDefinition;

		// Token: 0x04000311 RID: 785
		[SerializeField]
		private uint[] m_OpeningTagArray;

		// Token: 0x04000312 RID: 786
		[SerializeField]
		private uint[] m_ClosingTagArray;
	}
}
