using System;

namespace System.Security.AccessControl
{
	// Token: 0x020005F6 RID: 1526
	[Flags]
	public enum MutexRights
	{
		// Token: 0x040021C8 RID: 8648
		Modify = 1,
		// Token: 0x040021C9 RID: 8649
		Delete = 65536,
		// Token: 0x040021CA RID: 8650
		ReadPermissions = 131072,
		// Token: 0x040021CB RID: 8651
		ChangePermissions = 262144,
		// Token: 0x040021CC RID: 8652
		TakeOwnership = 524288,
		// Token: 0x040021CD RID: 8653
		Synchronize = 1048576,
		// Token: 0x040021CE RID: 8654
		FullControl = 2031617
	}
}
