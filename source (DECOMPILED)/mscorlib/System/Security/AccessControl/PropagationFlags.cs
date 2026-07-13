using System;

namespace System.Security.AccessControl
{
	// Token: 0x02000607 RID: 1543
	[Flags]
	public enum PropagationFlags
	{
		// Token: 0x040021E8 RID: 8680
		None = 0,
		// Token: 0x040021E9 RID: 8681
		NoPropagateInherit = 1,
		// Token: 0x040021EA RID: 8682
		InheritOnly = 2
	}
}
