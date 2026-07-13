using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x020009E0 RID: 2528
	[ComVisible(true)]
	[Serializable]
	public abstract class ReadOnlyCollectionBase : ICollection, IEnumerable
	{
		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x06005D60 RID: 23904 RVA: 0x00134AC0 File Offset: 0x00132CC0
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

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x06005D61 RID: 23905 RVA: 0x00134ADB File Offset: 0x00132CDB
		public virtual int Count
		{
			get
			{
				return this.InnerList.Count;
			}
		}

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x06005D62 RID: 23906 RVA: 0x00134AE8 File Offset: 0x00132CE8
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.InnerList.IsSynchronized;
			}
		}

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x06005D63 RID: 23907 RVA: 0x00134AF5 File Offset: 0x00132CF5
		object ICollection.SyncRoot
		{
			get
			{
				return this.InnerList.SyncRoot;
			}
		}

		// Token: 0x06005D64 RID: 23908 RVA: 0x000E9185 File Offset: 0x000E7385
		void ICollection.CopyTo(Array array, int index)
		{
			this.InnerList.CopyTo(array, index);
		}

		// Token: 0x06005D65 RID: 23909 RVA: 0x00134B02 File Offset: 0x00132D02
		public virtual IEnumerator GetEnumerator()
		{
			return this.InnerList.GetEnumerator();
		}

		// Token: 0x04002F8D RID: 12173
		private ArrayList list;
	}
}
