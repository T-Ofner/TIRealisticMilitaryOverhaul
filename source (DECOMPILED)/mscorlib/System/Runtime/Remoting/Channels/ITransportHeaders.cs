using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007B3 RID: 1971
	[ComVisible(true)]
	public interface ITransportHeaders
	{
		// Token: 0x17000D6C RID: 3436
		object this[object key] { get; set; }

		// Token: 0x06004FFA RID: 20474
		IEnumerator GetEnumerator();
	}
}
