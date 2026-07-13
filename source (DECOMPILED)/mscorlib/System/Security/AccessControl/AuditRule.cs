using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005CD RID: 1485
	public abstract class AuditRule : AuthorizationRule
	{
		// Token: 0x0600417F RID: 16767 RVA: 0x000E8FFC File Offset: 0x000E71FC
		protected AuditRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags auditFlags)
			: base(identity, accessMask, isInherited, inheritanceFlags, propagationFlags)
		{
			if (auditFlags != ((AuditFlags.Success | AuditFlags.Failure) & auditFlags))
			{
				throw new ArgumentException("Invalid audit flags.", "auditFlags");
			}
			this.auditFlags = auditFlags;
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06004180 RID: 16768 RVA: 0x000E902B File Offset: 0x000E722B
		public AuditFlags AuditFlags
		{
			get
			{
				return this.auditFlags;
			}
		}

		// Token: 0x0400214F RID: 8527
		private AuditFlags auditFlags;
	}
}
