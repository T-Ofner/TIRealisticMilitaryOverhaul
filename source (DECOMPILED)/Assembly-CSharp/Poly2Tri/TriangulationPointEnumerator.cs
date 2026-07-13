using System;
using System.Collections;
using System.Collections.Generic;

namespace Poly2Tri
{
	// Token: 0x020004D8 RID: 1240
	public class TriangulationPointEnumerator : IEnumerator<TriangulationPoint>, IEnumerator, IDisposable
	{
		// Token: 0x06001D01 RID: 7425 RVA: 0x00099C08 File Offset: 0x00097E08
		public TriangulationPointEnumerator(IList<Point2D> points)
		{
			this.mPoints = points;
		}

		// Token: 0x06001D02 RID: 7426 RVA: 0x00099C1E File Offset: 0x00097E1E
		public bool MoveNext()
		{
			this.position++;
			return this.position < this.mPoints.Count;
		}

		// Token: 0x06001D03 RID: 7427 RVA: 0x00099C41 File Offset: 0x00097E41
		public void Reset()
		{
			this.position = -1;
		}

		// Token: 0x06001D04 RID: 7428 RVA: 0x00099C4A File Offset: 0x00097E4A
		void IDisposable.Dispose()
		{
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06001D05 RID: 7429 RVA: 0x00099C4C File Offset: 0x00097E4C
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06001D06 RID: 7430 RVA: 0x00099C54 File Offset: 0x00097E54
		public TriangulationPoint Current
		{
			get
			{
				if (this.position < 0 || this.position >= this.mPoints.Count)
				{
					return null;
				}
				return this.mPoints[this.position] as TriangulationPoint;
			}
		}

		// Token: 0x0400174D RID: 5965
		protected IList<Point2D> mPoints;

		// Token: 0x0400174E RID: 5966
		protected int position = -1;
	}
}
