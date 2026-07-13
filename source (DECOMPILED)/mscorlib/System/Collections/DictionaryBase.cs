using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x020009C0 RID: 2496
	[ComVisible(true)]
	[Serializable]
	public abstract class DictionaryBase : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x06005C47 RID: 23623 RVA: 0x001315FC File Offset: 0x0012F7FC
		protected Hashtable InnerHashtable
		{
			get
			{
				if (this.hashtable == null)
				{
					this.hashtable = new Hashtable();
				}
				return this.hashtable;
			}
		}

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x06005C48 RID: 23624 RVA: 0x00002119 File Offset: 0x00000319
		protected IDictionary Dictionary
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x06005C49 RID: 23625 RVA: 0x00131617 File Offset: 0x0012F817
		public int Count
		{
			get
			{
				if (this.hashtable != null)
				{
					return this.hashtable.Count;
				}
				return 0;
			}
		}

		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x06005C4A RID: 23626 RVA: 0x0013162E File Offset: 0x0012F82E
		bool IDictionary.IsReadOnly
		{
			get
			{
				return this.InnerHashtable.IsReadOnly;
			}
		}

		// Token: 0x1700101F RID: 4127
		// (get) Token: 0x06005C4B RID: 23627 RVA: 0x0013163B File Offset: 0x0012F83B
		bool IDictionary.IsFixedSize
		{
			get
			{
				return this.InnerHashtable.IsFixedSize;
			}
		}

		// Token: 0x17001020 RID: 4128
		// (get) Token: 0x06005C4C RID: 23628 RVA: 0x00131648 File Offset: 0x0012F848
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.InnerHashtable.IsSynchronized;
			}
		}

		// Token: 0x17001021 RID: 4129
		// (get) Token: 0x06005C4D RID: 23629 RVA: 0x00131655 File Offset: 0x0012F855
		ICollection IDictionary.Keys
		{
			get
			{
				return this.InnerHashtable.Keys;
			}
		}

		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x06005C4E RID: 23630 RVA: 0x00131662 File Offset: 0x0012F862
		object ICollection.SyncRoot
		{
			get
			{
				return this.InnerHashtable.SyncRoot;
			}
		}

		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x06005C4F RID: 23631 RVA: 0x0013166F File Offset: 0x0012F86F
		ICollection IDictionary.Values
		{
			get
			{
				return this.InnerHashtable.Values;
			}
		}

		// Token: 0x06005C50 RID: 23632 RVA: 0x0013167C File Offset: 0x0012F87C
		public void CopyTo(Array array, int index)
		{
			this.InnerHashtable.CopyTo(array, index);
		}

		// Token: 0x17001024 RID: 4132
		object IDictionary.this[object key]
		{
			get
			{
				object obj = this.InnerHashtable[key];
				this.OnGet(key, obj);
				return obj;
			}
			set
			{
				this.OnValidate(key, value);
				bool flag = true;
				object obj = this.InnerHashtable[key];
				if (obj == null)
				{
					flag = this.InnerHashtable.Contains(key);
				}
				this.OnSet(key, obj, value);
				this.InnerHashtable[key] = value;
				try
				{
					this.OnSetComplete(key, obj, value);
				}
				catch
				{
					if (flag)
					{
						this.InnerHashtable[key] = obj;
					}
					else
					{
						this.InnerHashtable.Remove(key);
					}
					throw;
				}
			}
		}

		// Token: 0x06005C53 RID: 23635 RVA: 0x00131738 File Offset: 0x0012F938
		bool IDictionary.Contains(object key)
		{
			return this.InnerHashtable.Contains(key);
		}

		// Token: 0x06005C54 RID: 23636 RVA: 0x00131748 File Offset: 0x0012F948
		void IDictionary.Add(object key, object value)
		{
			this.OnValidate(key, value);
			this.OnInsert(key, value);
			this.InnerHashtable.Add(key, value);
			try
			{
				this.OnInsertComplete(key, value);
			}
			catch
			{
				this.InnerHashtable.Remove(key);
				throw;
			}
		}

		// Token: 0x06005C55 RID: 23637 RVA: 0x0013179C File Offset: 0x0012F99C
		public void Clear()
		{
			this.OnClear();
			this.InnerHashtable.Clear();
			this.OnClearComplete();
		}

		// Token: 0x06005C56 RID: 23638 RVA: 0x001317B8 File Offset: 0x0012F9B8
		void IDictionary.Remove(object key)
		{
			if (this.InnerHashtable.Contains(key))
			{
				object obj = this.InnerHashtable[key];
				this.OnValidate(key, obj);
				this.OnRemove(key, obj);
				this.InnerHashtable.Remove(key);
				try
				{
					this.OnRemoveComplete(key, obj);
				}
				catch
				{
					this.InnerHashtable.Add(key, obj);
					throw;
				}
			}
		}

		// Token: 0x06005C57 RID: 23639 RVA: 0x00131828 File Offset: 0x0012FA28
		public IDictionaryEnumerator GetEnumerator()
		{
			return this.InnerHashtable.GetEnumerator();
		}

		// Token: 0x06005C58 RID: 23640 RVA: 0x00131828 File Offset: 0x0012FA28
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.InnerHashtable.GetEnumerator();
		}

		// Token: 0x06005C59 RID: 23641 RVA: 0x0006F4ED File Offset: 0x0006D6ED
		protected virtual object OnGet(object key, object currentValue)
		{
			return currentValue;
		}

		// Token: 0x06005C5A RID: 23642 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnSet(object key, object oldValue, object newValue)
		{
		}

		// Token: 0x06005C5B RID: 23643 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnInsert(object key, object value)
		{
		}

		// Token: 0x06005C5C RID: 23644 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnClear()
		{
		}

		// Token: 0x06005C5D RID: 23645 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnRemove(object key, object value)
		{
		}

		// Token: 0x06005C5E RID: 23646 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnValidate(object key, object value)
		{
		}

		// Token: 0x06005C5F RID: 23647 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnSetComplete(object key, object oldValue, object newValue)
		{
		}

		// Token: 0x06005C60 RID: 23648 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnInsertComplete(object key, object value)
		{
		}

		// Token: 0x06005C61 RID: 23649 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnClearComplete()
		{
		}

		// Token: 0x06005C62 RID: 23650 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void OnRemoveComplete(object key, object value)
		{
		}

		// Token: 0x04002F3E RID: 12094
		private Hashtable hashtable;
	}
}
