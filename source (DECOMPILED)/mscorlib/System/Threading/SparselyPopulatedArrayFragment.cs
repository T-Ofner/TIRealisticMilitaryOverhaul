using System;

namespace System.Threading
{
	// Token: 0x02000455 RID: 1109
	internal class SparselyPopulatedArrayFragment<T> where T : class
	{
		// Token: 0x0600350E RID: 13582 RVA: 0x000C458E File Offset: 0x000C278E
		internal SparselyPopulatedArrayFragment(int size)
			: this(size, null)
		{
		}

		// Token: 0x0600350F RID: 13583 RVA: 0x000C4598 File Offset: 0x000C2798
		internal SparselyPopulatedArrayFragment(int size, SparselyPopulatedArrayFragment<T> prev)
		{
			this.m_elements = new T[size];
			this.m_freeCount = size;
			this.m_prev = prev;
		}

		// Token: 0x170008DF RID: 2271
		internal T this[int index]
		{
			get
			{
				return Volatile.Read<T>(ref this.m_elements[index]);
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06003511 RID: 13585 RVA: 0x000C45D1 File Offset: 0x000C27D1
		internal int Length
		{
			get
			{
				return this.m_elements.Length;
			}
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06003512 RID: 13586 RVA: 0x000C45DB File Offset: 0x000C27DB
		internal SparselyPopulatedArrayFragment<T> Prev
		{
			get
			{
				return this.m_prev;
			}
		}

		// Token: 0x06003513 RID: 13587 RVA: 0x000C45E8 File Offset: 0x000C27E8
		internal T SafeAtomicRemove(int index, T expectedElement)
		{
			T t = Interlocked.CompareExchange<T>(ref this.m_elements[index], default(T), expectedElement);
			if (t != null)
			{
				this.m_freeCount++;
			}
			return t;
		}

		// Token: 0x04001C4B RID: 7243
		internal readonly T[] m_elements;

		// Token: 0x04001C4C RID: 7244
		internal volatile int m_freeCount;

		// Token: 0x04001C4D RID: 7245
		internal volatile SparselyPopulatedArrayFragment<T> m_next;

		// Token: 0x04001C4E RID: 7246
		internal volatile SparselyPopulatedArrayFragment<T> m_prev;
	}
}
