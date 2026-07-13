using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005C1 RID: 1473
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class ZoneIdentityPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x0600416D RID: 16749 RVA: 0x000E8EAB File Offset: 0x000E70AB
		public ZoneIdentityPermissionAttribute(SecurityAction action)
			: base(action)
		{
			this.zone = SecurityZone.NoZone;
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x0600416E RID: 16750 RVA: 0x000E8EBB File Offset: 0x000E70BB
		// (set) Token: 0x0600416F RID: 16751 RVA: 0x000E8EC3 File Offset: 0x000E70C3
		public SecurityZone Zone
		{
			get
			{
				return this.zone;
			}
			set
			{
				this.zone = value;
			}
		}

		// Token: 0x06004170 RID: 16752 RVA: 0x000E8ECC File Offset: 0x000E70CC
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new ZoneIdentityPermission(PermissionState.Unrestricted);
			}
			return new ZoneIdentityPermission(this.zone);
		}

		// Token: 0x0400210F RID: 8463
		private SecurityZone zone;
	}
}
