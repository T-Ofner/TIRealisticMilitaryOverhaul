using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Security.Principal
{
	// Token: 0x02000624 RID: 1572
	[ComVisible(false)]
	public class IdentityReferenceCollection : IEnumerable, ICollection<IdentityReference>, IEnumerable<IdentityReference>
	{
		// Token: 0x06004450 RID: 17488 RVA: 0x000F0200 File Offset: 0x000EE400
		public IdentityReferenceCollection()
		{
			this._list = new ArrayList();
		}

		// Token: 0x06004451 RID: 17489 RVA: 0x000F0213 File Offset: 0x000EE413
		public IdentityReferenceCollection(int capacity)
		{
			this._list = new ArrayList(capacity);
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06004452 RID: 17490 RVA: 0x000F0227 File Offset: 0x000EE427
		public int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06004453 RID: 17491 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B70 RID: 2928
		public IdentityReference this[int index]
		{
			get
			{
				if (index >= this._list.Count)
				{
					return null;
				}
				return (IdentityReference)this._list[index];
			}
			set
			{
				this._list[index] = value;
			}
		}

		// Token: 0x06004456 RID: 17494 RVA: 0x000F0266 File Offset: 0x000EE466
		public void Add(IdentityReference identity)
		{
			this._list.Add(identity);
		}

		// Token: 0x06004457 RID: 17495 RVA: 0x000F0275 File Offset: 0x000EE475
		public void Clear()
		{
			this._list.Clear();
		}

		// Token: 0x06004458 RID: 17496 RVA: 0x000F0284 File Offset: 0x000EE484
		public bool Contains(IdentityReference identity)
		{
			using (IEnumerator enumerator = this._list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (((IdentityReference)enumerator.Current).Equals(identity))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06004459 RID: 17497 RVA: 0x0002126B File Offset: 0x0001F46B
		public void CopyTo(IdentityReference[] array, int offset)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600445A RID: 17498 RVA: 0x0002126B File Offset: 0x0001F46B
		public IEnumerator<IdentityReference> GetEnumerator()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600445B RID: 17499 RVA: 0x0002126B File Offset: 0x0001F46B
		IEnumerator IEnumerable.GetEnumerator()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600445C RID: 17500 RVA: 0x000F02E4 File Offset: 0x000EE4E4
		public bool Remove(IdentityReference identity)
		{
			foreach (object obj in this._list)
			{
				IdentityReference identityReference = (IdentityReference)obj;
				if (identityReference.Equals(identity))
				{
					this._list.Remove(identityReference);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600445D RID: 17501 RVA: 0x0002126B File Offset: 0x0001F46B
		public IdentityReferenceCollection Translate(Type targetType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600445E RID: 17502 RVA: 0x0002126B File Offset: 0x0001F46B
		public IdentityReferenceCollection Translate(Type targetType, bool forceSuccess)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400226D RID: 8813
		private ArrayList _list;
	}
}
