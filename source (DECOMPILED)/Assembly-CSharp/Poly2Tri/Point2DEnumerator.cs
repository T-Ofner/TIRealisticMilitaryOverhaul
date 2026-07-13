using System;
using System.Collections;
using System.Collections.Generic;

namespace Poly2Tri
{
	// Token: 0x020004E1 RID: 1249
	public class Point2DEnumerator : IEnumerator<Point2D>, IEnumerator, IDisposable
	{
		// Token: 0x06001D7C RID: 7548 RVA: 0x0009B0E7 File Offset: 0x000992E7
		public Point2DEnumerator(IList<Point2D> points)
		{
			this.mPoints = points;
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x0009B0FD File Offset: 0x000992FD
		public bool MoveNext()
		{
			this.position++;
			return this.position < this.mPoints.Count;
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x0009B120 File Offset: 0x00099320
		public void Reset()
		{
			this.position = -1;
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x0009B129 File Offset: 0x00099329
		void IDisposable.Dispose()
		{
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06001D80 RID: 7552 RVA: 0x0009B12B File Offset: 0x0009932B
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06001D81 RID: 7553 RVA: 0x0009B133 File Offset: 0x00099333
		public Point2D Current
		{
			get
			{
				if (this.position < 0 || this.position >= this.mPoints.Count)
				{
					return null;
				}
				return this.mPoints[this.position];
			}
		}

		// Token: 0x0400175C RID: 5980
		protected IList<Point2D> mPoints;

		// Token: 0x0400175D RID: 5981
		protected int position = -1;
	}
}
