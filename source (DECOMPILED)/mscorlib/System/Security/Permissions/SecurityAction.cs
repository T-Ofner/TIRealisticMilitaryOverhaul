using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005AF RID: 1455
	[ComVisible(true)]
	[Serializable]
	public enum SecurityAction
	{
		// Token: 0x040020CE RID: 8398
		Demand = 2,
		// Token: 0x040020CF RID: 8399
		Assert,
		// Token: 0x040020D0 RID: 8400
		[Obsolete("This requests should not be used")]
		Deny,
		// Token: 0x040020D1 RID: 8401
		PermitOnly,
		// Token: 0x040020D2 RID: 8402
		LinkDemand,
		// Token: 0x040020D3 RID: 8403
		InheritanceDemand,
		// Token: 0x040020D4 RID: 8404
		[Obsolete("This requests should not be used")]
		RequestMinimum,
		// Token: 0x040020D5 RID: 8405
		[Obsolete("This requests should not be used")]
		RequestOptional,
		// Token: 0x040020D6 RID: 8406
		[Obsolete("This requests should not be used")]
		RequestRefuse
	}
}
