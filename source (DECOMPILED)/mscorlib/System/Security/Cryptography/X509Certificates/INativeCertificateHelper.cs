using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020006AC RID: 1708
	internal interface INativeCertificateHelper
	{
		// Token: 0x060048CA RID: 18634
		X509CertificateImpl Import(byte[] data, string password, X509KeyStorageFlags flags);

		// Token: 0x060048CB RID: 18635
		X509CertificateImpl Import(X509Certificate cert);
	}
}
