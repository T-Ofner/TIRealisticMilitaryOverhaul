using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005B5 RID: 1461
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class SiteIdentityPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06004107 RID: 16647 RVA: 0x000E3028 File Offset: 0x000E1228
		public SiteIdentityPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06004108 RID: 16648 RVA: 0x000E7810 File Offset: 0x000E5A10
		// (set) Token: 0x06004109 RID: 16649 RVA: 0x000E7818 File Offset: 0x000E5A18
		public string Site
		{
			get
			{
				return this.site;
			}
			set
			{
				this.site = value;
			}
		}

		// Token: 0x0600410A RID: 16650 RVA: 0x000E7824 File Offset: 0x000E5A24
		public override IPermission CreatePermission()
		{
			SiteIdentityPermission siteIdentityPermission;
			if (base.Unrestricted)
			{
				siteIdentityPermission = new SiteIdentityPermission(PermissionState.Unrestricted);
			}
			else if (this.site == null)
			{
				siteIdentityPermission = new SiteIdentityPermission(PermissionState.None);
			}
			else
			{
				siteIdentityPermission = new SiteIdentityPermission(this.site);
			}
			return siteIdentityPermission;
		}

		// Token: 0x040020F0 RID: 8432
		private string site;
	}
}
