using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007DB RID: 2011
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapIdrefs : ISoapXsd
	{
		// Token: 0x060050DC RID: 20700 RVA: 0x00002111 File Offset: 0x00000311
		public SoapIdrefs()
		{
		}

		// Token: 0x060050DD RID: 20701 RVA: 0x00120697 File Offset: 0x0011E897
		public SoapIdrefs(string value)
		{
			this._value = SoapHelper.Normalize(value);
		}

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x060050DE RID: 20702 RVA: 0x001206AB File Offset: 0x0011E8AB
		// (set) Token: 0x060050DF RID: 20703 RVA: 0x001206B3 File Offset: 0x0011E8B3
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

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x060050E0 RID: 20704 RVA: 0x001206BC File Offset: 0x0011E8BC
		public static string XsdType
		{
			get
			{
				return "IDREFS";
			}
		}

		// Token: 0x060050E1 RID: 20705 RVA: 0x001206C3 File Offset: 0x0011E8C3
		public string GetXsdType()
		{
			return SoapIdrefs.XsdType;
		}

		// Token: 0x060050E2 RID: 20706 RVA: 0x001206CA File Offset: 0x0011E8CA
		public static SoapIdrefs Parse(string value)
		{
			return new SoapIdrefs(value);
		}

		// Token: 0x060050E3 RID: 20707 RVA: 0x001206AB File Offset: 0x0011E8AB
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x04002AA6 RID: 10918
		private string _value;
	}
}
