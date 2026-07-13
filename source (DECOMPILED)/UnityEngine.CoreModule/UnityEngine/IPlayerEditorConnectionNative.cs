using System;

namespace UnityEngine
{
	// Token: 0x020001B2 RID: 434
	internal interface IPlayerEditorConnectionNative
	{
		// Token: 0x0600140E RID: 5134
		void Initialize();

		// Token: 0x0600140F RID: 5135
		void DisconnectAll();

		// Token: 0x06001410 RID: 5136
		void SendMessage(Guid messageId, byte[] data, int playerId);

		// Token: 0x06001411 RID: 5137
		bool TrySendMessage(Guid messageId, byte[] data, int playerId);

		// Token: 0x06001412 RID: 5138
		void Poll();

		// Token: 0x06001413 RID: 5139
		void RegisterInternal(Guid messageId);

		// Token: 0x06001414 RID: 5140
		void UnregisterInternal(Guid messageId);

		// Token: 0x06001415 RID: 5141
		bool IsConnected();
	}
}
