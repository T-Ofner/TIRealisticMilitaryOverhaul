using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005E6 RID: 1510
	public sealed class EventWaitHandleAccessRule : AccessRule
	{
		// Token: 0x06004254 RID: 16980 RVA: 0x000EA778 File Offset: 0x000E8978
		public EventWaitHandleAccessRule(IdentityReference identity, EventWaitHandleRights eventRights, AccessControlType type)
			: base(identity, (int)eventRights, false, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow)
		{
		}

		// Token: 0x06004255 RID: 16981 RVA: 0x000EB13E File Offset: 0x000E933E
		public EventWaitHandleAccessRule(string identity, EventWaitHandleRights eventRights, AccessControlType type)
			: this(new NTAccount(identity), eventRights, type)
		{
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06004256 RID: 16982 RVA: 0x000EA796 File Offset: 0x000E8996
		public EventWaitHandleRights EventWaitHandleRights
		{
			get
			{
				return (EventWaitHandleRights)base.AccessMask;
			}
		}
	}
}
