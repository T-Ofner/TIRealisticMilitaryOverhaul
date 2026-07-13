using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Security.Permissions;
using Unity;

namespace System.Security.Principal
{
	// Token: 0x02000630 RID: 1584
	[ComVisible(true)]
	[Serializable]
	public class WindowsPrincipal : ClaimsPrincipal
	{
		// Token: 0x060044CD RID: 17613 RVA: 0x000F1F8F File Offset: 0x000F018F
		public WindowsPrincipal(WindowsIdentity ntIdentity)
		{
			if (ntIdentity == null)
			{
				throw new ArgumentNullException("ntIdentity");
			}
			this._identity = ntIdentity;
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x060044CE RID: 17614 RVA: 0x000F1FAC File Offset: 0x000F01AC
		public override IIdentity Identity
		{
			get
			{
				return this._identity;
			}
		}

		// Token: 0x060044CF RID: 17615 RVA: 0x000F1FB4 File Offset: 0x000F01B4
		public virtual bool IsInRole(int rid)
		{
			if (Environment.IsUnix)
			{
				return WindowsPrincipal.IsMemberOfGroupId(this.Token, (IntPtr)rid);
			}
			string text;
			switch (rid)
			{
			case 544:
				text = "BUILTIN\\Administrators";
				break;
			case 545:
				text = "BUILTIN\\Users";
				break;
			case 546:
				text = "BUILTIN\\Guests";
				break;
			case 547:
				text = "BUILTIN\\Power Users";
				break;
			case 548:
				text = "BUILTIN\\Account Operators";
				break;
			case 549:
				text = "BUILTIN\\System Operators";
				break;
			case 550:
				text = "BUILTIN\\Print Operators";
				break;
			case 551:
				text = "BUILTIN\\Backup Operators";
				break;
			case 552:
				text = "BUILTIN\\Replicator";
				break;
			default:
				return false;
			}
			return this.IsInRole(text);
		}

		// Token: 0x060044D0 RID: 17616 RVA: 0x000F2060 File Offset: 0x000F0260
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Demand, ControlPrincipal = true)]
		public override bool IsInRole(string role)
		{
			if (role == null)
			{
				return false;
			}
			if (Environment.IsUnix)
			{
				return WindowsPrincipal.IsMemberOfGroupName(this.Token, role);
			}
			if (this.m_roles == null)
			{
				this.m_roles = WindowsIdentity._GetRoles(this.Token);
			}
			role = role.ToUpperInvariant();
			foreach (string text in this.m_roles)
			{
				if (text != null && role == text.ToUpperInvariant())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060044D1 RID: 17617 RVA: 0x000F20D4 File Offset: 0x000F02D4
		public virtual bool IsInRole(WindowsBuiltInRole role)
		{
			if (!Environment.IsUnix)
			{
				return this.IsInRole((int)role);
			}
			if (role == WindowsBuiltInRole.Administrator)
			{
				string text = "root";
				return this.IsInRole(text);
			}
			return false;
		}

		// Token: 0x060044D2 RID: 17618 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("not implemented")]
		[ComVisible(false)]
		public virtual bool IsInRole(SecurityIdentifier sid)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x060044D3 RID: 17619 RVA: 0x000F210B File Offset: 0x000F030B
		private IntPtr Token
		{
			get
			{
				return this._identity.Token;
			}
		}

		// Token: 0x060044D4 RID: 17620
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool IsMemberOfGroupId(IntPtr user, IntPtr group);

		// Token: 0x060044D5 RID: 17621
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool IsMemberOfGroupName(IntPtr user, string group);

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x060044D6 RID: 17622 RVA: 0x000F1EF7 File Offset: 0x000F00F7
		public virtual IEnumerable<Claim> DeviceClaims
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x060044D7 RID: 17623 RVA: 0x000F1EF7 File Offset: 0x000F00F7
		public virtual IEnumerable<Claim> UserClaims
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x0400230B RID: 8971
		private WindowsIdentity _identity;

		// Token: 0x0400230C RID: 8972
		private string[] m_roles;
	}
}
