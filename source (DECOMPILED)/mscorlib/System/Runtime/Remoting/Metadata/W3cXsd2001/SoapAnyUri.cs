using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007CF RID: 1999
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapAnyUri : ISoapXsd
	{
		// Token: 0x06005080 RID: 20608 RVA: 0x00002111 File Offset: 0x00000311
		public SoapAnyUri()
		{
		}

		// Token: 0x06005081 RID: 20609 RVA: 0x0011FD5F File Offset: 0x0011DF5F
		public SoapAnyUri(string value)
		{
			this._value = value;
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06005082 RID: 20610 RVA: 0x0011FD6E File Offset: 0x0011DF6E
		// (set) Token: 0x06005083 RID: 20611 RVA: 0x0011FD76 File Offset: 0x0011DF76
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

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06005084 RID: 20612 RVA: 0x0011FD7F File Offset: 0x0011DF7F
		public static string XsdType
		{
			get
			{
				return "anyUri";
			}
		}

		// Token: 0x06005085 RID: 20613 RVA: 0x0011FD86 File Offset: 0x0011DF86
		public string GetXsdType()
		{
			return SoapAnyUri.XsdType;
		}

		// Token: 0x06005086 RID: 20614 RVA: 0x0011FD8D File Offset: 0x0011DF8D
		public static SoapAnyUri Parse(string value)
		{
			return new SoapAnyUri(value);
		}

		// Token: 0x06005087 RID: 20615 RVA: 0x0011FD6E File Offset: 0x0011DF6E
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x04002A98 RID: 10904
		private string _value;
	}
}
