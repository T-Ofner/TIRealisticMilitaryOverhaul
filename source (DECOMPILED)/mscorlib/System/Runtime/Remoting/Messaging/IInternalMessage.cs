using System;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000809 RID: 2057
	internal interface IInternalMessage
	{
		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06005252 RID: 21074
		// (set) Token: 0x06005253 RID: 21075
		Identity TargetIdentity { get; set; }

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06005254 RID: 21076
		// (set) Token: 0x06005255 RID: 21077
		string Uri { get; set; }

		// Token: 0x06005256 RID: 21078
		bool HasProperties();
	}
}
