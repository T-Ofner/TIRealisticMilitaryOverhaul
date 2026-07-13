using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000646 RID: 1606
	[ComVisible(true)]
	public abstract class AsymmetricSignatureDeformatter
	{
		// Token: 0x060045B1 RID: 17841
		public abstract void SetKey(AsymmetricAlgorithm key);

		// Token: 0x060045B2 RID: 17842
		public abstract void SetHashAlgorithm(string strName);

		// Token: 0x060045B3 RID: 17843 RVA: 0x000F4F45 File Offset: 0x000F3145
		public virtual bool VerifySignature(HashAlgorithm hash, byte[] rgbSignature)
		{
			if (hash == null)
			{
				throw new ArgumentNullException("hash");
			}
			this.SetHashAlgorithm(hash.ToString());
			return this.VerifySignature(hash.Hash, rgbSignature);
		}

		// Token: 0x060045B4 RID: 17844
		public abstract bool VerifySignature(byte[] rgbHash, byte[] rgbSignature);
	}
}
