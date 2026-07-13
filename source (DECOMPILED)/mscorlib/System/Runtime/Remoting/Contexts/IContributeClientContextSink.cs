using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x02000786 RID: 1926
	[ComVisible(true)]
	public interface IContributeClientContextSink
	{
		// Token: 0x06004F34 RID: 20276
		IMessageSink GetClientContextSink(IMessageSink nextSink);
	}
}
