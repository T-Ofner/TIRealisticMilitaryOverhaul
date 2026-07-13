using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Buffers
{
	// Token: 0x02000471 RID: 1137
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1 })]
	internal sealed class ConfigurableArrayPool<[Nullable(2)] T> : ArrayPool<T>
	{
		// Token: 0x060018E8 RID: 6376 RVA: 0x00051E31 File Offset: 0x00050031
		internal ConfigurableArrayPool()
			: this(1048576, 50)
		{
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x00051E40 File Offset: 0x00050040
		internal ConfigurableArrayPool(int maxArrayLength, int maxArraysPerBucket)
		{
			if (maxArrayLength <= 0)
			{
				throw new ArgumentOutOfRangeException("maxArrayLength");
			}
			if (maxArraysPerBucket <= 0)
			{
				throw new ArgumentOutOfRangeException("maxArraysPerBucket");
			}
			if (maxArrayLength > 1073741824)
			{
				maxArrayLength = 1073741824;
			}
			else if (maxArrayLength < 16)
			{
				maxArrayLength = 16;
			}
			int id = this.Id;
			ConfigurableArrayPool<T>.Bucket[] array = new ConfigurableArrayPool<T>.Bucket[Utilities.SelectBucketIndex(maxArrayLength) + 1];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new ConfigurableArrayPool<T>.Bucket(Utilities.GetMaxSizeForBucket(i), maxArraysPerBucket, id);
			}
			this._buckets = array;
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x060018EA RID: 6378 RVA: 0x00051EC5 File Offset: 0x000500C5
		private int Id
		{
			get
			{
				return this.GetHashCode();
			}
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x00051ED0 File Offset: 0x000500D0
		public override T[] Rent(int minimumLength)
		{
			if (minimumLength < 0)
			{
				throw new ArgumentOutOfRangeException("minimumLength");
			}
			if (minimumLength == 0)
			{
				return ArrayEx.Empty<T>();
			}
			int num = Utilities.SelectBucketIndex(minimumLength);
			T[] array;
			if (num < this._buckets.Length)
			{
				int num2 = num;
				for (;;)
				{
					array = this._buckets[num2].Rent();
					if (array != null)
					{
						break;
					}
					if (++num2 >= this._buckets.Length || num2 == num + 2)
					{
						goto IL_0054;
					}
				}
				return array;
				IL_0054:
				array = new T[this._buckets[num]._bufferLength];
			}
			else
			{
				array = new T[minimumLength];
			}
			return array;
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x00051F50 File Offset: 0x00050150
		public override void Return(T[] array, bool clearArray = false)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Length == 0)
			{
				return;
			}
			int num = Utilities.SelectBucketIndex(array.Length);
			if (num < this._buckets.Length)
			{
				if (clearArray)
				{
					Array.Clear(array, 0, array.Length);
				}
				this._buckets[num].Return(array);
			}
		}

		// Token: 0x0400103C RID: 4156
		private const int DefaultMaxArrayLength = 1048576;

		// Token: 0x0400103D RID: 4157
		private const int DefaultMaxNumberOfArraysPerBucket = 50;

		// Token: 0x0400103E RID: 4158
		[Nullable(new byte[] { 1, 1, 0 })]
		private readonly ConfigurableArrayPool<T>.Bucket[] _buckets;

		// Token: 0x02000472 RID: 1138
		[NullableContext(0)]
		private sealed class Bucket
		{
			// Token: 0x060018ED RID: 6381 RVA: 0x00051FA1 File Offset: 0x000501A1
			internal Bucket(int bufferLength, int numberOfBuffers, int poolId)
			{
				this._lock = new SpinLock(Debugger.IsAttached);
				this._buffers = new T[numberOfBuffers][];
				this._bufferLength = bufferLength;
				this._poolId = poolId;
			}

			// Token: 0x17000596 RID: 1430
			// (get) Token: 0x060018EE RID: 6382 RVA: 0x00051EC5 File Offset: 0x000500C5
			internal int Id
			{
				get
				{
					return this.GetHashCode();
				}
			}

			// Token: 0x060018EF RID: 6383 RVA: 0x00051FD4 File Offset: 0x000501D4
			[return: Nullable(new byte[] { 2, 1 })]
			internal T[] Rent()
			{
				T[][] buffers = this._buffers;
				T[] array = null;
				bool flag = false;
				bool flag2 = false;
				try
				{
					this._lock.Enter(ref flag);
					if (this._index < buffers.Length)
					{
						array = buffers[this._index];
						T[][] array2 = buffers;
						int index = this._index;
						this._index = index + 1;
						array2[index] = null;
						flag2 = array == null;
					}
				}
				finally
				{
					if (flag)
					{
						this._lock.Exit(false);
					}
				}
				if (flag2)
				{
					array = new T[this._bufferLength];
				}
				return array;
			}

			// Token: 0x060018F0 RID: 6384 RVA: 0x00052060 File Offset: 0x00050260
			[NullableContext(1)]
			internal void Return(T[] array)
			{
				if (array.Length != this._bufferLength)
				{
					throw new ArgumentException("Buffer not from this pool", "array");
				}
				bool flag = false;
				try
				{
					this._lock.Enter(ref flag);
					bool flag2 = this._index != 0;
					if (flag2)
					{
						T[][] buffers = this._buffers;
						int num = this._index - 1;
						this._index = num;
						buffers[num] = array;
					}
				}
				finally
				{
					if (flag)
					{
						this._lock.Exit(false);
					}
				}
			}

			// Token: 0x0400103F RID: 4159
			internal readonly int _bufferLength;

			// Token: 0x04001040 RID: 4160
			[Nullable(new byte[] { 1, 2, 1 })]
			private readonly T[][] _buffers;

			// Token: 0x04001041 RID: 4161
			private readonly int _poolId;

			// Token: 0x04001042 RID: 4162
			private SpinLock _lock;

			// Token: 0x04001043 RID: 4163
			private int _index;
		}
	}
}
