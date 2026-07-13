using System;
using System.Collections.Generic;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000491 RID: 1169
	[NullableContext(1)]
	internal interface ICWTEnumerable<[Nullable(2)] T>
	{
		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x060019CC RID: 6604
		IEnumerable<T> SelfEnumerable { get; }

		// Token: 0x060019CD RID: 6605
		IEnumerator<T> GetEnumerator();
	}
}
