using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007E0 RID: 2016
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapName : ISoapXsd
	{
		// Token: 0x06005106 RID: 20742 RVA: 0x00002111 File Offset: 0x00000311
		public SoapName()
		{
		}

		// Token: 0x06005107 RID: 20743 RVA: 0x00120841 File Offset: 0x0011EA41
		public SoapName(string value)
		{
			this._value = SoapHelper.Normalize(value);
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06005108 RID: 20744 RVA: 0x00120855 File Offset: 0x0011EA55
		// (set) Token: 0x06005109 RID: 20745 RVA: 0x0012085D File Offset: 0x0011EA5D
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

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x0600510A RID: 20746 RVA: 0x00120866 File Offset: 0x0011EA66
		public static string XsdType
		{
			get
			{
				return "Name";
			}
		}

		// Token: 0x0600510B RID: 20747 RVA: 0x0012086D File Offset: 0x0011EA6D
		public string GetXsdType()
		{
			return SoapName.XsdType;
		}

		// Token: 0x0600510C RID: 20748 RVA: 0x00120874 File Offset: 0x0011EA74
		public static SoapName Parse(string value)
		{
			return new SoapName(value);
		}

		// Token: 0x0600510D RID: 20749 RVA: 0x00120855 File Offset: 0x0011EA55
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x04002AAD RID: 10925
		private string _value;
	}
}
