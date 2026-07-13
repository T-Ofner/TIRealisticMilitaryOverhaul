using System;
using System.Collections.Generic;
using System.Threading;

namespace System.Collections.Concurrent
{
	// Token: 0x02000A0C RID: 2572
	public static class Partitioner
	{
		// Token: 0x06005F70 RID: 24432 RVA: 0x0013A943 File Offset: 0x00138B43
		public static OrderablePartitioner<TSource> Create<TSource>(IList<TSource> list, bool loadBalance)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			if (loadBalance)
			{
				return new Partitioner.DynamicPartitionerForIList<TSource>(list);
			}
			return new Partitioner.StaticIndexRangePartitionerForIList<TSource>(list);
		}

		// Token: 0x06005F71 RID: 24433 RVA: 0x0013A963 File Offset: 0x00138B63
		public static OrderablePartitioner<TSource> Create<TSource>(TSource[] array, bool loadBalance)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (loadBalance)
			{
				return new Partitioner.DynamicPartitionerForArray<TSource>(array);
			}
			return new Partitioner.StaticIndexRangePartitionerForArray<TSource>(array);
		}

		// Token: 0x06005F72 RID: 24434 RVA: 0x0013A983 File Offset: 0x00138B83
		public static OrderablePartitioner<TSource> Create<TSource>(IEnumerable<TSource> source)
		{
			return Partitioner.Create<TSource>(source, EnumerablePartitionerOptions.None);
		}

		// Token: 0x06005F73 RID: 24435 RVA: 0x0013A98C File Offset: 0x00138B8C
		public static OrderablePartitioner<TSource> Create<TSource>(IEnumerable<TSource> source, EnumerablePartitionerOptions partitionerOptions)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if ((partitionerOptions & ~EnumerablePartitionerOptions.NoBuffering) != EnumerablePartitionerOptions.None)
			{
				throw new ArgumentOutOfRangeException("partitionerOptions");
			}
			return new Partitioner.DynamicPartitionerForIEnumerable<TSource>(source, partitionerOptions);
		}

		// Token: 0x06005F74 RID: 24436 RVA: 0x0013A9B4 File Offset: 0x00138BB4
		public static OrderablePartitioner<Tuple<long, long>> Create(long fromInclusive, long toExclusive)
		{
			int num = 3;
			if (toExclusive <= fromInclusive)
			{
				throw new ArgumentOutOfRangeException("toExclusive");
			}
			long num2 = (toExclusive - fromInclusive) / (long)(PlatformHelper.ProcessorCount * num);
			if (num2 == 0L)
			{
				num2 = 1L;
			}
			return Partitioner.Create<Tuple<long, long>>(Partitioner.CreateRanges(fromInclusive, toExclusive, num2), EnumerablePartitionerOptions.NoBuffering);
		}

		// Token: 0x06005F75 RID: 24437 RVA: 0x0013A9F3 File Offset: 0x00138BF3
		public static OrderablePartitioner<Tuple<long, long>> Create(long fromInclusive, long toExclusive, long rangeSize)
		{
			if (toExclusive <= fromInclusive)
			{
				throw new ArgumentOutOfRangeException("toExclusive");
			}
			if (rangeSize <= 0L)
			{
				throw new ArgumentOutOfRangeException("rangeSize");
			}
			return Partitioner.Create<Tuple<long, long>>(Partitioner.CreateRanges(fromInclusive, toExclusive, rangeSize), EnumerablePartitionerOptions.NoBuffering);
		}

		// Token: 0x06005F76 RID: 24438 RVA: 0x0013AA22 File Offset: 0x00138C22
		private static IEnumerable<Tuple<long, long>> CreateRanges(long fromInclusive, long toExclusive, long rangeSize)
		{
			bool shouldQuit = false;
			long i = fromInclusive;
			while (i < toExclusive && !shouldQuit)
			{
				long num = i;
				long num2;
				try
				{
					num2 = checked(i + rangeSize);
				}
				catch (OverflowException)
				{
					num2 = toExclusive;
					shouldQuit = true;
				}
				if (num2 > toExclusive)
				{
					num2 = toExclusive;
				}
				yield return new Tuple<long, long>(num, num2);
				i += rangeSize;
			}
			yield break;
		}

		// Token: 0x06005F77 RID: 24439 RVA: 0x0013AA40 File Offset: 0x00138C40
		public static OrderablePartitioner<Tuple<int, int>> Create(int fromInclusive, int toExclusive)
		{
			int num = 3;
			if (toExclusive <= fromInclusive)
			{
				throw new ArgumentOutOfRangeException("toExclusive");
			}
			int num2 = (toExclusive - fromInclusive) / (PlatformHelper.ProcessorCount * num);
			if (num2 == 0)
			{
				num2 = 1;
			}
			return Partitioner.Create<Tuple<int, int>>(Partitioner.CreateRanges(fromInclusive, toExclusive, num2), EnumerablePartitionerOptions.NoBuffering);
		}

		// Token: 0x06005F78 RID: 24440 RVA: 0x0013AA7D File Offset: 0x00138C7D
		public static OrderablePartitioner<Tuple<int, int>> Create(int fromInclusive, int toExclusive, int rangeSize)
		{
			if (toExclusive <= fromInclusive)
			{
				throw new ArgumentOutOfRangeException("toExclusive");
			}
			if (rangeSize <= 0)
			{
				throw new ArgumentOutOfRangeException("rangeSize");
			}
			return Partitioner.Create<Tuple<int, int>>(Partitioner.CreateRanges(fromInclusive, toExclusive, rangeSize), EnumerablePartitionerOptions.NoBuffering);
		}

		// Token: 0x06005F79 RID: 24441 RVA: 0x0013AAAB File Offset: 0x00138CAB
		private static IEnumerable<Tuple<int, int>> CreateRanges(int fromInclusive, int toExclusive, int rangeSize)
		{
			bool shouldQuit = false;
			int i = fromInclusive;
			while (i < toExclusive && !shouldQuit)
			{
				int num = i;
				int num2;
				try
				{
					num2 = checked(i + rangeSize);
				}
				catch (OverflowException)
				{
					num2 = toExclusive;
					shouldQuit = true;
				}
				if (num2 > toExclusive)
				{
					num2 = toExclusive;
				}
				yield return new Tuple<int, int>(num, num2);
				i += rangeSize;
			}
			yield break;
		}

		// Token: 0x06005F7A RID: 24442 RVA: 0x0013AACC File Offset: 0x00138CCC
		private static int GetDefaultChunkSize<TSource>()
		{
			int num;
			if (default(TSource) != null || Nullable.GetUnderlyingType(typeof(TSource)) != null)
			{
				num = 128;
			}
			else
			{
				num = 512 / IntPtr.Size;
			}
			return num;
		}

		// Token: 0x04003016 RID: 12310
		private const int DEFAULT_BYTES_PER_UNIT = 128;

		// Token: 0x04003017 RID: 12311
		private const int DEFAULT_BYTES_PER_CHUNK = 512;

		// Token: 0x02000A0D RID: 2573
		private abstract class DynamicPartitionEnumerator_Abstract<TSource, TSourceReader> : IEnumerator<KeyValuePair<long, TSource>>, IDisposable, IEnumerator
		{
			// Token: 0x06005F7B RID: 24443 RVA: 0x0013AB15 File Offset: 0x00138D15
			protected DynamicPartitionEnumerator_Abstract(TSourceReader sharedReader, Partitioner.SharedLong sharedIndex)
				: this(sharedReader, sharedIndex, false)
			{
			}

			// Token: 0x06005F7C RID: 24444 RVA: 0x0013AB20 File Offset: 0x00138D20
			protected DynamicPartitionEnumerator_Abstract(TSourceReader sharedReader, Partitioner.SharedLong sharedIndex, bool useSingleChunking)
			{
				this._sharedReader = sharedReader;
				this._sharedIndex = sharedIndex;
				this._maxChunkSize = (useSingleChunking ? 1 : Partitioner.DynamicPartitionEnumerator_Abstract<TSource, TSourceReader>.s_defaultMaxChunkSize);
			}

			// Token: 0x06005F7D RID: 24445
			protected abstract bool GrabNextChunk(int requestedChunkSize);

			// Token: 0x17001108 RID: 4360
			// (get) Token: 0x06005F7E RID: 24446
			// (set) Token: 0x06005F7F RID: 24447
			protected abstract bool HasNoElementsLeft { get; set; }

			// Token: 0x17001109 RID: 4361
			// (get) Token: 0x06005F80 RID: 24448
			public abstract KeyValuePair<long, TSource> Current { get; }

			// Token: 0x06005F81 RID: 24449
			public abstract void Dispose();

			// Token: 0x06005F82 RID: 24450 RVA: 0x00014B5A File Offset: 0x00012D5A
			public void Reset()
			{
				throw new NotSupportedException();
			}

			// Token: 0x1700110A RID: 4362
			// (get) Token: 0x06005F83 RID: 24451 RVA: 0x0013AB47 File Offset: 0x00138D47
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06005F84 RID: 24452 RVA: 0x0013AB54 File Offset: 0x00138D54
			public bool MoveNext()
			{
				if (this._localOffset == null)
				{
					this._localOffset = new Partitioner.SharedInt(-1);
					this._currentChunkSize = new Partitioner.SharedInt(0);
					this._doublingCountdown = 3;
				}
				if (this._localOffset.Value < this._currentChunkSize.Value - 1)
				{
					this._localOffset.Value++;
					return true;
				}
				int num;
				if (this._currentChunkSize.Value == 0)
				{
					num = 1;
				}
				else if (this._doublingCountdown > 0)
				{
					num = this._currentChunkSize.Value;
				}
				else
				{
					num = Math.Min(this._currentChunkSize.Value * 2, this._maxChunkSize);
					this._doublingCountdown = 3;
				}
				this._doublingCountdown--;
				if (this.GrabNextChunk(num))
				{
					this._localOffset.Value = 0;
					return true;
				}
				return false;
			}

			// Token: 0x04003018 RID: 12312
			protected readonly TSourceReader _sharedReader;

			// Token: 0x04003019 RID: 12313
			protected static int s_defaultMaxChunkSize = Partitioner.GetDefaultChunkSize<TSource>();

			// Token: 0x0400301A RID: 12314
			protected Partitioner.SharedInt _currentChunkSize;

			// Token: 0x0400301B RID: 12315
			protected Partitioner.SharedInt _localOffset;

			// Token: 0x0400301C RID: 12316
			private const int CHUNK_DOUBLING_RATE = 3;

			// Token: 0x0400301D RID: 12317
			private int _doublingCountdown;

			// Token: 0x0400301E RID: 12318
			protected readonly int _maxChunkSize;

			// Token: 0x0400301F RID: 12319
			protected readonly Partitioner.SharedLong _sharedIndex;
		}

		// Token: 0x02000A0E RID: 2574
		private class DynamicPartitionerForIEnumerable<TSource> : OrderablePartitioner<TSource>
		{
			// Token: 0x06005F86 RID: 24454 RVA: 0x0013AC41 File Offset: 0x00138E41
			internal DynamicPartitionerForIEnumerable(IEnumerable<TSource> source, EnumerablePartitionerOptions partitionerOptions)
				: base(true, false, true)
			{
				this._source = source;
				this._useSingleChunking = (partitionerOptions & EnumerablePartitionerOptions.NoBuffering) > EnumerablePartitionerOptions.None;
			}

			// Token: 0x06005F87 RID: 24455 RVA: 0x0013AC60 File Offset: 0x00138E60
			public override IList<IEnumerator<KeyValuePair<long, TSource>>> GetOrderablePartitions(int partitionCount)
			{
				if (partitionCount <= 0)
				{
					throw new ArgumentOutOfRangeException("partitionCount");
				}
				IEnumerator<KeyValuePair<long, TSource>>[] array = new IEnumerator<KeyValuePair<long, TSource>>[partitionCount];
				IEnumerable<KeyValuePair<long, TSource>> enumerable = new Partitioner.DynamicPartitionerForIEnumerable<TSource>.InternalPartitionEnumerable(this._source.GetEnumerator(), this._useSingleChunking, true);
				for (int i = 0; i < partitionCount; i++)
				{
					array[i] = enumerable.GetEnumerator();
				}
				return array;
			}

			// Token: 0x06005F88 RID: 24456 RVA: 0x0013ACB1 File Offset: 0x00138EB1
			public override IEnumerable<KeyValuePair<long, TSource>> GetOrderableDynamicPartitions()
			{
				return new Partitioner.DynamicPartitionerForIEnumerable<TSource>.InternalPartitionEnumerable(this._source.GetEnumerator(), this._useSingleChunking, false);
			}

			// Token: 0x1700110B RID: 4363
			// (get) Token: 0x06005F89 RID: 24457 RVA: 0x00003B29 File Offset: 0x00001D29
			public override bool SupportsDynamicPartitions
			{
				get
				{
					return true;
				}
			}

			// Token: 0x04003020 RID: 12320
			private IEnumerable<TSource> _source;

			// Token: 0x04003021 RID: 12321
			private readonly bool _useSingleChunking;

			// Token: 0x02000A0F RID: 2575
			private class InternalPartitionEnumerable : IEnumerable<KeyValuePair<long, TSource>>, IEnumerable, IDisposable
			{
				// Token: 0x06005F8A RID: 24458 RVA: 0x0013ACCC File Offset: 0x00138ECC
				internal InternalPartitionEnumerable(IEnumerator<TSource> sharedReader, bool useSingleChunking, bool isStaticPartitioning)
				{
					this._sharedReader = sharedReader;
					this._sharedIndex = new Partitioner.SharedLong(-1L);
					this._hasNoElementsLeft = new Partitioner.SharedBool(false);
					this._sourceDepleted = new Partitioner.SharedBool(false);
					this._sharedLock = new object();
					this._useSingleChunking = useSingleChunking;
					if (!this._useSingleChunking)
					{
						int num = ((PlatformHelper.ProcessorCount > 4) ? 4 : 1);
						this._fillBuffer = new KeyValuePair<long, TSource>[num * Partitioner.GetDefaultChunkSize<TSource>()];
					}
					if (isStaticPartitioning)
					{
						this._activePartitionCount = new Partitioner.SharedInt(0);
						return;
					}
					this._activePartitionCount = null;
				}

				// Token: 0x06005F8B RID: 24459 RVA: 0x0013AD5D File Offset: 0x00138F5D
				public IEnumerator<KeyValuePair<long, TSource>> GetEnumerator()
				{
					if (this._disposed)
					{
						throw new ObjectDisposedException("Can not call GetEnumerator on partitions after the source enumerable is disposed");
					}
					return new Partitioner.DynamicPartitionerForIEnumerable<TSource>.InternalPartitionEnumerator(this._sharedReader, this._sharedIndex, this._hasNoElementsLeft, this._activePartitionCount, this, this._useSingleChunking);
				}

				// Token: 0x06005F8C RID: 24460 RVA: 0x0013AD96 File Offset: 0x00138F96
				IEnumerator IEnumerable.GetEnumerator()
				{
					return this.GetEnumerator();
				}

				// Token: 0x06005F8D RID: 24461 RVA: 0x0013ADA0 File Offset: 0x00138FA0
				private void TryCopyFromFillBuffer(KeyValuePair<long, TSource>[] destArray, int requestedChunkSize, ref int actualNumElementsGrabbed)
				{
					actualNumElementsGrabbed = 0;
					KeyValuePair<long, TSource>[] fillBuffer = this._fillBuffer;
					if (fillBuffer == null)
					{
						return;
					}
					if (this._fillBufferCurrentPosition >= this._fillBufferSize)
					{
						return;
					}
					Interlocked.Increment(ref this._activeCopiers);
					int num = Interlocked.Add(ref this._fillBufferCurrentPosition, requestedChunkSize);
					int num2 = num - requestedChunkSize;
					if (num2 < this._fillBufferSize)
					{
						actualNumElementsGrabbed = ((num < this._fillBufferSize) ? num : (this._fillBufferSize - num2));
						Array.Copy(fillBuffer, num2, destArray, 0, actualNumElementsGrabbed);
					}
					Interlocked.Decrement(ref this._activeCopiers);
				}

				// Token: 0x06005F8E RID: 24462 RVA: 0x0013AE29 File Offset: 0x00139029
				internal bool GrabChunk(KeyValuePair<long, TSource>[] destArray, int requestedChunkSize, ref int actualNumElementsGrabbed)
				{
					actualNumElementsGrabbed = 0;
					if (this._hasNoElementsLeft.Value)
					{
						return false;
					}
					if (this._useSingleChunking)
					{
						return this.GrabChunk_Single(destArray, requestedChunkSize, ref actualNumElementsGrabbed);
					}
					return this.GrabChunk_Buffered(destArray, requestedChunkSize, ref actualNumElementsGrabbed);
				}

				// Token: 0x06005F8F RID: 24463 RVA: 0x0013AE5C File Offset: 0x0013905C
				internal bool GrabChunk_Single(KeyValuePair<long, TSource>[] destArray, int requestedChunkSize, ref int actualNumElementsGrabbed)
				{
					object sharedLock = this._sharedLock;
					bool flag2;
					lock (sharedLock)
					{
						if (this._hasNoElementsLeft.Value)
						{
							flag2 = false;
						}
						else
						{
							try
							{
								if (this._sharedReader.MoveNext())
								{
									this._sharedIndex.Value = checked(this._sharedIndex.Value + 1L);
									destArray[0] = new KeyValuePair<long, TSource>(this._sharedIndex.Value, this._sharedReader.Current);
									actualNumElementsGrabbed = 1;
									flag2 = true;
								}
								else
								{
									this._sourceDepleted.Value = true;
									this._hasNoElementsLeft.Value = true;
									flag2 = false;
								}
							}
							catch
							{
								this._sourceDepleted.Value = true;
								this._hasNoElementsLeft.Value = true;
								throw;
							}
						}
					}
					return flag2;
				}

				// Token: 0x06005F90 RID: 24464 RVA: 0x0013AF48 File Offset: 0x00139148
				internal bool GrabChunk_Buffered(KeyValuePair<long, TSource>[] destArray, int requestedChunkSize, ref int actualNumElementsGrabbed)
				{
					this.TryCopyFromFillBuffer(destArray, requestedChunkSize, ref actualNumElementsGrabbed);
					if (actualNumElementsGrabbed == requestedChunkSize)
					{
						return true;
					}
					if (this._sourceDepleted.Value)
					{
						this._hasNoElementsLeft.Value = true;
						this._fillBuffer = null;
						return actualNumElementsGrabbed > 0;
					}
					object sharedLock = this._sharedLock;
					lock (sharedLock)
					{
						if (this._sourceDepleted.Value)
						{
							return actualNumElementsGrabbed > 0;
						}
						try
						{
							if (this._activeCopiers > 0)
							{
								SpinWait spinWait = default(SpinWait);
								while (this._activeCopiers > 0)
								{
									spinWait.SpinOnce();
								}
							}
							while (actualNumElementsGrabbed < requestedChunkSize)
							{
								if (!this._sharedReader.MoveNext())
								{
									this._sourceDepleted.Value = true;
									break;
								}
								this._sharedIndex.Value = checked(this._sharedIndex.Value + 1L);
								destArray[actualNumElementsGrabbed] = new KeyValuePair<long, TSource>(this._sharedIndex.Value, this._sharedReader.Current);
								actualNumElementsGrabbed++;
							}
							KeyValuePair<long, TSource>[] fillBuffer = this._fillBuffer;
							if (!this._sourceDepleted.Value && fillBuffer != null && this._fillBufferCurrentPosition >= fillBuffer.Length)
							{
								for (int i = 0; i < fillBuffer.Length; i++)
								{
									if (!this._sharedReader.MoveNext())
									{
										this._sourceDepleted.Value = true;
										this._fillBufferSize = i;
										break;
									}
									this._sharedIndex.Value = checked(this._sharedIndex.Value + 1L);
									fillBuffer[i] = new KeyValuePair<long, TSource>(this._sharedIndex.Value, this._sharedReader.Current);
								}
								this._fillBufferCurrentPosition = 0;
							}
						}
						catch
						{
							this._sourceDepleted.Value = true;
							this._hasNoElementsLeft.Value = true;
							throw;
						}
					}
					return actualNumElementsGrabbed > 0;
				}

				// Token: 0x06005F91 RID: 24465 RVA: 0x0013B164 File Offset: 0x00139364
				public void Dispose()
				{
					if (!this._disposed)
					{
						this._disposed = true;
						this._sharedReader.Dispose();
					}
				}

				// Token: 0x04003022 RID: 12322
				private readonly IEnumerator<TSource> _sharedReader;

				// Token: 0x04003023 RID: 12323
				private Partitioner.SharedLong _sharedIndex;

				// Token: 0x04003024 RID: 12324
				private volatile KeyValuePair<long, TSource>[] _fillBuffer;

				// Token: 0x04003025 RID: 12325
				private volatile int _fillBufferSize;

				// Token: 0x04003026 RID: 12326
				private volatile int _fillBufferCurrentPosition;

				// Token: 0x04003027 RID: 12327
				private volatile int _activeCopiers;

				// Token: 0x04003028 RID: 12328
				private Partitioner.SharedBool _hasNoElementsLeft;

				// Token: 0x04003029 RID: 12329
				private Partitioner.SharedBool _sourceDepleted;

				// Token: 0x0400302A RID: 12330
				private object _sharedLock;

				// Token: 0x0400302B RID: 12331
				private bool _disposed;

				// Token: 0x0400302C RID: 12332
				private Partitioner.SharedInt _activePartitionCount;

				// Token: 0x0400302D RID: 12333
				private readonly bool _useSingleChunking;
			}

			// Token: 0x02000A10 RID: 2576
			private class InternalPartitionEnumerator : Partitioner.DynamicPartitionEnumerator_Abstract<TSource, IEnumerator<TSource>>
			{
				// Token: 0x06005F92 RID: 24466 RVA: 0x0013B180 File Offset: 0x00139380
				internal InternalPartitionEnumerator(IEnumerator<TSource> sharedReader, Partitioner.SharedLong sharedIndex, Partitioner.SharedBool hasNoElementsLeft, Partitioner.SharedInt activePartitionCount, Partitioner.DynamicPartitionerForIEnumerable<TSource>.InternalPartitionEnumerable enumerable, bool useSingleChunking)
					: base(sharedReader, sharedIndex, useSingleChunking)
				{
					this._hasNoElementsLeft = hasNoElementsLeft;
					this._enumerable = enumerable;
					this._activePartitionCount = activePartitionCount;
					if (this._activePartitionCount != null)
					{
						Interlocked.Increment(ref this._activePartitionCount.Value);
					}
				}

				// Token: 0x06005F93 RID: 24467 RVA: 0x0013B1BC File Offset: 0x001393BC
				protected override bool GrabNextChunk(int requestedChunkSize)
				{
					if (this.HasNoElementsLeft)
					{
						return false;
					}
					if (this._localList == null)
					{
						this._localList = new KeyValuePair<long, TSource>[this._maxChunkSize];
					}
					return this._enumerable.GrabChunk(this._localList, requestedChunkSize, ref this._currentChunkSize.Value);
				}

				// Token: 0x1700110C RID: 4364
				// (get) Token: 0x06005F94 RID: 24468 RVA: 0x0013B209 File Offset: 0x00139409
				// (set) Token: 0x06005F95 RID: 24469 RVA: 0x0013B218 File Offset: 0x00139418
				protected override bool HasNoElementsLeft
				{
					get
					{
						return this._hasNoElementsLeft.Value;
					}
					set
					{
						this._hasNoElementsLeft.Value = true;
					}
				}

				// Token: 0x1700110D RID: 4365
				// (get) Token: 0x06005F96 RID: 24470 RVA: 0x0013B228 File Offset: 0x00139428
				public override KeyValuePair<long, TSource> Current
				{
					get
					{
						if (this._currentChunkSize == null)
						{
							throw new InvalidOperationException("MoveNext must be called at least once before calling Current.");
						}
						return this._localList[this._localOffset.Value];
					}
				}

				// Token: 0x06005F97 RID: 24471 RVA: 0x0013B255 File Offset: 0x00139455
				public override void Dispose()
				{
					if (this._activePartitionCount != null && Interlocked.Decrement(ref this._activePartitionCount.Value) == 0)
					{
						this._enumerable.Dispose();
					}
				}

				// Token: 0x0400302E RID: 12334
				private KeyValuePair<long, TSource>[] _localList;

				// Token: 0x0400302F RID: 12335
				private readonly Partitioner.SharedBool _hasNoElementsLeft;

				// Token: 0x04003030 RID: 12336
				private readonly Partitioner.SharedInt _activePartitionCount;

				// Token: 0x04003031 RID: 12337
				private Partitioner.DynamicPartitionerForIEnumerable<TSource>.InternalPartitionEnumerable _enumerable;
			}
		}

		// Token: 0x02000A11 RID: 2577
		private abstract class DynamicPartitionerForIndexRange_Abstract<TSource, TCollection> : OrderablePartitioner<TSource>
		{
			// Token: 0x06005F98 RID: 24472 RVA: 0x0013B27C File Offset: 0x0013947C
			protected DynamicPartitionerForIndexRange_Abstract(TCollection data)
				: base(true, false, true)
			{
				this._data = data;
			}

			// Token: 0x06005F99 RID: 24473
			protected abstract IEnumerable<KeyValuePair<long, TSource>> GetOrderableDynamicPartitions_Factory(TCollection data);

			// Token: 0x06005F9A RID: 24474 RVA: 0x0013B290 File Offset: 0x00139490
			public override IList<IEnumerator<KeyValuePair<long, TSource>>> GetOrderablePartitions(int partitionCount)
			{
				if (partitionCount <= 0)
				{
					throw new ArgumentOutOfRangeException("partitionCount");
				}
				IEnumerator<KeyValuePair<long, TSource>>[] array = new IEnumerator<KeyValuePair<long, TSource>>[partitionCount];
				IEnumerable<KeyValuePair<long, TSource>> orderableDynamicPartitions_Factory = this.GetOrderableDynamicPartitions_Factory(this._data);
				for (int i = 0; i < partitionCount; i++)
				{
					array[i] = orderableDynamicPartitions_Factory.GetEnumerator();
				}
				return array;
			}

			// Token: 0x06005F9B RID: 24475 RVA: 0x0013B2D6 File Offset: 0x001394D6
			public override IEnumerable<KeyValuePair<long, TSource>> GetOrderableDynamicPartitions()
			{
				return this.GetOrderableDynamicPartitions_Factory(this._data);
			}

			// Token: 0x1700110E RID: 4366
			// (get) Token: 0x06005F9C RID: 24476 RVA: 0x00003B29 File Offset: 0x00001D29
			public override bool SupportsDynamicPartitions
			{
				get
				{
					return true;
				}
			}

			// Token: 0x04003032 RID: 12338
			private TCollection _data;
		}

		// Token: 0x02000A12 RID: 2578
		private abstract class DynamicPartitionEnumeratorForIndexRange_Abstract<TSource, TSourceReader> : Partitioner.DynamicPartitionEnumerator_Abstract<TSource, TSourceReader>
		{
			// Token: 0x06005F9D RID: 24477 RVA: 0x0013B2E4 File Offset: 0x001394E4
			protected DynamicPartitionEnumeratorForIndexRange_Abstract(TSourceReader sharedReader, Partitioner.SharedLong sharedIndex)
				: base(sharedReader, sharedIndex)
			{
			}

			// Token: 0x1700110F RID: 4367
			// (get) Token: 0x06005F9E RID: 24478
			protected abstract int SourceCount { get; }

			// Token: 0x06005F9F RID: 24479 RVA: 0x0013B2F0 File Offset: 0x001394F0
			protected override bool GrabNextChunk(int requestedChunkSize)
			{
				while (!this.HasNoElementsLeft)
				{
					long num = Volatile.Read(ref this._sharedIndex.Value);
					if (this.HasNoElementsLeft)
					{
						return false;
					}
					long num2 = Math.Min((long)(this.SourceCount - 1), num + (long)requestedChunkSize);
					if (Interlocked.CompareExchange(ref this._sharedIndex.Value, num2, num) == num)
					{
						this._currentChunkSize.Value = (int)(num2 - num);
						this._localOffset.Value = -1;
						this._startIndex = (int)(num + 1L);
						return true;
					}
				}
				return false;
			}

			// Token: 0x17001110 RID: 4368
			// (get) Token: 0x06005FA0 RID: 24480 RVA: 0x0013B377 File Offset: 0x00139577
			// (set) Token: 0x06005FA1 RID: 24481 RVA: 0x00002194 File Offset: 0x00000394
			protected override bool HasNoElementsLeft
			{
				get
				{
					return Volatile.Read(ref this._sharedIndex.Value) >= (long)(this.SourceCount - 1);
				}
				set
				{
				}
			}

			// Token: 0x06005FA2 RID: 24482 RVA: 0x00002194 File Offset: 0x00000394
			public override void Dispose()
			{
			}

			// Token: 0x04003033 RID: 12339
			protected int _startIndex;
		}

		// Token: 0x02000A13 RID: 2579
		private class DynamicPartitionerForIList<TSource> : Partitioner.DynamicPartitionerForIndexRange_Abstract<TSource, IList<TSource>>
		{
			// Token: 0x06005FA3 RID: 24483 RVA: 0x0013B397 File Offset: 0x00139597
			internal DynamicPartitionerForIList(IList<TSource> source)
				: base(source)
			{
			}

			// Token: 0x06005FA4 RID: 24484 RVA: 0x0013B3A0 File Offset: 0x001395A0
			protected override IEnumerable<KeyValuePair<long, TSource>> GetOrderableDynamicPartitions_Factory(IList<TSource> _data)
			{
				return new Partitioner.DynamicPartitionerForIList<TSource>.InternalPartitionEnumerable(_data);
			}

			// Token: 0x02000A14 RID: 2580
			private class InternalPartitionEnumerable : IEnumerable<KeyValuePair<long, TSource>>, IEnumerable
			{
				// Token: 0x06005FA5 RID: 24485 RVA: 0x0013B3A8 File Offset: 0x001395A8
				internal InternalPartitionEnumerable(IList<TSource> sharedReader)
				{
					this._sharedReader = sharedReader;
					this._sharedIndex = new Partitioner.SharedLong(-1L);
				}

				// Token: 0x06005FA6 RID: 24486 RVA: 0x0013B3C4 File Offset: 0x001395C4
				public IEnumerator<KeyValuePair<long, TSource>> GetEnumerator()
				{
					return new Partitioner.DynamicPartitionerForIList<TSource>.InternalPartitionEnumerator(this._sharedReader, this._sharedIndex);
				}

				// Token: 0x06005FA7 RID: 24487 RVA: 0x0013B3D7 File Offset: 0x001395D7
				IEnumerator IEnumerable.GetEnumerator()
				{
					return this.GetEnumerator();
				}

				// Token: 0x04003034 RID: 12340
				private readonly IList<TSource> _sharedReader;

				// Token: 0x04003035 RID: 12341
				private Partitioner.SharedLong _sharedIndex;
			}

			// Token: 0x02000A15 RID: 2581
			private class InternalPartitionEnumerator : Partitioner.DynamicPartitionEnumeratorForIndexRange_Abstract<TSource, IList<TSource>>
			{
				// Token: 0x06005FA8 RID: 24488 RVA: 0x0013B3DF File Offset: 0x001395DF
				internal InternalPartitionEnumerator(IList<TSource> sharedReader, Partitioner.SharedLong sharedIndex)
					: base(sharedReader, sharedIndex)
				{
				}

				// Token: 0x17001111 RID: 4369
				// (get) Token: 0x06005FA9 RID: 24489 RVA: 0x0013B3E9 File Offset: 0x001395E9
				protected override int SourceCount
				{
					get
					{
						return this._sharedReader.Count;
					}
				}

				// Token: 0x17001112 RID: 4370
				// (get) Token: 0x06005FAA RID: 24490 RVA: 0x0013B3F8 File Offset: 0x001395F8
				public override KeyValuePair<long, TSource> Current
				{
					get
					{
						if (this._currentChunkSize == null)
						{
							throw new InvalidOperationException("MoveNext must be called at least once before calling Current.");
						}
						return new KeyValuePair<long, TSource>((long)(this._startIndex + this._localOffset.Value), this._sharedReader[this._startIndex + this._localOffset.Value]);
					}
				}
			}
		}

		// Token: 0x02000A16 RID: 2582
		private class DynamicPartitionerForArray<TSource> : Partitioner.DynamicPartitionerForIndexRange_Abstract<TSource, TSource[]>
		{
			// Token: 0x06005FAB RID: 24491 RVA: 0x0013B451 File Offset: 0x00139651
			internal DynamicPartitionerForArray(TSource[] source)
				: base(source)
			{
			}

			// Token: 0x06005FAC RID: 24492 RVA: 0x0013B45A File Offset: 0x0013965A
			protected override IEnumerable<KeyValuePair<long, TSource>> GetOrderableDynamicPartitions_Factory(TSource[] _data)
			{
				return new Partitioner.DynamicPartitionerForArray<TSource>.InternalPartitionEnumerable(_data);
			}

			// Token: 0x02000A17 RID: 2583
			private class InternalPartitionEnumerable : IEnumerable<KeyValuePair<long, TSource>>, IEnumerable
			{
				// Token: 0x06005FAD RID: 24493 RVA: 0x0013B462 File Offset: 0x00139662
				internal InternalPartitionEnumerable(TSource[] sharedReader)
				{
					this._sharedReader = sharedReader;
					this._sharedIndex = new Partitioner.SharedLong(-1L);
				}

				// Token: 0x06005FAE RID: 24494 RVA: 0x0013B47E File Offset: 0x0013967E
				IEnumerator IEnumerable.GetEnumerator()
				{
					return this.GetEnumerator();
				}

				// Token: 0x06005FAF RID: 24495 RVA: 0x0013B486 File Offset: 0x00139686
				public IEnumerator<KeyValuePair<long, TSource>> GetEnumerator()
				{
					return new Partitioner.DynamicPartitionerForArray<TSource>.InternalPartitionEnumerator(this._sharedReader, this._sharedIndex);
				}

				// Token: 0x04003036 RID: 12342
				private readonly TSource[] _sharedReader;

				// Token: 0x04003037 RID: 12343
				private Partitioner.SharedLong _sharedIndex;
			}

			// Token: 0x02000A18 RID: 2584
			private class InternalPartitionEnumerator : Partitioner.DynamicPartitionEnumeratorForIndexRange_Abstract<TSource, TSource[]>
			{
				// Token: 0x06005FB0 RID: 24496 RVA: 0x0013B499 File Offset: 0x00139699
				internal InternalPartitionEnumerator(TSource[] sharedReader, Partitioner.SharedLong sharedIndex)
					: base(sharedReader, sharedIndex)
				{
				}

				// Token: 0x17001113 RID: 4371
				// (get) Token: 0x06005FB1 RID: 24497 RVA: 0x0013B4A3 File Offset: 0x001396A3
				protected override int SourceCount
				{
					get
					{
						return this._sharedReader.Length;
					}
				}

				// Token: 0x17001114 RID: 4372
				// (get) Token: 0x06005FB2 RID: 24498 RVA: 0x0013B4B0 File Offset: 0x001396B0
				public override KeyValuePair<long, TSource> Current
				{
					get
					{
						if (this._currentChunkSize == null)
						{
							throw new InvalidOperationException("MoveNext must be called at least once before calling Current.");
						}
						return new KeyValuePair<long, TSource>((long)(this._startIndex + this._localOffset.Value), this._sharedReader[this._startIndex + this._localOffset.Value]);
					}
				}
			}
		}

		// Token: 0x02000A19 RID: 2585
		private abstract class StaticIndexRangePartitioner<TSource, TCollection> : OrderablePartitioner<TSource>
		{
			// Token: 0x06005FB3 RID: 24499 RVA: 0x0013B509 File Offset: 0x00139709
			protected StaticIndexRangePartitioner()
				: base(true, true, true)
			{
			}

			// Token: 0x17001115 RID: 4373
			// (get) Token: 0x06005FB4 RID: 24500
			protected abstract int SourceCount { get; }

			// Token: 0x06005FB5 RID: 24501
			protected abstract IEnumerator<KeyValuePair<long, TSource>> CreatePartition(int startIndex, int endIndex);

			// Token: 0x06005FB6 RID: 24502 RVA: 0x0013B514 File Offset: 0x00139714
			public override IList<IEnumerator<KeyValuePair<long, TSource>>> GetOrderablePartitions(int partitionCount)
			{
				if (partitionCount <= 0)
				{
					throw new ArgumentOutOfRangeException("partitionCount");
				}
				int num = this.SourceCount / partitionCount;
				int num2 = this.SourceCount % partitionCount;
				IEnumerator<KeyValuePair<long, TSource>>[] array = new IEnumerator<KeyValuePair<long, TSource>>[partitionCount];
				int num3 = -1;
				for (int i = 0; i < partitionCount; i++)
				{
					int num4 = num3 + 1;
					if (i < num2)
					{
						num3 = num4 + num;
					}
					else
					{
						num3 = num4 + num - 1;
					}
					array[i] = this.CreatePartition(num4, num3);
				}
				return array;
			}
		}

		// Token: 0x02000A1A RID: 2586
		private abstract class StaticIndexRangePartition<TSource> : IEnumerator<KeyValuePair<long, TSource>>, IDisposable, IEnumerator
		{
			// Token: 0x06005FB7 RID: 24503 RVA: 0x0013B581 File Offset: 0x00139781
			protected StaticIndexRangePartition(int startIndex, int endIndex)
			{
				this._startIndex = startIndex;
				this._endIndex = endIndex;
				this._offset = startIndex - 1;
			}

			// Token: 0x17001116 RID: 4374
			// (get) Token: 0x06005FB8 RID: 24504
			public abstract KeyValuePair<long, TSource> Current { get; }

			// Token: 0x06005FB9 RID: 24505 RVA: 0x00002194 File Offset: 0x00000394
			public void Dispose()
			{
			}

			// Token: 0x06005FBA RID: 24506 RVA: 0x00014B5A File Offset: 0x00012D5A
			public void Reset()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005FBB RID: 24507 RVA: 0x0013B5A2 File Offset: 0x001397A2
			public bool MoveNext()
			{
				if (this._offset < this._endIndex)
				{
					this._offset++;
					return true;
				}
				this._offset = this._endIndex + 1;
				return false;
			}

			// Token: 0x17001117 RID: 4375
			// (get) Token: 0x06005FBC RID: 24508 RVA: 0x0013B5D9 File Offset: 0x001397D9
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x04003038 RID: 12344
			protected readonly int _startIndex;

			// Token: 0x04003039 RID: 12345
			protected readonly int _endIndex;

			// Token: 0x0400303A RID: 12346
			protected volatile int _offset;
		}

		// Token: 0x02000A1B RID: 2587
		private class StaticIndexRangePartitionerForIList<TSource> : Partitioner.StaticIndexRangePartitioner<TSource, IList<TSource>>
		{
			// Token: 0x06005FBD RID: 24509 RVA: 0x0013B5E6 File Offset: 0x001397E6
			internal StaticIndexRangePartitionerForIList(IList<TSource> list)
			{
				this._list = list;
			}

			// Token: 0x17001118 RID: 4376
			// (get) Token: 0x06005FBE RID: 24510 RVA: 0x0013B5F5 File Offset: 0x001397F5
			protected override int SourceCount
			{
				get
				{
					return this._list.Count;
				}
			}

			// Token: 0x06005FBF RID: 24511 RVA: 0x0013B602 File Offset: 0x00139802
			protected override IEnumerator<KeyValuePair<long, TSource>> CreatePartition(int startIndex, int endIndex)
			{
				return new Partitioner.StaticIndexRangePartitionForIList<TSource>(this._list, startIndex, endIndex);
			}

			// Token: 0x0400303B RID: 12347
			private IList<TSource> _list;
		}

		// Token: 0x02000A1C RID: 2588
		private class StaticIndexRangePartitionForIList<TSource> : Partitioner.StaticIndexRangePartition<TSource>
		{
			// Token: 0x06005FC0 RID: 24512 RVA: 0x0013B611 File Offset: 0x00139811
			internal StaticIndexRangePartitionForIList(IList<TSource> list, int startIndex, int endIndex)
				: base(startIndex, endIndex)
			{
				this._list = list;
			}

			// Token: 0x17001119 RID: 4377
			// (get) Token: 0x06005FC1 RID: 24513 RVA: 0x0013B624 File Offset: 0x00139824
			public override KeyValuePair<long, TSource> Current
			{
				get
				{
					if (this._offset < this._startIndex)
					{
						throw new InvalidOperationException("MoveNext must be called at least once before calling Current.");
					}
					return new KeyValuePair<long, TSource>((long)this._offset, this._list[this._offset]);
				}
			}

			// Token: 0x0400303C RID: 12348
			private volatile IList<TSource> _list;
		}

		// Token: 0x02000A1D RID: 2589
		private class StaticIndexRangePartitionerForArray<TSource> : Partitioner.StaticIndexRangePartitioner<TSource, TSource[]>
		{
			// Token: 0x06005FC2 RID: 24514 RVA: 0x0013B664 File Offset: 0x00139864
			internal StaticIndexRangePartitionerForArray(TSource[] array)
			{
				this._array = array;
			}

			// Token: 0x1700111A RID: 4378
			// (get) Token: 0x06005FC3 RID: 24515 RVA: 0x0013B673 File Offset: 0x00139873
			protected override int SourceCount
			{
				get
				{
					return this._array.Length;
				}
			}

			// Token: 0x06005FC4 RID: 24516 RVA: 0x0013B67D File Offset: 0x0013987D
			protected override IEnumerator<KeyValuePair<long, TSource>> CreatePartition(int startIndex, int endIndex)
			{
				return new Partitioner.StaticIndexRangePartitionForArray<TSource>(this._array, startIndex, endIndex);
			}

			// Token: 0x0400303D RID: 12349
			private TSource[] _array;
		}

		// Token: 0x02000A1E RID: 2590
		private class StaticIndexRangePartitionForArray<TSource> : Partitioner.StaticIndexRangePartition<TSource>
		{
			// Token: 0x06005FC5 RID: 24517 RVA: 0x0013B68C File Offset: 0x0013988C
			internal StaticIndexRangePartitionForArray(TSource[] array, int startIndex, int endIndex)
				: base(startIndex, endIndex)
			{
				this._array = array;
			}

			// Token: 0x1700111B RID: 4379
			// (get) Token: 0x06005FC6 RID: 24518 RVA: 0x0013B69F File Offset: 0x0013989F
			public override KeyValuePair<long, TSource> Current
			{
				get
				{
					if (this._offset < this._startIndex)
					{
						throw new InvalidOperationException("MoveNext must be called at least once before calling Current.");
					}
					return new KeyValuePair<long, TSource>((long)this._offset, this._array[this._offset]);
				}
			}

			// Token: 0x0400303E RID: 12350
			private volatile TSource[] _array;
		}

		// Token: 0x02000A1F RID: 2591
		private class SharedInt
		{
			// Token: 0x06005FC7 RID: 24519 RVA: 0x0013B6DF File Offset: 0x001398DF
			internal SharedInt(int value)
			{
				this.Value = value;
			}

			// Token: 0x0400303F RID: 12351
			internal volatile int Value;
		}

		// Token: 0x02000A20 RID: 2592
		private class SharedBool
		{
			// Token: 0x06005FC8 RID: 24520 RVA: 0x0013B6F0 File Offset: 0x001398F0
			internal SharedBool(bool value)
			{
				this.Value = value;
			}

			// Token: 0x04003040 RID: 12352
			internal volatile bool Value;
		}

		// Token: 0x02000A21 RID: 2593
		private class SharedLong
		{
			// Token: 0x06005FC9 RID: 24521 RVA: 0x0013B701 File Offset: 0x00139901
			internal SharedLong(long value)
			{
				this.Value = value;
			}

			// Token: 0x04003041 RID: 12353
			internal long Value;
		}
	}
}
