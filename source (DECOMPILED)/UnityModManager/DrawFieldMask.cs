using System;

namespace UnityModManagerNet
{
	/// <summary>
	/// [0.18.0]
	/// </summary>
	// Token: 0x02000012 RID: 18
	[Flags]
	public enum DrawFieldMask
	{
		// Token: 0x0400004A RID: 74
		Any = 0,
		// Token: 0x0400004B RID: 75
		Public = 1,
		// Token: 0x0400004C RID: 76
		Serialized = 2,
		// Token: 0x0400004D RID: 77
		SkipNotSerialized = 4,
		// Token: 0x0400004E RID: 78
		OnlyDrawAttr = 8
	}
}
