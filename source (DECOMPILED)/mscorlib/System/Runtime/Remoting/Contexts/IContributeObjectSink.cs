using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x02000789 RID: 1929
	[ComVisible(true)]
	public interface IContributeObjectSink
	{
		// Token: 0x06004F37 RID: 20279
		IMessageSink GetObjectSink(MarshalByRefObject obj, IMessageSink nextSink);
	}
}
