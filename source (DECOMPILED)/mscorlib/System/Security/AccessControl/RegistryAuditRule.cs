using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x0200060C RID: 1548
	public sealed class RegistryAuditRule : AuditRule
	{
		// Token: 0x060043CB RID: 17355 RVA: 0x000EE02E File Offset: 0x000EC22E
		public RegistryAuditRule(IdentityReference identity, RegistryRights registryRights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
			: this(identity, registryRights, false, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x060043CC RID: 17356 RVA: 0x000E907E File Offset: 0x000E727E
		internal RegistryAuditRule(IdentityReference identity, RegistryRights registryRights, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
			: base(identity, (int)registryRights, isInherited, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x060043CD RID: 17357 RVA: 0x000EE03E File Offset: 0x000EC23E
		public RegistryAuditRule(string identity, RegistryRights registryRights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
			: this(new NTAccount(identity), registryRights, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x060043CE RID: 17358 RVA: 0x000EA796 File Offset: 0x000E8996
		public RegistryRights RegistryRights
		{
			get
			{
				return (RegistryRights)base.AccessMask;
			}
		}
	}
}
