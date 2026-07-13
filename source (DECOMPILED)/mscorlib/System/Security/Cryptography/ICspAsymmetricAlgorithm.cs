using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200069D RID: 1693
	[ComVisible(true)]
	public interface ICspAsymmetricAlgorithm
	{
		// Token: 0x06004890 RID: 18576
		byte[] ExportCspBlob(bool includePrivateParameters);

		// Token: 0x06004891 RID: 18577
		void ImportCspBlob(byte[] rawData);

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06004892 RID: 18578
		CspKeyContainerInfo CspKeyContainerInfo { get; }
	}
}
