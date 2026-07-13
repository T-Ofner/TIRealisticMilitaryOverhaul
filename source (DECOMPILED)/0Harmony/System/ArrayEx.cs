using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000449 RID: 1097
	internal static class ArrayEx
	{
		// Token: 0x0600172F RID: 5935 RVA: 0x00049E39 File Offset: 0x00048039
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T[] Empty<[Nullable(2)] T>()
		{
			return ArrayEx.TypeHolder<T>.Empty;
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001730 RID: 5936 RVA: 0x00049E40 File Offset: 0x00048040
		public static int MaxLength
		{
			get
			{
				return 1879048191;
			}
		}

		// Token: 0x0200044A RID: 1098
		private static class TypeHolder<[Nullable(2)] T>
		{
			// Token: 0x04000FEB RID: 4075
			[Nullable(1)]
			public static readonly T[] Empty = new T[0];
		}
	}
}
