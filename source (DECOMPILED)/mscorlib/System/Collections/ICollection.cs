using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x020009CB RID: 2507
	[ComVisible(true)]
	public interface ICollection : IEnumerable
	{
		// Token: 0x06005CE9 RID: 23785
		void CopyTo(Array array, int index);

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x06005CEA RID: 23786
		int Count { get; }

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x06005CEB RID: 23787
		object SyncRoot { get; }

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x06005CEC RID: 23788
		bool IsSynchronized { get; }
	}
}
