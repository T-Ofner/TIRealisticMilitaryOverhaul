using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005BB RID: 1467
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class UIPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06004149 RID: 16713 RVA: 0x000E3028 File Offset: 0x000E1228
		public UIPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x0600414A RID: 16714 RVA: 0x000E890B File Offset: 0x000E6B0B
		// (set) Token: 0x0600414B RID: 16715 RVA: 0x000E8913 File Offset: 0x000E6B13
		public UIPermissionClipboard Clipboard
		{
			get
			{
				return this.clipboard;
			}
			set
			{
				this.clipboard = value;
			}
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x0600414C RID: 16716 RVA: 0x000E891C File Offset: 0x000E6B1C
		// (set) Token: 0x0600414D RID: 16717 RVA: 0x000E8924 File Offset: 0x000E6B24
		public UIPermissionWindow Window
		{
			get
			{
				return this.window;
			}
			set
			{
				this.window = value;
			}
		}

		// Token: 0x0600414E RID: 16718 RVA: 0x000E8930 File Offset: 0x000E6B30
		public override IPermission CreatePermission()
		{
			UIPermission uipermission;
			if (base.Unrestricted)
			{
				uipermission = new UIPermission(PermissionState.Unrestricted);
			}
			else
			{
				uipermission = new UIPermission(this.window, this.clipboard);
			}
			return uipermission;
		}

		// Token: 0x040020FF RID: 8447
		private UIPermissionClipboard clipboard;

		// Token: 0x04002100 RID: 8448
		private UIPermissionWindow window;
	}
}
