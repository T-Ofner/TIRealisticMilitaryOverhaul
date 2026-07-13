using System;

namespace UnityModManagerNet
{
	/// <summary>
	/// [0.18.0]
	/// </summary>
	// Token: 0x02000022 RID: 34
	[Flags]
	public enum CopyFieldMask
	{
		// Token: 0x04000072 RID: 114
		Any = 0,
		// Token: 0x04000073 RID: 115
		Matching = 1,
		// Token: 0x04000074 RID: 116
		Public = 2,
		// Token: 0x04000075 RID: 117
		Serialized = 4,
		// Token: 0x04000076 RID: 118
		SkipNotSerialized = 8,
		// Token: 0x04000077 RID: 119
		OnlyCopyAttr = 16
	}
}
