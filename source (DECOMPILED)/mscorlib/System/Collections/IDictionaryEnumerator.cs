using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x020009CE RID: 2510
	[ComVisible(true)]
	public interface IDictionaryEnumerator : IEnumerator
	{
		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x06005CF9 RID: 23801
		object Key { get; }

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x06005CFA RID: 23802
		object Value { get; }

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x06005CFB RID: 23803
		DictionaryEntry Entry { get; }
	}
}
