using System;

namespace System.Security
{
	// Token: 0x02000550 RID: 1360
	public abstract class SecurityState
	{
		// Token: 0x06003D54 RID: 15700
		public abstract void EnsureState();

		// Token: 0x06003D55 RID: 15701 RVA: 0x000DCE08 File Offset: 0x000DB008
		public bool IsStateAvailable()
		{
			AppDomainManager domainManager = AppDomain.CurrentDomain.DomainManager;
			return domainManager != null && domainManager.CheckSecuritySettings(this);
		}
	}
}
