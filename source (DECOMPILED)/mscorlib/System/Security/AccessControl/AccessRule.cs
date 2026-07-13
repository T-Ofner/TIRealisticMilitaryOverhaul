using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005C6 RID: 1478
	public abstract class AccessRule : AuthorizationRule
	{
		// Token: 0x06004171 RID: 16753 RVA: 0x000E8EE8 File Offset: 0x000E70E8
		protected AccessRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
			: base(identity, accessMask, isInherited, inheritanceFlags, propagationFlags)
		{
			if (type < AccessControlType.Allow || type > AccessControlType.Deny)
			{
				throw new ArgumentException("Invalid access control type.", "type");
			}
			this.type = type;
		}

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06004172 RID: 16754 RVA: 0x000E8F19 File Offset: 0x000E7119
		public AccessControlType AccessControlType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x04002125 RID: 8485
		private AccessControlType type;
	}
}
