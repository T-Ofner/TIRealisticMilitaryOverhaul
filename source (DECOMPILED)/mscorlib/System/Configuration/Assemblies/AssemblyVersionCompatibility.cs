using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Assemblies
{
	// Token: 0x02000262 RID: 610
	[ComVisible(true)]
	[Serializable]
	public enum AssemblyVersionCompatibility
	{
		// Token: 0x04000FB6 RID: 4022
		SameMachine = 1,
		// Token: 0x04000FB7 RID: 4023
		SameProcess,
		// Token: 0x04000FB8 RID: 4024
		SameDomain
	}
}
