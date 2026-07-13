using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x020007C0 RID: 1984
	[ComVisible(true)]
	public interface IConstructionCallMessage : IMessage, IMethodCallMessage, IMethodMessage
	{
		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06005036 RID: 20534
		Type ActivationType { get; }

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06005037 RID: 20535
		string ActivationTypeName { get; }

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06005038 RID: 20536
		// (set) Token: 0x06005039 RID: 20537
		IActivator Activator { get; set; }

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x0600503A RID: 20538
		object[] CallSiteActivationAttributes { get; }

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x0600503B RID: 20539
		IList ContextProperties { get; }
	}
}
