using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x020007BF RID: 1983
	[ComVisible(true)]
	public interface IActivator
	{
		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06005032 RID: 20530
		ActivatorLevel Level { get; }

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06005033 RID: 20531
		// (set) Token: 0x06005034 RID: 20532
		IActivator NextActivator { get; set; }

		// Token: 0x06005035 RID: 20533
		IConstructionReturnMessage Activate(IConstructionCallMessage msg);
	}
}
