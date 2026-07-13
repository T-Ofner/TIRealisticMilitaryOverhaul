using System;

namespace System.IO
{
	// Token: 0x020003DC RID: 988
	internal enum MonoFileType
	{
		// Token: 0x04001817 RID: 6167
		Unknown,
		// Token: 0x04001818 RID: 6168
		Disk,
		// Token: 0x04001819 RID: 6169
		Char,
		// Token: 0x0400181A RID: 6170
		Pipe,
		// Token: 0x0400181B RID: 6171
		Remote = 32768
	}
}
