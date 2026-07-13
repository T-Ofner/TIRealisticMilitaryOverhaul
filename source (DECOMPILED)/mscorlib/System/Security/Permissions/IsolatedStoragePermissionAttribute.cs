using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x0200059B RID: 1435
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public abstract class IsolatedStoragePermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06003FFB RID: 16379 RVA: 0x000E3028 File Offset: 0x000E1228
		protected IsolatedStoragePermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06003FFC RID: 16380 RVA: 0x000E4924 File Offset: 0x000E2B24
		// (set) Token: 0x06003FFD RID: 16381 RVA: 0x000E492C File Offset: 0x000E2B2C
		public IsolatedStorageContainment UsageAllowed
		{
			get
			{
				return this.usage_allowed;
			}
			set
			{
				this.usage_allowed = value;
			}
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06003FFE RID: 16382 RVA: 0x000E4935 File Offset: 0x000E2B35
		// (set) Token: 0x06003FFF RID: 16383 RVA: 0x000E493D File Offset: 0x000E2B3D
		public long UserQuota
		{
			get
			{
				return this.user_quota;
			}
			set
			{
				this.user_quota = value;
			}
		}

		// Token: 0x0400207C RID: 8316
		private IsolatedStorageContainment usage_allowed;

		// Token: 0x0400207D RID: 8317
		private long user_quota;
	}
}
