using System;
using System.Runtime.InteropServices;

namespace System.Security
{
	// Token: 0x02000547 RID: 1351
	[ComVisible(true)]
	[Serializable]
	public enum PolicyLevelType
	{
		// Token: 0x04001F5B RID: 8027
		User,
		// Token: 0x04001F5C RID: 8028
		Machine,
		// Token: 0x04001F5D RID: 8029
		Enterprise,
		// Token: 0x04001F5E RID: 8030
		AppDomain
	}
}
