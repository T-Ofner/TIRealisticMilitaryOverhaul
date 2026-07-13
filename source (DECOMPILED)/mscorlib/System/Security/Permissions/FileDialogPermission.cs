using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x02000589 RID: 1417
	[ComVisible(true)]
	[Serializable]
	public sealed class FileDialogPermission : CodeAccessPermission, IUnrestrictedPermission, IBuiltInPermission
	{
		// Token: 0x06003F68 RID: 16232 RVA: 0x000E30C2 File Offset: 0x000E12C2
		public FileDialogPermission(PermissionState state)
		{
			if (CodeAccessPermission.CheckPermissionState(state, true) == PermissionState.Unrestricted)
			{
				this._access = FileDialogPermissionAccess.OpenSave;
				return;
			}
			this._access = FileDialogPermissionAccess.None;
		}

		// Token: 0x06003F69 RID: 16233 RVA: 0x000E30E3 File Offset: 0x000E12E3
		public FileDialogPermission(FileDialogPermissionAccess access)
		{
			this.Access = access;
		}

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06003F6A RID: 16234 RVA: 0x000E30F2 File Offset: 0x000E12F2
		// (set) Token: 0x06003F6B RID: 16235 RVA: 0x000E30FA File Offset: 0x000E12FA
		public FileDialogPermissionAccess Access
		{
			get
			{
				return this._access;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FileDialogPermissionAccess), value))
				{
					throw new ArgumentException(string.Format(Locale.GetText("Invalid enum {0}"), value), "FileDialogPermissionAccess");
				}
				this._access = value;
			}
		}

		// Token: 0x06003F6C RID: 16236 RVA: 0x000E313A File Offset: 0x000E133A
		public override IPermission Copy()
		{
			return new FileDialogPermission(this._access);
		}

		// Token: 0x06003F6D RID: 16237 RVA: 0x000E3148 File Offset: 0x000E1348
		public override void FromXml(SecurityElement esd)
		{
			CodeAccessPermission.CheckSecurityElement(esd, "esd", 1, 1);
			if (CodeAccessPermission.IsUnrestricted(esd))
			{
				this._access = FileDialogPermissionAccess.OpenSave;
				return;
			}
			string text = esd.Attribute("Access");
			if (text == null)
			{
				this._access = FileDialogPermissionAccess.None;
				return;
			}
			this._access = (FileDialogPermissionAccess)Enum.Parse(typeof(FileDialogPermissionAccess), text);
		}

		// Token: 0x06003F6E RID: 16238 RVA: 0x000E31A8 File Offset: 0x000E13A8
		public override IPermission Intersect(IPermission target)
		{
			FileDialogPermission fileDialogPermission = this.Cast(target);
			if (fileDialogPermission == null)
			{
				return null;
			}
			FileDialogPermissionAccess fileDialogPermissionAccess = this._access & fileDialogPermission._access;
			if (fileDialogPermissionAccess != FileDialogPermissionAccess.None)
			{
				return new FileDialogPermission(fileDialogPermissionAccess);
			}
			return null;
		}

		// Token: 0x06003F6F RID: 16239 RVA: 0x000E31DC File Offset: 0x000E13DC
		public override bool IsSubsetOf(IPermission target)
		{
			FileDialogPermission fileDialogPermission = this.Cast(target);
			return fileDialogPermission != null && (this._access & fileDialogPermission._access) == this._access;
		}

		// Token: 0x06003F70 RID: 16240 RVA: 0x000E320B File Offset: 0x000E140B
		public bool IsUnrestricted()
		{
			return this._access == FileDialogPermissionAccess.OpenSave;
		}

		// Token: 0x06003F71 RID: 16241 RVA: 0x000E3218 File Offset: 0x000E1418
		public override SecurityElement ToXml()
		{
			SecurityElement securityElement = base.Element(1);
			switch (this._access)
			{
			case FileDialogPermissionAccess.Open:
				securityElement.AddAttribute("Access", "Open");
				break;
			case FileDialogPermissionAccess.Save:
				securityElement.AddAttribute("Access", "Save");
				break;
			case FileDialogPermissionAccess.OpenSave:
				securityElement.AddAttribute("Unrestricted", "true");
				break;
			}
			return securityElement;
		}

		// Token: 0x06003F72 RID: 16242 RVA: 0x000E3280 File Offset: 0x000E1480
		public override IPermission Union(IPermission target)
		{
			FileDialogPermission fileDialogPermission = this.Cast(target);
			if (fileDialogPermission == null)
			{
				return this.Copy();
			}
			if (this.IsUnrestricted() || fileDialogPermission.IsUnrestricted())
			{
				return new FileDialogPermission(PermissionState.Unrestricted);
			}
			return new FileDialogPermission(this._access | fileDialogPermission._access);
		}

		// Token: 0x06003F73 RID: 16243 RVA: 0x00003B29 File Offset: 0x00001D29
		int IBuiltInPermission.GetTokenIndex()
		{
			return 1;
		}

		// Token: 0x06003F74 RID: 16244 RVA: 0x000E32C8 File Offset: 0x000E14C8
		private FileDialogPermission Cast(IPermission target)
		{
			if (target == null)
			{
				return null;
			}
			FileDialogPermission fileDialogPermission = target as FileDialogPermission;
			if (fileDialogPermission == null)
			{
				CodeAccessPermission.ThrowInvalidPermission(target, typeof(FileDialogPermission));
			}
			return fileDialogPermission;
		}

		// Token: 0x04002025 RID: 8229
		private const int version = 1;

		// Token: 0x04002026 RID: 8230
		private FileDialogPermissionAccess _access;
	}
}
