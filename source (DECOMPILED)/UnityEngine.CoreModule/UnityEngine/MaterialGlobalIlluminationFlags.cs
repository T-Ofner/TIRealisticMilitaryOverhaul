using System;

namespace UnityEngine
{
	// Token: 0x02000168 RID: 360
	[Flags]
	public enum MaterialGlobalIlluminationFlags
	{
		// Token: 0x040004E8 RID: 1256
		None = 0,
		// Token: 0x040004E9 RID: 1257
		RealtimeEmissive = 1,
		// Token: 0x040004EA RID: 1258
		BakedEmissive = 2,
		// Token: 0x040004EB RID: 1259
		EmissiveIsBlack = 4,
		// Token: 0x040004EC RID: 1260
		AnyEmissive = 3
	}
}
