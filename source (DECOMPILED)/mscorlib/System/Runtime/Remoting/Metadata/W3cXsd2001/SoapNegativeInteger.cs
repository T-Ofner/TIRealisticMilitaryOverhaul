using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007E2 RID: 2018
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNegativeInteger : ISoapXsd
	{
		// Token: 0x06005116 RID: 20758 RVA: 0x00002111 File Offset: 0x00000311
		public SoapNegativeInteger()
		{
		}

		// Token: 0x06005117 RID: 20759 RVA: 0x001208B7 File Offset: 0x0011EAB7
		public SoapNegativeInteger(decimal value)
		{
			if (value >= 0m)
			{
				throw SoapHelper.GetException(this, "invalid " + value);
			}
			this._value = value;
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06005118 RID: 20760 RVA: 0x001208EA File Offset: 0x0011EAEA
		// (set) Token: 0x06005119 RID: 20761 RVA: 0x001208F2 File Offset: 0x0011EAF2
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

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x0600511A RID: 20762 RVA: 0x001208FB File Offset: 0x0011EAFB
		public static string XsdType
		{
			get
			{
				return "negativeInteger";
			}
		}

		// Token: 0x0600511B RID: 20763 RVA: 0x00120902 File Offset: 0x0011EB02
		public string GetXsdType()
		{
			return SoapNegativeInteger.XsdType;
		}

		// Token: 0x0600511C RID: 20764 RVA: 0x00120909 File Offset: 0x0011EB09
		public static SoapNegativeInteger Parse(string value)
		{
			return new SoapNegativeInteger(decimal.Parse(value));
		}

		// Token: 0x0600511D RID: 20765 RVA: 0x00120916 File Offset: 0x0011EB16
		public override string ToString()
		{
			return this._value.ToString();
		}

		// Token: 0x04002AAF RID: 10927
		private decimal _value;
	}
}
