using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x02000785 RID: 1925
	[ComVisible(true)]
	public interface IContextPropertyActivator
	{
		// Token: 0x06004F2F RID: 20271
		void CollectFromClientContext(IConstructionCallMessage msg);

		// Token: 0x06004F30 RID: 20272
		void CollectFromServerContext(IConstructionReturnMessage msg);

		// Token: 0x06004F31 RID: 20273
		bool DeliverClientContextToServerContext(IConstructionCallMessage msg);

		// Token: 0x06004F32 RID: 20274
		bool DeliverServerContextToClientContext(IConstructionReturnMessage msg);

		// Token: 0x06004F33 RID: 20275
		bool IsOKToActivate(IConstructionCallMessage msg);
	}
}
