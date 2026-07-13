using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000B0 RID: 176
	[Flags]
	public enum ImplicitUseTargetFlags
	{
		// Token: 0x04000200 RID: 512
		Default = 1,
		// Token: 0x04000201 RID: 513
		Itself = 1,
		// Token: 0x04000202 RID: 514
		Members = 2,
		// Token: 0x04000203 RID: 515
		WithMembers = 3
	}
}
