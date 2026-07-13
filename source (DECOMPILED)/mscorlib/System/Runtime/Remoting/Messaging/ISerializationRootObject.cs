using System;
using System.Runtime.Serialization;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000811 RID: 2065
	internal interface ISerializationRootObject
	{
		// Token: 0x06005273 RID: 21107
		void RootSetObjectData(SerializationInfo info, StreamingContext context);
	}
}
