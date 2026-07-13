using System;
using System.Runtime.InteropServices;

namespace System.Security
{
	// Token: 0x0200053E RID: 1342
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum HostSecurityManagerOptions
	{
		// Token: 0x04001F46 RID: 8006
		None = 0,
		// Token: 0x04001F47 RID: 8007
		HostAppDomainEvidence = 1,
		// Token: 0x04001F48 RID: 8008
		HostPolicyLevel = 2,
		// Token: 0x04001F49 RID: 8009
		HostAssemblyEvidence = 4,
		// Token: 0x04001F4A RID: 8010
		HostDetermineApplicationTrust = 8,
		// Token: 0x04001F4B RID: 8011
		HostResolvePolicy = 16,
		// Token: 0x04001F4C RID: 8012
		AllFlags = 31
	}
}
