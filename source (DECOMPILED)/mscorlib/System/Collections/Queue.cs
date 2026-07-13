using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;

namespace System.Collections
{
	// Token: 0x020009DC RID: 2524
	[ComVisible(true)]
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(Queue.QueueDebugView))]
	[Serializable]
	public class Queue : ICollection, IEnumerable, ICloneable
	{
		// Token: 0x06005D37 RID: 23863 RVA: 0x00133F57 File Offset: 0x00132157
		public Queue()
			: this(32, 2f)
		{
		}

		// Token: 0x06005D38 RID: 23864 RVA: 0x00133F66 File Offset: 0x00132166
		public Queue(int capacity)
			: this(capacity, 2f)
		{
		}

		// Token: 0x06005D39 RID: 23865 RVA: 0x00133F74 File Offset: 0x00132174
		public Queue(int capacity, float growFactor)
		{
			if (capacity < 0)
			{
				throw new ArgumentOutOfRangeException("capacity", Environment.GetResourceString("Non-negative number required."));
			}
			if ((double)growFactor < 1.0 || (double)growFactor > 10.0)
			{
				throw new ArgumentOutOfRangeException("growFactor", Environment.GetResourceString("Queue grow factor must be between {0} and {1}.", new object[] { 1, 10 }));
			}
			this._array = new object[capacity];
			this._head = 0;
			this._tail = 0;
			this._size = 0;
			this._growFactor = (int)(growFactor * 100f);
		}

		// Token: 0x06005D3A RID: 23866 RVA: 0x00134018 File Offset: 0x00132218
		public Queue(ICollection col)
			: this((col == null) ? 32 : col.Count)
		{
			if (col == null)
			{
				throw new ArgumentNullException("col");
			}
			foreach (object obj in col)
			{
				this.Enqueue(obj);
			}
		}

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x06005D3B RID: 23867 RVA: 0x00134063 File Offset: 0x00132263
		public virtual int Count
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x06005D3C RID: 23868 RVA: 0x0013406C File Offset: 0x0013226C
		public virtual object Clone()
		{
			Queue queue = new Queue(this._size);
			queue._size = this._size;
			int num = this._size;
			int num2 = ((this._array.Length - this._head < num) ? (this._array.Length - this._head) : num);
			Array.Copy(this._array, this._head, queue._array, 0, num2);
			num -= num2;
			if (num > 0)
			{
				Array.Copy(this._array, 0, queue._array, this._array.Length - this._head, num);
			}
			queue._version = this._version;
			return queue;
		}

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x06005D3D RID: 23869 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x06005D3E RID: 23870 RVA: 0x0013410D File Offset: 0x0013230D
		public virtual object SyncRoot
		{
			get
			{
				if (this._syncRoot == null)
				{
					Interlocked.CompareExchange(ref this._syncRoot, new object(), null);
				}
				return this._syncRoot;
			}
		}

		// Token: 0x06005D3F RID: 23871 RVA: 0x00134130 File Offset: 0x00132330
		public virtual void Clear()
		{
			if (this._head < this._tail)
			{
				Array.Clear(this._array, this._head, this._size);
			}
			else
			{
				Array.Clear(this._array, this._head, this._array.Length - this._head);
				Array.Clear(this._array, 0, this._tail);
			}
			this._head = 0;
			this._tail = 0;
			this._size = 0;
			this._version++;
		}

		// Token: 0x06005D40 RID: 23872 RVA: 0x001341BC File Offset: 0x001323BC
		public virtual void CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(Environment.GetResourceString("Only single dimensional arrays are supported for the requested action."));
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("Index was out of range. Must be non-negative and less than the size of the collection."));
			}
			if (array.Length - index < this._size)
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection."));
			}
			int num = this._size;
			if (num == 0)
			{
				return;
			}
			int num2 = ((this._array.Length - this._head < num) ? (this._array.Length - this._head) : num);
			Array.Copy(this._array, this._head, array, index, num2);
			num -= num2;
			if (num > 0)
			{
				Array.Copy(this._array, 0, array, index + this._array.Length - this._head, num);
			}
		}

		// Token: 0x06005D41 RID: 23873 RVA: 0x00134294 File Offset: 0x00132494
		public virtual void Enqueue(object obj)
		{
			if (this._size == this._array.Length)
			{
				int num = (int)((long)this._array.Length * (long)this._growFactor / 100L);
				if (num < this._array.Length + 4)
				{
					num = this._array.Length + 4;
				}
				this.SetCapacity(num);
			}
			this._array[this._tail] = obj;
			this._tail = (this._tail + 1) % this._array.Length;
			this._size++;
			this._version++;
		}

		// Token: 0x06005D42 RID: 23874 RVA: 0x00134328 File Offset: 0x00132528
		public virtual IEnumerator GetEnumerator()
		{
			return new Queue.QueueEnumerator(this);
		}

		// Token: 0x06005D43 RID: 23875 RVA: 0x00134330 File Offset: 0x00132530
		public virtual object Dequeue()
		{
			if (this.Count == 0)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Queue empty."));
			}
			object obj = this._array[this._head];
			this._array[this._head] = null;
			this._head = (this._head + 1) % this._array.Length;
			this._size--;
			this._version++;
			return obj;
		}

		// Token: 0x06005D44 RID: 23876 RVA: 0x001343A3 File Offset: 0x001325A3
		public virtual object Peek()
		{
			if (this.Count == 0)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Queue empty."));
			}
			return this._array[this._head];
		}

		// Token: 0x06005D45 RID: 23877 RVA: 0x001343CA File Offset: 0x001325CA
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public static Queue Synchronized(Queue queue)
		{
			if (queue == null)
			{
				throw new ArgumentNullException("queue");
			}
			return new Queue.SynchronizedQueue(queue);
		}

		// Token: 0x06005D46 RID: 23878 RVA: 0x001343E0 File Offset: 0x001325E0
		public virtual bool Contains(object obj)
		{
			int num = this._head;
			int size = this._size;
			while (size-- > 0)
			{
				if (obj == null)
				{
					if (this._array[num] == null)
					{
						return true;
					}
				}
				else if (this._array[num] != null && this._array[num].Equals(obj))
				{
					return true;
				}
				num = (num + 1) % this._array.Length;
			}
			return false;
		}

		// Token: 0x06005D47 RID: 23879 RVA: 0x0013443E File Offset: 0x0013263E
		internal object GetElement(int i)
		{
			return this._array[(this._head + i) % this._array.Length];
		}

		// Token: 0x06005D48 RID: 23880 RVA: 0x00134458 File Offset: 0x00132658
		public virtual object[] ToArray()
		{
			object[] array = new object[this._size];
			if (this._size == 0)
			{
				return array;
			}
			if (this._head < this._tail)
			{
				Array.Copy(this._array, this._head, array, 0, this._size);
			}
			else
			{
				Array.Copy(this._array, this._head, array, 0, this._array.Length - this._head);
				Array.Copy(this._array, 0, array, this._array.Length - this._head, this._tail);
			}
			return array;
		}

		// Token: 0x06005D49 RID: 23881 RVA: 0x001344EC File Offset: 0x001326EC
		private void SetCapacity(int capacity)
		{
			object[] array = new object[capacity];
			if (this._size > 0)
			{
				if (this._head < this._tail)
				{
					Array.Copy(this._array, this._head, array, 0, this._size);
				}
				else
				{
					Array.Copy(this._array, this._head, array, 0, this._array.Length - this._head);
					Array.Copy(this._array, 0, array, this._array.Length - this._head, this._tail);
				}
			}
			this._array = array;
			this._head = 0;
			this._tail = ((this._size == capacity) ? 0 : this._size);
			this._version++;
		}

		// Token: 0x06005D4A RID: 23882 RVA: 0x001345AA File Offset: 0x001327AA
		public virtual void TrimToSize()
		{
			this.SetCapacity(this._size);
		}

		// Token: 0x04002F7D RID: 12157
		private object[] _array;

		// Token: 0x04002F7E RID: 12158
		private int _head;

		// Token: 0x04002F7F RID: 12159
		private int _tail;

		// Token: 0x04002F80 RID: 12160
		private int _size;

		// Token: 0x04002F81 RID: 12161
		private int _growFactor;

		// Token: 0x04002F82 RID: 12162
		private int _version;

		// Token: 0x04002F83 RID: 12163
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x04002F84 RID: 12164
		private const int _MinimumGrow = 4;

		// Token: 0x04002F85 RID: 12165
		private const int _ShrinkThreshold = 32;

		// Token: 0x020009DD RID: 2525
		[Serializable]
		private class SynchronizedQueue : Queue
		{
			// Token: 0x06005D4B RID: 23883 RVA: 0x001345B8 File Offset: 0x001327B8
			internal SynchronizedQueue(Queue q)
			{
				this._q = q;
				this.root = this._q.SyncRoot;
			}

			// Token: 0x17001074 RID: 4212
			// (get) Token: 0x06005D4C RID: 23884 RVA: 0x00003B29 File Offset: 0x00001D29
			public override bool IsSynchronized
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001075 RID: 4213
			// (get) Token: 0x06005D4D RID: 23885 RVA: 0x001345D8 File Offset: 0x001327D8
			public override object SyncRoot
			{
				get
				{
					return this.root;
				}
			}

			// Token: 0x17001076 RID: 4214
			// (get) Token: 0x06005D4E RID: 23886 RVA: 0x001345E0 File Offset: 0x001327E0
			public override int Count
			{
				get
				{
					object obj = this.root;
					int count;
					lock (obj)
					{
						count = this._q.Count;
					}
					return count;
				}
			}

			// Token: 0x06005D4F RID: 23887 RVA: 0x00134628 File Offset: 0x00132828
			public override void Clear()
			{
				object obj = this.root;
				lock (obj)
				{
					this._q.Clear();
				}
			}

			// Token: 0x06005D50 RID: 23888 RVA: 0x00134670 File Offset: 0x00132870
			public override object Clone()
			{
				object obj = this.root;
				object obj2;
				lock (obj)
				{
					obj2 = new Queue.SynchronizedQueue((Queue)this._q.Clone());
				}
				return obj2;
			}

			// Token: 0x06005D51 RID: 23889 RVA: 0x001346C4 File Offset: 0x001328C4
			public override bool Contains(object obj)
			{
				object obj2 = this.root;
				bool flag2;
				lock (obj2)
				{
					flag2 = this._q.Contains(obj);
				}
				return flag2;
			}

			// Token: 0x06005D52 RID: 23890 RVA: 0x0013470C File Offset: 0x0013290C
			public override void CopyTo(Array array, int arrayIndex)
			{
				object obj = this.root;
				lock (obj)
				{
					this._q.CopyTo(array, arrayIndex);
				}
			}

			// Token: 0x06005D53 RID: 23891 RVA: 0x00134754 File Offset: 0x00132954
			public override void Enqueue(object value)
			{
				object obj = this.root;
				lock (obj)
				{
					this._q.Enqueue(value);
				}
			}

			// Token: 0x06005D54 RID: 23892 RVA: 0x0013479C File Offset: 0x0013299C
			public override object Dequeue()
			{
				object obj = this.root;
				object obj2;
				lock (obj)
				{
					obj2 = this._q.Dequeue();
				}
				return obj2;
			}

			// Token: 0x06005D55 RID: 23893 RVA: 0x001347E4 File Offset: 0x001329E4
			public override IEnumerator GetEnumerator()
			{
				object obj = this.root;
				IEnumerator enumerator;
				lock (obj)
				{
					enumerator = this._q.GetEnumerator();
				}
				return enumerator;
			}

			// Token: 0x06005D56 RID: 23894 RVA: 0x0013482C File Offset: 0x00132A2C
			public override object Peek()
			{
				object obj = this.root;
				object obj2;
				lock (obj)
				{
					obj2 = this._q.Peek();
				}
				return obj2;
			}

			// Token: 0x06005D57 RID: 23895 RVA: 0x00134874 File Offset: 0x00132A74
			public override object[] ToArray()
			{
				object obj = this.root;
				object[] array;
				lock (obj)
				{
					array = this._q.ToArray();
				}
				return array;
			}

			// Token: 0x06005D58 RID: 23896 RVA: 0x001348BC File Offset: 0x00132ABC
			public override void TrimToSize()
			{
				object obj = this.root;
				lock (obj)
				{
					this._q.TrimToSize();
				}
			}

			// Token: 0x04002F86 RID: 12166
			private Queue _q;

			// Token: 0x04002F87 RID: 12167
			private object root;
		}

		// Token: 0x020009DE RID: 2526
		[Serializable]
		private class QueueEnumerator : IEnumerator, ICloneable
		{
			// Token: 0x06005D59 RID: 23897 RVA: 0x00134904 File Offset: 0x00132B04
			internal QueueEnumerator(Queue q)
			{
				this._q = q;
				this._version = this._q._version;
				this._index = 0;
				this.currentElement = this._q._array;
				if (this._q._size == 0)
				{
					this._index = -1;
				}
			}

			// Token: 0x06005D5A RID: 23898 RVA: 0x0002C3A3 File Offset: 0x0002A5A3
			public object Clone()
			{
				return base.MemberwiseClone();
			}

			// Token: 0x06005D5B RID: 23899 RVA: 0x0013495C File Offset: 0x00132B5C
			public virtual bool MoveNext()
			{
				if (this._version != this._q._version)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Collection was modified; enumeration operation may not execute."));
				}
				if (this._index < 0)
				{
					this.currentElement = this._q._array;
					return false;
				}
				this.currentElement = this._q.GetElement(this._index);
				this._index++;
				if (this._index == this._q._size)
				{
					this._index = -1;
				}
				return true;
			}

			// Token: 0x17001077 RID: 4215
			// (get) Token: 0x06005D5C RID: 23900 RVA: 0x001349E8 File Offset: 0x00132BE8
			public virtual object Current
			{
				get
				{
					if (this.currentElement != this._q._array)
					{
						return this.currentElement;
					}
					if (this._index == 0)
					{
						throw new InvalidOperationException(Environment.GetResourceString("Enumeration has not started. Call MoveNext."));
					}
					throw new InvalidOperationException(Environment.GetResourceString("Enumeration already finished."));
				}
			}

			// Token: 0x06005D5D RID: 23901 RVA: 0x00134A38 File Offset: 0x00132C38
			public virtual void Reset()
			{
				if (this._version != this._q._version)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Collection was modified; enumeration operation may not execute."));
				}
				if (this._q._size == 0)
				{
					this._index = -1;
				}
				else
				{
					this._index = 0;
				}
				this.currentElement = this._q._array;
			}

			// Token: 0x04002F88 RID: 12168
			private Queue _q;

			// Token: 0x04002F89 RID: 12169
			private int _index;

			// Token: 0x04002F8A RID: 12170
			private int _version;

			// Token: 0x04002F8B RID: 12171
			private object currentElement;
		}

		// Token: 0x020009DF RID: 2527
		internal class QueueDebugView
		{
			// Token: 0x06005D5E RID: 23902 RVA: 0x00134A96 File Offset: 0x00132C96
			public QueueDebugView(Queue queue)
			{
				if (queue == null)
				{
					throw new ArgumentNullException("queue");
				}
				this.queue = queue;
			}

			// Token: 0x17001078 RID: 4216
			// (get) Token: 0x06005D5F RID: 23903 RVA: 0x00134AB3 File Offset: 0x00132CB3
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public object[] Items
			{
				get
				{
					return this.queue.ToArray();
				}
			}

			// Token: 0x04002F8C RID: 12172
			private Queue queue;
		}
	}
}
