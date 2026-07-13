using System;
using System.Runtime.InteropServices;
using System.Security.Claims;

namespace System.Security.Principal
{
	// Token: 0x0200061F RID: 1567
	[ComVisible(true)]
	[Serializable]
	public class GenericPrincipal : ClaimsPrincipal
	{
		// Token: 0x06004439 RID: 17465 RVA: 0x000F00DC File Offset: 0x000EE2DC
		public GenericPrincipal(IIdentity identity, string[] roles)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			this.m_identity = identity;
			if (roles != null)
			{
				this.m_roles = new string[roles.Length];
				for (int i = 0; i < roles.Length; i++)
				{
					this.m_roles[i] = roles[i];
				}
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x0600443A RID: 17466 RVA: 0x000F012E File Offset: 0x000EE32E
		internal string[] Roles
		{
			get
			{
				return this.m_roles;
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x0600443B RID: 17467 RVA: 0x000F0136 File Offset: 0x000EE336
		public override IIdentity Identity
		{
			get
			{
				return this.m_identity;
			}
		}

		// Token: 0x0600443C RID: 17468 RVA: 0x000F0140 File Offset: 0x000EE340
		public override bool IsInRole(string role)
		{
			if (this.m_roles == null)
			{
				return false;
			}
			int length = role.Length;
			foreach (string text in this.m_roles)
			{
				if (text != null && length == text.Length && string.Compare(role, 0, text, 0, length, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400226A RID: 8810
		private IIdentity m_identity;

		// Token: 0x0400226B RID: 8811
		private string[] m_roles;
	}
}
