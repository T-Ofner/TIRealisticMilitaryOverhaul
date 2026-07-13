using System;

namespace System.Security.AccessControl
{
	// Token: 0x0200060D RID: 1549
	[Flags]
	public enum RegistryRights
	{
		// Token: 0x040021F5 RID: 8693
		QueryValues = 1,
		// Token: 0x040021F6 RID: 8694
		SetValue = 2,
		// Token: 0x040021F7 RID: 8695
		CreateSubKey = 4,
		// Token: 0x040021F8 RID: 8696
		EnumerateSubKeys = 8,
		// Token: 0x040021F9 RID: 8697
		Notify = 16,
		// Token: 0x040021FA RID: 8698
		CreateLink = 32,
		// Token: 0x040021FB RID: 8699
		Delete = 65536,
		// Token: 0x040021FC RID: 8700
		ReadPermissions = 131072,
		// Token: 0x040021FD RID: 8701
		WriteKey = 131078,
		// Token: 0x040021FE RID: 8702
		ReadKey = 131097,
		// Token: 0x040021FF RID: 8703
		ExecuteKey = 131097,
		// Token: 0x04002200 RID: 8704
		ChangePermissions = 262144,
		// Token: 0x04002201 RID: 8705
		TakeOwnership = 524288,
		// Token: 0x04002202 RID: 8706
		FullControl = 983103
	}
}
