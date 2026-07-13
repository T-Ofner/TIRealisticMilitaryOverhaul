using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005F4 RID: 1524
	public sealed class MutexAccessRule : AccessRule
	{
		// Token: 0x060042D9 RID: 17113 RVA: 0x000EC0BC File Offset: 0x000EA2BC
		public MutexAccessRule(IdentityReference identity, MutexRights eventRights, AccessControlType type)
			: base(identity, (int)eventRights, false, InheritanceFlags.None, PropagationFlags.None, type)
		{
		}

		// Token: 0x060042DA RID: 17114 RVA: 0x000EC0CA File Offset: 0x000EA2CA
		public MutexAccessRule(string identity, MutexRights eventRights, AccessControlType type)
			: this(new NTAccount(identity), eventRights, type)
		{
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x060042DB RID: 17115 RVA: 0x000EA796 File Offset: 0x000E8996
		public MutexRights MutexRights
		{
			get
			{
				return (MutexRights)base.AccessMask;
			}
		}
	}
}
