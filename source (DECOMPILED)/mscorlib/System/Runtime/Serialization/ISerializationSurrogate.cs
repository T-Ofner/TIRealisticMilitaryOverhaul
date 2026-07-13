using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Serialization
{
	// Token: 0x020006D5 RID: 1749
	[ComVisible(true)]
	public interface ISerializationSurrogate
	{
		// Token: 0x06004A0A RID: 18954
		[SecurityCritical]
		void GetObjectData(object obj, SerializationInfo info, StreamingContext context);

		// Token: 0x06004A0B RID: 18955
		[SecurityCritical]
		object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector);
	}
}
