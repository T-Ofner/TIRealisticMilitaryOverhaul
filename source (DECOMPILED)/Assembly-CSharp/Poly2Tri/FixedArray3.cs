using System;
using System.Collections;
using System.Collections.Generic;

namespace Poly2Tri
{
	// Token: 0x020004DD RID: 1245
	public struct FixedArray3<T> : IEnumerable<T>, IEnumerable where T : class
	{
		// Token: 0x17000420 RID: 1056
		public T this[int index]
		{
			get
			{
				switch (index)
				{
				case 0:
					return this._0;
				case 1:
					return this._1;
				case 2:
					return this._2;
				default:
					throw new IndexOutOfRangeException();
				}
			}
			set
			{
				switch (index)
				{
				case 0:
					this._0 = value;
					return;
				case 1:
					this._1 = value;
					return;
				case 2:
					this._2 = value;
					return;
				default:
					throw new IndexOutOfRangeException();
				}
			}
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x0009A584 File Offset: 0x00098784
		public bool Contains(T value)
		{
			for (int i = 0; i < 3; i++)
			{
				if (this[i] != null && this[i].Equals(value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x0009A5C8 File Offset: 0x000987C8
		public int IndexOf(T value)
		{
			for (int i = 0; i < 3; i++)
			{
				if (this[i] != null && this[i].Equals(value))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x0009A60C File Offset: 0x0009880C
		public void Clear()
		{
			this._0 = (this._1 = (this._2 = default(T)));
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x0009A63C File Offset: 0x0009883C
		public void Clear(T value)
		{
			for (int i = 0; i < 3; i++)
			{
				if (this[i] != null && this[i].Equals(value))
				{
					this[i] = default(T);
				}
			}
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x0009A68C File Offset: 0x0009888C
		private IEnumerable<T> Enumerate()
		{
			int num;
			for (int i = 0; i < 3; i = num)
			{
				yield return this[i];
				num = i + 1;
			}
			yield break;
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x0009A6A1 File Offset: 0x000988A1
		public IEnumerator<T> GetEnumerator()
		{
			return this.Enumerate().GetEnumerator();
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x0009A6AE File Offset: 0x000988AE
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04001752 RID: 5970
		public T _0;

		// Token: 0x04001753 RID: 5971
		public T _1;

		// Token: 0x04001754 RID: 5972
		public T _2;
	}
}
