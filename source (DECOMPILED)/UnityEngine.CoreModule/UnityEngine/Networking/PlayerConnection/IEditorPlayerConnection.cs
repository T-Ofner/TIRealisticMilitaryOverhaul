using System;
using UnityEngine.Events;

namespace UnityEngine.Networking.PlayerConnection
{
	// Token: 0x0200034F RID: 847
	public interface IEditorPlayerConnection
	{
		// Token: 0x06001CA6 RID: 7334
		void Register(Guid messageId, UnityAction<MessageEventArgs> callback);

		// Token: 0x06001CA7 RID: 7335
		void Unregister(Guid messageId, UnityAction<MessageEventArgs> callback);

		// Token: 0x06001CA8 RID: 7336
		void DisconnectAll();

		// Token: 0x06001CA9 RID: 7337
		void RegisterConnection(UnityAction<int> callback);

		// Token: 0x06001CAA RID: 7338
		void RegisterDisconnection(UnityAction<int> callback);

		// Token: 0x06001CAB RID: 7339
		void UnregisterConnection(UnityAction<int> callback);

		// Token: 0x06001CAC RID: 7340
		void UnregisterDisconnection(UnityAction<int> callback);

		// Token: 0x06001CAD RID: 7341
		void Send(Guid messageId, byte[] data);

		// Token: 0x06001CAE RID: 7342
		bool TrySend(Guid messageId, byte[] data);
	}
}
