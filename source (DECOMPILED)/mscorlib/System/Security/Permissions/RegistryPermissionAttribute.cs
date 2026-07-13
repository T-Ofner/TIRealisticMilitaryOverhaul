using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005AE RID: 1454
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class RegistryPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x060040B3 RID: 16563 RVA: 0x000E3028 File Offset: 0x000E1228
		public RegistryPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x060040B4 RID: 16564 RVA: 0x000E3031 File Offset: 0x000E1231
		// (set) Token: 0x060040B5 RID: 16565 RVA: 0x000E6DB0 File Offset: 0x000E4FB0
		[Obsolete("use newer properties")]
		public string All
		{
			get
			{
				throw new NotSupportedException("All");
			}
			set
			{
				this.create = value;
				this.read = value;
				this.write = value;
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x060040B6 RID: 16566 RVA: 0x000E6DC7 File Offset: 0x000E4FC7
		// (set) Token: 0x060040B7 RID: 16567 RVA: 0x000E6DCF File Offset: 0x000E4FCF
		public string Create
		{
			get
			{
				return this.create;
			}
			set
			{
				this.create = value;
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x060040B8 RID: 16568 RVA: 0x000E6DD8 File Offset: 0x000E4FD8
		// (set) Token: 0x060040B9 RID: 16569 RVA: 0x000E6DE0 File Offset: 0x000E4FE0
		public string Read
		{
			get
			{
				return this.read;
			}
			set
			{
				this.read = value;
			}
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x060040BA RID: 16570 RVA: 0x000E6DE9 File Offset: 0x000E4FE9
		// (set) Token: 0x060040BB RID: 16571 RVA: 0x000E6DF1 File Offset: 0x000E4FF1
		public string Write
		{
			get
			{
				return this.write;
			}
			set
			{
				this.write = value;
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x060040BC RID: 16572 RVA: 0x000E6DFA File Offset: 0x000E4FFA
		// (set) Token: 0x060040BD RID: 16573 RVA: 0x000E6E02 File Offset: 0x000E5002
		public string ChangeAccessControl
		{
			get
			{
				return this.changeAccessControl;
			}
			set
			{
				this.changeAccessControl = value;
			}
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x060040BE RID: 16574 RVA: 0x000E6E0B File Offset: 0x000E500B
		// (set) Token: 0x060040BF RID: 16575 RVA: 0x000E6E13 File Offset: 0x000E5013
		public string ViewAccessControl
		{
			get
			{
				return this.viewAccessControl;
			}
			set
			{
				this.viewAccessControl = value;
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x060040C0 RID: 16576 RVA: 0x00014B5A File Offset: 0x00012D5A
		// (set) Token: 0x060040C1 RID: 16577 RVA: 0x000E6DB0 File Offset: 0x000E4FB0
		public string ViewAndModify
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				this.create = value;
				this.read = value;
				this.write = value;
			}
		}

		// Token: 0x060040C2 RID: 16578 RVA: 0x000E6E1C File Offset: 0x000E501C
		public override IPermission CreatePermission()
		{
			RegistryPermission registryPermission;
			if (base.Unrestricted)
			{
				registryPermission = new RegistryPermission(PermissionState.Unrestricted);
			}
			else
			{
				registryPermission = new RegistryPermission(PermissionState.None);
				if (this.create != null)
				{
					registryPermission.AddPathList(RegistryPermissionAccess.Create, this.create);
				}
				if (this.read != null)
				{
					registryPermission.AddPathList(RegistryPermissionAccess.Read, this.read);
				}
				if (this.write != null)
				{
					registryPermission.AddPathList(RegistryPermissionAccess.Write, this.write);
				}
			}
			return registryPermission;
		}

		// Token: 0x040020C8 RID: 8392
		private string create;

		// Token: 0x040020C9 RID: 8393
		private string read;

		// Token: 0x040020CA RID: 8394
		private string write;

		// Token: 0x040020CB RID: 8395
		private string changeAccessControl;

		// Token: 0x040020CC RID: 8396
		private string viewAccessControl;
	}
}
