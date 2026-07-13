using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002F9 RID: 761
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum ParameterAttributes
	{
		// Token: 0x04001295 RID: 4757
		None = 0,
		// Token: 0x04001296 RID: 4758
		In = 1,
		// Token: 0x04001297 RID: 4759
		Out = 2,
		// Token: 0x04001298 RID: 4760
		Lcid = 4,
		// Token: 0x04001299 RID: 4761
		Retval = 8,
		// Token: 0x0400129A RID: 4762
		Optional = 16,
		// Token: 0x0400129B RID: 4763
		ReservedMask = 61440,
		// Token: 0x0400129C RID: 4764
		HasDefault = 4096,
		// Token: 0x0400129D RID: 4765
		HasFieldMarshal = 8192,
		// Token: 0x0400129E RID: 4766
		Reserved3 = 16384,
		// Token: 0x0400129F RID: 4767
		Reserved4 = 32768
	}
}
