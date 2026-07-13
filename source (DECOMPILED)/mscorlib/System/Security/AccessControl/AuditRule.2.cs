using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005CE RID: 1486
	public class AuditRule<T> : AuditRule where T : struct
	{
		// Token: 0x06004181 RID: 16769 RVA: 0x000E9033 File Offset: 0x000E7233
		public AuditRule(string identity, T rights, AuditFlags flags)
			: this(new NTAccount(identity), rights, flags)
		{
		}

		// Token: 0x06004182 RID: 16770 RVA: 0x000E9043 File Offset: 0x000E7243
		public AuditRule(IdentityReference identity, T rights, AuditFlags flags)
			: this(identity, rights, InheritanceFlags.None, PropagationFlags.None, flags)
		{
		}

		// Token: 0x06004183 RID: 16771 RVA: 0x000E9050 File Offset: 0x000E7250
		public AuditRule(string identity, T rights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
			: this(new NTAccount(identity), rights, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x06004184 RID: 16772 RVA: 0x000E9064 File Offset: 0x000E7264
		public AuditRule(IdentityReference identity, T rights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
			: this(identity, (int)((object)rights), false, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x06004185 RID: 16773 RVA: 0x000E907E File Offset: 0x000E727E
		internal AuditRule(IdentityReference identity, int rights, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
			: base(identity, rights, isInherited, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06004186 RID: 16774 RVA: 0x000E8F7D File Offset: 0x000E717D
		public T Rights
		{
			get
			{
				return (T)((object)base.AccessMask);
			}
		}
	}
}
