using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007EC RID: 2028
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapToken : ISoapXsd
	{
		// Token: 0x0600516D RID: 20845 RVA: 0x00002111 File Offset: 0x00000311
		public SoapToken()
		{
		}

		// Token: 0x0600516E RID: 20846 RVA: 0x00120D98 File Offset: 0x0011EF98
		public SoapToken(string value)
		{
			this._value = SoapHelper.Normalize(value);
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x0600516F RID: 20847 RVA: 0x00120DAC File Offset: 0x0011EFAC
		// (set) Token: 0x06005170 RID: 20848 RVA: 0x00120DB4 File Offset: 0x0011EFB4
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

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06005171 RID: 20849 RVA: 0x00120DBD File Offset: 0x0011EFBD
		public static string XsdType
		{
			get
			{
				return "token";
			}
		}

		// Token: 0x06005172 RID: 20850 RVA: 0x00120DC4 File Offset: 0x0011EFC4
		public string GetXsdType()
		{
			return SoapToken.XsdType;
		}

		// Token: 0x06005173 RID: 20851 RVA: 0x00120DCB File Offset: 0x0011EFCB
		public static SoapToken Parse(string value)
		{
			return new SoapToken(value);
		}

		// Token: 0x06005174 RID: 20852 RVA: 0x00120DAC File Offset: 0x0011EFAC
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x04002ABC RID: 10940
		private string _value;
	}
}
