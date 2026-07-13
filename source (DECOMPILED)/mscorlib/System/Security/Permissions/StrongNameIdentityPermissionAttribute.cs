using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005B8 RID: 1464
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class StrongNameIdentityPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06004129 RID: 16681 RVA: 0x000E3028 File Offset: 0x000E1228
		public StrongNameIdentityPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x0600412A RID: 16682 RVA: 0x000E8340 File Offset: 0x000E6540
		// (set) Token: 0x0600412B RID: 16683 RVA: 0x000E8348 File Offset: 0x000E6548
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x0600412C RID: 16684 RVA: 0x000E8351 File Offset: 0x000E6551
		// (set) Token: 0x0600412D RID: 16685 RVA: 0x000E8359 File Offset: 0x000E6559
		public string PublicKey
		{
			get
			{
				return this.key;
			}
			set
			{
				this.key = value;
			}
		}

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x0600412E RID: 16686 RVA: 0x000E8362 File Offset: 0x000E6562
		// (set) Token: 0x0600412F RID: 16687 RVA: 0x000E836A File Offset: 0x000E656A
		public string Version
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = value;
			}
		}

		// Token: 0x06004130 RID: 16688 RVA: 0x000E8374 File Offset: 0x000E6574
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new StrongNameIdentityPermission(PermissionState.Unrestricted);
			}
			if (this.name == null && this.key == null && this.version == null)
			{
				return new StrongNameIdentityPermission(PermissionState.None);
			}
			if (this.key == null)
			{
				throw new ArgumentException(Locale.GetText("PublicKey is required"));
			}
			StrongNamePublicKeyBlob strongNamePublicKeyBlob = StrongNamePublicKeyBlob.FromString(this.key);
			Version version = null;
			if (this.version != null)
			{
				version = new Version(this.version);
			}
			return new StrongNameIdentityPermission(strongNamePublicKeyBlob, this.name, version);
		}

		// Token: 0x040020F8 RID: 8440
		private string name;

		// Token: 0x040020F9 RID: 8441
		private string key;

		// Token: 0x040020FA RID: 8442
		private string version;
	}
}
