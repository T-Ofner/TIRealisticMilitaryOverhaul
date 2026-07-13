using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005F5 RID: 1525
	public sealed class MutexAuditRule : AuditRule
	{
		// Token: 0x060042DC RID: 17116 RVA: 0x000EA79E File Offset: 0x000E899E
		public MutexAuditRule(IdentityReference identity, MutexRights eventRights, AuditFlags flags)
			: base(identity, (int)eventRights, false, InheritanceFlags.None, PropagationFlags.None, flags)
		{
		}

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x060042DD RID: 17117 RVA: 0x000EA796 File Offset: 0x000E8996
		public MutexRights MutexRights
		{
			get
			{
				return (MutexRights)base.AccessMask;
			}
		}
	}
}
