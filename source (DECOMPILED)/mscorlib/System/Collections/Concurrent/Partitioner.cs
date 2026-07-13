using System;
using System.Collections.Generic;

namespace System.Collections.Concurrent
{
	// Token: 0x02000A0A RID: 2570
	public abstract class Partitioner<TSource>
	{
		// Token: 0x06005F6C RID: 24428
		public abstract IList<IEnumerator<TSource>> GetPartitions(int partitionCount);

		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x06005F6D RID: 24429 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool SupportsDynamicPartitions
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06005F6E RID: 24430 RVA: 0x0013A7F9 File Offset: 0x001389F9
		public virtual IEnumerable<TSource> GetDynamicPartitions()
		{
			throw new NotSupportedException("Dynamic partitions are not supported by this partitioner.");
		}
	}
}
