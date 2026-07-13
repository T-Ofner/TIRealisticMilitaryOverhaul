using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x020009BD RID: 2493
	[ComVisible(true)]
	[Serializable]
	public abstract class CollectionBase : IList, ICollection, IEnumerable
	{
		// Token: 0x06005C1C RID: 23580 RVA: 0x0013107C File Offset: 0x0012F27C
		protected CollectionBase()
		{
			this.list = new ArrayList();
		}

		// Token: 0x06005C1D RID: 23581 RVA: 0x0013108F File Offset: 0x0012F28F
		protected CollectionBase(int capacity)
		{
			this.list = new ArrayList(capacity);
		}

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x06005C1E RID: 23582 RVA: 0x001310A3 File Offset: 0x0012F2A3
		protected ArrayList InnerList
		{
			get
			{
				if (this.list == null)
				{
					this.list = new ArrayList();
				}
				return this.list;
			}
		}

		// Token: 0x17001011 RID: 4113
		// (get) Token: 0x06005C1F RID: 23583 RVA: 0x00002119 File Offset: 0x00000319
		protected IList List
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x06005C20 RID: 23584 RVA: 0x001310BE File Offset: 0x0012F2BE
		// (set) Token: 0x06005C21 RID: 23585 RVA: 0x001310CB File Offset: 0x0012F2CB
		[ComVisible(false)]
		public int Capacity
		{
			get
			{
				return this.InnerList.Capacity;
			}
			set
			{
				this.InnerList.Capacity = value;
			}
		}

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x06005C22 RID: 23586 RVA: 0x001310D9 File Offset: 0x0012F2D9
		public int Count
		{
			get
			{
				if (this.list != null)
				{
					return this.list.Count;
				}
				return 0;
			}
		}

		// Token: 0x06005C23 RID: 23587 RVA: 0x001310F0 File Offset: 0x0012F2F0
		public void Clear()
		{
			this.OnClear();
			this.InnerList.Clear();
			this.OnClearComplete();
		}

		// Token: 0x06005C24 RID: 23588 RVA: 0x0013110C File Offset: 0x0012F30C
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("Index was out of range. Must be non-negative and less than the size of the collection."));
			}
			object obj = this.InnerList[index];
			this.OnValidate(obj);
			this.OnRemove(index, obj);
			this.InnerList.RemoveAt(index);
			try
			{
				this.OnRemoveComplete(index, obj);
			}
			catch
			{
				this.InnerList.Insert(index, obj);
				throw;
			}
		}

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x06005C25 RID: 23589 RVA: 0x00131190 File Offset: 0x0012F390
		bool IList.IsReadOnly
		{
			get
			{
				return this.InnerList.IsReadOnly;
			}
		}

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x06005C26 RID: 23590 RVA: 0x0013119D File Offset: 0x0012F39D
		bool IList.IsFixedSize
		{
			get
			{
				return this.InnerList.IsFixedSize;
			}
		}

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x06005C27 RID: 23591 RVA: 0x001311AA File Offset: 0x0012F3AA
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.InnerList.IsSynchronized;
			}
		}

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x06005C28 RID: 23592 RVA: 0x001311B7 File Offset: 0x0012F3B7
		object ICollection.SyncRoot
		{
			get
			{
				return this.InnerList.SyncRoot;
			}
		}

		// Token: 0x06005C29 RID: 23593 RVA: 0x00013B0B File Offset: 0x00011D0B
		void ICollection.CopyTo(Array array, int index)
		{
			this.InnerList.CopyTo(array, index);
		}

		// Token: 0x17001018 RID: 4120
		object IList.this[int index]
		{
			get
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("Index was out of range. Must be non-negative and less than the size of the collection."));
				}
				return this.InnerList[index];
			}
			set
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("Index was out of range. Must be non-negative and less than the size of the collection."));
				}
				this.OnValidate(value);
				object obj = this.InnerList[index];
				this.OnSet(index, obj, value);
				this.InnerList[index] = value;
				try
				{
					this.OnSetComplete(index, obj, value);
				}
				catch
				{
					this.InnerList[index] = obj;
					throw;
				}
			}
		}

		// Token: 0x06005C2C RID: 23596 RVA: 0x00131278 File Offset: 0x0012F478
		bool IList.Contains(object value)
		{
			return this.InnerList.Contains(value);
		}

		// Token: 0x06005C2D RID: 23597 RVA: 0x00131288 File Offset: 0x0012F488
		int IList.Add(object value)
		{
			this.OnValidate(value);
			this.OnInsert(this.InnerList.Count, value);
			int num = this.InnerList.Add(value);
			try
			{
				this.OnInsertComplete(num, value);
			}
			catch
			{
				this.InnerList.RemoveAt(num);
				throw;
			}
			return num;
		}

		// Token: 0x06005C2E RID: 23598 RVA: 0x001312E8 File Offset: 0x0012F4E8
		void IList.Remove(object value)
		{
			this.OnValidate(value);
			int num = this.InnerList.IndexOf(value);
			if (num < 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Cannot remove the specified item because it was not found in the specified Collection."));
			}
			this.OnRemove(num, value);
			this.InnerList.RemoveAt(num);
			try
			{
				this.OnRemoveComplete(num, value);
			}
			catch
			{
				this.InnerList.Insert(num, value);
				throw;
			}
		}

		// Token: 0x06005C2F RID: 23599 RVA: 0x0013135C File Offset: 0x0012F55C
		int IList.IndexOf(object value)
		{
			return this.InnerList.IndexOf(value);
		}

		// Token: 0x06005C30 RID: 23600 RVA: 0x0013136C File Offset: 0x0012F56C
		void IList.Insert(int index, object value)
		{
			if (index < 0 || index > this.Count)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("Index was out of range. Must be non-negative and less than the size of the collection."));
			}
			this.OnValidate(value);
			this.OnInsert(index, value);
			this.InnerList.Insert(index, value);
			try
			{
				this.OnInsertComplete(index, value);
			}
			catch
			{
				this.InnerList.RemoveAt(index);
				throw;
			}
		}

		// Token: 0x06005C31 RID: 23601 RVA: 0x00013B22 File Offset: 0x00011D22
		public IEnumerator GetEnumerator()
		{
			return this.InnerList.GetEnumerator();
		}

		// Token: 0x06005C32 RID: 23602 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnSet(int index, object oldValue, object newValue)
		{
		}

		// Token: 0x06005C33 RID: 23603 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnInsert(int index, object value)
		{
		}

		// Token: 0x06005C34 RID: 23604 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnClear()
		{
		}

		// Token: 0x06005C35 RID: 23605 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnRemove(int index, object value)
		{
		}

		// Token: 0x06005C36 RID: 23606 RVA: 0x001313E0 File Offset: 0x0012F5E0
		protected virtual void OnValidate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
		}

		// Token: 0x06005C37 RID: 23607 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnSetComplete(int index, object oldValue, object newValue)
		{
		}

		// Token: 0x06005C38 RID: 23608 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnInsertComplete(int index, object value)
		{
		}

		// Token: 0x06005C39 RID: 23609 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnClearComplete()
		{
		}

		// Token: 0x06005C3A RID: 23610 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnRemoveComplete(int index, object value)
		{
		}

		// Token: 0x04002F37 RID: 12087
		private ArrayList list;
	}
}
