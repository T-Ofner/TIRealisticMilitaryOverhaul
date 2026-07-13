using System;

namespace System.Security.AccessControl
{
	// Token: 0x020005E8 RID: 1512
	[Flags]
	public enum EventWaitHandleRights
	{
		// Token: 0x0400219D RID: 8605
		Modify = 2,
		// Token: 0x0400219E RID: 8606
		Delete = 65536,
		// Token: 0x0400219F RID: 8607
		ReadPermissions = 131072,
		// Token: 0x040021A0 RID: 8608
		ChangePermissions = 262144,
		// Token: 0x040021A1 RID: 8609
		TakeOwnership = 524288,
		// Token: 0x040021A2 RID: 8610
		Synchronize = 1048576,
		// Token: 0x040021A3 RID: 8611
		FullControl = 2031619
	}
}
