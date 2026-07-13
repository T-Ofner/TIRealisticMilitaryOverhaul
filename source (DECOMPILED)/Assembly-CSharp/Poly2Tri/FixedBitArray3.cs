using System;
using System.Collections;
using System.Collections.Generic;

namespace Poly2Tri
{
	// Token: 0x020004DE RID: 1246
	public struct FixedBitArray3 : IEnumerable<bool>, IEnumerable
	{
		// Token: 0x17000421 RID: 1057
		public bool this[int index]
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

		// Token: 0x06001D27 RID: 7463 RVA: 0x0009A71C File Offset: 0x0009891C
		public bool Contains(bool value)
		{
			for (int i = 0; i < 3; i++)
			{
				if (this[i] == value)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x0009A744 File Offset: 0x00098944
		public int IndexOf(bool value)
		{
			for (int i = 0; i < 3; i++)
			{
				if (this[i] == value)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x0009A76C File Offset: 0x0009896C
		public void Clear()
		{
			this._0 = (this._1 = (this._2 = false));
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x0009A794 File Offset: 0x00098994
		public void Clear(bool value)
		{
			for (int i = 0; i < 3; i++)
			{
				if (this[i] == value)
				{
					this[i] = false;
				}
			}
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x0009A7BF File Offset: 0x000989BF
		private IEnumerable<bool> Enumerate()
		{
			int num;
			for (int i = 0; i < 3; i = num)
			{
				yield return this[i];
				num = i + 1;
			}
			yield break;
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x0009A7D4 File Offset: 0x000989D4
		public IEnumerator<bool> GetEnumerator()
		{
			return this.Enumerate().GetEnumerator();
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x0009A7E1 File Offset: 0x000989E1
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04001755 RID: 5973
		public bool _0;

		// Token: 0x04001756 RID: 5974
		public bool _1;

		// Token: 0x04001757 RID: 5975
		public bool _2;
	}
}
