using System;
using System.Collections.Generic;
using Unity;

namespace System.Runtime.Serialization
{
	// Token: 0x020006E2 RID: 1762
	public sealed class SafeSerializationEventArgs : EventArgs
	{
		// Token: 0x06004A84 RID: 19076 RVA: 0x0010B076 File Offset: 0x00109276
		internal SafeSerializationEventArgs(StreamingContext streamingContext)
		{
			this.m_serializedStates = new List<object>();
			base..ctor();
			this.m_streamingContext = streamingContext;
		}

		// Token: 0x06004A85 RID: 19077 RVA: 0x0010B090 File Offset: 0x00109290
		public void AddSerializedState(ISafeSerializationData serializedState)
		{
			if (serializedState == null)
			{
				throw new ArgumentNullException("serializedState");
			}
			if (!serializedState.GetType().IsSerializable)
			{
				throw new ArgumentException(Environment.GetResourceString("Type '{0}' in Assembly '{1}' is not marked as serializable.", new object[]
				{
					serializedState.GetType(),
					serializedState.GetType().Assembly.FullName
				}));
			}
			this.m_serializedStates.Add(serializedState);
		}

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x06004A86 RID: 19078 RVA: 0x0010B0F6 File Offset: 0x001092F6
		internal IList<object> SerializedStates
		{
			get
			{
				return this.m_serializedStates;
			}
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x06004A87 RID: 19079 RVA: 0x0010B0FE File Offset: 0x001092FE
		public StreamingContext StreamingContext
		{
			get
			{
				return this.m_streamingContext;
			}
		}

		// Token: 0x06004A88 RID: 19080 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal SafeSerializationEventArgs()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040026F8 RID: 9976
		private StreamingContext m_streamingContext;

		// Token: 0x040026F9 RID: 9977
		private List<object> m_serializedStates;
	}
}
