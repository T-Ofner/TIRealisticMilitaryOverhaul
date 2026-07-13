using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002F3 RID: 755
	[Flags]
	[ComVisible(true)]
	public enum ExceptionHandlingClauseOptions
	{
		// Token: 0x04001278 RID: 4728
		Clause = 0,
		// Token: 0x04001279 RID: 4729
		Filter = 1,
		// Token: 0x0400127A RID: 4730
		Finally = 2,
		// Token: 0x0400127B RID: 4731
		Fault = 4
	}
}
