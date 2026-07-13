using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005C7 RID: 1479
	public class AccessRule<T> : AccessRule where T : struct
	{
		// Token: 0x06004173 RID: 16755 RVA: 0x000E8F21 File Offset: 0x000E7121
		public AccessRule(string identity, T rights, AccessControlType type)
			: this(new NTAccount(identity), rights, type)
		{
		}

		// Token: 0x06004174 RID: 16756 RVA: 0x000E8F31 File Offset: 0x000E7131
		public AccessRule(IdentityReference identity, T rights, AccessControlType type)
			: this(identity, rights, InheritanceFlags.None, PropagationFlags.None, type)
		{
		}

		// Token: 0x06004175 RID: 16757 RVA: 0x000E8F3E File Offset: 0x000E713E
		public AccessRule(string identity, T rights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
			: this(new NTAccount(identity), rights, inheritanceFlags, propagationFlags, type)
		{
		}

		// Token: 0x06004176 RID: 16758 RVA: 0x000E8F52 File Offset: 0x000E7152
		public AccessRule(IdentityReference identity, T rights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
			: this(identity, (int)((object)rights), false, inheritanceFlags, propagationFlags, type)
		{
		}

		// Token: 0x06004177 RID: 16759 RVA: 0x000E8F6C File Offset: 0x000E716C
		internal AccessRule(IdentityReference identity, int rights, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
			: base(identity, rights, isInherited, inheritanceFlags, propagationFlags, type)
		{
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06004178 RID: 16760 RVA: 0x000E8F7D File Offset: 0x000E717D
		public T Rights
		{
			get
			{
				return (T)((object)base.AccessMask);
			}
		}
	}
}
