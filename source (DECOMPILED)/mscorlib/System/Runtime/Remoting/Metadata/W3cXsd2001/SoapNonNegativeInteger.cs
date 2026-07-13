using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007E5 RID: 2021
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNonNegativeInteger : ISoapXsd
	{
		// Token: 0x0600512E RID: 20782 RVA: 0x00002111 File Offset: 0x00000311
		public SoapNonNegativeInteger()
		{
		}

		// Token: 0x0600512F RID: 20783 RVA: 0x00120999 File Offset: 0x0011EB99
		public SoapNonNegativeInteger(decimal value)
		{
			if (value < 0m)
			{
				throw SoapHelper.GetException(this, "invalid " + value);
			}
			this._value = value;
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06005130 RID: 20784 RVA: 0x001209CC File Offset: 0x0011EBCC
		// (set) Token: 0x06005131 RID: 20785 RVA: 0x001209D4 File Offset: 0x0011EBD4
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

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06005132 RID: 20786 RVA: 0x001209DD File Offset: 0x0011EBDD
		public static string XsdType
		{
			get
			{
				return "nonNegativeInteger";
			}
		}

		// Token: 0x06005133 RID: 20787 RVA: 0x001209E4 File Offset: 0x0011EBE4
		public string GetXsdType()
		{
			return SoapNonNegativeInteger.XsdType;
		}

		// Token: 0x06005134 RID: 20788 RVA: 0x001209EB File Offset: 0x0011EBEB
		public static SoapNonNegativeInteger Parse(string value)
		{
			return new SoapNonNegativeInteger(decimal.Parse(value));
		}

		// Token: 0x06005135 RID: 20789 RVA: 0x001209F8 File Offset: 0x0011EBF8
		public override string ToString()
		{
			return this._value.ToString();
		}

		// Token: 0x04002AB2 RID: 10930
		private decimal _value;
	}
}
