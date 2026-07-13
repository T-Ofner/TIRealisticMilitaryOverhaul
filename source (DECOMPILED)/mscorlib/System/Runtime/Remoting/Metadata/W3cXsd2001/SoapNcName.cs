using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007E1 RID: 2017
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNcName : ISoapXsd
	{
		// Token: 0x0600510E RID: 20750 RVA: 0x00002111 File Offset: 0x00000311
		public SoapNcName()
		{
		}

		// Token: 0x0600510F RID: 20751 RVA: 0x0012087C File Offset: 0x0011EA7C
		public SoapNcName(string value)
		{
			this._value = SoapHelper.Normalize(value);
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06005110 RID: 20752 RVA: 0x00120890 File Offset: 0x0011EA90
		// (set) Token: 0x06005111 RID: 20753 RVA: 0x00120898 File Offset: 0x0011EA98
		public string Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06005112 RID: 20754 RVA: 0x001208A1 File Offset: 0x0011EAA1
		public static string XsdType
		{
			get
			{
				return "NCName";
			}
		}

		// Token: 0x06005113 RID: 20755 RVA: 0x001208A8 File Offset: 0x0011EAA8
		public string GetXsdType()
		{
			return SoapNcName.XsdType;
		}

		// Token: 0x06005114 RID: 20756 RVA: 0x001208AF File Offset: 0x0011EAAF
		public static SoapNcName Parse(string value)
		{
			return new SoapNcName(value);
		}

		// Token: 0x06005115 RID: 20757 RVA: 0x00120890 File Offset: 0x0011EA90
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x04002AAE RID: 10926
		private string _value;
	}
}
