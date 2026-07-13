using System;

namespace System.Security.Cryptography
{
	// Token: 0x02000690 RID: 1680
	internal class DSASignatureDescription : SignatureDescription
	{
		// Token: 0x060047F2 RID: 18418 RVA: 0x0010120A File Offset: 0x000FF40A
		public DSASignatureDescription()
		{
			base.KeyAlgorithm = "System.Security.Cryptography.DSACryptoServiceProvider";
			base.DigestAlgorithm = "System.Security.Cryptography.SHA1CryptoServiceProvider";
			base.FormatterAlgorithm = "System.Security.Cryptography.DSASignatureFormatter";
			base.DeformatterAlgorithm = "System.Security.Cryptography.DSASignatureDeformatter";
		}
	}
}
