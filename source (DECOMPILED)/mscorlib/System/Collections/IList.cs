using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x020009D3 RID: 2515
	[ComVisible(true)]
	public interface IList : ICollection, IEnumerable
	{
		// Token: 0x1700105C RID: 4188
		object this[int index] { get; set; }

		// Token: 0x06005D05 RID: 23813
		int Add(object value);

		// Token: 0x06005D06 RID: 23814
		bool Contains(object value);

		// Token: 0x06005D07 RID: 23815
		void Clear();

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x06005D08 RID: 23816
		bool IsReadOnly { get; }

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x06005D09 RID: 23817
		bool IsFixedSize { get; }

		// Token: 0x06005D0A RID: 23818
		int IndexOf(object value);

		// Token: 0x06005D0B RID: 23819
		void Insert(int index, object value);

		// Token: 0x06005D0C RID: 23820
		void Remove(object value);

		// Token: 0x06005D0D RID: 23821
		void RemoveAt(int index);
	}
}
