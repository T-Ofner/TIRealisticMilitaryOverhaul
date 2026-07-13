using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200080F RID: 2063
	[ComVisible(true)]
	public interface IMethodReturnMessage : IMethodMessage, IMessage
	{
		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x0600526B RID: 21099
		Exception Exception { get; }

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x0600526C RID: 21100
		int OutArgCount { get; }

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x0600526D RID: 21101
		object[] OutArgs { get; }

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x0600526E RID: 21102
		object ReturnValue { get; }

		// Token: 0x0600526F RID: 21103
		object GetOutArg(int argNum);

		// Token: 0x06005270 RID: 21104
		string GetOutArgName(int index);
	}
}
