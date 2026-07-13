using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002FC RID: 764
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum PropertyAttributes
	{
		// Token: 0x040012A4 RID: 4772
		None = 0,
		// Token: 0x040012A5 RID: 4773
		SpecialName = 512,
		// Token: 0x040012A6 RID: 4774
		ReservedMask = 62464,
		// Token: 0x040012A7 RID: 4775
		RTSpecialName = 1024,
		// Token: 0x040012A8 RID: 4776
		HasDefault = 4096,
		// Token: 0x040012A9 RID: 4777
		Reserved2 = 8192,
		// Token: 0x040012AA RID: 4778
		Reserved3 = 16384,
		// Token: 0x040012AB RID: 4779
		Reserved4 = 32768
	}
}
