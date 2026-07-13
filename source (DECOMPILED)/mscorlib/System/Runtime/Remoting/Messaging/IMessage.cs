using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200080A RID: 2058
	[ComVisible(true)]
	public interface IMessage
	{
		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06005257 RID: 21079
		IDictionary Properties { get; }
	}
}
