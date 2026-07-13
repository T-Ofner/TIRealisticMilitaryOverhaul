using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Serialization
{
	// Token: 0x020006D3 RID: 1747
	[ComVisible(true)]
	public interface IObjectReference
	{
		// Token: 0x06004A08 RID: 18952
		[SecurityCritical]
		object GetRealObject(StreamingContext context);
	}
}
