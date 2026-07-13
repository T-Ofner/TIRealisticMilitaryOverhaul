using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x02000787 RID: 1927
	[ComVisible(true)]
	public interface IContributeDynamicSink
	{
		// Token: 0x06004F35 RID: 20277
		IDynamicMessageSink GetDynamicSink();
	}
}
