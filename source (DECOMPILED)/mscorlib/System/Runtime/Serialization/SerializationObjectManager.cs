using System;
using System.Collections;
using System.Security;

namespace System.Runtime.Serialization
{
	// Token: 0x020006F2 RID: 1778
	public sealed class SerializationObjectManager
	{
		// Token: 0x06004B04 RID: 19204 RVA: 0x0010C61A File Offset: 0x0010A81A
		public SerializationObjectManager(StreamingContext context)
		{
			this.m_context = context;
			this.m_objectSeenTable = new Hashtable();
		}

		// Token: 0x06004B05 RID: 19205 RVA: 0x0010C640 File Offset: 0x0010A840
		[SecurityCritical]
		public void RegisterObject(object obj)
		{
			SerializationEvents serializationEventsForType = SerializationEventsCache.GetSerializationEventsForType(obj.GetType());
			if (serializationEventsForType.HasOnSerializingEvents && this.m_objectSeenTable[obj] == null)
			{
				this.m_objectSeenTable[obj] = true;
				serializationEventsForType.InvokeOnSerializing(obj, this.m_context);
				this.AddOnSerialized(obj);
			}
		}

		// Token: 0x06004B06 RID: 19206 RVA: 0x0010C695 File Offset: 0x0010A895
		public void RaiseOnSerializedEvent()
		{
			if (this.m_onSerializedHandler != null)
			{
				this.m_onSerializedHandler(this.m_context);
			}
		}

		// Token: 0x06004B07 RID: 19207 RVA: 0x0010C6B0 File Offset: 0x0010A8B0
		[SecuritySafeCritical]
		private void AddOnSerialized(object obj)
		{
			SerializationEvents serializationEventsForType = SerializationEventsCache.GetSerializationEventsForType(obj.GetType());
			this.m_onSerializedHandler = serializationEventsForType.AddOnSerialized(obj, this.m_onSerializedHandler);
		}

		// Token: 0x04002723 RID: 10019
		private Hashtable m_objectSeenTable = new Hashtable();

		// Token: 0x04002724 RID: 10020
		private SerializationEventHandler m_onSerializedHandler;

		// Token: 0x04002725 RID: 10021
		private StreamingContext m_context;
	}
}
