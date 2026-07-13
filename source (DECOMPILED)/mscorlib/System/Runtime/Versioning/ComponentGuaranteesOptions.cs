using System;

namespace System.Runtime.Versioning
{
	// Token: 0x020006BC RID: 1724
	[Flags]
	[Serializable]
	public enum ComponentGuaranteesOptions
	{
		// Token: 0x04002683 RID: 9859
		None = 0,
		// Token: 0x04002684 RID: 9860
		Exchange = 1,
		// Token: 0x04002685 RID: 9861
		Stable = 2,
		// Token: 0x04002686 RID: 9862
		SideBySide = 4
	}
}
