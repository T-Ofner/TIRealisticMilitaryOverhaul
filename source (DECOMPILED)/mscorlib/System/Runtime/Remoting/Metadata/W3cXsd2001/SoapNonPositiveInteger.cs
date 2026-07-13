using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007E6 RID: 2022
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNonPositiveInteger : ISoapXsd
	{
		// Token: 0x06005136 RID: 20790 RVA: 0x00002111 File Offset: 0x00000311
		public SoapNonPositiveInteger()
		{
		}

		// Token: 0x06005137 RID: 20791 RVA: 0x00120A05 File Offset: 0x0011EC05
		public SoapNonPositiveInteger(decimal value)
		{
			if (value > 0m)
			{
				throw SoapHelper.GetException(this, "invalid " + value);
			}
			this._value = value;
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06005138 RID: 20792 RVA: 0x00120A38 File Offset: 0x0011EC38
		// (set) Token: 0x06005139 RID: 20793 RVA: 0x00120A40 File Offset: 0x0011EC40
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

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x0600513A RID: 20794 RVA: 0x00120A49 File Offset: 0x0011EC49
		public static string XsdType
		{
			get
			{
				return "nonPositiveInteger";
			}
		}

		// Token: 0x0600513B RID: 20795 RVA: 0x00120A50 File Offset: 0x0011EC50
		public string GetXsdType()
		{
			return SoapNonPositiveInteger.XsdType;
		}

		// Token: 0x0600513C RID: 20796 RVA: 0x00120A57 File Offset: 0x0011EC57
		public static SoapNonPositiveInteger Parse(string value)
		{
			return new SoapNonPositiveInteger(decimal.Parse(value));
		}

		// Token: 0x0600513D RID: 20797 RVA: 0x00120A64 File Offset: 0x0011EC64
		public override string ToString()
		{
			return this._value.ToString();
		}

		// Token: 0x04002AB3 RID: 10931
		private decimal _value;
	}
}
