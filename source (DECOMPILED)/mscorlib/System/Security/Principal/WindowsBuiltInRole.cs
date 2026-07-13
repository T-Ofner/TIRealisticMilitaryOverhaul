using System;
using System.Runtime.InteropServices;

namespace System.Security.Principal
{
	// Token: 0x0200062D RID: 1581
	[ComVisible(true)]
	[Serializable]
	public enum WindowsBuiltInRole
	{
		// Token: 0x040022F8 RID: 8952
		Administrator = 544,
		// Token: 0x040022F9 RID: 8953
		User,
		// Token: 0x040022FA RID: 8954
		Guest,
		// Token: 0x040022FB RID: 8955
		PowerUser,
		// Token: 0x040022FC RID: 8956
		AccountOperator,
		// Token: 0x040022FD RID: 8957
		SystemOperator,
		// Token: 0x040022FE RID: 8958
		PrintOperator,
		// Token: 0x040022FF RID: 8959
		BackupOperator,
		// Token: 0x04002300 RID: 8960
		Replicator
	}
}
