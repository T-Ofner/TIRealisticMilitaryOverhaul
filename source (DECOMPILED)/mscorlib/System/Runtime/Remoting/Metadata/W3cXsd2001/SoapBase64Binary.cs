using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007D0 RID: 2000
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapBase64Binary : ISoapXsd
	{
		// Token: 0x06005088 RID: 20616 RVA: 0x00002111 File Offset: 0x00000311
		public SoapBase64Binary()
		{
		}

		// Token: 0x06005089 RID: 20617 RVA: 0x0011FD95 File Offset: 0x0011DF95
		public SoapBase64Binary(byte[] value)
		{
			this._value = value;
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x0600508A RID: 20618 RVA: 0x0011FDA4 File Offset: 0x0011DFA4
		// (set) Token: 0x0600508B RID: 20619 RVA: 0x0011FDAC File Offset: 0x0011DFAC
		public byte[] Value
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

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x0600508C RID: 20620 RVA: 0x0011FDB5 File Offset: 0x0011DFB5
		public static string XsdType
		{
			get
			{
				return "base64Binary";
			}
		}

		// Token: 0x0600508D RID: 20621 RVA: 0x0011FDBC File Offset: 0x0011DFBC
		public string GetXsdType()
		{
			return SoapBase64Binary.XsdType;
		}

		// Token: 0x0600508E RID: 20622 RVA: 0x0011FDC3 File Offset: 0x0011DFC3
		public static SoapBase64Binary Parse(string value)
		{
			return new SoapBase64Binary(Convert.FromBase64String(value));
		}

		// Token: 0x0600508F RID: 20623 RVA: 0x0011FDD0 File Offset: 0x0011DFD0
		public override string ToString()
		{
			return Convert.ToBase64String(this._value);
		}

		// Token: 0x04002A99 RID: 10905
		private byte[] _value;
	}
}
