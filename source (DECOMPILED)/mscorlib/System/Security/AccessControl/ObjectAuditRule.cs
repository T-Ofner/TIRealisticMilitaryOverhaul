using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x02000603 RID: 1539
	public abstract class ObjectAuditRule : AuditRule
	{
		// Token: 0x0600433B RID: 17211 RVA: 0x000ECC92 File Offset: 0x000EAE92
		protected ObjectAuditRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, Guid objectType, Guid inheritedObjectType, AuditFlags auditFlags)
			: base(identity, accessMask, isInherited, inheritanceFlags, propagationFlags, auditFlags)
		{
			this.object_type = objectType;
			this.inherited_object_type = inheritedObjectType;
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x0600433C RID: 17212 RVA: 0x000ECCB3 File Offset: 0x000EAEB3
		public Guid InheritedObjectType
		{
			get
			{
				return this.inherited_object_type;
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x0600433D RID: 17213 RVA: 0x000ECCBC File Offset: 0x000EAEBC
		public ObjectAceFlags ObjectFlags
		{
			get
			{
				ObjectAceFlags objectAceFlags = ObjectAceFlags.None;
				if (this.object_type != Guid.Empty)
				{
					objectAceFlags |= ObjectAceFlags.ObjectAceTypePresent;
				}
				if (this.inherited_object_type != Guid.Empty)
				{
					objectAceFlags |= ObjectAceFlags.InheritedObjectAceTypePresent;
				}
				return objectAceFlags;
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x0600433E RID: 17214 RVA: 0x000ECCF8 File Offset: 0x000EAEF8
		public Guid ObjectType
		{
			get
			{
				return this.object_type;
			}
		}

		// Token: 0x040021E2 RID: 8674
		private Guid inherited_object_type;

		// Token: 0x040021E3 RID: 8675
		private Guid object_type;
	}
}
