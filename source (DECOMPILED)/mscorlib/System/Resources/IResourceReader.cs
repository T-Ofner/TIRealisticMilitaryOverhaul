using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Resources
{
	// Token: 0x0200029E RID: 670
	[ComVisible(true)]
	public interface IResourceReader : IEnumerable, IDisposable
	{
		// Token: 0x06001EEB RID: 7915
		void Close();

		// Token: 0x06001EEC RID: 7916
		IDictionaryEnumerator GetEnumerator();
	}
}
