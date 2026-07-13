using System;
using System.Runtime.InteropServices;

namespace Microsoft.Win32
{
	// Token: 0x020000AE RID: 174
	[ComVisible(true)]
	[Serializable]
	public enum RegistryHive
	{
		// Token: 0x04000616 RID: 1558
		ClassesRoot = -2147483648,
		// Token: 0x04000617 RID: 1559
		CurrentConfig = -2147483643,
		// Token: 0x04000618 RID: 1560
		CurrentUser = -2147483647,
		// Token: 0x04000619 RID: 1561
		DynData = -2147483642,
		// Token: 0x0400061A RID: 1562
		LocalMachine = -2147483646,
		// Token: 0x0400061B RID: 1563
		PerformanceData = -2147483644,
		// Token: 0x0400061C RID: 1564
		Users = -2147483645
	}
}
