using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Assemblies
{
	// Token: 0x02000261 RID: 609
	[ComVisible(true)]
	[Serializable]
	public enum AssemblyHashAlgorithm
	{
		// Token: 0x04000FAF RID: 4015
		None,
		// Token: 0x04000FB0 RID: 4016
		MD5 = 32771,
		// Token: 0x04000FB1 RID: 4017
		SHA1,
		// Token: 0x04000FB2 RID: 4018
		SHA256 = 32780,
		// Token: 0x04000FB3 RID: 4019
		SHA384,
		// Token: 0x04000FB4 RID: 4020
		SHA512
	}
}
