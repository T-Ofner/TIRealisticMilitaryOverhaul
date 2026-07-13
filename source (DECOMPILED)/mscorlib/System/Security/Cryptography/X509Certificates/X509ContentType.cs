using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020006A7 RID: 1703
	public enum X509ContentType
	{
		// Token: 0x04002619 RID: 9753
		Unknown,
		// Token: 0x0400261A RID: 9754
		Cert,
		// Token: 0x0400261B RID: 9755
		SerializedCert,
		// Token: 0x0400261C RID: 9756
		Pfx,
		// Token: 0x0400261D RID: 9757
		Pkcs12 = 3,
		// Token: 0x0400261E RID: 9758
		SerializedStore,
		// Token: 0x0400261F RID: 9759
		Pkcs7,
		// Token: 0x04002620 RID: 9760
		Authenticode
	}
}
