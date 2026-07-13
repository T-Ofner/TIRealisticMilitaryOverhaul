using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x02000557 RID: 1367
	[ComVisible(true)]
	public sealed class ApplicationSecurityInfo
	{
		// Token: 0x06003D7E RID: 15742 RVA: 0x000DD124 File Offset: 0x000DB324
		public ApplicationSecurityInfo(ActivationContext activationContext)
		{
			if (activationContext == null)
			{
				throw new ArgumentNullException("activationContext");
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06003D7F RID: 15743 RVA: 0x000DD13A File Offset: 0x000DB33A
		// (set) Token: 0x06003D80 RID: 15744 RVA: 0x000DD142 File Offset: 0x000DB342
		public Evidence ApplicationEvidence
		{
			get
			{
				return this._evidence;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("ApplicationEvidence");
				}
				this._evidence = value;
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06003D81 RID: 15745 RVA: 0x000DD159 File Offset: 0x000DB359
		// (set) Token: 0x06003D82 RID: 15746 RVA: 0x000DD161 File Offset: 0x000DB361
		public ApplicationId ApplicationId
		{
			get
			{
				return this._appid;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("ApplicationId");
				}
				this._appid = value;
			}
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06003D83 RID: 15747 RVA: 0x000DD178 File Offset: 0x000DB378
		// (set) Token: 0x06003D84 RID: 15748 RVA: 0x000DD18F File Offset: 0x000DB38F
		public PermissionSet DefaultRequestSet
		{
			get
			{
				if (this._defaultSet == null)
				{
					return new PermissionSet(PermissionState.None);
				}
				return this._defaultSet;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("DefaultRequestSet");
				}
				this._defaultSet = value;
			}
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06003D85 RID: 15749 RVA: 0x000DD1A6 File Offset: 0x000DB3A6
		// (set) Token: 0x06003D86 RID: 15750 RVA: 0x000DD1AE File Offset: 0x000DB3AE
		public ApplicationId DeploymentId
		{
			get
			{
				return this._deployid;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("DeploymentId");
				}
				this._deployid = value;
			}
		}

		// Token: 0x04001F98 RID: 8088
		private Evidence _evidence;

		// Token: 0x04001F99 RID: 8089
		private ApplicationId _appid;

		// Token: 0x04001F9A RID: 8090
		private PermissionSet _defaultSet;

		// Token: 0x04001F9B RID: 8091
		private ApplicationId _deployid;
	}
}
