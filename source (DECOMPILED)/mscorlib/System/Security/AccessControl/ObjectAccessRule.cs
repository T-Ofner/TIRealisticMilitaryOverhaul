using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x02000600 RID: 1536
	public abstract class ObjectAccessRule : AccessRule
	{
		// Token: 0x06004325 RID: 17189 RVA: 0x000EC7D9 File Offset: 0x000EA9D9
		protected ObjectAccessRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, Guid objectType, Guid inheritedObjectType, AccessControlType type)
			: base(identity, accessMask, isInherited, inheritanceFlags, propagationFlags, type)
		{
			this.object_type = objectType;
			this.inherited_object_type = inheritedObjectType;
		}

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06004326 RID: 17190 RVA: 0x000EC7FA File Offset: 0x000EA9FA
		public Guid InheritedObjectType
		{
			get
			{
				return this.inherited_object_type;
			}
		}

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06004327 RID: 17191 RVA: 0x000EC804 File Offset: 0x000EAA04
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

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06004328 RID: 17192 RVA: 0x000EC840 File Offset: 0x000EAA40
		public Guid ObjectType
		{
			get
			{
				return this.object_type;
			}
		}

		// Token: 0x040021D9 RID: 8665
		private Guid object_type;

		// Token: 0x040021DA RID: 8666
		private Guid inherited_object_type;
	}
}
