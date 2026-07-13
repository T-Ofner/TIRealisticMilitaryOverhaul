using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007E3 RID: 2019
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNmtoken : ISoapXsd
	{
		// Token: 0x0600511E RID: 20766 RVA: 0x00002111 File Offset: 0x00000311
		public SoapNmtoken()
		{
		}

		// Token: 0x0600511F RID: 20767 RVA: 0x00120923 File Offset: 0x0011EB23
		public SoapNmtoken(string value)
		{
			this._value = SoapHelper.Normalize(value);
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06005120 RID: 20768 RVA: 0x00120937 File Offset: 0x0011EB37
		// (set) Token: 0x06005121 RID: 20769 RVA: 0x0012093F File Offset: 0x0011EB3F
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

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06005122 RID: 20770 RVA: 0x00120948 File Offset: 0x0011EB48
		public static string XsdType
		{
			get
			{
				return "NMTOKEN";
			}
		}

		// Token: 0x06005123 RID: 20771 RVA: 0x0012094F File Offset: 0x0011EB4F
		public string GetXsdType()
		{
			return SoapNmtoken.XsdType;
		}

		// Token: 0x06005124 RID: 20772 RVA: 0x00120956 File Offset: 0x0011EB56
		public static SoapNmtoken Parse(string value)
		{
			return new SoapNmtoken(value);
		}

		// Token: 0x06005125 RID: 20773 RVA: 0x00120937 File Offset: 0x0011EB37
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x04002AB0 RID: 10928
		private string _value;
	}
}
