using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000922 RID: 2338
	[Flags]
	public enum RegistrationConnectionType
	{
		// Token: 0x04002DD2 RID: 11730
		MultipleUse = 1,
		// Token: 0x04002DD3 RID: 11731
		MultiSeparate = 2,
		// Token: 0x04002DD4 RID: 11732
		SingleUse = 0,
		// Token: 0x04002DD5 RID: 11733
		Suspended = 4,
		// Token: 0x04002DD6 RID: 11734
		Surrogate = 8
	}
}
