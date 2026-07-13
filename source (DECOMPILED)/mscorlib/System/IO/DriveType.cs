using System;
using System.Runtime.InteropServices;

namespace System.IO
{
	// Token: 0x020003CF RID: 975
	[ComVisible(true)]
	[Serializable]
	public enum DriveType
	{
		// Token: 0x040017BC RID: 6076
		CDRom = 5,
		// Token: 0x040017BD RID: 6077
		Fixed = 3,
		// Token: 0x040017BE RID: 6078
		Network,
		// Token: 0x040017BF RID: 6079
		NoRootDirectory = 1,
		// Token: 0x040017C0 RID: 6080
		Ram = 6,
		// Token: 0x040017C1 RID: 6081
		Removable = 2,
		// Token: 0x040017C2 RID: 6082
		Unknown = 0
	}
}
