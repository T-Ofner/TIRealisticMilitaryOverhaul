using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x02000588 RID: 1416
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class EnvironmentPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06003F60 RID: 16224 RVA: 0x000E3028 File Offset: 0x000E1228
		public EnvironmentPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06003F61 RID: 16225 RVA: 0x000E3031 File Offset: 0x000E1231
		// (set) Token: 0x06003F62 RID: 16226 RVA: 0x000E303D File Offset: 0x000E123D
		public string All
		{
			get
			{
				throw new NotSupportedException("All");
			}
			set
			{
				this.read = value;
				this.write = value;
			}
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06003F63 RID: 16227 RVA: 0x000E304D File Offset: 0x000E124D
		// (set) Token: 0x06003F64 RID: 16228 RVA: 0x000E3055 File Offset: 0x000E1255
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

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06003F65 RID: 16229 RVA: 0x000E305E File Offset: 0x000E125E
		// (set) Token: 0x06003F66 RID: 16230 RVA: 0x000E3066 File Offset: 0x000E1266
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

		// Token: 0x06003F67 RID: 16231 RVA: 0x000E3070 File Offset: 0x000E1270
		public override IPermission CreatePermission()
		{
			EnvironmentPermission environmentPermission;
			if (base.Unrestricted)
			{
				environmentPermission = new EnvironmentPermission(PermissionState.Unrestricted);
			}
			else
			{
				environmentPermission = new EnvironmentPermission(PermissionState.None);
				if (this.read != null)
				{
					environmentPermission.AddPathList(EnvironmentPermissionAccess.Read, this.read);
				}
				if (this.write != null)
				{
					environmentPermission.AddPathList(EnvironmentPermissionAccess.Write, this.write);
				}
			}
			return environmentPermission;
		}

		// Token: 0x04002023 RID: 8227
		private string read;

		// Token: 0x04002024 RID: 8228
		private string write;
	}
}
