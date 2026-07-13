using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000647 RID: 1607
	[ComVisible(true)]
	public abstract class AsymmetricSignatureFormatter
	{
		// Token: 0x060045B6 RID: 17846
		public abstract void SetKey(AsymmetricAlgorithm key);

		// Token: 0x060045B7 RID: 17847
		public abstract void SetHashAlgorithm(string strName);

		// Token: 0x060045B8 RID: 17848 RVA: 0x000F4F6E File Offset: 0x000F316E
		public virtual byte[] CreateSignature(HashAlgorithm hash)
		{
			if (hash == null)
			{
				throw new ArgumentNullException("hash");
			}
			this.SetHashAlgorithm(hash.ToString());
			return this.CreateSignature(hash.Hash);
		}

		// Token: 0x060045B9 RID: 17849
		public abstract byte[] CreateSignature(byte[] rgbHash);
	}
}
