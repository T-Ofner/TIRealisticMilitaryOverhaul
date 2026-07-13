using System;
using System.Runtime.InteropServices;
using Mono.Security.Cryptography;

namespace System.Security.Cryptography
{
	// Token: 0x020006A2 RID: 1698
	[ComVisible(true)]
	public class RSAPKCS1SignatureDeformatter : AsymmetricSignatureDeformatter
	{
		// Token: 0x060048AE RID: 18606 RVA: 0x00105BC1 File Offset: 0x00103DC1
		public RSAPKCS1SignatureDeformatter()
		{
		}

		// Token: 0x060048AF RID: 18607 RVA: 0x00105BC9 File Offset: 0x00103DC9
		public RSAPKCS1SignatureDeformatter(AsymmetricAlgorithm key)
		{
			this.SetKey(key);
		}

		// Token: 0x060048B0 RID: 18608 RVA: 0x00105BD8 File Offset: 0x00103DD8
		public override void SetHashAlgorithm(string strName)
		{
			if (strName == null)
			{
				throw new ArgumentNullException("strName");
			}
			this.hashName = strName;
		}

		// Token: 0x060048B1 RID: 18609 RVA: 0x00105BEF File Offset: 0x00103DEF
		public override void SetKey(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.rsa = (RSA)key;
		}

		// Token: 0x060048B2 RID: 18610 RVA: 0x00105C0C File Offset: 0x00103E0C
		public override bool VerifySignature(byte[] rgbHash, byte[] rgbSignature)
		{
			if (this.rsa == null)
			{
				throw new CryptographicUnexpectedOperationException(Locale.GetText("No public key available."));
			}
			if (this.hashName == null)
			{
				throw new CryptographicUnexpectedOperationException(Locale.GetText("Missing hash algorithm."));
			}
			if (rgbHash == null)
			{
				throw new ArgumentNullException("rgbHash");
			}
			if (rgbSignature == null)
			{
				throw new ArgumentNullException("rgbSignature");
			}
			return PKCS1.Verify_v15(this.rsa, this.hashName, rgbHash, rgbSignature);
		}

		// Token: 0x04002607 RID: 9735
		private RSA rsa;

		// Token: 0x04002608 RID: 9736
		private string hashName;
	}
}
