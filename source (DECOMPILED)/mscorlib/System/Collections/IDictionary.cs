using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x020009CD RID: 2509
	[ComVisible(true)]
	public interface IDictionary : ICollection, IEnumerable
	{
		// Token: 0x17001053 RID: 4179
		object this[object key] { get; set; }

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x06005CF0 RID: 23792
		ICollection Keys { get; }

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x06005CF1 RID: 23793
		ICollection Values { get; }

		// Token: 0x06005CF2 RID: 23794
		bool Contains(object key);

		// Token: 0x06005CF3 RID: 23795
		void Add(object key, object value);

		// Token: 0x06005CF4 RID: 23796
		void Clear();

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x06005CF5 RID: 23797
		bool IsReadOnly { get; }

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x06005CF6 RID: 23798
		bool IsFixedSize { get; }

		// Token: 0x06005CF7 RID: 23799
		IDictionaryEnumerator GetEnumerator();

		// Token: 0x06005CF8 RID: 23800
		void Remove(object key);
	}
}
