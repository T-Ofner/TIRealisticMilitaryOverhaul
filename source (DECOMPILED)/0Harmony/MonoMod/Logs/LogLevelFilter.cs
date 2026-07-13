using System;

namespace MonoMod.Logs
{
	// Token: 0x020007FB RID: 2043
	[Flags]
	internal enum LogLevelFilter
	{
		// Token: 0x04003953 RID: 14675
		None = 0,
		// Token: 0x04003954 RID: 14676
		Spam = 1,
		// Token: 0x04003955 RID: 14677
		Trace = 2,
		// Token: 0x04003956 RID: 14678
		Info = 4,
		// Token: 0x04003957 RID: 14679
		Warning = 8,
		// Token: 0x04003958 RID: 14680
		Error = 16,
		// Token: 0x04003959 RID: 14681
		Assert = 32,
		// Token: 0x0400395A RID: 14682
		DefaultFilter = -2
	}
}
