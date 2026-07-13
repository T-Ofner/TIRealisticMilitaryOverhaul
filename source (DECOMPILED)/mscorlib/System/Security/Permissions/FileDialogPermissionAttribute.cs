using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x0200058B RID: 1419
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class FileDialogPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06003F75 RID: 16245 RVA: 0x000E3028 File Offset: 0x000E1228
		public FileDialogPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06003F76 RID: 16246 RVA: 0x000E32E8 File Offset: 0x000E14E8
		// (set) Token: 0x06003F77 RID: 16247 RVA: 0x000E32F0 File Offset: 0x000E14F0
		public bool Open
		{
			get
			{
				return this.canOpen;
			}
			set
			{
				this.canOpen = value;
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06003F78 RID: 16248 RVA: 0x000E32F9 File Offset: 0x000E14F9
		// (set) Token: 0x06003F79 RID: 16249 RVA: 0x000E3301 File Offset: 0x000E1501
		public bool Save
		{
			get
			{
				return this.canSave;
			}
			set
			{
				this.canSave = value;
			}
		}

		// Token: 0x06003F7A RID: 16250 RVA: 0x000E330C File Offset: 0x000E150C
		public override IPermission CreatePermission()
		{
			FileDialogPermission fileDialogPermission;
			if (base.Unrestricted)
			{
				fileDialogPermission = new FileDialogPermission(PermissionState.Unrestricted);
			}
			else
			{
				FileDialogPermissionAccess fileDialogPermissionAccess = FileDialogPermissionAccess.None;
				if (this.canOpen)
				{
					fileDialogPermissionAccess |= FileDialogPermissionAccess.Open;
				}
				if (this.canSave)
				{
					fileDialogPermissionAccess |= FileDialogPermissionAccess.Save;
				}
				fileDialogPermission = new FileDialogPermission(fileDialogPermissionAccess);
			}
			return fileDialogPermission;
		}

		// Token: 0x0400202C RID: 8236
		private bool canOpen;

		// Token: 0x0400202D RID: 8237
		private bool canSave;
	}
}
