using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007E4 RID: 2020
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNmtokens : ISoapXsd
	{
		// Token: 0x06005126 RID: 20774 RVA: 0x00002111 File Offset: 0x00000311
		public SoapNmtokens()
		{
		}

		// Token: 0x06005127 RID: 20775 RVA: 0x0012095E File Offset: 0x0011EB5E
		public SoapNmtokens(string value)
		{
			this._value = SoapHelper.Normalize(value);
		}

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06005128 RID: 20776 RVA: 0x00120972 File Offset: 0x0011EB72
		// (set) Token: 0x06005129 RID: 20777 RVA: 0x0012097A File Offset: 0x0011EB7A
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

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x0600512A RID: 20778 RVA: 0x00120983 File Offset: 0x0011EB83
		public static string XsdType
		{
			get
			{
				return "NMTOKENS";
			}
		}

		// Token: 0x0600512B RID: 20779 RVA: 0x0012098A File Offset: 0x0011EB8A
		public string GetXsdType()
		{
			return SoapNmtokens.XsdType;
		}

		// Token: 0x0600512C RID: 20780 RVA: 0x00120991 File Offset: 0x0011EB91
		public static SoapNmtokens Parse(string value)
		{
			return new SoapNmtokens(value);
		}

		// Token: 0x0600512D RID: 20781 RVA: 0x00120972 File Offset: 0x0011EB72
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x04002AB1 RID: 10929
		private string _value;
	}
}
