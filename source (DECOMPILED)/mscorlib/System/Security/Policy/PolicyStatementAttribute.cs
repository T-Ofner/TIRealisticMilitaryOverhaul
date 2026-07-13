using System;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x02000577 RID: 1399
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum PolicyStatementAttribute
	{
		// Token: 0x04001FF8 RID: 8184
		Nothing = 0,
		// Token: 0x04001FF9 RID: 8185
		Exclusive = 1,
		// Token: 0x04001FFA RID: 8186
		LevelFinal = 2,
		// Token: 0x04001FFB RID: 8187
		All = 3
	}
}
