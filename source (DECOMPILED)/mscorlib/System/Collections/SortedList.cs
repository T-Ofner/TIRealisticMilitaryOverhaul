using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;

namespace System.Collections
{
	// Token: 0x020009E1 RID: 2529
	[ComVisible(true)]
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(SortedList.SortedListDebugView))]
	[Serializable]
	public class SortedList : IDictionary, ICollection, IEnumerable, ICloneable
	{
		// Token: 0x06005D67 RID: 23911 RVA: 0x00134B0F File Offset: 0x00132D0F
		public SortedList()
		{
			this.Init();
		}

		// Token: 0x06005D68 RID: 23912 RVA: 0x00134B1D File Offset: 0x00132D1D
		private void Init()
		{
			this.keys = SortedList.emptyArray;
			this.values = SortedList.emptyArray;
			this._size = 0;
			this.comparer = new Comparer(CultureInfo.CurrentCulture);
		}

		// Token: 0x06005D69 RID: 23913 RVA: 0x00134B4C File Offset: 0x00132D4C
		public SortedList(int initialCapacity)
		{
			if (initialCapacity < 0)
			{
				throw new ArgumentOutOfRangeException("initialCapacity", Environment.GetResourceString("Non-negative number required."));
			}
			this.keys = new object[initialCapacity];
			this.values = new object[initialCapacity];
			this.comparer = new Comparer(CultureInfo.CurrentCulture);
		}

		// Token: 0x06005D6A RID: 23914 RVA: 0x00134BA0 File Offset: 0x00132DA0
		public SortedList(IComparer comparer)
			: this()
		{
			if (comparer != null)
			{
				this.comparer = comparer;
			}
		}

		// Token: 0x06005D6B RID: 23915 RVA: 0x00134BB2 File Offset: 0x00132DB2
		public SortedList(IComparer comparer, int capacity)
			: this(comparer)
		{
			this.Capacity = capacity;
		}

		// Token: 0x06005D6C RID: 23916 RVA: 0x00134BC2 File Offset: 0x00132DC2
		public SortedList(IDictionary d)
			: this(d, null)
		{
		}

		// Token: 0x06005D6D RID: 23917 RVA: 0x00134BCC File Offset: 0x00132DCC
		public SortedList(IDictionary d, IComparer comparer)
			: this(comparer, (d != null) ? d.Count : 0)
		{
			if (d == null)
			{
				throw new ArgumentNullException("d", Environment.GetResourceString("Dictionary cannot be null."));
			}
			d.Keys.CopyTo(this.keys, 0);
			d.Values.CopyTo(this.values, 0);
			Array.Sort(this.keys, this.values, comparer);
			this._size = d.Count;
		}

		// Token: 0x06005D6E RID: 23918 RVA: 0x00134C48 File Offset: 0x00132E48
		public virtual void Add(object key, object value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key", Environment.GetResourceString("Key cannot be null."));
			}
			int num = Array.BinarySearch(this.keys, 0, this._size, key, this.comparer);
			if (num >= 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Item has already been added. Key in dictionary: '{0}'  Key being added: '{1}'", new object[]
				{
					this.GetKey(num),
					key
				}));
			}
			this.Insert(~num, key, value);
		}

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x06005D6F RID: 23919 RVA: 0x00134CB9 File Offset: 0x00132EB9
		// (set) Token: 0x06005D70 RID: 23920 RVA: 0x00134CC4 File Offset: 0x00132EC4
		public virtual int Capacity
		{
			get
			{
				return this.keys.Length;
			}
			set
			{
				if (value < this.Count)
				{
					throw new ArgumentOutOfRangeException("value", Environment.GetResourceString("capacity was less than the current size."));
				}
				if (value != this.keys.Length)
				{
					if (value > 0)
					{
						object[] array = new object[value];
						object[] array2 = new object[value];
						if (this._size > 0)
						{
							Array.Copy(this.keys, 0, array, 0, this._size);
							Array.Copy(this.values, 0, array2, 0, this._size);
						}
						this.keys = array;
						this.values = array2;
						return;
					}
					this.keys = SortedList.emptyArray;
					this.values = SortedList.emptyArray;
				}
			}
		}

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x06005D71 RID: 23921 RVA: 0x00134D62 File Offset: 0x00132F62
		public virtual int Count
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x06005D72 RID: 23922 RVA: 0x00134D6A File Offset: 0x00132F6A
		public virtual ICollection Keys
		{
			get
			{
				return this.GetKeyList();
			}
		}

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x06005D73 RID: 23923 RVA: 0x00134D72 File Offset: 0x00132F72
		public virtual ICollection Values
		{
			get
			{
				return this.GetValueList();
			}
		}

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x06005D74 RID: 23924 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x06005D75 RID: 23925 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x06005D76 RID: 23926 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x06005D77 RID: 23927 RVA: 0x00134D7A File Offset: 0x00132F7A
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

		// Token: 0x06005D78 RID: 23928 RVA: 0x00134D9C File Offset: 0x00132F9C
		public virtual void Clear()
		{
			this.version++;
			Array.Clear(this.keys, 0, this._size);
			Array.Clear(this.values, 0, this._size);
			this._size = 0;
		}

		// Token: 0x06005D79 RID: 23929 RVA: 0x00134DD8 File Offset: 0x00132FD8
		public virtual object Clone()
		{
			SortedList sortedList = new SortedList(this._size);
			Array.Copy(this.keys, 0, sortedList.keys, 0, this._size);
			Array.Copy(this.values, 0, sortedList.values, 0, this._size);
			sortedList._size = this._size;
			sortedList.version = this.version;
			sortedList.comparer = this.comparer;
			return sortedList;
		}

		// Token: 0x06005D7A RID: 23930 RVA: 0x00134E48 File Offset: 0x00133048
		public virtual bool Contains(object key)
		{
			return this.IndexOfKey(key) >= 0;
		}

		// Token: 0x06005D7B RID: 23931 RVA: 0x00134E48 File Offset: 0x00133048
		public virtual bool ContainsKey(object key)
		{
			return this.IndexOfKey(key) >= 0;
		}

		// Token: 0x06005D7C RID: 23932 RVA: 0x00134E57 File Offset: 0x00133057
		public virtual bool ContainsValue(object value)
		{
			return this.IndexOfValue(value) >= 0;
		}

		// Token: 0x06005D7D RID: 23933 RVA: 0x00134E68 File Offset: 0x00133068
		public virtual void CopyTo(Array array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array", Environment.GetResourceString("Array cannot be null."));
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(Environment.GetResourceString("Only single dimensional arrays are supported for the requested action."));
			}
			if (arrayIndex < 0)
			{
				throw new ArgumentOutOfRangeException("arrayIndex", Environment.GetResourceString("Non-negative number required."));
			}
			if (array.Length - arrayIndex < this.Count)
			{
				throw new ArgumentException(Environment.GetResourceString("Destination array is not long enough to copy all the items in the collection. Check array index and length."));
			}
			for (int i = 0; i < this.Count; i++)
			{
				DictionaryEntry dictionaryEntry = new DictionaryEntry(this.keys[i], this.values[i]);
				array.SetValue(dictionaryEntry, i + arrayIndex);
			}
		}

		// Token: 0x06005D7E RID: 23934 RVA: 0x00134F18 File Offset: 0x00133118
		internal virtual KeyValuePairs[] ToKeyValuePairsArray()
		{
			KeyValuePairs[] array = new KeyValuePairs[this.Count];
			for (int i = 0; i < this.Count; i++)
			{
				array[i] = new KeyValuePairs(this.keys[i], this.values[i]);
			}
			return array;
		}

		// Token: 0x06005D7F RID: 23935 RVA: 0x00134F5C File Offset: 0x0013315C
		private void EnsureCapacity(int min)
		{
			int num = ((this.keys.Length == 0) ? 16 : (this.keys.Length * 2));
			if (num > 2146435071)
			{
				num = 2146435071;
			}
			if (num < min)
			{
				num = min;
			}
			this.Capacity = num;
		}

		// Token: 0x06005D80 RID: 23936 RVA: 0x00134F9C File Offset: 0x0013319C
		public virtual object GetByIndex(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("Index was out of range. Must be non-negative and less than the size of the collection."));
			}
			return this.values[index];
		}

		// Token: 0x06005D81 RID: 23937 RVA: 0x00134FC8 File Offset: 0x001331C8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new SortedList.SortedListEnumerator(this, 0, this._size, 3);
		}

		// Token: 0x06005D82 RID: 23938 RVA: 0x00134FC8 File Offset: 0x001331C8
		public virtual IDictionaryEnumerator GetEnumerator()
		{
			return new SortedList.SortedListEnumerator(this, 0, this._size, 3);
		}

		// Token: 0x06005D83 RID: 23939 RVA: 0x00134FD8 File Offset: 0x001331D8
		public virtual object GetKey(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("Index was out of range. Must be non-negative and less than the size of the collection."));
			}
			return this.keys[index];
		}

		// Token: 0x06005D84 RID: 23940 RVA: 0x00135004 File Offset: 0x00133204
		public virtual IList GetKeyList()
		{
			if (this.keyList == null)
			{
				this.keyList = new SortedList.KeyList(this);
			}
			return this.keyList;
		}

		// Token: 0x06005D85 RID: 23941 RVA: 0x00135020 File Offset: 0x00133220
		public virtual IList GetValueList()
		{
			if (this.valueList == null)
			{
				this.valueList = new SortedList.ValueList(this);
			}
			return this.valueList;
		}

		// Token: 0x17001085 RID: 4229
		public virtual object this[object key]
		{
			get
			{
				int num = this.IndexOfKey(key);
				if (num >= 0)
				{
					return this.values[num];
				}
				return null;
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key", Environment.GetResourceString("Key cannot be null."));
				}
				int num = Array.BinarySearch(this.keys, 0, this._size, key, this.comparer);
				if (num >= 0)
				{
					this.values[num] = value;
					this.version++;
					return;
				}
				this.Insert(~num, key, value);
			}
		}

		// Token: 0x06005D88 RID: 23944 RVA: 0x001350C8 File Offset: 0x001332C8
		public virtual int IndexOfKey(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key", Environment.GetResourceString("Key cannot be null."));
			}
			int num = Array.BinarySearch(this.keys, 0, this._size, key, this.comparer);
			if (num < 0)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x06005D89 RID: 23945 RVA: 0x0013510E File Offset: 0x0013330E
		public virtual int IndexOfValue(object value)
		{
			return Array.IndexOf<object>(this.values, value, 0, this._size);
		}

		// Token: 0x06005D8A RID: 23946 RVA: 0x00135124 File Offset: 0x00133324
		private void Insert(int index, object key, object value)
		{
			if (this._size == this.keys.Length)
			{
				this.EnsureCapacity(this._size + 1);
			}
			if (index < this._size)
			{
				Array.Copy(this.keys, index, this.keys, index + 1, this._size - index);
				Array.Copy(this.values, index, this.values, index + 1, this._size - index);
			}
			this.keys[index] = key;
			this.values[index] = value;
			this._size++;
			this.version++;
		}

		// Token: 0x06005D8B RID: 23947 RVA: 0x001351C0 File Offset: 0x001333C0
		public virtual void RemoveAt(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("Index was out of range. Must be non-negative and less than the size of the collection."));
			}
			this._size--;
			if (index < this._size)
			{
				Array.Copy(this.keys, index + 1, this.keys, index, this._size - index);
				Array.Copy(this.values, index + 1, this.values, index, this._size - index);
			}
			this.keys[this._size] = null;
			this.values[this._size] = null;
			this.version++;
		}

		// Token: 0x06005D8C RID: 23948 RVA: 0x0013526C File Offset: 0x0013346C
		public virtual void Remove(object key)
		{
			int num = this.IndexOfKey(key);
			if (num >= 0)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x06005D8D RID: 23949 RVA: 0x0013528C File Offset: 0x0013348C
		public virtual void SetByIndex(int index, object value)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("Index was out of range. Must be non-negative and less than the size of the collection."));
			}
			this.values[index] = value;
			this.version++;
		}

		// Token: 0x06005D8E RID: 23950 RVA: 0x001352C7 File Offset: 0x001334C7
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public static SortedList Synchronized(SortedList list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			return new SortedList.SyncSortedList(list);
		}

		// Token: 0x06005D8F RID: 23951 RVA: 0x001352DD File Offset: 0x001334DD
		public virtual void TrimToSize()
		{
			this.Capacity = this._size;
		}

		// Token: 0x04002F8E RID: 12174
		private object[] keys;

		// Token: 0x04002F8F RID: 12175
		private object[] values;

		// Token: 0x04002F90 RID: 12176
		private int _size;

		// Token: 0x04002F91 RID: 12177
		private int version;

		// Token: 0x04002F92 RID: 12178
		private IComparer comparer;

		// Token: 0x04002F93 RID: 12179
		private SortedList.KeyList keyList;

		// Token: 0x04002F94 RID: 12180
		private SortedList.ValueList valueList;

		// Token: 0x04002F95 RID: 12181
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x04002F96 RID: 12182
		private const int _defaultCapacity = 16;

		// Token: 0x04002F97 RID: 12183
		private static object[] emptyArray = EmptyArray<object>.Value;

		// Token: 0x020009E2 RID: 2530
		[Serializable]
		private class SyncSortedList : SortedList
		{
			// Token: 0x06005D91 RID: 23953 RVA: 0x001352F7 File Offset: 0x001334F7
			internal SyncSortedList(SortedList list)
			{
				this._list = list;
				this._root = list.SyncRoot;
			}

			// Token: 0x17001086 RID: 4230
			// (get) Token: 0x06005D92 RID: 23954 RVA: 0x00135314 File Offset: 0x00133514
			public override int Count
			{
				get
				{
					object root = this._root;
					int count;
					lock (root)
					{
						count = this._list.Count;
					}
					return count;
				}
			}

			// Token: 0x17001087 RID: 4231
			// (get) Token: 0x06005D93 RID: 23955 RVA: 0x0013535C File Offset: 0x0013355C
			public override object SyncRoot
			{
				get
				{
					return this._root;
				}
			}

			// Token: 0x17001088 RID: 4232
			// (get) Token: 0x06005D94 RID: 23956 RVA: 0x00135364 File Offset: 0x00133564
			public override bool IsReadOnly
			{
				get
				{
					return this._list.IsReadOnly;
				}
			}

			// Token: 0x17001089 RID: 4233
			// (get) Token: 0x06005D95 RID: 23957 RVA: 0x00135371 File Offset: 0x00133571
			public override bool IsFixedSize
			{
				get
				{
					return this._list.IsFixedSize;
				}
			}

			// Token: 0x1700108A RID: 4234
			// (get) Token: 0x06005D96 RID: 23958 RVA: 0x00003B29 File Offset: 0x00001D29
			public override bool IsSynchronized
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700108B RID: 4235
			public override object this[object key]
			{
				get
				{
					object root = this._root;
					object obj;
					lock (root)
					{
						obj = this._list[key];
					}
					return obj;
				}
				set
				{
					object root = this._root;
					lock (root)
					{
						this._list[key] = value;
					}
				}
			}

			// Token: 0x06005D99 RID: 23961 RVA: 0x00135410 File Offset: 0x00133610
			public override void Add(object key, object value)
			{
				object root = this._root;
				lock (root)
				{
					this._list.Add(key, value);
				}
			}

			// Token: 0x1700108C RID: 4236
			// (get) Token: 0x06005D9A RID: 23962 RVA: 0x00135458 File Offset: 0x00133658
			public override int Capacity
			{
				get
				{
					object root = this._root;
					int capacity;
					lock (root)
					{
						capacity = this._list.Capacity;
					}
					return capacity;
				}
			}

			// Token: 0x06005D9B RID: 23963 RVA: 0x001354A0 File Offset: 0x001336A0
			public override void Clear()
			{
				object root = this._root;
				lock (root)
				{
					this._list.Clear();
				}
			}

			// Token: 0x06005D9C RID: 23964 RVA: 0x001354E8 File Offset: 0x001336E8
			public override object Clone()
			{
				object root = this._root;
				object obj;
				lock (root)
				{
					obj = this._list.Clone();
				}
				return obj;
			}

			// Token: 0x06005D9D RID: 23965 RVA: 0x00135530 File Offset: 0x00133730
			public override bool Contains(object key)
			{
				object root = this._root;
				bool flag2;
				lock (root)
				{
					flag2 = this._list.Contains(key);
				}
				return flag2;
			}

			// Token: 0x06005D9E RID: 23966 RVA: 0x00135578 File Offset: 0x00133778
			public override bool ContainsKey(object key)
			{
				object root = this._root;
				bool flag2;
				lock (root)
				{
					flag2 = this._list.ContainsKey(key);
				}
				return flag2;
			}

			// Token: 0x06005D9F RID: 23967 RVA: 0x001355C0 File Offset: 0x001337C0
			public override bool ContainsValue(object key)
			{
				object root = this._root;
				bool flag2;
				lock (root)
				{
					flag2 = this._list.ContainsValue(key);
				}
				return flag2;
			}

			// Token: 0x06005DA0 RID: 23968 RVA: 0x00135608 File Offset: 0x00133808
			public override void CopyTo(Array array, int index)
			{
				object root = this._root;
				lock (root)
				{
					this._list.CopyTo(array, index);
				}
			}

			// Token: 0x06005DA1 RID: 23969 RVA: 0x00135650 File Offset: 0x00133850
			public override object GetByIndex(int index)
			{
				object root = this._root;
				object byIndex;
				lock (root)
				{
					byIndex = this._list.GetByIndex(index);
				}
				return byIndex;
			}

			// Token: 0x06005DA2 RID: 23970 RVA: 0x00135698 File Offset: 0x00133898
			public override IDictionaryEnumerator GetEnumerator()
			{
				object root = this._root;
				IDictionaryEnumerator enumerator;
				lock (root)
				{
					enumerator = this._list.GetEnumerator();
				}
				return enumerator;
			}

			// Token: 0x06005DA3 RID: 23971 RVA: 0x001356E0 File Offset: 0x001338E0
			public override object GetKey(int index)
			{
				object root = this._root;
				object key;
				lock (root)
				{
					key = this._list.GetKey(index);
				}
				return key;
			}

			// Token: 0x06005DA4 RID: 23972 RVA: 0x00135728 File Offset: 0x00133928
			public override IList GetKeyList()
			{
				object root = this._root;
				IList keyList;
				lock (root)
				{
					keyList = this._list.GetKeyList();
				}
				return keyList;
			}

			// Token: 0x06005DA5 RID: 23973 RVA: 0x00135770 File Offset: 0x00133970
			public override IList GetValueList()
			{
				object root = this._root;
				IList valueList;
				lock (root)
				{
					valueList = this._list.GetValueList();
				}
				return valueList;
			}

			// Token: 0x06005DA6 RID: 23974 RVA: 0x001357B8 File Offset: 0x001339B8
			public override int IndexOfKey(object key)
			{
				if (key == null)
				{
					throw new ArgumentNullException("key", Environment.GetResourceString("Key cannot be null."));
				}
				object root = this._root;
				int num;
				lock (root)
				{
					num = this._list.IndexOfKey(key);
				}
				return num;
			}

			// Token: 0x06005DA7 RID: 23975 RVA: 0x00135818 File Offset: 0x00133A18
			public override int IndexOfValue(object value)
			{
				object root = this._root;
				int num;
				lock (root)
				{
					num = this._list.IndexOfValue(value);
				}
				return num;
			}

			// Token: 0x06005DA8 RID: 23976 RVA: 0x00135860 File Offset: 0x00133A60
			public override void RemoveAt(int index)
			{
				object root = this._root;
				lock (root)
				{
					this._list.RemoveAt(index);
				}
			}

			// Token: 0x06005DA9 RID: 23977 RVA: 0x001358A8 File Offset: 0x00133AA8
			public override void Remove(object key)
			{
				object root = this._root;
				lock (root)
				{
					this._list.Remove(key);
				}
			}

			// Token: 0x06005DAA RID: 23978 RVA: 0x001358F0 File Offset: 0x00133AF0
			public override void SetByIndex(int index, object value)
			{
				object root = this._root;
				lock (root)
				{
					this._list.SetByIndex(index, value);
				}
			}

			// Token: 0x06005DAB RID: 23979 RVA: 0x00135938 File Offset: 0x00133B38
			internal override KeyValuePairs[] ToKeyValuePairsArray()
			{
				return this._list.ToKeyValuePairsArray();
			}

			// Token: 0x06005DAC RID: 23980 RVA: 0x00135948 File Offset: 0x00133B48
			public override void TrimToSize()
			{
				object root = this._root;
				lock (root)
				{
					this._list.TrimToSize();
				}
			}

			// Token: 0x04002F98 RID: 12184
			private SortedList _list;

			// Token: 0x04002F99 RID: 12185
			private object _root;
		}

		// Token: 0x020009E3 RID: 2531
		[Serializable]
		private class SortedListEnumerator : IDictionaryEnumerator, IEnumerator, ICloneable
		{
			// Token: 0x06005DAD RID: 23981 RVA: 0x00135990 File Offset: 0x00133B90
			internal SortedListEnumerator(SortedList sortedList, int index, int count, int getObjRetType)
			{
				this.sortedList = sortedList;
				this.index = index;
				this.startIndex = index;
				this.endIndex = index + count;
				this.version = sortedList.version;
				this.getObjectRetType = getObjRetType;
				this.current = false;
			}

			// Token: 0x06005DAE RID: 23982 RVA: 0x0002C3A3 File Offset: 0x0002A5A3
			public object Clone()
			{
				return base.MemberwiseClone();
			}

			// Token: 0x1700108D RID: 4237
			// (get) Token: 0x06005DAF RID: 23983 RVA: 0x001359DC File Offset: 0x00133BDC
			public virtual object Key
			{
				get
				{
					if (this.version != this.sortedList.version)
					{
						throw new InvalidOperationException(Environment.GetResourceString("Collection was modified; enumeration operation may not execute."));
					}
					if (!this.current)
					{
						throw new InvalidOperationException(Environment.GetResourceString("Enumeration has either not started or has already finished."));
					}
					return this.key;
				}
			}

			// Token: 0x06005DB0 RID: 23984 RVA: 0x00135A2C File Offset: 0x00133C2C
			public virtual bool MoveNext()
			{
				if (this.version != this.sortedList.version)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Collection was modified; enumeration operation may not execute."));
				}
				if (this.index < this.endIndex)
				{
					this.key = this.sortedList.keys[this.index];
					this.value = this.sortedList.values[this.index];
					this.index++;
					this.current = true;
					return true;
				}
				this.key = null;
				this.value = null;
				this.current = false;
				return false;
			}

			// Token: 0x1700108E RID: 4238
			// (get) Token: 0x06005DB1 RID: 23985 RVA: 0x00135AC8 File Offset: 0x00133CC8
			public virtual DictionaryEntry Entry
			{
				get
				{
					if (this.version != this.sortedList.version)
					{
						throw new InvalidOperationException(Environment.GetResourceString("Collection was modified; enumeration operation may not execute."));
					}
					if (!this.current)
					{
						throw new InvalidOperationException(Environment.GetResourceString("Enumeration has either not started or has already finished."));
					}
					return new DictionaryEntry(this.key, this.value);
				}
			}

			// Token: 0x1700108F RID: 4239
			// (get) Token: 0x06005DB2 RID: 23986 RVA: 0x00135B24 File Offset: 0x00133D24
			public virtual object Current
			{
				get
				{
					if (!this.current)
					{
						throw new InvalidOperationException(Environment.GetResourceString("Enumeration has either not started or has already finished."));
					}
					if (this.getObjectRetType == 1)
					{
						return this.key;
					}
					if (this.getObjectRetType == 2)
					{
						return this.value;
					}
					return new DictionaryEntry(this.key, this.value);
				}
			}

			// Token: 0x17001090 RID: 4240
			// (get) Token: 0x06005DB3 RID: 23987 RVA: 0x00135B80 File Offset: 0x00133D80
			public virtual object Value
			{
				get
				{
					if (this.version != this.sortedList.version)
					{
						throw new InvalidOperationException(Environment.GetResourceString("Collection was modified; enumeration operation may not execute."));
					}
					if (!this.current)
					{
						throw new InvalidOperationException(Environment.GetResourceString("Enumeration has either not started or has already finished."));
					}
					return this.value;
				}
			}

			// Token: 0x06005DB4 RID: 23988 RVA: 0x00135BD0 File Offset: 0x00133DD0
			public virtual void Reset()
			{
				if (this.version != this.sortedList.version)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Collection was modified; enumeration operation may not execute."));
				}
				this.index = this.startIndex;
				this.current = false;
				this.key = null;
				this.value = null;
			}

			// Token: 0x04002F9A RID: 12186
			private SortedList sortedList;

			// Token: 0x04002F9B RID: 12187
			private object key;

			// Token: 0x04002F9C RID: 12188
			private object value;

			// Token: 0x04002F9D RID: 12189
			private int index;

			// Token: 0x04002F9E RID: 12190
			private int startIndex;

			// Token: 0x04002F9F RID: 12191
			private int endIndex;

			// Token: 0x04002FA0 RID: 12192
			private int version;

			// Token: 0x04002FA1 RID: 12193
			private bool current;

			// Token: 0x04002FA2 RID: 12194
			private int getObjectRetType;

			// Token: 0x04002FA3 RID: 12195
			internal const int Keys = 1;

			// Token: 0x04002FA4 RID: 12196
			internal const int Values = 2;

			// Token: 0x04002FA5 RID: 12197
			internal const int DictEntry = 3;
		}

		// Token: 0x020009E4 RID: 2532
		[Serializable]
		private class KeyList : IList, ICollection, IEnumerable
		{
			// Token: 0x06005DB5 RID: 23989 RVA: 0x00135C21 File Offset: 0x00133E21
			internal KeyList(SortedList sortedList)
			{
				this.sortedList = sortedList;
			}

			// Token: 0x17001091 RID: 4241
			// (get) Token: 0x06005DB6 RID: 23990 RVA: 0x00135C30 File Offset: 0x00133E30
			public virtual int Count
			{
				get
				{
					return this.sortedList._size;
				}
			}

			// Token: 0x17001092 RID: 4242
			// (get) Token: 0x06005DB7 RID: 23991 RVA: 0x00003B29 File Offset: 0x00001D29
			public virtual bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001093 RID: 4243
			// (get) Token: 0x06005DB8 RID: 23992 RVA: 0x00003B29 File Offset: 0x00001D29
			public virtual bool IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001094 RID: 4244
			// (get) Token: 0x06005DB9 RID: 23993 RVA: 0x00135C3D File Offset: 0x00133E3D
			public virtual bool IsSynchronized
			{
				get
				{
					return this.sortedList.IsSynchronized;
				}
			}

			// Token: 0x17001095 RID: 4245
			// (get) Token: 0x06005DBA RID: 23994 RVA: 0x00135C4A File Offset: 0x00133E4A
			public virtual object SyncRoot
			{
				get
				{
					return this.sortedList.SyncRoot;
				}
			}

			// Token: 0x06005DBB RID: 23995 RVA: 0x00135C57 File Offset: 0x00133E57
			public virtual int Add(object key)
			{
				throw new NotSupportedException(Environment.GetResourceString("This operation is not supported on SortedList nested types because they require modifying the original SortedList."));
			}

			// Token: 0x06005DBC RID: 23996 RVA: 0x00135C57 File Offset: 0x00133E57
			public virtual void Clear()
			{
				throw new NotSupportedException(Environment.GetResourceString("This operation is not supported on SortedList nested types because they require modifying the original SortedList."));
			}

			// Token: 0x06005DBD RID: 23997 RVA: 0x00135C68 File Offset: 0x00133E68
			public virtual bool Contains(object key)
			{
				return this.sortedList.Contains(key);
			}

			// Token: 0x06005DBE RID: 23998 RVA: 0x00135C76 File Offset: 0x00133E76
			public virtual void CopyTo(Array array, int arrayIndex)
			{
				if (array != null && array.Rank != 1)
				{
					throw new ArgumentException(Environment.GetResourceString("Only single dimensional arrays are supported for the requested action."));
				}
				Array.Copy(this.sortedList.keys, 0, array, arrayIndex, this.sortedList.Count);
			}

			// Token: 0x06005DBF RID: 23999 RVA: 0x00135C57 File Offset: 0x00133E57
			public virtual void Insert(int index, object value)
			{
				throw new NotSupportedException(Environment.GetResourceString("This operation is not supported on SortedList nested types because they require modifying the original SortedList."));
			}

			// Token: 0x17001096 RID: 4246
			public virtual object this[int index]
			{
				get
				{
					return this.sortedList.GetKey(index);
				}
				set
				{
					throw new NotSupportedException(Environment.GetResourceString("Mutating a key collection derived from a dictionary is not allowed."));
				}
			}

			// Token: 0x06005DC2 RID: 24002 RVA: 0x00135CD1 File Offset: 0x00133ED1
			public virtual IEnumerator GetEnumerator()
			{
				return new SortedList.SortedListEnumerator(this.sortedList, 0, this.sortedList.Count, 1);
			}

			// Token: 0x06005DC3 RID: 24003 RVA: 0x00135CEC File Offset: 0x00133EEC
			public virtual int IndexOf(object key)
			{
				if (key == null)
				{
					throw new ArgumentNullException("key", Environment.GetResourceString("Key cannot be null."));
				}
				int num = Array.BinarySearch(this.sortedList.keys, 0, this.sortedList.Count, key, this.sortedList.comparer);
				if (num >= 0)
				{
					return num;
				}
				return -1;
			}

			// Token: 0x06005DC4 RID: 24004 RVA: 0x00135C57 File Offset: 0x00133E57
			public virtual void Remove(object key)
			{
				throw new NotSupportedException(Environment.GetResourceString("This operation is not supported on SortedList nested types because they require modifying the original SortedList."));
			}

			// Token: 0x06005DC5 RID: 24005 RVA: 0x00135C57 File Offset: 0x00133E57
			public virtual void RemoveAt(int index)
			{
				throw new NotSupportedException(Environment.GetResourceString("This operation is not supported on SortedList nested types because they require modifying the original SortedList."));
			}

			// Token: 0x04002FA6 RID: 12198
			private SortedList sortedList;
		}

		// Token: 0x020009E5 RID: 2533
		[Serializable]
		private class ValueList : IList, ICollection, IEnumerable
		{
			// Token: 0x06005DC6 RID: 24006 RVA: 0x00135D41 File Offset: 0x00133F41
			internal ValueList(SortedList sortedList)
			{
				this.sortedList = sortedList;
			}

			// Token: 0x17001097 RID: 4247
			// (get) Token: 0x06005DC7 RID: 24007 RVA: 0x00135D50 File Offset: 0x00133F50
			public virtual int Count
			{
				get
				{
					return this.sortedList._size;
				}
			}

			// Token: 0x17001098 RID: 4248
			// (get) Token: 0x06005DC8 RID: 24008 RVA: 0x00003B29 File Offset: 0x00001D29
			public virtual bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001099 RID: 4249
			// (get) Token: 0x06005DC9 RID: 24009 RVA: 0x00003B29 File Offset: 0x00001D29
			public virtual bool IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700109A RID: 4250
			// (get) Token: 0x06005DCA RID: 24010 RVA: 0x00135D5D File Offset: 0x00133F5D
			public virtual bool IsSynchronized
			{
				get
				{
					return this.sortedList.IsSynchronized;
				}
			}

			// Token: 0x1700109B RID: 4251
			// (get) Token: 0x06005DCB RID: 24011 RVA: 0x00135D6A File Offset: 0x00133F6A
			public virtual object SyncRoot
			{
				get
				{
					return this.sortedList.SyncRoot;
				}
			}

			// Token: 0x06005DCC RID: 24012 RVA: 0x00135C57 File Offset: 0x00133E57
			public virtual int Add(object key)
			{
				throw new NotSupportedException(Environment.GetResourceString("This operation is not supported on SortedList nested types because they require modifying the original SortedList."));
			}

			// Token: 0x06005DCD RID: 24013 RVA: 0x00135C57 File Offset: 0x00133E57
			public virtual void Clear()
			{
				throw new NotSupportedException(Environment.GetResourceString("This operation is not supported on SortedList nested types because they require modifying the original SortedList."));
			}

			// Token: 0x06005DCE RID: 24014 RVA: 0x00135D77 File Offset: 0x00133F77
			public virtual bool Contains(object value)
			{
				return this.sortedList.ContainsValue(value);
			}

			// Token: 0x06005DCF RID: 24015 RVA: 0x00135D85 File Offset: 0x00133F85
			public virtual void CopyTo(Array array, int arrayIndex)
			{
				if (array != null && array.Rank != 1)
				{
					throw new ArgumentException(Environment.GetResourceString("Only single dimensional arrays are supported for the requested action."));
				}
				Array.Copy(this.sortedList.values, 0, array, arrayIndex, this.sortedList.Count);
			}

			// Token: 0x06005DD0 RID: 24016 RVA: 0x00135C57 File Offset: 0x00133E57
			public virtual void Insert(int index, object value)
			{
				throw new NotSupportedException(Environment.GetResourceString("This operation is not supported on SortedList nested types because they require modifying the original SortedList."));
			}

			// Token: 0x1700109C RID: 4252
			public virtual object this[int index]
			{
				get
				{
					return this.sortedList.GetByIndex(index);
				}
				set
				{
					throw new NotSupportedException(Environment.GetResourceString("This operation is not supported on SortedList nested types because they require modifying the original SortedList."));
				}
			}

			// Token: 0x06005DD3 RID: 24019 RVA: 0x00135DCF File Offset: 0x00133FCF
			public virtual IEnumerator GetEnumerator()
			{
				return new SortedList.SortedListEnumerator(this.sortedList, 0, this.sortedList.Count, 2);
			}

			// Token: 0x06005DD4 RID: 24020 RVA: 0x00135DE9 File Offset: 0x00133FE9
			public virtual int IndexOf(object value)
			{
				return Array.IndexOf<object>(this.sortedList.values, value, 0, this.sortedList.Count);
			}

			// Token: 0x06005DD5 RID: 24021 RVA: 0x00135C57 File Offset: 0x00133E57
			public virtual void Remove(object value)
			{
				throw new NotSupportedException(Environment.GetResourceString("This operation is not supported on SortedList nested types because they require modifying the original SortedList."));
			}

			// Token: 0x06005DD6 RID: 24022 RVA: 0x00135C57 File Offset: 0x00133E57
			public virtual void RemoveAt(int index)
			{
				throw new NotSupportedException(Environment.GetResourceString("This operation is not supported on SortedList nested types because they require modifying the original SortedList."));
			}

			// Token: 0x04002FA7 RID: 12199
			private SortedList sortedList;
		}

		// Token: 0x020009E6 RID: 2534
		internal class SortedListDebugView
		{
			// Token: 0x06005DD7 RID: 24023 RVA: 0x00135E08 File Offset: 0x00134008
			public SortedListDebugView(SortedList sortedList)
			{
				if (sortedList == null)
				{
					throw new ArgumentNullException("sortedList");
				}
				this.sortedList = sortedList;
			}

			// Token: 0x1700109D RID: 4253
			// (get) Token: 0x06005DD8 RID: 24024 RVA: 0x00135E25 File Offset: 0x00134025
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public KeyValuePairs[] Items
			{
				get
				{
					return this.sortedList.ToKeyValuePairsArray();
				}
			}

			// Token: 0x04002FA8 RID: 12200
			private SortedList sortedList;
		}
	}
}
