using System;

namespace System.Threading
{
	// Token: 0x02000454 RID: 1108
	internal struct SparselyPopulatedArrayAddInfo<T> where T : class
	{
		// Token: 0x0600350B RID: 13579 RVA: 0x000C456E File Offset: 0x000C276E
		internal SparselyPopulatedArrayAddInfo(SparselyPopulatedArrayFragment<T> source, int index)
		{
			this.m_source = source;
			this.m_index = index;
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x0600350C RID: 13580 RVA: 0x000C457E File Offset: 0x000C277E
		internal SparselyPopulatedArrayFragment<T> Source
		{
			get
			{
				return this.m_source;
			}
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x0600350D RID: 13581 RVA: 0x000C4586 File Offset: 0x000C2786
		internal int Index
		{
			get
			{
				return this.m_index;
			}
		}

		// Token: 0x04001C49 RID: 7241
		private SparselyPopulatedArrayFragment<T> m_source;

		// Token: 0x04001C4A RID: 7242
		private int m_index;
	}
}
