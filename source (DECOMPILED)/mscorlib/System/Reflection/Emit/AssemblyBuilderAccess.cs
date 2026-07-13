using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000349 RID: 841
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum AssemblyBuilderAccess
	{
		// Token: 0x040013C1 RID: 5057
		Run = 1,
		// Token: 0x040013C2 RID: 5058
		Save = 2,
		// Token: 0x040013C3 RID: 5059
		RunAndSave = 3,
		// Token: 0x040013C4 RID: 5060
		ReflectionOnly = 6,
		// Token: 0x040013C5 RID: 5061
		RunAndCollect = 9
	}
}
