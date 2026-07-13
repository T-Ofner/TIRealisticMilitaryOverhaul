using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002DC RID: 732
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum EventAttributes
	{
		// Token: 0x040011A6 RID: 4518
		None = 0,
		// Token: 0x040011A7 RID: 4519
		SpecialName = 512,
		// Token: 0x040011A8 RID: 4520
		ReservedMask = 1024,
		// Token: 0x040011A9 RID: 4521
		RTSpecialName = 1024
	}
}
