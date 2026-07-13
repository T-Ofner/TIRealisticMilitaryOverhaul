using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Networking.PlayerConnection
{
	// Token: 0x0200034D RID: 845
	[MovedFrom("UnityEngine.Experimental.Networking.PlayerConnection")]
	public interface IConnectionState : IDisposable
	{
		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06001CA3 RID: 7331
		ConnectionTarget connectedToTarget { get; }

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06001CA4 RID: 7332
		string connectionName { get; }
	}
}
