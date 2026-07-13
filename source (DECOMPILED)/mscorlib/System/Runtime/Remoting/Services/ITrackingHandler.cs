using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Services
{
	// Token: 0x0200076B RID: 1899
	[ComVisible(true)]
	public interface ITrackingHandler
	{
		// Token: 0x06004E66 RID: 20070
		void DisconnectedObject(object obj);

		// Token: 0x06004E67 RID: 20071
		void MarshaledObject(object obj, ObjRef or);

		// Token: 0x06004E68 RID: 20072
		void UnmarshaledObject(object obj, ObjRef or);
	}
}
