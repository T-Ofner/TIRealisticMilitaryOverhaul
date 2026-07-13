using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200080E RID: 2062
	[ComVisible(true)]
	public interface IMethodMessage : IMessage
	{
		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06005260 RID: 21088
		int ArgCount { get; }

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06005261 RID: 21089
		object[] Args { get; }

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06005262 RID: 21090
		bool HasVarArgs { get; }

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06005263 RID: 21091
		LogicalCallContext LogicalCallContext { get; }

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x06005264 RID: 21092
		MethodBase MethodBase { get; }

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x06005265 RID: 21093
		string MethodName { get; }

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x06005266 RID: 21094
		object MethodSignature { get; }

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x06005267 RID: 21095
		string TypeName { get; }

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x06005268 RID: 21096
		string Uri { get; }

		// Token: 0x06005269 RID: 21097
		object GetArg(int argNum);

		// Token: 0x0600526A RID: 21098
		string GetArgName(int index);
	}
}
