using System;

namespace System.Reflection
{
	// Token: 0x020002D2 RID: 722
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false, AllowMultiple = false)]
	public sealed class AssemblySignatureKeyAttribute : Attribute
	{
		// Token: 0x0600204A RID: 8266 RVA: 0x0007E2A6 File Offset: 0x0007C4A6
		public AssemblySignatureKeyAttribute(string publicKey, string countersignature)
		{
			this._publicKey = publicKey;
			this._countersignature = countersignature;
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x0600204B RID: 8267 RVA: 0x0007E2BC File Offset: 0x0007C4BC
		public string PublicKey
		{
			get
			{
				return this._publicKey;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x0600204C RID: 8268 RVA: 0x0007E2C4 File Offset: 0x0007C4C4
		public string Countersignature
		{
			get
			{
				return this._countersignature;
			}
		}

		// Token: 0x04001176 RID: 4470
		private string _publicKey;

		// Token: 0x04001177 RID: 4471
		private string _countersignature;
	}
}
