using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Serialization
{
	// Token: 0x020006D4 RID: 1748
	[ComVisible(true)]
	public interface ISerializable
	{
		// Token: 0x06004A09 RID: 18953
		[SecurityCritical]
		void GetObjectData(SerializationInfo info, StreamingContext context);
	}
}
