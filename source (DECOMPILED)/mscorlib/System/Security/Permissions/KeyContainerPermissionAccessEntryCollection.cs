using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x0200059E RID: 1438
	[ComVisible(true)]
	[Serializable]
	public sealed class KeyContainerPermissionAccessEntryCollection : ICollection, IEnumerable
	{
		// Token: 0x06004020 RID: 16416 RVA: 0x000E4DE5 File Offset: 0x000E2FE5
		internal KeyContainerPermissionAccessEntryCollection()
		{
			this._list = new ArrayList();
		}

		// Token: 0x06004021 RID: 16417 RVA: 0x000E4DF8 File Offset: 0x000E2FF8
		internal KeyContainerPermissionAccessEntryCollection(KeyContainerPermissionAccessEntry[] entries)
		{
			if (entries != null)
			{
				foreach (KeyContainerPermissionAccessEntry keyContainerPermissionAccessEntry in entries)
				{
					this.Add(keyContainerPermissionAccessEntry);
				}
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06004022 RID: 16418 RVA: 0x000E4E2A File Offset: 0x000E302A
		public int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06004023 RID: 16419 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A8F RID: 2703
		public KeyContainerPermissionAccessEntry this[int index]
		{
			get
			{
				return (KeyContainerPermissionAccessEntry)this._list[index];
			}
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06004025 RID: 16421 RVA: 0x00002119 File Offset: 0x00000319
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06004026 RID: 16422 RVA: 0x000E4E4A File Offset: 0x000E304A
		public int Add(KeyContainerPermissionAccessEntry accessEntry)
		{
			return this._list.Add(accessEntry);
		}

		// Token: 0x06004027 RID: 16423 RVA: 0x000E4E58 File Offset: 0x000E3058
		public void Clear()
		{
			this._list.Clear();
		}

		// Token: 0x06004028 RID: 16424 RVA: 0x000E4E65 File Offset: 0x000E3065
		public void CopyTo(KeyContainerPermissionAccessEntry[] array, int index)
		{
			this._list.CopyTo(array, index);
		}

		// Token: 0x06004029 RID: 16425 RVA: 0x000E4E65 File Offset: 0x000E3065
		void ICollection.CopyTo(Array array, int index)
		{
			this._list.CopyTo(array, index);
		}

		// Token: 0x0600402A RID: 16426 RVA: 0x000E4E74 File Offset: 0x000E3074
		public KeyContainerPermissionAccessEntryEnumerator GetEnumerator()
		{
			return new KeyContainerPermissionAccessEntryEnumerator(this._list);
		}

		// Token: 0x0600402B RID: 16427 RVA: 0x000E4E74 File Offset: 0x000E3074
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new KeyContainerPermissionAccessEntryEnumerator(this._list);
		}

		// Token: 0x0600402C RID: 16428 RVA: 0x000E4E84 File Offset: 0x000E3084
		public int IndexOf(KeyContainerPermissionAccessEntry accessEntry)
		{
			if (accessEntry == null)
			{
				throw new ArgumentNullException("accessEntry");
			}
			for (int i = 0; i < this._list.Count; i++)
			{
				if (accessEntry.Equals(this._list[i]))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600402D RID: 16429 RVA: 0x000E4ECC File Offset: 0x000E30CC
		public void Remove(KeyContainerPermissionAccessEntry accessEntry)
		{
			if (accessEntry == null)
			{
				throw new ArgumentNullException("accessEntry");
			}
			for (int i = 0; i < this._list.Count; i++)
			{
				if (accessEntry.Equals(this._list[i]))
				{
					this._list.RemoveAt(i);
				}
			}
		}

		// Token: 0x04002087 RID: 8327
		private ArrayList _list;
	}
}
