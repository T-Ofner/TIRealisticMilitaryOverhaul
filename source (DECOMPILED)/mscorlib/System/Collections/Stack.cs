using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;

namespace System.Collections
{
	// Token: 0x020009E7 RID: 2535
	[DebuggerTypeProxy(typeof(Stack.StackDebugView))]
	[ComVisible(true)]
	[DebuggerDisplay("Count = {Count}")]
	[Serializable]
	public class Stack : ICollection, IEnumerable, ICloneable
	{
		// Token: 0x06005DD9 RID: 24025 RVA: 0x00135E32 File Offset: 0x00134032
		public Stack()
		{
			this._array = new object[10];
			this._size = 0;
			this._version = 0;
		}

		// Token: 0x06005DDA RID: 24026 RVA: 0x00135E58 File Offset: 0x00134058
		public Stack(int initialCapacity)
		{
			if (initialCapacity < 0)
			{
				throw new ArgumentOutOfRangeException("initialCapacity", Environment.GetResourceString("Non-negative number required."));
			}
			if (initialCapacity < 10)
			{
				initialCapacity = 10;
			}
			this._array = new object[initialCapacity];
			this._size = 0;
			this._version = 0;
		}

		// Token: 0x06005DDB RID: 24027 RVA: 0x00135EA8 File Offset: 0x001340A8
		public Stack(ICollection col)
			: this((col == null) ? 32 : col.Count)
		{
			if (col == null)
			{
				throw new ArgumentNullException("col");
			}
			foreach (object obj in col)
			{
				this.Push(obj);
			}
		}

		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x06005DDC RID: 24028 RVA: 0x00135EF3 File Offset: 0x001340F3
		public virtual int Count
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x06005DDD RID: 24029 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x06005DDE RID: 24030 RVA: 0x00135EFB File Offset: 0x001340FB
		public virtual object SyncRoot
		{
			get
			{
				if (this._syncRoot == null)
				{
					Interlocked.CompareExchange<object>(ref this._syncRoot, new object(), null);
				}
				return this._syncRoot;
			}
		}

		// Token: 0x06005DDF RID: 24031 RVA: 0x00135F1D File Offset: 0x0013411D
		public virtual void Clear()
		{
			Array.Clear(this._array, 0, this._size);
			this._size = 0;
			this._version++;
		}

		// Token: 0x06005DE0 RID: 24032 RVA: 0x00135F48 File Offset: 0x00134148
		public virtual object Clone()
		{
			Stack stack = new Stack(this._size);
			stack._size = this._size;
			Array.Copy(this._array, 0, stack._array, 0, this._size);
			stack._version = this._version;
			return stack;
		}

		// Token: 0x06005DE1 RID: 24033 RVA: 0x00135F94 File Offset: 0x00134194
		public virtual bool Contains(object obj)
		{
			int size = this._size;
			while (size-- > 0)
			{
				if (obj == null)
				{
					if (this._array[size] == null)
					{
						return true;
					}
				}
				else if (this._array[size] != null && this._array[size].Equals(obj))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06005DE2 RID: 24034 RVA: 0x00135FE0 File Offset: 0x001341E0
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
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("Non-negative number required."));
			}
			if (array.Length - index < this._size)
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection."));
			}
			int i = 0;
			if (array is object[])
			{
				object[] array2 = (object[])array;
				while (i < this._size)
				{
					array2[i + index] = this._array[this._size - i - 1];
					i++;
				}
				return;
			}
			while (i < this._size)
			{
				array.SetValue(this._array[this._size - i - 1], i + index);
				i++;
			}
		}

		// Token: 0x06005DE3 RID: 24035 RVA: 0x001360AB File Offset: 0x001342AB
		public virtual IEnumerator GetEnumerator()
		{
			return new Stack.StackEnumerator(this);
		}

		// Token: 0x06005DE4 RID: 24036 RVA: 0x001360B3 File Offset: 0x001342B3
		public virtual object Peek()
		{
			if (this._size == 0)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Stack empty."));
			}
			return this._array[this._size - 1];
		}

		// Token: 0x06005DE5 RID: 24037 RVA: 0x001360DC File Offset: 0x001342DC
		public virtual object Pop()
		{
			if (this._size == 0)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Stack empty."));
			}
			this._version++;
			object[] array = this._array;
			int num = this._size - 1;
			this._size = num;
			object obj = array[num];
			this._array[this._size] = null;
			return obj;
		}

		// Token: 0x06005DE6 RID: 24038 RVA: 0x00136138 File Offset: 0x00134338
		public virtual void Push(object obj)
		{
			if (this._size == this._array.Length)
			{
				object[] array = new object[2 * this._array.Length];
				Array.Copy(this._array, 0, array, 0, this._size);
				this._array = array;
			}
			object[] array2 = this._array;
			int size = this._size;
			this._size = size + 1;
			array2[size] = obj;
			this._version++;
		}

		// Token: 0x06005DE7 RID: 24039 RVA: 0x001361A7 File Offset: 0x001343A7
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public static Stack Synchronized(Stack stack)
		{
			if (stack == null)
			{
				throw new ArgumentNullException("stack");
			}
			return new Stack.SyncStack(stack);
		}

		// Token: 0x06005DE8 RID: 24040 RVA: 0x001361C0 File Offset: 0x001343C0
		public virtual object[] ToArray()
		{
			object[] array = new object[this._size];
			for (int i = 0; i < this._size; i++)
			{
				array[i] = this._array[this._size - i - 1];
			}
			return array;
		}

		// Token: 0x04002FA9 RID: 12201
		private object[] _array;

		// Token: 0x04002FAA RID: 12202
		private int _size;

		// Token: 0x04002FAB RID: 12203
		private int _version;

		// Token: 0x04002FAC RID: 12204
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x04002FAD RID: 12205
		private const int _defaultCapacity = 10;

		// Token: 0x020009E8 RID: 2536
		[Serializable]
		private class SyncStack : Stack
		{
			// Token: 0x06005DE9 RID: 24041 RVA: 0x001361FF File Offset: 0x001343FF
			internal SyncStack(Stack stack)
			{
				this._s = stack;
				this._root = stack.SyncRoot;
			}

			// Token: 0x170010A1 RID: 4257
			// (get) Token: 0x06005DEA RID: 24042 RVA: 0x00003B29 File Offset: 0x00001D29
			public override bool IsSynchronized
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170010A2 RID: 4258
			// (get) Token: 0x06005DEB RID: 24043 RVA: 0x0013621A File Offset: 0x0013441A
			public override object SyncRoot
			{
				get
				{
					return this._root;
				}
			}

			// Token: 0x170010A3 RID: 4259
			// (get) Token: 0x06005DEC RID: 24044 RVA: 0x00136224 File Offset: 0x00134424
			public override int Count
			{
				get
				{
					object root = this._root;
					int count;
					lock (root)
					{
						count = this._s.Count;
					}
					return count;
				}
			}

			// Token: 0x06005DED RID: 24045 RVA: 0x0013626C File Offset: 0x0013446C
			public override bool Contains(object obj)
			{
				object root = this._root;
				bool flag2;
				lock (root)
				{
					flag2 = this._s.Contains(obj);
				}
				return flag2;
			}

			// Token: 0x06005DEE RID: 24046 RVA: 0x001362B4 File Offset: 0x001344B4
			public override object Clone()
			{
				object root = this._root;
				object obj;
				lock (root)
				{
					obj = new Stack.SyncStack((Stack)this._s.Clone());
				}
				return obj;
			}

			// Token: 0x06005DEF RID: 24047 RVA: 0x00136308 File Offset: 0x00134508
			public override void Clear()
			{
				object root = this._root;
				lock (root)
				{
					this._s.Clear();
				}
			}

			// Token: 0x06005DF0 RID: 24048 RVA: 0x00136350 File Offset: 0x00134550
			public override void CopyTo(Array array, int arrayIndex)
			{
				object root = this._root;
				lock (root)
				{
					this._s.CopyTo(array, arrayIndex);
				}
			}

			// Token: 0x06005DF1 RID: 24049 RVA: 0x00136398 File Offset: 0x00134598
			public override void Push(object value)
			{
				object root = this._root;
				lock (root)
				{
					this._s.Push(value);
				}
			}

			// Token: 0x06005DF2 RID: 24050 RVA: 0x001363E0 File Offset: 0x001345E0
			public override object Pop()
			{
				object root = this._root;
				object obj;
				lock (root)
				{
					obj = this._s.Pop();
				}
				return obj;
			}

			// Token: 0x06005DF3 RID: 24051 RVA: 0x00136428 File Offset: 0x00134628
			public override IEnumerator GetEnumerator()
			{
				object root = this._root;
				IEnumerator enumerator;
				lock (root)
				{
					enumerator = this._s.GetEnumerator();
				}
				return enumerator;
			}

			// Token: 0x06005DF4 RID: 24052 RVA: 0x00136470 File Offset: 0x00134670
			public override object Peek()
			{
				object root = this._root;
				object obj;
				lock (root)
				{
					obj = this._s.Peek();
				}
				return obj;
			}

			// Token: 0x06005DF5 RID: 24053 RVA: 0x001364B8 File Offset: 0x001346B8
			public override object[] ToArray()
			{
				object root = this._root;
				object[] array;
				lock (root)
				{
					array = this._s.ToArray();
				}
				return array;
			}

			// Token: 0x04002FAE RID: 12206
			private Stack _s;

			// Token: 0x04002FAF RID: 12207
			private object _root;
		}

		// Token: 0x020009E9 RID: 2537
		[Serializable]
		private class StackEnumerator : IEnumerator, ICloneable
		{
			// Token: 0x06005DF6 RID: 24054 RVA: 0x00136500 File Offset: 0x00134700
			internal StackEnumerator(Stack stack)
			{
				this._stack = stack;
				this._version = this._stack._version;
				this._index = -2;
				this.currentElement = null;
			}

			// Token: 0x06005DF7 RID: 24055 RVA: 0x0002C3A3 File Offset: 0x0002A5A3
			public object Clone()
			{
				return base.MemberwiseClone();
			}

			// Token: 0x06005DF8 RID: 24056 RVA: 0x00136530 File Offset: 0x00134730
			public virtual bool MoveNext()
			{
				if (this._version != this._stack._version)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Collection was modified; enumeration operation may not execute."));
				}
				if (this._index == -2)
				{
					this._index = this._stack._size - 1;
					bool flag = this._index >= 0;
					if (flag)
					{
						this.currentElement = this._stack._array[this._index];
					}
					return flag;
				}
				if (this._index == -1)
				{
					return false;
				}
				int num = this._index - 1;
				this._index = num;
				bool flag2 = num >= 0;
				if (flag2)
				{
					this.currentElement = this._stack._array[this._index];
					return flag2;
				}
				this.currentElement = null;
				return flag2;
			}

			// Token: 0x170010A4 RID: 4260
			// (get) Token: 0x06005DF9 RID: 24057 RVA: 0x001365EA File Offset: 0x001347EA
			public virtual object Current
			{
				get
				{
					if (this._index == -2)
					{
						throw new InvalidOperationException(Environment.GetResourceString("Enumeration has not started. Call MoveNext."));
					}
					if (this._index == -1)
					{
						throw new InvalidOperationException(Environment.GetResourceString("Enumeration already finished."));
					}
					return this.currentElement;
				}
			}

			// Token: 0x06005DFA RID: 24058 RVA: 0x00136625 File Offset: 0x00134825
			public virtual void Reset()
			{
				if (this._version != this._stack._version)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Collection was modified; enumeration operation may not execute."));
				}
				this._index = -2;
				this.currentElement = null;
			}

			// Token: 0x04002FB0 RID: 12208
			private Stack _stack;

			// Token: 0x04002FB1 RID: 12209
			private int _index;

			// Token: 0x04002FB2 RID: 12210
			private int _version;

			// Token: 0x04002FB3 RID: 12211
			private object currentElement;
		}

		// Token: 0x020009EA RID: 2538
		internal class StackDebugView
		{
			// Token: 0x06005DFB RID: 24059 RVA: 0x00136659 File Offset: 0x00134859
			public StackDebugView(Stack stack)
			{
				if (stack == null)
				{
					throw new ArgumentNullException("stack");
				}
				this.stack = stack;
			}

			// Token: 0x170010A5 RID: 4261
			// (get) Token: 0x06005DFC RID: 24060 RVA: 0x00136676 File Offset: 0x00134876
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public object[] Items
			{
				get
				{
					return this.stack.ToArray();
				}
			}

			// Token: 0x04002FB4 RID: 12212
			private Stack stack;
		}
	}
}
