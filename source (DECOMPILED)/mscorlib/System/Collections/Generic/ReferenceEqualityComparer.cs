using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	// Token: 0x02000A24 RID: 2596
	internal sealed class ReferenceEqualityComparer<T> : IEqualityComparer<T> where T : class
	{
		// Token: 0x06005FDA RID: 24538 RVA: 0x00002111 File Offset: 0x00000311
		private ReferenceEqualityComparer()
		{
		}

		// Token: 0x06005FDB RID: 24539 RVA: 0x0013B9AF File Offset: 0x00139BAF
		public bool Equals(T x, T y)
		{
			return x == y;
		}

		// Token: 0x06005FDC RID: 24540 RVA: 0x0013B9BF File Offset: 0x00139BBF
		public int GetHashCode(T obj)
		{
			return RuntimeHelpers.GetHashCode(obj);
		}

		// Token: 0x04003058 RID: 12376
		internal static readonly ReferenceEqualityComparer<T> Instance = new ReferenceEqualityComparer<T>();
	}
}
