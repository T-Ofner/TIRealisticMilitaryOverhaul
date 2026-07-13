using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000492 RID: 1170
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class CWTEnumerable<TKey, [Nullable(2)] TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable where TKey : class where TValue : class
	{
		// Token: 0x060019CE RID: 6606 RVA: 0x0005459E File Offset: 0x0005279E
		public CWTEnumerable(ConditionalWeakTable<TKey, TValue> table)
		{
			this.cwt = table;
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x000545AD File Offset: 0x000527AD
		[return: Nullable(new byte[] { 1, 0, 1, 1 })]
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return this.cwt.GetEnumerator<TKey, TValue>();
		}

		// Token: 0x060019D0 RID: 6608 RVA: 0x000545BA File Offset: 0x000527BA
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04001089 RID: 4233
		private readonly ConditionalWeakTable<TKey, TValue> cwt;
	}
}
