using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007E9 RID: 2025
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapPositiveInteger : ISoapXsd
	{
		// Token: 0x0600514E RID: 20814 RVA: 0x00002111 File Offset: 0x00000311
		public SoapPositiveInteger()
		{
		}

		// Token: 0x0600514F RID: 20815 RVA: 0x00120AE2 File Offset: 0x0011ECE2
		public SoapPositiveInteger(decimal value)
		{
			if (value <= 0m)
			{
				throw SoapHelper.GetException(this, "invalid " + value);
			}
			this._value = value;
		}

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06005150 RID: 20816 RVA: 0x00120B15 File Offset: 0x0011ED15
		// (set) Token: 0x06005151 RID: 20817 RVA: 0x00120B1D File Offset: 0x0011ED1D
		public decimal Value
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

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06005152 RID: 20818 RVA: 0x00120B26 File Offset: 0x0011ED26
		public static string XsdType
		{
			get
			{
				return "positiveInteger";
			}
		}

		// Token: 0x06005153 RID: 20819 RVA: 0x00120B2D File Offset: 0x0011ED2D
		public string GetXsdType()
		{
			return SoapPositiveInteger.XsdType;
		}

		// Token: 0x06005154 RID: 20820 RVA: 0x00120B34 File Offset: 0x0011ED34
		public static SoapPositiveInteger Parse(string value)
		{
			return new SoapPositiveInteger(decimal.Parse(value));
		}

		// Token: 0x06005155 RID: 20821 RVA: 0x00120B41 File Offset: 0x0011ED41
		public override string ToString()
		{
			return this._value.ToString();
		}

		// Token: 0x04002AB6 RID: 10934
		private decimal _value;
	}
}
