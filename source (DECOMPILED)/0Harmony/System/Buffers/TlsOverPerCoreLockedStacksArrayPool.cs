using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Buffers
{
	// Token: 0x02000480 RID: 1152
	[Nullable(new byte[] { 0, 1 })]
	internal sealed class TlsOverPerCoreLockedStacksArrayPool<[Nullable(2)] T> : ArrayPool<T>
	{
		// Token: 0x06001953 RID: 6483 RVA: 0x00053468 File Offset: 0x00051668
		[return: Nullable(new byte[] { 1, 0 })]
		private TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks CreatePerCoreLockedStacks(int bucketIndex)
		{
			TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks perCoreLockedStacks = new TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks();
			return Interlocked.CompareExchange<TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks>(ref this._buckets[bucketIndex], perCoreLockedStacks, null) ?? perCoreLockedStacks;
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06001954 RID: 6484 RVA: 0x00051EC5 File Offset: 0x000500C5
		private int Id
		{
			get
			{
				return this.GetHashCode();
			}
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x00053494 File Offset: 0x00051694
		[NullableContext(1)]
		public override T[] Rent(int minimumLength)
		{
			int num = Utilities.SelectBucketIndex(minimumLength);
			TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[] array = TlsOverPerCoreLockedStacksArrayPool<T>.t_tlsBuckets;
			if (array != null && num < array.Length)
			{
				T[] array2 = array[num].Array;
				if (array2 != null)
				{
					array[num].Array = null;
					return array2;
				}
			}
			TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks[] buckets = this._buckets;
			if (num < buckets.Length)
			{
				TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks perCoreLockedStacks = buckets[num];
				if (perCoreLockedStacks != null)
				{
					T[] array2 = perCoreLockedStacks.TryPop();
					if (array2 != null)
					{
						return array2;
					}
				}
				minimumLength = Utilities.GetMaxSizeForBucket(num);
			}
			else
			{
				if (minimumLength == 0)
				{
					return ArrayEx.Empty<T>();
				}
				if (minimumLength < 0)
				{
					throw new ArgumentOutOfRangeException("minimumLength");
				}
			}
			return new T[minimumLength];
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x00053524 File Offset: 0x00051724
		[NullableContext(1)]
		public override void Return(T[] array, bool clearArray = false)
		{
			if (array == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.array);
			}
			int num = Utilities.SelectBucketIndex(array.Length);
			TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[] array2 = TlsOverPerCoreLockedStacksArrayPool<T>.t_tlsBuckets ?? this.InitializeTlsBucketsAndTrimming();
			if (num < array2.Length)
			{
				if (clearArray)
				{
					Array.Clear(array, 0, array.Length);
				}
				if (array.Length != Utilities.GetMaxSizeForBucket(num))
				{
					throw new ArgumentException("Buffer not from this pool", "array");
				}
				TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[] array3 = array2;
				int num2 = num;
				T[] array4 = array3[num2].Array;
				array3[num2] = new TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray(array);
				if (array4 != null)
				{
					(this._buckets[num] ?? this.CreatePerCoreLockedStacks(num)).TryPush(array4);
				}
			}
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x000535B8 File Offset: 0x000517B8
		public bool Trim()
		{
			int tickCount = Environment.TickCount;
			Utilities.MemoryPressure memoryPressure = Utilities.GetMemoryPressure();
			TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks[] buckets = this._buckets;
			for (int i = 0; i < buckets.Length; i++)
			{
				TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks perCoreLockedStacks = buckets[i];
				if (perCoreLockedStacks != null)
				{
					perCoreLockedStacks.Trim(tickCount, this.Id, memoryPressure, Utilities.GetMaxSizeForBucket(i));
				}
			}
			if (memoryPressure == Utilities.MemoryPressure.High)
			{
				using (IEnumerator<KeyValuePair<TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[], object>> enumerator = this._allTlsBuckets.GetEnumerator<TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[], object>())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[], object> keyValuePair = enumerator.Current;
						Array.Clear(keyValuePair.Key, 0, keyValuePair.Key.Length);
					}
					goto IL_0143;
				}
			}
			uint num;
			if (memoryPressure == Utilities.MemoryPressure.Medium)
			{
				num = 15000U;
			}
			else
			{
				num = 30000U;
			}
			uint num2 = num;
			using (IEnumerator<KeyValuePair<TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[], object>> enumerator = this._allTlsBuckets.GetEnumerator<TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[], object>())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[], object> keyValuePair2 = enumerator.Current;
					TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[] key = keyValuePair2.Key;
					for (int j = 0; j < key.Length; j++)
					{
						if (key[j].Array != null)
						{
							int millisecondsTimeStamp = key[j].MillisecondsTimeStamp;
							if (millisecondsTimeStamp == 0)
							{
								key[j].MillisecondsTimeStamp = tickCount;
							}
							else if ((long)(tickCount - millisecondsTimeStamp) >= (long)((ulong)num2))
							{
								Interlocked.Exchange<T[]>(ref key[j].Array, null);
							}
						}
					}
				}
			}
			IL_0143:
			return !Environment.HasShutdownStarted && !AppDomain.CurrentDomain.IsFinalizingForUnload();
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x0005373C File Offset: 0x0005193C
		[return: Nullable(new byte[] { 1, 0, 0 })]
		private TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[] InitializeTlsBucketsAndTrimming()
		{
			TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[] array = new TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[27];
			TlsOverPerCoreLockedStacksArrayPool<T>.t_tlsBuckets = array;
			this._allTlsBuckets.Add(array, null);
			if (Interlocked.Exchange(ref this._trimCallbackCreated, 1) == 0)
			{
				Gen2GcCallback.Register((object s) => ((TlsOverPerCoreLockedStacksArrayPool<T>)s).Trim(), this);
			}
			return array;
		}

		// Token: 0x04001067 RID: 4199
		private const int NumBuckets = 27;

		// Token: 0x04001068 RID: 4200
		private const int MaxPerCorePerArraySizeStacks = 64;

		// Token: 0x04001069 RID: 4201
		private const int MaxBuffersPerArraySizePerCore = 8;

		// Token: 0x0400106A RID: 4202
		[Nullable(new byte[] { 2, 0, 0 })]
		[ThreadStatic]
		private static TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[] t_tlsBuckets;

		// Token: 0x0400106B RID: 4203
		[Nullable(new byte[] { 1, 1, 0, 0, 2 })]
		private readonly ConditionalWeakTable<TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[], object> _allTlsBuckets = new ConditionalWeakTable<TlsOverPerCoreLockedStacksArrayPool<T>.ThreadLocalArray[], object>();

		// Token: 0x0400106C RID: 4204
		[Nullable(new byte[] { 1, 2, 0 })]
		private readonly TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks[] _buckets = new TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks[27];

		// Token: 0x0400106D RID: 4205
		private int _trimCallbackCreated;

		// Token: 0x02000481 RID: 1153
		private sealed class PerCoreLockedStacks
		{
			// Token: 0x0600195A RID: 6490 RVA: 0x000537B8 File Offset: 0x000519B8
			public PerCoreLockedStacks()
			{
				TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack[] array = new TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack[TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks.s_lockedStackCount];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = new TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack();
				}
				this._perCoreStacks = array;
			}

			// Token: 0x0600195B RID: 6491 RVA: 0x000537F4 File Offset: 0x000519F4
			[NullableContext(1)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool TryPush(T[] array)
			{
				TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack[] perCoreStacks = this._perCoreStacks;
				int num = EnvironmentEx.CurrentManagedThreadId % TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks.s_lockedStackCount;
				for (int i = 0; i < perCoreStacks.Length; i++)
				{
					if (perCoreStacks[num].TryPush(array))
					{
						return true;
					}
					if (++num == perCoreStacks.Length)
					{
						num = 0;
					}
				}
				return false;
			}

			// Token: 0x0600195C RID: 6492 RVA: 0x0005383C File Offset: 0x00051A3C
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[return: Nullable(new byte[] { 2, 1 })]
			public T[] TryPop()
			{
				TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack[] perCoreStacks = this._perCoreStacks;
				int num = EnvironmentEx.CurrentManagedThreadId % TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks.s_lockedStackCount;
				for (int i = 0; i < perCoreStacks.Length; i++)
				{
					T[] array;
					if ((array = perCoreStacks[num].TryPop()) != null)
					{
						return array;
					}
					if (++num == perCoreStacks.Length)
					{
						num = 0;
					}
				}
				return null;
			}

			// Token: 0x0600195D RID: 6493 RVA: 0x00053888 File Offset: 0x00051A88
			public void Trim(int currentMilliseconds, int id, Utilities.MemoryPressure pressure, int bucketSize)
			{
				TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack[] perCoreStacks = this._perCoreStacks;
				for (int i = 0; i < perCoreStacks.Length; i++)
				{
					perCoreStacks[i].Trim(currentMilliseconds, id, pressure, bucketSize);
				}
			}

			// Token: 0x0400106E RID: 4206
			private static readonly int s_lockedStackCount = Math.Min(Environment.ProcessorCount, 64);

			// Token: 0x0400106F RID: 4207
			[Nullable(new byte[] { 1, 1, 0 })]
			private readonly TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack[] _perCoreStacks;
		}

		// Token: 0x02000482 RID: 1154
		private sealed class LockedStack
		{
			// Token: 0x0600195F RID: 6495 RVA: 0x000538CC File Offset: 0x00051ACC
			[NullableContext(1)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool TryPush(T[] array)
			{
				bool flag = false;
				Monitor.Enter(this);
				T[][] arrays = this._arrays;
				int count = this._count;
				if (count < arrays.Length)
				{
					if (count == 0)
					{
						this._millisecondsTimestamp = 0;
					}
					arrays[count] = array;
					this._count = count + 1;
					flag = true;
				}
				Monitor.Exit(this);
				return flag;
			}

			// Token: 0x06001960 RID: 6496 RVA: 0x00053918 File Offset: 0x00051B18
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[return: Nullable(new byte[] { 2, 1 })]
			public T[] TryPop()
			{
				T[] array = null;
				Monitor.Enter(this);
				T[][] arrays = this._arrays;
				int num = this._count - 1;
				if (num < arrays.Length)
				{
					array = arrays[num];
					arrays[num] = null;
					this._count = num;
				}
				Monitor.Exit(this);
				return array;
			}

			// Token: 0x06001961 RID: 6497 RVA: 0x0005395C File Offset: 0x00051B5C
			public void Trim(int currentMilliseconds, int id, Utilities.MemoryPressure pressure, int bucketSize)
			{
				if (this._count == 0)
				{
					return;
				}
				int num = ((pressure == Utilities.MemoryPressure.High) ? 10000 : 60000);
				lock (this)
				{
					if (this._count != 0)
					{
						if (this._millisecondsTimestamp == 0)
						{
							this._millisecondsTimestamp = currentMilliseconds;
						}
						else if (currentMilliseconds - this._millisecondsTimestamp > num)
						{
							int num2 = 1;
							if (pressure != Utilities.MemoryPressure.Medium)
							{
								if (pressure == Utilities.MemoryPressure.High)
								{
									num2 = 8;
									if (bucketSize > 16384)
									{
										num2++;
									}
									if (Unsafe.SizeOf<T>() > 16)
									{
										num2++;
									}
									if (Unsafe.SizeOf<T>() > 32)
									{
										num2++;
									}
								}
							}
							else
							{
								num2 = 2;
							}
							while (this._count > 0 && num2-- > 0)
							{
								T[][] arrays = this._arrays;
								int num3 = this._count - 1;
								this._count = num3;
								object obj = arrays[num3];
								this._arrays[this._count] = null;
							}
							this._millisecondsTimestamp = ((this._count > 0) ? (this._millisecondsTimestamp + num / 4) : 0);
						}
					}
				}
			}

			// Token: 0x04001070 RID: 4208
			[Nullable(new byte[] { 1, 2, 1 })]
			private readonly T[][] _arrays = new T[8][];

			// Token: 0x04001071 RID: 4209
			private int _count;

			// Token: 0x04001072 RID: 4210
			private int _millisecondsTimestamp;
		}

		// Token: 0x02000483 RID: 1155
		private struct ThreadLocalArray
		{
			// Token: 0x06001963 RID: 6499 RVA: 0x00053A80 File Offset: 0x00051C80
			[NullableContext(1)]
			public ThreadLocalArray(T[] array)
			{
				this.Array = array;
				this.MillisecondsTimeStamp = 0;
			}

			// Token: 0x04001073 RID: 4211
			[Nullable(new byte[] { 2, 1 })]
			public T[] Array;

			// Token: 0x04001074 RID: 4212
			public int MillisecondsTimeStamp;
		}
	}
}
