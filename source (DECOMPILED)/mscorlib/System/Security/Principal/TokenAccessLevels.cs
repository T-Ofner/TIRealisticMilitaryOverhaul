using System;
using System.Runtime.InteropServices;

namespace System.Security.Principal
{
	// Token: 0x02000628 RID: 1576
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum TokenAccessLevels
	{
		// Token: 0x04002277 RID: 8823
		AssignPrimary = 1,
		// Token: 0x04002278 RID: 8824
		Duplicate = 2,
		// Token: 0x04002279 RID: 8825
		Impersonate = 4,
		// Token: 0x0400227A RID: 8826
		Query = 8,
		// Token: 0x0400227B RID: 8827
		QuerySource = 16,
		// Token: 0x0400227C RID: 8828
		AdjustPrivileges = 32,
		// Token: 0x0400227D RID: 8829
		AdjustGroups = 64,
		// Token: 0x0400227E RID: 8830
		AdjustDefault = 128,
		// Token: 0x0400227F RID: 8831
		AdjustSessionId = 256,
		// Token: 0x04002280 RID: 8832
		Read = 131080,
		// Token: 0x04002281 RID: 8833
		Write = 131296,
		// Token: 0x04002282 RID: 8834
		AllAccess = 983551,
		// Token: 0x04002283 RID: 8835
		MaximumAllowed = 33554432
	}
}
