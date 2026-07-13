using System;

namespace System.Security.AccessControl
{
	// Token: 0x02000602 RID: 1538
	[Flags]
	public enum ObjectAceFlags
	{
		// Token: 0x040021DF RID: 8671
		None = 0,
		// Token: 0x040021E0 RID: 8672
		ObjectAceTypePresent = 1,
		// Token: 0x040021E1 RID: 8673
		InheritedObjectAceTypePresent = 2
	}
}
