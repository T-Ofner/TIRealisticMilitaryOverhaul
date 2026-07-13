using System;
using System.Collections;
using System.Collections.Generic;

namespace System
{
	// Token: 0x0200012A RID: 298
	[Serializable]
	public struct ArraySegment<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
	{
		// Token: 0x06000A61 RID: 2657 RVA: 0x00032BB0 File Offset: 0x00030DB0
		public ArraySegment(T[] array)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			this._array = array;
			this._offset = 0;
			this._count = array.Length;
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00032BD8 File Offset: 0x00030DD8
		public ArraySegment(T[] array, int offset, int count)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", Environment.GetResourceString("Non-negative number required."));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", Environment.GetResourceString("Non-negative number required."));
			}
			if (array.Length - offset < count)
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection."));
			}
			this._array = array;
			this._offset = offset;
			this._count = count;
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x00032C52 File Offset: 0x00030E52
		public T[] Array
		{
			get
			{
				return this._array;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x00032C5A File Offset: 0x00030E5A
		public int Offset
		{
			get
			{
				return this._offset;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x00032C62 File Offset: 0x00030E62
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00032C6A File Offset: 0x00030E6A
		public override int GetHashCode()
		{
			if (this._array != null)
			{
				return this._array.GetHashCode() ^ this._offset ^ this._count;
			}
			return 0;
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00032C8F File Offset: 0x00030E8F
		public override bool Equals(object obj)
		{
			return obj is ArraySegment<T> && this.Equals((ArraySegment<T>)obj);
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00032CA7 File Offset: 0x00030EA7
		public bool Equals(ArraySegment<T> obj)
		{
			return obj._array == this._array && obj._offset == this._offset && obj._count == this._count;
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00032CD5 File Offset: 0x00030ED5
		public static bool operator ==(ArraySegment<T> a, ArraySegment<T> b)
		{
			return a.Equals(b);
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00032CDF File Offset: 0x00030EDF
		public static bool operator !=(ArraySegment<T> a, ArraySegment<T> b)
		{
			return !(a == b);
		}

		// Token: 0x170001AD RID: 429
		T IList<T>.this[int index]
		{
			get
			{
				if (this._array == null)
				{
					throw new InvalidOperationException(Environment.GetResourceString("The underlying array is null."));
				}
				if (index < 0 || index >= this._count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this._array[this._offset + index];
			}
			set
			{
				if (this._array == null)
				{
					throw new InvalidOperationException(Environment.GetResourceString("The underlying array is null."));
				}
				if (index < 0 || index >= this._count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				this._array[this._offset + index] = value;
			}
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00032D90 File Offset: 0x00030F90
		int IList<T>.IndexOf(T item)
		{
			if (this._array == null)
			{
				throw new InvalidOperationException(Environment.GetResourceString("The underlying array is null."));
			}
			int num = global::System.Array.IndexOf<T>(this._array, item, this._offset, this._count);
			if (num < 0)
			{
				return -1;
			}
			return num - this._offset;
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x00014B5A File Offset: 0x00012D5A
		void IList<T>.Insert(int index, T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00014B5A File Offset: 0x00012D5A
		void IList<T>.RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x170001AE RID: 430
		T IReadOnlyList<T>.this[int index]
		{
			get
			{
				if (this._array == null)
				{
					throw new InvalidOperationException(Environment.GetResourceString("The underlying array is null."));
				}
				if (index < 0 || index >= this._count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this._array[this._offset + index];
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x00003B29 File Offset: 0x00001D29
		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00014B5A File Offset: 0x00012D5A
		void ICollection<T>.Add(T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00014B5A File Offset: 0x00012D5A
		void ICollection<T>.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00032E2C File Offset: 0x0003102C
		bool ICollection<T>.Contains(T item)
		{
			if (this._array == null)
			{
				throw new InvalidOperationException(Environment.GetResourceString("The underlying array is null."));
			}
			return global::System.Array.IndexOf<T>(this._array, item, this._offset, this._count) >= 0;
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00032E64 File Offset: 0x00031064
		void ICollection<T>.CopyTo(T[] array, int arrayIndex)
		{
			if (this._array == null)
			{
				throw new InvalidOperationException(Environment.GetResourceString("The underlying array is null."));
			}
			global::System.Array.Copy(this._array, this._offset, array, arrayIndex, this._count);
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00014B5A File Offset: 0x00012D5A
		bool ICollection<T>.Remove(T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00032E97 File Offset: 0x00031097
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			if (this._array == null)
			{
				throw new InvalidOperationException(Environment.GetResourceString("The underlying array is null."));
			}
			return new ArraySegment<T>.ArraySegmentEnumerator(this);
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00032E97 File Offset: 0x00031097
		IEnumerator IEnumerable.GetEnumerator()
		{
			if (this._array == null)
			{
				throw new InvalidOperationException(Environment.GetResourceString("The underlying array is null."));
			}
			return new ArraySegment<T>.ArraySegmentEnumerator(this);
		}

		// Token: 0x0400079F RID: 1951
		private T[] _array;

		// Token: 0x040007A0 RID: 1952
		private int _offset;

		// Token: 0x040007A1 RID: 1953
		private int _count;

		// Token: 0x0200012B RID: 299
		[Serializable]
		private sealed class ArraySegmentEnumerator : IEnumerator<T>, IDisposable, IEnumerator
		{
			// Token: 0x06000A79 RID: 2681 RVA: 0x00032EBC File Offset: 0x000310BC
			internal ArraySegmentEnumerator(ArraySegment<T> arraySegment)
			{
				this._array = arraySegment._array;
				this._start = arraySegment._offset;
				this._end = this._start + arraySegment._count;
				this._current = this._start - 1;
			}

			// Token: 0x06000A7A RID: 2682 RVA: 0x00032F08 File Offset: 0x00031108
			public bool MoveNext()
			{
				if (this._current < this._end)
				{
					this._current++;
					return this._current < this._end;
				}
				return false;
			}

			// Token: 0x170001B0 RID: 432
			// (get) Token: 0x06000A7B RID: 2683 RVA: 0x00032F38 File Offset: 0x00031138
			public T Current
			{
				get
				{
					if (this._current < this._start)
					{
						throw new InvalidOperationException(Environment.GetResourceString("Enumeration has not started. Call MoveNext."));
					}
					if (this._current >= this._end)
					{
						throw new InvalidOperationException(Environment.GetResourceString("Enumeration already finished."));
					}
					return this._array[this._current];
				}
			}

			// Token: 0x170001B1 RID: 433
			// (get) Token: 0x06000A7C RID: 2684 RVA: 0x00032F92 File Offset: 0x00031192
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06000A7D RID: 2685 RVA: 0x00032F9F File Offset: 0x0003119F
			void IEnumerator.Reset()
			{
				this._current = this._start - 1;
			}

			// Token: 0x06000A7E RID: 2686 RVA: 0x00002194 File Offset: 0x00000394
			public void Dispose()
			{
			}

			// Token: 0x040007A2 RID: 1954
			private T[] _array;

			// Token: 0x040007A3 RID: 1955
			private int _start;

			// Token: 0x040007A4 RID: 1956
			private int _end;

			// Token: 0x040007A5 RID: 1957
			private int _current;
		}
	}
}
