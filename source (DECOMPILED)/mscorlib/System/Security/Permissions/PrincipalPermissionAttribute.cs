using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005A6 RID: 1446
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class PrincipalPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06004068 RID: 16488 RVA: 0x000E5C45 File Offset: 0x000E3E45
		public PrincipalPermissionAttribute(SecurityAction action)
			: base(action)
		{
			this.authenticated = true;
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06004069 RID: 16489 RVA: 0x000E5C55 File Offset: 0x000E3E55
		// (set) Token: 0x0600406A RID: 16490 RVA: 0x000E5C5D File Offset: 0x000E3E5D
		public bool Authenticated
		{
			get
			{
				return this.authenticated;
			}
			set
			{
				this.authenticated = value;
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x0600406B RID: 16491 RVA: 0x000E5C66 File Offset: 0x000E3E66
		// (set) Token: 0x0600406C RID: 16492 RVA: 0x000E5C6E File Offset: 0x000E3E6E
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x0600406D RID: 16493 RVA: 0x000E5C77 File Offset: 0x000E3E77
		// (set) Token: 0x0600406E RID: 16494 RVA: 0x000E5C7F File Offset: 0x000E3E7F
		public string Role
		{
			get
			{
				return this.role;
			}
			set
			{
				this.role = value;
			}
		}

		// Token: 0x0600406F RID: 16495 RVA: 0x000E5C88 File Offset: 0x000E3E88
		public override IPermission CreatePermission()
		{
			PrincipalPermission principalPermission;
			if (base.Unrestricted)
			{
				principalPermission = new PrincipalPermission(PermissionState.Unrestricted);
			}
			else
			{
				principalPermission = new PrincipalPermission(this.name, this.role, this.authenticated);
			}
			return principalPermission;
		}

		// Token: 0x040020A8 RID: 8360
		private bool authenticated;

		// Token: 0x040020A9 RID: 8361
		private string name;

		// Token: 0x040020AA RID: 8362
		private string role;
	}
}
