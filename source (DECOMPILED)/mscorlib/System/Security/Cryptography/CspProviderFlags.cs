using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000650 RID: 1616
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum CspProviderFlags
	{
		// Token: 0x040023EC RID: 9196
		NoFlags = 0,
		// Token: 0x040023ED RID: 9197
		UseMachineKeyStore = 1,
		// Token: 0x040023EE RID: 9198
		UseDefaultKeyContainer = 2,
		// Token: 0x040023EF RID: 9199
		UseNonExportableKey = 4,
		// Token: 0x040023F0 RID: 9200
		UseExistingKey = 8,
		// Token: 0x040023F1 RID: 9201
		UseArchivableKey = 16,
		// Token: 0x040023F2 RID: 9202
		UseUserProtectedKey = 32,
		// Token: 0x040023F3 RID: 9203
		NoPrompt = 64,
		// Token: 0x040023F4 RID: 9204
		CreateEphemeralKey = 128
	}
}
