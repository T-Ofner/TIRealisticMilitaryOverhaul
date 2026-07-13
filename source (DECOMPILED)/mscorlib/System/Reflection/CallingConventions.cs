using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002DA RID: 730
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum CallingConventions
	{
		// Token: 0x0400119F RID: 4511
		Standard = 1,
		// Token: 0x040011A0 RID: 4512
		VarArgs = 2,
		// Token: 0x040011A1 RID: 4513
		Any = 3,
		// Token: 0x040011A2 RID: 4514
		HasThis = 32,
		// Token: 0x040011A3 RID: 4515
		ExplicitThis = 64
	}
}
