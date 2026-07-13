using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x020007BA RID: 1978
	internal static class Array2
	{
		// Token: 0x0600257F RID: 9599 RVA: 0x00082E17 File Offset: 0x00081017
		[NullableContext(1)]
		public static T[] Empty<[Nullable(2)] T>()
		{
			return Array2.EmptyClass<T>.Empty;
		}

		// Token: 0x020007BB RID: 1979
		private static class EmptyClass<T>
		{
			// Token: 0x040038DF RID: 14559
			public static readonly T[] Empty = new T[0];
		}
	}
}
