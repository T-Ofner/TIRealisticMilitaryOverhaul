using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005EC RID: 1516
	public sealed class FileSystemAuditRule : AuditRule
	{
		// Token: 0x06004275 RID: 17013 RVA: 0x000EB22E File Offset: 0x000E942E
		public FileSystemAuditRule(IdentityReference identity, FileSystemRights fileSystemRights, AuditFlags flags)
			: this(identity, fileSystemRights, InheritanceFlags.None, PropagationFlags.None, flags)
		{
		}

		// Token: 0x06004276 RID: 17014 RVA: 0x000EB23B File Offset: 0x000E943B
		public FileSystemAuditRule(string identity, FileSystemRights fileSystemRights, AuditFlags flags)
			: this(new NTAccount(identity), fileSystemRights, flags)
		{
		}

		// Token: 0x06004277 RID: 17015 RVA: 0x000EB24B File Offset: 0x000E944B
		public FileSystemAuditRule(IdentityReference identity, FileSystemRights fileSystemRights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
			: this(identity, fileSystemRights, false, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x06004278 RID: 17016 RVA: 0x000E907E File Offset: 0x000E727E
		internal FileSystemAuditRule(IdentityReference identity, FileSystemRights fileSystemRights, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
			: base(identity, (int)fileSystemRights, isInherited, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x06004279 RID: 17017 RVA: 0x000EB25B File Offset: 0x000E945B
		public FileSystemAuditRule(string identity, FileSystemRights fileSystemRights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
			: this(new NTAccount(identity), fileSystemRights, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x0600427A RID: 17018 RVA: 0x000EA796 File Offset: 0x000E8996
		public FileSystemRights FileSystemRights
		{
			get
			{
				return (FileSystemRights)base.AccessMask;
			}
		}
	}
}
