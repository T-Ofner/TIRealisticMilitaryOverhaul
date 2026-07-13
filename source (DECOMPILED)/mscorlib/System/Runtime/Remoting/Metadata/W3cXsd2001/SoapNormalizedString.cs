using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007E7 RID: 2023
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNormalizedString : ISoapXsd
	{
		// Token: 0x0600513E RID: 20798 RVA: 0x00002111 File Offset: 0x00000311
		public SoapNormalizedString()
		{
		}

		// Token: 0x0600513F RID: 20799 RVA: 0x00120A71 File Offset: 0x0011EC71
		public SoapNormalizedString(string value)
		{
			this._value = SoapHelper.Normalize(value);
		}

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06005140 RID: 20800 RVA: 0x00120A85 File Offset: 0x0011EC85
		// (set) Token: 0x06005141 RID: 20801 RVA: 0x00120A8D File Offset: 0x0011EC8D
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

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06005142 RID: 20802 RVA: 0x00120A96 File Offset: 0x0011EC96
		public static string XsdType
		{
			get
			{
				return "normalizedString";
			}
		}

		// Token: 0x06005143 RID: 20803 RVA: 0x00120A9D File Offset: 0x0011EC9D
		public string GetXsdType()
		{
			return SoapNormalizedString.XsdType;
		}

		// Token: 0x06005144 RID: 20804 RVA: 0x00120AA4 File Offset: 0x0011ECA4
		public static SoapNormalizedString Parse(string value)
		{
			return new SoapNormalizedString(value);
		}

		// Token: 0x06005145 RID: 20805 RVA: 0x00120A85 File Offset: 0x0011EC85
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x04002AB4 RID: 10932
		private string _value;
	}
}
