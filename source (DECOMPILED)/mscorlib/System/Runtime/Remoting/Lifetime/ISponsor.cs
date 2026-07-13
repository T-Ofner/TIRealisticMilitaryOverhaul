using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x02000773 RID: 1907
	[ComVisible(true)]
	public interface ISponsor
	{
		// Token: 0x06004EB7 RID: 20151
		TimeSpan Renewal(ILease lease);
	}
}
