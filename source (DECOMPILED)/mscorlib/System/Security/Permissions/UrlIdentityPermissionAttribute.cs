using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005BF RID: 1471
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class UrlIdentityPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x0600415D RID: 16733 RVA: 0x000E3028 File Offset: 0x000E1228
		public UrlIdentityPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x0600415E RID: 16734 RVA: 0x000E8C68 File Offset: 0x000E6E68
		// (set) Token: 0x0600415F RID: 16735 RVA: 0x000E8C70 File Offset: 0x000E6E70
		public string Url
		{
			get
			{
				return this.url;
			}
			set
			{
				this.url = value;
			}
		}

		// Token: 0x06004160 RID: 16736 RVA: 0x000E8C79 File Offset: 0x000E6E79
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new UrlIdentityPermission(PermissionState.Unrestricted);
			}
			if (this.url == null)
			{
				return new UrlIdentityPermission(PermissionState.None);
			}
			return new UrlIdentityPermission(this.url);
		}

		// Token: 0x0400210C RID: 8460
		private string url;
	}
}
