using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000812 RID: 2066
	[ComVisible(true)]
	public class InternalMessageWrapper
	{
		// Token: 0x06005274 RID: 21108 RVA: 0x00122E7D File Offset: 0x0012107D
		public InternalMessageWrapper(IMessage msg)
		{
			this.WrappedMessage = msg;
		}

		// Token: 0x04002B0C RID: 11020
		protected IMessage WrappedMessage;
	}
}
