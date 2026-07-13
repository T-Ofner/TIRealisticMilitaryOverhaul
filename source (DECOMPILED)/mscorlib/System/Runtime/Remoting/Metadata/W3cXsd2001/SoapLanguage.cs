using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007DD RID: 2013
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapLanguage : ISoapXsd
	{
		// Token: 0x060050EC RID: 20716 RVA: 0x00002111 File Offset: 0x00000311
		public SoapLanguage()
		{
		}

		// Token: 0x060050ED RID: 20717 RVA: 0x0012071A File Offset: 0x0011E91A
		public SoapLanguage(string value)
		{
			this._value = SoapHelper.Normalize(value);
		}

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x060050EE RID: 20718 RVA: 0x0012072E File Offset: 0x0011E92E
		// (set) Token: 0x060050EF RID: 20719 RVA: 0x00120736 File Offset: 0x0011E936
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

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x060050F0 RID: 20720 RVA: 0x0012073F File Offset: 0x0011E93F
		public static string XsdType
		{
			get
			{
				return "language";
			}
		}

		// Token: 0x060050F1 RID: 20721 RVA: 0x00120746 File Offset: 0x0011E946
		public string GetXsdType()
		{
			return SoapLanguage.XsdType;
		}

		// Token: 0x060050F2 RID: 20722 RVA: 0x0012074D File Offset: 0x0011E94D
		public static SoapLanguage Parse(string value)
		{
			return new SoapLanguage(value);
		}

		// Token: 0x060050F3 RID: 20723 RVA: 0x0012072E File Offset: 0x0011E92E
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x04002AA8 RID: 10920
		private string _value;
	}
}
