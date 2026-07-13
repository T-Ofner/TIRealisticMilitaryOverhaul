using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005C0 RID: 1472
	[ComVisible(true)]
	[Serializable]
	public sealed class ZoneIdentityPermission : CodeAccessPermission, IBuiltInPermission
	{
		// Token: 0x06004161 RID: 16737 RVA: 0x000E8CA4 File Offset: 0x000E6EA4
		public ZoneIdentityPermission(PermissionState state)
		{
			CodeAccessPermission.CheckPermissionState(state, false);
			this.zone = SecurityZone.NoZone;
		}

		// Token: 0x06004162 RID: 16738 RVA: 0x000E8CBB File Offset: 0x000E6EBB
		public ZoneIdentityPermission(SecurityZone zone)
		{
			this.SecurityZone = zone;
		}

		// Token: 0x06004163 RID: 16739 RVA: 0x000E8CCA File Offset: 0x000E6ECA
		public override IPermission Copy()
		{
			return new ZoneIdentityPermission(this.zone);
		}

		// Token: 0x06004164 RID: 16740 RVA: 0x000E8CD8 File Offset: 0x000E6ED8
		public override bool IsSubsetOf(IPermission target)
		{
			ZoneIdentityPermission zoneIdentityPermission = this.Cast(target);
			if (zoneIdentityPermission == null)
			{
				return this.zone == SecurityZone.NoZone;
			}
			return this.zone == SecurityZone.NoZone || this.zone == zoneIdentityPermission.zone;
		}

		// Token: 0x06004165 RID: 16741 RVA: 0x000E8D14 File Offset: 0x000E6F14
		public override IPermission Union(IPermission target)
		{
			ZoneIdentityPermission zoneIdentityPermission = this.Cast(target);
			if (zoneIdentityPermission == null)
			{
				if (this.zone != SecurityZone.NoZone)
				{
					return this.Copy();
				}
				return null;
			}
			else
			{
				if (this.zone == zoneIdentityPermission.zone || zoneIdentityPermission.zone == SecurityZone.NoZone)
				{
					return this.Copy();
				}
				if (this.zone == SecurityZone.NoZone)
				{
					return zoneIdentityPermission.Copy();
				}
				throw new ArgumentException(Locale.GetText("Union impossible"));
			}
		}

		// Token: 0x06004166 RID: 16742 RVA: 0x000E8D7C File Offset: 0x000E6F7C
		public override IPermission Intersect(IPermission target)
		{
			ZoneIdentityPermission zoneIdentityPermission = this.Cast(target);
			if (zoneIdentityPermission == null || this.zone == SecurityZone.NoZone)
			{
				return null;
			}
			if (this.zone == zoneIdentityPermission.zone)
			{
				return this.Copy();
			}
			return null;
		}

		// Token: 0x06004167 RID: 16743 RVA: 0x000E8DB8 File Offset: 0x000E6FB8
		public override void FromXml(SecurityElement esd)
		{
			CodeAccessPermission.CheckSecurityElement(esd, "esd", 1, 1);
			string text = esd.Attribute("Zone");
			if (text == null)
			{
				this.zone = SecurityZone.NoZone;
				return;
			}
			this.zone = (SecurityZone)Enum.Parse(typeof(SecurityZone), text);
		}

		// Token: 0x06004168 RID: 16744 RVA: 0x000E8E08 File Offset: 0x000E7008
		public override SecurityElement ToXml()
		{
			SecurityElement securityElement = base.Element(1);
			if (this.zone != SecurityZone.NoZone)
			{
				securityElement.AddAttribute("Zone", this.zone.ToString());
			}
			return securityElement;
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06004169 RID: 16745 RVA: 0x000E8E43 File Offset: 0x000E7043
		// (set) Token: 0x0600416A RID: 16746 RVA: 0x000E8E4B File Offset: 0x000E704B
		public SecurityZone SecurityZone
		{
			get
			{
				return this.zone;
			}
			set
			{
				if (!Enum.IsDefined(typeof(SecurityZone), value))
				{
					throw new ArgumentException(string.Format(Locale.GetText("Invalid enum {0}"), value), "SecurityZone");
				}
				this.zone = value;
			}
		}

		// Token: 0x0600416B RID: 16747 RVA: 0x0003CD83 File Offset: 0x0003AF83
		int IBuiltInPermission.GetTokenIndex()
		{
			return 14;
		}

		// Token: 0x0600416C RID: 16748 RVA: 0x000E8E8B File Offset: 0x000E708B
		private ZoneIdentityPermission Cast(IPermission target)
		{
			if (target == null)
			{
				return null;
			}
			ZoneIdentityPermission zoneIdentityPermission = target as ZoneIdentityPermission;
			if (zoneIdentityPermission == null)
			{
				CodeAccessPermission.ThrowInvalidPermission(target, typeof(ZoneIdentityPermission));
			}
			return zoneIdentityPermission;
		}

		// Token: 0x0400210D RID: 8461
		private const int version = 1;

		// Token: 0x0400210E RID: 8462
		private SecurityZone zone;
	}
}
