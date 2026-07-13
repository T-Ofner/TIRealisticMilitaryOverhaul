using System;
using System.Collections.Generic;

namespace System.Collections.Concurrent
{
	// Token: 0x02000A07 RID: 2567
	public abstract class OrderablePartitioner<TSource> : Partitioner<TSource>
	{
		// Token: 0x06005F57 RID: 24407 RVA: 0x0013A7DC File Offset: 0x001389DC
		protected OrderablePartitioner(bool keysOrderedInEachPartition, bool keysOrderedAcrossPartitions, bool keysNormalized)
		{
			this.KeysOrderedInEachPartition = keysOrderedInEachPartition;
			this.KeysOrderedAcrossPartitions = keysOrderedAcrossPartitions;
			this.KeysNormalized = keysNormalized;
		}

		// Token: 0x06005F58 RID: 24408
		public abstract IList<IEnumerator<KeyValuePair<long, TSource>>> GetOrderablePartitions(int partitionCount);

		// Token: 0x06005F59 RID: 24409 RVA: 0x0013A7F9 File Offset: 0x001389F9
		public virtual IEnumerable<KeyValuePair<long, TSource>> GetOrderableDynamicPartitions()
		{
			throw new NotSupportedException("Dynamic partitions are not supported by this partitioner.");
		}

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x06005F5A RID: 24410 RVA: 0x0013A805 File Offset: 0x00138A05
		// (set) Token: 0x06005F5B RID: 24411 RVA: 0x0013A80D File Offset: 0x00138A0D
		public bool KeysOrderedInEachPartition { get; private set; }

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x06005F5C RID: 24412 RVA: 0x0013A816 File Offset: 0x00138A16
		// (set) Token: 0x06005F5D RID: 24413 RVA: 0x0013A81E File Offset: 0x00138A1E
		public bool KeysOrderedAcrossPartitions { get; private set; }

		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x06005F5E RID: 24414 RVA: 0x0013A827 File Offset: 0x00138A27
		// (set) Token: 0x06005F5F RID: 24415 RVA: 0x0013A82F File Offset: 0x00138A2F
		public bool KeysNormalized { get; private set; }

		// Token: 0x06005F60 RID: 24416 RVA: 0x0013A838 File Offset: 0x00138A38
		public override IList<IEnumerator<TSource>> GetPartitions(int partitionCount)
		{
			IList<IEnumerator<KeyValuePair<long, TSource>>> orderablePartitions = this.GetOrderablePartitions(partitionCount);
			if (orderablePartitions.Count != partitionCount)
			{
				throw new InvalidOperationException("GetPartitions returned an incorrect number of partitions.");
			}
			IEnumerator<TSource>[] array = new IEnumerator<TSource>[partitionCount];
			for (int i = 0; i < partitionCount; i++)
			{
				array[i] = new OrderablePartitioner<TSource>.EnumeratorDropIndices(orderablePartitions[i]);
			}
			return array;
		}

		// Token: 0x06005F61 RID: 24417 RVA: 0x0013A884 File Offset: 0x00138A84
		public override IEnumerable<TSource> GetDynamicPartitions()
		{
			return new OrderablePartitioner<TSource>.EnumerableDropIndices(this.GetOrderableDynamicPartitions());
		}

		// Token: 0x02000A08 RID: 2568
		private class EnumerableDropIndices : IEnumerable<TSource>, IEnumerable, IDisposable
		{
			// Token: 0x06005F62 RID: 24418 RVA: 0x0013A891 File Offset: 0x00138A91
			public EnumerableDropIndices(IEnumerable<KeyValuePair<long, TSource>> source)
			{
				this._source = source;
			}

			// Token: 0x06005F63 RID: 24419 RVA: 0x0013A8A0 File Offset: 0x00138AA0
			public IEnumerator<TSource> GetEnumerator()
			{
				return new OrderablePartitioner<TSource>.EnumeratorDropIndices(this._source.GetEnumerator());
			}

			// Token: 0x06005F64 RID: 24420 RVA: 0x0013A8B2 File Offset: 0x00138AB2
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06005F65 RID: 24421 RVA: 0x0013A8BC File Offset: 0x00138ABC
			public void Dispose()
			{
				IDisposable disposable = this._source as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}

			// Token: 0x04003011 RID: 12305
			private readonly IEnumerable<KeyValuePair<long, TSource>> _source;
		}

		// Token: 0x02000A09 RID: 2569
		private class EnumeratorDropIndices : IEnumerator<TSource>, IDisposable, IEnumerator
		{
			// Token: 0x06005F66 RID: 24422 RVA: 0x0013A8DE File Offset: 0x00138ADE
			public EnumeratorDropIndices(IEnumerator<KeyValuePair<long, TSource>> source)
			{
				this._source = source;
			}

			// Token: 0x06005F67 RID: 24423 RVA: 0x0013A8ED File Offset: 0x00138AED
			public bool MoveNext()
			{
				return this._source.MoveNext();
			}

			// Token: 0x17001105 RID: 4357
			// (get) Token: 0x06005F68 RID: 24424 RVA: 0x0013A8FC File Offset: 0x00138AFC
			public TSource Current
			{
				get
				{
					KeyValuePair<long, TSource> keyValuePair = this._source.Current;
					return keyValuePair.Value;
				}
			}

			// Token: 0x17001106 RID: 4358
			// (get) Token: 0x06005F69 RID: 24425 RVA: 0x0013A91C File Offset: 0x00138B1C
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06005F6A RID: 24426 RVA: 0x0013A929 File Offset: 0x00138B29
			public void Dispose()
			{
				this._source.Dispose();
			}

			// Token: 0x06005F6B RID: 24427 RVA: 0x0013A936 File Offset: 0x00138B36
			public void Reset()
			{
				this._source.Reset();
			}

			// Token: 0x04003012 RID: 12306
			private readonly IEnumerator<KeyValuePair<long, TSource>> _source;
		}
	}
}
