using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x02000788 RID: 1928
	[ComVisible(true)]
	public interface IContributeEnvoySink
	{
		// Token: 0x06004F36 RID: 20278
		IMessageSink GetEnvoySink(MarshalByRefObject obj, IMessageSink nextSink);
	}
}
