using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007D9 RID: 2009
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapId : ISoapXsd
	{
		// Token: 0x060050CC RID: 20684 RVA: 0x00002111 File Offset: 0x00000311
		public SoapId()
		{
		}

		// Token: 0x060050CD RID: 20685 RVA: 0x00120621 File Offset: 0x0011E821
		public SoapId(string value)
		{
			this._value = SoapHelper.Normalize(value);
		}

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x060050CE RID: 20686 RVA: 0x00120635 File Offset: 0x0011E835
		// (set) Token: 0x060050CF RID: 20687 RVA: 0x0012063D File Offset: 0x0011E83D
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

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x060050D0 RID: 20688 RVA: 0x00120646 File Offset: 0x0011E846
		public static string XsdType
		{
			get
			{
				return "ID";
			}
		}

		// Token: 0x060050D1 RID: 20689 RVA: 0x0012064D File Offset: 0x0011E84D
		public string GetXsdType()
		{
			return SoapId.XsdType;
		}

		// Token: 0x060050D2 RID: 20690 RVA: 0x00120654 File Offset: 0x0011E854
		public static SoapId Parse(string value)
		{
			return new SoapId(value);
		}

		// Token: 0x060050D3 RID: 20691 RVA: 0x00120635 File Offset: 0x0011E835
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x04002AA4 RID: 10916
		private string _value;
	}
}
