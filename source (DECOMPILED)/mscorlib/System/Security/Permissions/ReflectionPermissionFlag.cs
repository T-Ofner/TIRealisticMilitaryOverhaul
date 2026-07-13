using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005AB RID: 1451
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum ReflectionPermissionFlag
	{
		// Token: 0x040020B7 RID: 8375
		NoFlags = 0,
		// Token: 0x040020B8 RID: 8376
		[Obsolete("not used anymore")]
		TypeInformation = 1,
		// Token: 0x040020B9 RID: 8377
		MemberAccess = 2,
		// Token: 0x040020BA RID: 8378
		[Obsolete]
		ReflectionEmit = 4,
		// Token: 0x040020BB RID: 8379
		[Obsolete]
		AllFlags = 7,
		// Token: 0x040020BC RID: 8380
		[ComVisible(false)]
		RestrictedMemberAccess = 8
	}
}
