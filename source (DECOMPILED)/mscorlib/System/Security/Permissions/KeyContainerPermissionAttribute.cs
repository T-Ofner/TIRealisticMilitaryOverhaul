using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005A0 RID: 1440
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class KeyContainerPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06004034 RID: 16436 RVA: 0x000E4F6A File Offset: 0x000E316A
		public KeyContainerPermissionAttribute(SecurityAction action)
			: base(action)
		{
			this._spec = -1;
			this._type = -1;
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06004035 RID: 16437 RVA: 0x000E4F81 File Offset: 0x000E3181
		// (set) Token: 0x06004036 RID: 16438 RVA: 0x000E4F89 File Offset: 0x000E3189
		public KeyContainerPermissionFlags Flags
		{
			get
			{
				return this._flags;
			}
			set
			{
				this._flags = value;
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06004037 RID: 16439 RVA: 0x000E4F92 File Offset: 0x000E3192
		// (set) Token: 0x06004038 RID: 16440 RVA: 0x000E4F9A File Offset: 0x000E319A
		public string KeyContainerName
		{
			get
			{
				return this._containerName;
			}
			set
			{
				this._containerName = value;
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06004039 RID: 16441 RVA: 0x000E4FA3 File Offset: 0x000E31A3
		// (set) Token: 0x0600403A RID: 16442 RVA: 0x000E4FAB File Offset: 0x000E31AB
		public int KeySpec
		{
			get
			{
				return this._spec;
			}
			set
			{
				this._spec = value;
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x0600403B RID: 16443 RVA: 0x000E4FB4 File Offset: 0x000E31B4
		// (set) Token: 0x0600403C RID: 16444 RVA: 0x000E4FBC File Offset: 0x000E31BC
		public string KeyStore
		{
			get
			{
				return this._store;
			}
			set
			{
				this._store = value;
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x0600403D RID: 16445 RVA: 0x000E4FC5 File Offset: 0x000E31C5
		// (set) Token: 0x0600403E RID: 16446 RVA: 0x000E4FCD File Offset: 0x000E31CD
		public string ProviderName
		{
			get
			{
				return this._providerName;
			}
			set
			{
				this._providerName = value;
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x0600403F RID: 16447 RVA: 0x000E4FD6 File Offset: 0x000E31D6
		// (set) Token: 0x06004040 RID: 16448 RVA: 0x000E4FDE File Offset: 0x000E31DE
		public int ProviderType
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x06004041 RID: 16449 RVA: 0x000E4FE8 File Offset: 0x000E31E8
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new KeyContainerPermission(PermissionState.Unrestricted);
			}
			if (this.EmptyEntry())
			{
				return new KeyContainerPermission(this._flags);
			}
			KeyContainerPermissionAccessEntry[] array = new KeyContainerPermissionAccessEntry[]
			{
				new KeyContainerPermissionAccessEntry(this._store, this._providerName, this._type, this._containerName, this._spec, this._flags)
			};
			return new KeyContainerPermission(this._flags, array);
		}

		// Token: 0x06004042 RID: 16450 RVA: 0x000E5057 File Offset: 0x000E3257
		private bool EmptyEntry()
		{
			return this._containerName == null && this._spec == 0 && this._store == null && this._providerName == null && this._type == 0;
		}

		// Token: 0x04002089 RID: 8329
		private KeyContainerPermissionFlags _flags;

		// Token: 0x0400208A RID: 8330
		private string _containerName;

		// Token: 0x0400208B RID: 8331
		private int _spec;

		// Token: 0x0400208C RID: 8332
		private string _store;

		// Token: 0x0400208D RID: 8333
		private string _providerName;

		// Token: 0x0400208E RID: 8334
		private int _type;
	}
}
