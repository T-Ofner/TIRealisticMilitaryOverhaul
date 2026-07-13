using System;

namespace UnityEngine
{
	// Token: 0x02000235 RID: 565
	[Flags]
	public enum DrivenTransformProperties
	{
		// Token: 0x040007F5 RID: 2037
		None = 0,
		// Token: 0x040007F6 RID: 2038
		All = -1,
		// Token: 0x040007F7 RID: 2039
		AnchoredPositionX = 2,
		// Token: 0x040007F8 RID: 2040
		AnchoredPositionY = 4,
		// Token: 0x040007F9 RID: 2041
		AnchoredPositionZ = 8,
		// Token: 0x040007FA RID: 2042
		Rotation = 16,
		// Token: 0x040007FB RID: 2043
		ScaleX = 32,
		// Token: 0x040007FC RID: 2044
		ScaleY = 64,
		// Token: 0x040007FD RID: 2045
		ScaleZ = 128,
		// Token: 0x040007FE RID: 2046
		AnchorMinX = 256,
		// Token: 0x040007FF RID: 2047
		AnchorMinY = 512,
		// Token: 0x04000800 RID: 2048
		AnchorMaxX = 1024,
		// Token: 0x04000801 RID: 2049
		AnchorMaxY = 2048,
		// Token: 0x04000802 RID: 2050
		SizeDeltaX = 4096,
		// Token: 0x04000803 RID: 2051
		SizeDeltaY = 8192,
		// Token: 0x04000804 RID: 2052
		PivotX = 16384,
		// Token: 0x04000805 RID: 2053
		PivotY = 32768,
		// Token: 0x04000806 RID: 2054
		AnchoredPosition = 6,
		// Token: 0x04000807 RID: 2055
		AnchoredPosition3D = 14,
		// Token: 0x04000808 RID: 2056
		Scale = 224,
		// Token: 0x04000809 RID: 2057
		AnchorMin = 768,
		// Token: 0x0400080A RID: 2058
		AnchorMax = 3072,
		// Token: 0x0400080B RID: 2059
		Anchors = 3840,
		// Token: 0x0400080C RID: 2060
		SizeDelta = 12288,
		// Token: 0x0400080D RID: 2061
		Pivot = 49152
	}
}
