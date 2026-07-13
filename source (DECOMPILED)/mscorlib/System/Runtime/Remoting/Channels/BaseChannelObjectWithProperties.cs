using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000793 RID: 1939
	[ComVisible(true)]
	public abstract class BaseChannelObjectWithProperties : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06004F6F RID: 20335 RVA: 0x0011DF7D File Offset: 0x0011C17D
		protected BaseChannelObjectWithProperties()
		{
			this.table = new Hashtable();
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06004F70 RID: 20336 RVA: 0x0011DF90 File Offset: 0x0011C190
		public virtual int Count
		{
			[SecuritySafeCritical]
			get
			{
				return this.table.Count;
			}
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06004F71 RID: 20337 RVA: 0x00003B29 File Offset: 0x00001D29
		public virtual bool IsFixedSize
		{
			[SecuritySafeCritical]
			get
			{
				return true;
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06004F72 RID: 20338 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool IsReadOnly
		{
			[SecuritySafeCritical]
			get
			{
				return false;
			}
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06004F73 RID: 20339 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool IsSynchronized
		{
			[SecuritySafeCritical]
			get
			{
				return false;
			}
		}

		// Token: 0x17000D4C RID: 3404
		public virtual object this[object key]
		{
			[SecuritySafeCritical]
			get
			{
				throw new NotImplementedException();
			}
			[SecuritySafeCritical]
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06004F76 RID: 20342 RVA: 0x0011DF9D File Offset: 0x0011C19D
		public virtual ICollection Keys
		{
			[SecuritySafeCritical]
			get
			{
				return this.table.Keys;
			}
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x06004F77 RID: 20343 RVA: 0x00002119 File Offset: 0x00000319
		public virtual IDictionary Properties
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06004F78 RID: 20344 RVA: 0x00002119 File Offset: 0x00000319
		public virtual object SyncRoot
		{
			[SecuritySafeCritical]
			get
			{
				return this;
			}
		}

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06004F79 RID: 20345 RVA: 0x0011DFAA File Offset: 0x0011C1AA
		public virtual ICollection Values
		{
			[SecuritySafeCritical]
			get
			{
				return this.table.Values;
			}
		}

		// Token: 0x06004F7A RID: 20346 RVA: 0x00014B5A File Offset: 0x00012D5A
		[SecuritySafeCritical]
		public virtual void Add(object key, object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004F7B RID: 20347 RVA: 0x00014B5A File Offset: 0x00012D5A
		[SecuritySafeCritical]
		public virtual void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004F7C RID: 20348 RVA: 0x0011DFB7 File Offset: 0x0011C1B7
		[SecuritySafeCritical]
		public virtual bool Contains(object key)
		{
			return this.table.Contains(key);
		}

		// Token: 0x06004F7D RID: 20349 RVA: 0x00014B5A File Offset: 0x00012D5A
		[SecuritySafeCritical]
		public virtual void CopyTo(Array array, int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004F7E RID: 20350 RVA: 0x0011DFC5 File Offset: 0x0011C1C5
		[SecuritySafeCritical]
		public virtual IDictionaryEnumerator GetEnumerator()
		{
			return this.table.GetEnumerator();
		}

		// Token: 0x06004F7F RID: 20351 RVA: 0x0011DFC5 File Offset: 0x0011C1C5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.table.GetEnumerator();
		}

		// Token: 0x06004F80 RID: 20352 RVA: 0x00014B5A File Offset: 0x00012D5A
		[SecuritySafeCritical]
		public virtual void Remove(object key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04002A46 RID: 10822
		private Hashtable table;
	}
}
