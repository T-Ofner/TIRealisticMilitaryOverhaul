using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007DA RID: 2010
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapIdref : ISoapXsd
	{
		// Token: 0x060050D4 RID: 20692 RVA: 0x00002111 File Offset: 0x00000311
		public SoapIdref()
		{
		}

		// Token: 0x060050D5 RID: 20693 RVA: 0x0012065C File Offset: 0x0011E85C
		public SoapIdref(string value)
		{
			this._value = SoapHelper.Normalize(value);
		}

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x060050D6 RID: 20694 RVA: 0x00120670 File Offset: 0x0011E870
		// (set) Token: 0x060050D7 RID: 20695 RVA: 0x00120678 File Offset: 0x0011E878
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

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x060050D8 RID: 20696 RVA: 0x00120681 File Offset: 0x0011E881
		public static string XsdType
		{
			get
			{
				return "IDREF";
			}
		}

		// Token: 0x060050D9 RID: 20697 RVA: 0x00120688 File Offset: 0x0011E888
		public string GetXsdType()
		{
			return SoapIdref.XsdType;
		}

		// Token: 0x060050DA RID: 20698 RVA: 0x0012068F File Offset: 0x0011E88F
		public static SoapIdref Parse(string value)
		{
			return new SoapIdref(value);
		}

		// Token: 0x060050DB RID: 20699 RVA: 0x00120670 File Offset: 0x0011E870
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x04002AA5 RID: 10917
		private string _value;
	}
}
