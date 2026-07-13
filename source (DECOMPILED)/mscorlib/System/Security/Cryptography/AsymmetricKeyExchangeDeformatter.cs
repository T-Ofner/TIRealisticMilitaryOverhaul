using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000644 RID: 1604
	[ComVisible(true)]
	public abstract class AsymmetricKeyExchangeDeformatter
	{
		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x060045A7 RID: 17831
		// (set) Token: 0x060045A8 RID: 17832
		public abstract string Parameters { get; set; }

		// Token: 0x060045A9 RID: 17833
		public abstract void SetKey(AsymmetricAlgorithm key);

		// Token: 0x060045AA RID: 17834
		public abstract byte[] DecryptKeyExchange(byte[] rgb);
	}
}
