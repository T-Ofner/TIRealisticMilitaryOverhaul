using System;
using System.Runtime.InteropServices;

namespace System.Security
{
	// Token: 0x02000551 RID: 1361
	[ComVisible(true)]
	[Serializable]
	public enum SecurityZone
	{
		// Token: 0x04001F8F RID: 8079
		MyComputer,
		// Token: 0x04001F90 RID: 8080
		Intranet,
		// Token: 0x04001F91 RID: 8081
		Trusted,
		// Token: 0x04001F92 RID: 8082
		Internet,
		// Token: 0x04001F93 RID: 8083
		Untrusted,
		// Token: 0x04001F94 RID: 8084
		NoZone = -1
	}
}
