using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007E8 RID: 2024
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNotation : ISoapXsd
	{
		// Token: 0x06005146 RID: 20806 RVA: 0x00002111 File Offset: 0x00000311
		public SoapNotation()
		{
		}

		// Token: 0x06005147 RID: 20807 RVA: 0x00120AAC File Offset: 0x0011ECAC
		public SoapNotation(string value)
		{
			this._value = value;
		}

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06005148 RID: 20808 RVA: 0x00120ABB File Offset: 0x0011ECBB
		// (set) Token: 0x06005149 RID: 20809 RVA: 0x00120AC3 File Offset: 0x0011ECC3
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

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x0600514A RID: 20810 RVA: 0x00120ACC File Offset: 0x0011ECCC
		public static string XsdType
		{
			get
			{
				return "NOTATION";
			}
		}

		// Token: 0x0600514B RID: 20811 RVA: 0x00120AD3 File Offset: 0x0011ECD3
		public string GetXsdType()
		{
			return SoapNotation.XsdType;
		}

		// Token: 0x0600514C RID: 20812 RVA: 0x00120ADA File Offset: 0x0011ECDA
		public static SoapNotation Parse(string value)
		{
			return new SoapNotation(value);
		}

		// Token: 0x0600514D RID: 20813 RVA: 0x00120ABB File Offset: 0x0011ECBB
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x04002AB5 RID: 10933
		private string _value;
	}
}
