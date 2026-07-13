using System;
using System.Security.Permissions;

namespace System.Reflection.Emit
{
	// Token: 0x02000344 RID: 836
	internal struct RefEmitPermissionSet
	{
		// Token: 0x060024F3 RID: 9459 RVA: 0x00084C9A File Offset: 0x00082E9A
		public RefEmitPermissionSet(SecurityAction action, string pset)
		{
			this.action = action;
			this.pset = pset;
		}

		// Token: 0x0400138B RID: 5003
		public SecurityAction action;

		// Token: 0x0400138C RID: 5004
		public string pset;
	}
}
