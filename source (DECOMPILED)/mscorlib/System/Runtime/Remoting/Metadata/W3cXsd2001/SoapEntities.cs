using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007D5 RID: 2005
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapEntities : ISoapXsd
	{
		// Token: 0x060050AE RID: 20654 RVA: 0x00002111 File Offset: 0x00000311
		public SoapEntities()
		{
		}

		// Token: 0x060050AF RID: 20655 RVA: 0x00120401 File Offset: 0x0011E601
		public SoapEntities(string value)
		{
			this._value = SoapHelper.Normalize(value);
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x060050B0 RID: 20656 RVA: 0x00120415 File Offset: 0x0011E615
		// (set) Token: 0x060050B1 RID: 20657 RVA: 0x0012041D File Offset: 0x0011E61D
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

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x060050B2 RID: 20658 RVA: 0x00120426 File Offset: 0x0011E626
		public static string XsdType
		{
			get
			{
				return "ENTITIES";
			}
		}

		// Token: 0x060050B3 RID: 20659 RVA: 0x0012042D File Offset: 0x0011E62D
		public string GetXsdType()
		{
			return SoapEntities.XsdType;
		}

		// Token: 0x060050B4 RID: 20660 RVA: 0x00120434 File Offset: 0x0011E634
		public static SoapEntities Parse(string value)
		{
			return new SoapEntities(value);
		}

		// Token: 0x060050B5 RID: 20661 RVA: 0x00120415 File Offset: 0x0011E615
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x04002AA0 RID: 10912
		private string _value;
	}
}
