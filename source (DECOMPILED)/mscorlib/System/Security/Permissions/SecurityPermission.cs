using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005B1 RID: 1457
	[ComVisible(true)]
	[Serializable]
	public sealed class SecurityPermission : CodeAccessPermission, IUnrestrictedPermission, IBuiltInPermission
	{
		// Token: 0x060040C9 RID: 16585 RVA: 0x000E6EB4 File Offset: 0x000E50B4
		public SecurityPermission(PermissionState state)
		{
			if (CodeAccessPermission.CheckPermissionState(state, true) == PermissionState.Unrestricted)
			{
				this.flags = SecurityPermissionFlag.AllFlags;
				return;
			}
			this.flags = SecurityPermissionFlag.NoFlags;
		}

		// Token: 0x060040CA RID: 16586 RVA: 0x000E6ED9 File Offset: 0x000E50D9
		public SecurityPermission(SecurityPermissionFlag flag)
		{
			this.Flags = flag;
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x060040CB RID: 16587 RVA: 0x000E6EE8 File Offset: 0x000E50E8
		// (set) Token: 0x060040CC RID: 16588 RVA: 0x000E6EF0 File Offset: 0x000E50F0
		public SecurityPermissionFlag Flags
		{
			get
			{
				return this.flags;
			}
			set
			{
				if ((value & SecurityPermissionFlag.AllFlags) != value)
				{
					throw new ArgumentException(string.Format(Locale.GetText("Invalid flags {0}"), value), "SecurityPermissionFlag");
				}
				this.flags = value;
			}
		}

		// Token: 0x060040CD RID: 16589 RVA: 0x000E6F23 File Offset: 0x000E5123
		public bool IsUnrestricted()
		{
			return this.flags == SecurityPermissionFlag.AllFlags;
		}

		// Token: 0x060040CE RID: 16590 RVA: 0x000E6F32 File Offset: 0x000E5132
		public override IPermission Copy()
		{
			return new SecurityPermission(this.flags);
		}

		// Token: 0x060040CF RID: 16591 RVA: 0x000E6F40 File Offset: 0x000E5140
		public override IPermission Intersect(IPermission target)
		{
			SecurityPermission securityPermission = this.Cast(target);
			if (securityPermission == null)
			{
				return null;
			}
			if (this.IsEmpty() || securityPermission.IsEmpty())
			{
				return null;
			}
			if (this.IsUnrestricted() && securityPermission.IsUnrestricted())
			{
				return new SecurityPermission(PermissionState.Unrestricted);
			}
			if (this.IsUnrestricted())
			{
				return securityPermission.Copy();
			}
			if (securityPermission.IsUnrestricted())
			{
				return this.Copy();
			}
			SecurityPermissionFlag securityPermissionFlag = this.flags & securityPermission.flags;
			if (securityPermissionFlag == SecurityPermissionFlag.NoFlags)
			{
				return null;
			}
			return new SecurityPermission(securityPermissionFlag);
		}

		// Token: 0x060040D0 RID: 16592 RVA: 0x000E6FBC File Offset: 0x000E51BC
		public override IPermission Union(IPermission target)
		{
			SecurityPermission securityPermission = this.Cast(target);
			if (securityPermission == null)
			{
				return this.Copy();
			}
			if (this.IsUnrestricted() || securityPermission.IsUnrestricted())
			{
				return new SecurityPermission(PermissionState.Unrestricted);
			}
			return new SecurityPermission(this.flags | securityPermission.flags);
		}

		// Token: 0x060040D1 RID: 16593 RVA: 0x000E7004 File Offset: 0x000E5204
		public override bool IsSubsetOf(IPermission target)
		{
			SecurityPermission securityPermission = this.Cast(target);
			if (securityPermission == null)
			{
				return this.IsEmpty();
			}
			return securityPermission.IsUnrestricted() || (!this.IsUnrestricted() && (this.flags & ~securityPermission.flags) == SecurityPermissionFlag.NoFlags);
		}

		// Token: 0x060040D2 RID: 16594 RVA: 0x000E7048 File Offset: 0x000E5248
		public override void FromXml(SecurityElement esd)
		{
			CodeAccessPermission.CheckSecurityElement(esd, "esd", 1, 1);
			if (CodeAccessPermission.IsUnrestricted(esd))
			{
				this.flags = SecurityPermissionFlag.AllFlags;
				return;
			}
			string text = esd.Attribute("Flags");
			if (text == null)
			{
				this.flags = SecurityPermissionFlag.NoFlags;
				return;
			}
			this.flags = (SecurityPermissionFlag)Enum.Parse(typeof(SecurityPermissionFlag), text);
		}

		// Token: 0x060040D3 RID: 16595 RVA: 0x000E70AC File Offset: 0x000E52AC
		public override SecurityElement ToXml()
		{
			SecurityElement securityElement = base.Element(1);
			if (this.IsUnrestricted())
			{
				securityElement.AddAttribute("Unrestricted", "true");
			}
			else
			{
				securityElement.AddAttribute("Flags", this.flags.ToString());
			}
			return securityElement;
		}

		// Token: 0x060040D4 RID: 16596 RVA: 0x00029D4E File Offset: 0x00027F4E
		int IBuiltInPermission.GetTokenIndex()
		{
			return 6;
		}

		// Token: 0x060040D5 RID: 16597 RVA: 0x000E70F8 File Offset: 0x000E52F8
		private bool IsEmpty()
		{
			return this.flags == SecurityPermissionFlag.NoFlags;
		}

		// Token: 0x060040D6 RID: 16598 RVA: 0x000E7103 File Offset: 0x000E5303
		private SecurityPermission Cast(IPermission target)
		{
			if (target == null)
			{
				return null;
			}
			SecurityPermission securityPermission = target as SecurityPermission;
			if (securityPermission == null)
			{
				CodeAccessPermission.ThrowInvalidPermission(target, typeof(SecurityPermission));
			}
			return securityPermission;
		}

		// Token: 0x040020D9 RID: 8409
		private const int version = 1;

		// Token: 0x040020DA RID: 8410
		private SecurityPermissionFlag flags;
	}
}
