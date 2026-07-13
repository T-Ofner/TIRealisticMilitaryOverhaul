using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200080D RID: 2061
	[ComVisible(true)]
	public interface IMethodCallMessage : IMethodMessage, IMessage
	{
		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x0600525C RID: 21084
		int InArgCount { get; }

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x0600525D RID: 21085
		object[] InArgs { get; }

		// Token: 0x0600525E RID: 21086
		object GetInArg(int argNum);

		// Token: 0x0600525F RID: 21087
		string GetInArgName(int index);
	}
}
