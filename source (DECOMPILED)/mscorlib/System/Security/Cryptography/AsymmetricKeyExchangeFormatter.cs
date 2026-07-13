using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000645 RID: 1605
	[ComVisible(true)]
	public abstract class AsymmetricKeyExchangeFormatter
	{
		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x060045AC RID: 17836
		public abstract string Parameters { get; }

		// Token: 0x060045AD RID: 17837
		public abstract void SetKey(AsymmetricAlgorithm key);

		// Token: 0x060045AE RID: 17838
		public abstract byte[] CreateKeyExchange(byte[] data);

		// Token: 0x060045AF RID: 17839
		public abstract byte[] CreateKeyExchange(byte[] data, Type symAlgType);
	}
}
