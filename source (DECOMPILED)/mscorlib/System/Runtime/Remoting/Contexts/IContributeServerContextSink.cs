using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x0200078A RID: 1930
	[ComVisible(true)]
	public interface IContributeServerContextSink
	{
		// Token: 0x06004F38 RID: 20280
		IMessageSink GetServerContextSink(IMessageSink nextSink);
	}
}
