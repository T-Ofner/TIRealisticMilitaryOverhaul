using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007DC RID: 2012
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapInteger : ISoapXsd
	{
		// Token: 0x060050E4 RID: 20708 RVA: 0x00002111 File Offset: 0x00000311
		public SoapInteger()
		{
		}

		// Token: 0x060050E5 RID: 20709 RVA: 0x001206D2 File Offset: 0x0011E8D2
		public SoapInteger(decimal value)
		{
			this._value = value;
		}

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x060050E6 RID: 20710 RVA: 0x001206E1 File Offset: 0x0011E8E1
		// (set) Token: 0x060050E7 RID: 20711 RVA: 0x001206E9 File Offset: 0x0011E8E9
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

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x060050E8 RID: 20712 RVA: 0x001206F2 File Offset: 0x0011E8F2
		public static string XsdType
		{
			get
			{
				return "integer";
			}
		}

		// Token: 0x060050E9 RID: 20713 RVA: 0x001206F9 File Offset: 0x0011E8F9
		public string GetXsdType()
		{
			return SoapInteger.XsdType;
		}

		// Token: 0x060050EA RID: 20714 RVA: 0x00120700 File Offset: 0x0011E900
		public static SoapInteger Parse(string value)
		{
			return new SoapInteger(decimal.Parse(value));
		}

		// Token: 0x060050EB RID: 20715 RVA: 0x0012070D File Offset: 0x0011E90D
		public override string ToString()
		{
			return this._value.ToString();
		}

		// Token: 0x04002AA7 RID: 10919
		private decimal _value;
	}
}
