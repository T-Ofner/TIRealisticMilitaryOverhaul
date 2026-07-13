using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000BA RID: 186
	[Flags]
	public enum CollectionAccessType
	{
		// Token: 0x0400020C RID: 524
		None = 0,
		// Token: 0x0400020D RID: 525
		Read = 1,
		// Token: 0x0400020E RID: 526
		ModifyExistingContent = 2,
		// Token: 0x0400020F RID: 527
		UpdatedContent = 6
	}
}
