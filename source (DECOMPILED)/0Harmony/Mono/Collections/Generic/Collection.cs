using System;
using System.Collections;
using System.Collections.Generic;
using Mono.Cecil;

namespace Mono.Collections.Generic
{
	// Token: 0x020001C0 RID: 448
	internal class Collection<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection
	{
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x00019014 File Offset: 0x00017214
		public int Count
		{
			get
			{
				return this.size;
			}
		}

		// Token: 0x170001EF RID: 495
		public T this[int index]
		{
			get
			{
				if (index >= this.size)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.items[index];
			}
			set
			{
				this.CheckIndex(index);
				if (index == this.size)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.OnSet(value, index);
				this.items[index] = value;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x00019066 File Offset: 0x00017266
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x00019070 File Offset: 0x00017270
		public int Capacity
		{
			get
			{
				return this.items.Length;
			}
			set
			{
				if (value < 0 || value < this.size)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.Resize(value);
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x0001908C File Offset: 0x0001728C
		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x0001908C File Offset: 0x0001728C
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x0001908C File Offset: 0x0001728C
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001F4 RID: 500
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this.CheckIndex(index);
				try
				{
					this[index] = (T)((object)value);
					return;
				}
				catch (InvalidCastException)
				{
				}
				catch (NullReferenceException)
				{
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x000190EC File Offset: 0x000172EC
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x0001908C File Offset: 0x0001728C
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x000190F4 File Offset: 0x000172F4
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x000190F7 File Offset: 0x000172F7
		public Collection()
		{
			this.items = Empty<T>.Array;
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x0001910A File Offset: 0x0001730A
		public Collection(int capacity)
		{
			if (capacity < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.items = ((capacity == 0) ? Empty<T>.Array : new T[capacity]);
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00019134 File Offset: 0x00017334
		public Collection(ICollection<T> items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			this.items = new T[items.Count];
			items.CopyTo(this.items, 0);
			this.size = this.items.Length;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00019184 File Offset: 0x00017384
		public void Add(T item)
		{
			if (this.size == this.items.Length)
			{
				this.Grow(1);
			}
			this.OnAdd(item, this.size);
			T[] array = this.items;
			int num = this.size;
			this.size = num + 1;
			array[num] = item;
			this.version++;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x000191E0 File Offset: 0x000173E0
		public bool Contains(T item)
		{
			return this.IndexOf(item) != -1;
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x000191EF File Offset: 0x000173EF
		public int IndexOf(T item)
		{
			return Array.IndexOf<T>(this.items, item, 0, this.size);
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00019204 File Offset: 0x00017404
		public void Insert(int index, T item)
		{
			this.CheckIndex(index);
			if (this.size == this.items.Length)
			{
				this.Grow(1);
			}
			this.OnInsert(item, index);
			this.Shift(index, 1);
			this.items[index] = item;
			this.version++;
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0001925C File Offset: 0x0001745C
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this.size)
			{
				throw new ArgumentOutOfRangeException();
			}
			T t = this.items[index];
			this.OnRemove(t, index);
			this.Shift(index, -1);
			this.version++;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x000192A8 File Offset: 0x000174A8
		public bool Remove(T item)
		{
			int num = this.IndexOf(item);
			if (num == -1)
			{
				return false;
			}
			this.OnRemove(item, num);
			this.Shift(num, -1);
			this.version++;
			return true;
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x000192E2 File Offset: 0x000174E2
		public void Clear()
		{
			this.OnClear();
			Array.Clear(this.items, 0, this.size);
			this.size = 0;
			this.version++;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00019311 File Offset: 0x00017511
		public void CopyTo(T[] array, int arrayIndex)
		{
			Array.Copy(this.items, 0, array, arrayIndex, this.size);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00019328 File Offset: 0x00017528
		public T[] ToArray()
		{
			T[] array = new T[this.size];
			Array.Copy(this.items, 0, array, 0, this.size);
			return array;
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00019356 File Offset: 0x00017556
		private void CheckIndex(int index)
		{
			if (index < 0 || index > this.size)
			{
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x0001936C File Offset: 0x0001756C
		private void Shift(int start, int delta)
		{
			if (delta < 0)
			{
				start -= delta;
			}
			if (start < this.size)
			{
				Array.Copy(this.items, start, this.items, start + delta, this.size - start);
			}
			this.size += delta;
			if (delta < 0)
			{
				Array.Clear(this.items, this.size, -delta);
			}
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x000193CD File Offset: 0x000175CD
		protected virtual void OnAdd(T item, int index)
		{
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x000193CD File Offset: 0x000175CD
		protected virtual void OnInsert(T item, int index)
		{
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x000193CD File Offset: 0x000175CD
		protected virtual void OnSet(T item, int index)
		{
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x000193CD File Offset: 0x000175CD
		protected virtual void OnRemove(T item, int index)
		{
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x000193CD File Offset: 0x000175CD
		protected virtual void OnClear()
		{
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x000193D0 File Offset: 0x000175D0
		internal virtual void Grow(int desired)
		{
			int num = this.size + desired;
			if (num <= this.items.Length)
			{
				return;
			}
			num = Math.Max(Math.Max(this.items.Length * 2, 4), num);
			this.Resize(num);
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00019410 File Offset: 0x00017610
		protected void Resize(int new_size)
		{
			if (new_size == this.size)
			{
				return;
			}
			if (new_size < this.size)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.items = this.items.Resize<T>(new_size);
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00019440 File Offset: 0x00017640
		int IList.Add(object value)
		{
			try
			{
				this.Add((T)((object)value));
				return this.size - 1;
			}
			catch (InvalidCastException)
			{
			}
			catch (NullReferenceException)
			{
			}
			throw new ArgumentException();
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00019490 File Offset: 0x00017690
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00019498 File Offset: 0x00017698
		bool IList.Contains(object value)
		{
			return ((IList)this).IndexOf(value) > -1;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x000194A4 File Offset: 0x000176A4
		int IList.IndexOf(object value)
		{
			try
			{
				return this.IndexOf((T)((object)value));
			}
			catch (InvalidCastException)
			{
			}
			catch (NullReferenceException)
			{
			}
			return -1;
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x000194E8 File Offset: 0x000176E8
		void IList.Insert(int index, object value)
		{
			this.CheckIndex(index);
			try
			{
				this.Insert(index, (T)((object)value));
				return;
			}
			catch (InvalidCastException)
			{
			}
			catch (NullReferenceException)
			{
			}
			throw new ArgumentException();
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00019534 File Offset: 0x00017734
		void IList.Remove(object value)
		{
			try
			{
				this.Remove((T)((object)value));
			}
			catch (InvalidCastException)
			{
			}
			catch (NullReferenceException)
			{
			}
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00019574 File Offset: 0x00017774
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00019311 File Offset: 0x00017511
		void ICollection.CopyTo(Array array, int index)
		{
			Array.Copy(this.items, 0, array, index, this.size);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0001957D File Offset: 0x0001777D
		public Collection<T>.Enumerator GetEnumerator()
		{
			return new Collection<T>.Enumerator(this);
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00019585 File Offset: 0x00017785
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new Collection<T>.Enumerator(this);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00019585 File Offset: 0x00017785
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return new Collection<T>.Enumerator(this);
		}

		// Token: 0x04000254 RID: 596
		internal T[] items;

		// Token: 0x04000255 RID: 597
		internal int size;

		// Token: 0x04000256 RID: 598
		private int version;

		// Token: 0x020001C1 RID: 449
		public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
		{
			// Token: 0x170001F8 RID: 504
			// (get) Token: 0x060007C4 RID: 1988 RVA: 0x00019592 File Offset: 0x00017792
			public T Current
			{
				get
				{
					return this.current;
				}
			}

			// Token: 0x170001F9 RID: 505
			// (get) Token: 0x060007C5 RID: 1989 RVA: 0x0001959A File Offset: 0x0001779A
			object IEnumerator.Current
			{
				get
				{
					this.CheckState();
					if (this.next <= 0)
					{
						throw new InvalidOperationException();
					}
					return this.current;
				}
			}

			// Token: 0x060007C6 RID: 1990 RVA: 0x000195BC File Offset: 0x000177BC
			internal Enumerator(Collection<T> collection)
			{
				this = default(Collection<T>.Enumerator);
				this.collection = collection;
				this.version = collection.version;
			}

			// Token: 0x060007C7 RID: 1991 RVA: 0x000195D8 File Offset: 0x000177D8
			public bool MoveNext()
			{
				this.CheckState();
				if (this.next < 0)
				{
					return false;
				}
				if (this.next < this.collection.size)
				{
					T[] items = this.collection.items;
					int num = this.next;
					this.next = num + 1;
					this.current = items[num];
					return true;
				}
				this.next = -1;
				return false;
			}

			// Token: 0x060007C8 RID: 1992 RVA: 0x0001963A File Offset: 0x0001783A
			public void Reset()
			{
				this.CheckState();
				this.next = 0;
			}

			// Token: 0x060007C9 RID: 1993 RVA: 0x00019649 File Offset: 0x00017849
			private void CheckState()
			{
				if (this.collection == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				if (this.version != this.collection.version)
				{
					throw new InvalidOperationException();
				}
			}

			// Token: 0x060007CA RID: 1994 RVA: 0x00019687 File Offset: 0x00017887
			public void Dispose()
			{
				this.collection = null;
			}

			// Token: 0x04000257 RID: 599
			private Collection<T> collection;

			// Token: 0x04000258 RID: 600
			private T current;

			// Token: 0x04000259 RID: 601
			private int next;

			// Token: 0x0400025A RID: 602
			private readonly int version;
		}
	}
}
