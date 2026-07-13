using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x0200060B RID: 1547
	public sealed class RegistryAccessRule : AccessRule
	{
		// Token: 0x060043C5 RID: 17349 RVA: 0x000EDFED File Offset: 0x000EC1ED
		public RegistryAccessRule(IdentityReference identity, RegistryRights registryRights, AccessControlType type)
			: this(identity, registryRights, InheritanceFlags.None, PropagationFlags.None, type)
		{
		}

		// Token: 0x060043C6 RID: 17350 RVA: 0x000EDFFA File Offset: 0x000EC1FA
		public RegistryAccessRule(string identity, RegistryRights registryRights, AccessControlType type)
			: this(new NTAccount(identity), registryRights, type)
		{
		}

		// Token: 0x060043C7 RID: 17351 RVA: 0x000EE00A File Offset: 0x000EC20A
		public RegistryAccessRule(IdentityReference identity, RegistryRights registryRights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
			: this(identity, registryRights, false, inheritanceFlags, propagationFlags, type)
		{
		}

		// Token: 0x060043C8 RID: 17352 RVA: 0x000E8F6C File Offset: 0x000E716C
		internal RegistryAccessRule(IdentityReference identity, RegistryRights registryRights, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
			: base(identity, (int)registryRights, isInherited, inheritanceFlags, propagationFlags, type)
		{
		}

		// Token: 0x060043C9 RID: 17353 RVA: 0x000EE01A File Offset: 0x000EC21A
		public RegistryAccessRule(string identity, RegistryRights registryRights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
			: this(new NTAccount(identity), registryRights, inheritanceFlags, propagationFlags, type)
		{
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x060043CA RID: 17354 RVA: 0x000EA796 File Offset: 0x000E8996
		public RegistryRights RegistryRights
		{
			get
			{
				return (RegistryRights)base.AccessMask;
			}
		}
	}
}
