using System;
using System.Security;

namespace System.IO
{
	// Token: 0x02000398 RID: 920
	internal abstract class SearchResultHandler<TSource>
	{
		// Token: 0x06002AE0 RID: 10976
		[SecurityCritical]
		internal abstract bool IsResultIncluded(SearchResult result);

		// Token: 0x06002AE1 RID: 10977
		[SecurityCritical]
		internal abstract TSource CreateObject(SearchResult result);
	}
}
