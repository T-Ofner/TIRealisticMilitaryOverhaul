using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020006A8 RID: 1704
	[Flags]
	public enum X509KeyStorageFlags
	{
		// Token: 0x04002622 RID: 9762
		DefaultKeySet = 0,
		// Token: 0x04002623 RID: 9763
		UserKeySet = 1,
		// Token: 0x04002624 RID: 9764
		MachineKeySet = 2,
		// Token: 0x04002625 RID: 9765
		Exportable = 4,
		// Token: 0x04002626 RID: 9766
		UserProtected = 8,
		// Token: 0x04002627 RID: 9767
		PersistKeySet = 16,
		// Token: 0x04002628 RID: 9768
		EphemeralKeySet = 32
	}
}
