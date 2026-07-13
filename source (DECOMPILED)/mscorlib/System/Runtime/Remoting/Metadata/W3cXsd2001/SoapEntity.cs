using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007D6 RID: 2006
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapEntity : ISoapXsd
	{
		// Token: 0x060050B6 RID: 20662 RVA: 0x00002111 File Offset: 0x00000311
		public SoapEntity()
		{
		}

		// Token: 0x060050B7 RID: 20663 RVA: 0x0012043C File Offset: 0x0011E63C
		public SoapEntity(string value)
		{
			this._value = SoapHelper.Normalize(value);
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x060050B8 RID: 20664 RVA: 0x00120450 File Offset: 0x0011E650
		// (set) Token: 0x060050B9 RID: 20665 RVA: 0x00120458 File Offset: 0x0011E658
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

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x060050BA RID: 20666 RVA: 0x00120461 File Offset: 0x0011E661
		public static string XsdType
		{
			get
			{
				return "ENTITY";
			}
		}

		// Token: 0x060050BB RID: 20667 RVA: 0x00120468 File Offset: 0x0011E668
		public string GetXsdType()
		{
			return SoapEntity.XsdType;
		}

		// Token: 0x060050BC RID: 20668 RVA: 0x0012046F File Offset: 0x0011E66F
		public static SoapEntity Parse(string value)
		{
			return new SoapEntity(value);
		}

		// Token: 0x060050BD RID: 20669 RVA: 0x00120450 File Offset: 0x0011E650
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x04002AA1 RID: 10913
		private string _value;
	}
}
