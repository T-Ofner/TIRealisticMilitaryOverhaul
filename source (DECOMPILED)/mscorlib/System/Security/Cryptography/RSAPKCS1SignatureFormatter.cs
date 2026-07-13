using System;
using System.Runtime.InteropServices;
using Mono.Security.Cryptography;

namespace System.Security.Cryptography
{
	// Token: 0x020006A3 RID: 1699
	[ComVisible(true)]
	public class RSAPKCS1SignatureFormatter : AsymmetricSignatureFormatter
	{
		// Token: 0x060048B3 RID: 18611 RVA: 0x00105C78 File Offset: 0x00103E78
		public RSAPKCS1SignatureFormatter()
		{
		}

		// Token: 0x060048B4 RID: 18612 RVA: 0x00105C80 File Offset: 0x00103E80
		public RSAPKCS1SignatureFormatter(AsymmetricAlgorithm key)
		{
			this.SetKey(key);
		}

		// Token: 0x060048B5 RID: 18613 RVA: 0x00105C90 File Offset: 0x00103E90
		public override byte[] CreateSignature(byte[] rgbHash)
		{
			if (this.rsa == null)
			{
				throw new CryptographicUnexpectedOperationException(Locale.GetText("No key pair available."));
			}
			if (this.hash == null)
			{
				throw new CryptographicUnexpectedOperationException(Locale.GetText("Missing hash algorithm."));
			}
			if (rgbHash == null)
			{
				throw new ArgumentNullException("rgbHash");
			}
			return PKCS1.Sign_v15(this.rsa, this.hash, rgbHash);
		}

		// Token: 0x060048B6 RID: 18614 RVA: 0x00105CED File Offset: 0x00103EED
		public override void SetHashAlgorithm(string strName)
		{
			if (strName == null)
			{
				throw new ArgumentNullException("strName");
			}
			this.hash = strName;
		}

		// Token: 0x060048B7 RID: 18615 RVA: 0x00105D04 File Offset: 0x00103F04
		public override void SetKey(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.rsa = (RSA)key;
		}

		// Token: 0x04002609 RID: 9737
		private RSA rsa;

		// Token: 0x0400260A RID: 9738
		private string hash;
	}
}
