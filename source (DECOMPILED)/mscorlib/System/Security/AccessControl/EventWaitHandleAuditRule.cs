using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005E7 RID: 1511
	public sealed class EventWaitHandleAuditRule : AuditRule
	{
		// Token: 0x06004257 RID: 16983 RVA: 0x000EB14E File Offset: 0x000E934E
		public EventWaitHandleAuditRule(IdentityReference identity, EventWaitHandleRights eventRights, AuditFlags flags)
			: base(identity, (int)eventRights, false, InheritanceFlags.None, PropagationFlags.None, flags)
		{
			if (eventRights < EventWaitHandleRights.Modify || eventRights > EventWaitHandleRights.FullControl)
			{
				throw new ArgumentOutOfRangeException("eventRights");
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06004258 RID: 16984 RVA: 0x000EA796 File Offset: 0x000E8996
		public EventWaitHandleRights EventWaitHandleRights
		{
			get
			{
				return (EventWaitHandleRights)base.AccessMask;
			}
		}
	}
}
