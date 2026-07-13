using System;
using System.Runtime.CompilerServices;

namespace System.Buffers
{
	// Token: 0x0200046F RID: 1135
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class ArrayPool<[Nullable(2)] T>
	{
		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x060018DA RID: 6362 RVA: 0x00051BED File Offset: 0x0004FDED
		public static ArrayPool<T> Shared
		{
			get
			{
				return ArrayPool<T>.s_shared;
			}
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x00051BF4 File Offset: 0x0004FDF4
		public static ArrayPool<T> Create()
		{
			return new ConfigurableArrayPool<T>();
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x00051BFB File Offset: 0x0004FDFB
		public static ArrayPool<T> Create(int maxArrayLength, int maxArraysPerBucket)
		{
			return new ConfigurableArrayPool<T>(maxArrayLength, maxArraysPerBucket);
		}

		// Token: 0x060018DD RID: 6365
		public abstract T[] Rent(int minimumLength);

		// Token: 0x060018DE RID: 6366
		public abstract void Return(T[] array, bool clearArray = false);

		// Token: 0x0400103B RID: 4155
		private static readonly TlsOverPerCoreLockedStacksArrayPool<T> s_shared = new TlsOverPerCoreLockedStacksArrayPool<T>();
	}
}
