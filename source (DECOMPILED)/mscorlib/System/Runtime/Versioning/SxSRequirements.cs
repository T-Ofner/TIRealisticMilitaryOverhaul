using System;

namespace System.Runtime.Versioning
{
	// Token: 0x020006C3 RID: 1731
	[Flags]
	internal enum SxSRequirements
	{
		// Token: 0x04002696 RID: 9878
		None = 0,
		// Token: 0x04002697 RID: 9879
		AppDomainID = 1,
		// Token: 0x04002698 RID: 9880
		ProcessID = 2,
		// Token: 0x04002699 RID: 9881
		CLRInstanceID = 4,
		// Token: 0x0400269A RID: 9882
		AssemblyName = 8,
		// Token: 0x0400269B RID: 9883
		TypeName = 16
	}
}
