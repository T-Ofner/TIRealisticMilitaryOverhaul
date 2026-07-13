using System;

namespace Poly2Tri
{
	// Token: 0x020004BC RID: 1212
	public class AdvancingFrontNode
	{
		// Token: 0x06001B85 RID: 7045 RVA: 0x00093DB4 File Offset: 0x00091FB4
		public AdvancingFrontNode(TriangulationPoint point)
		{
			this.Point = point;
			this.Value = point.X;
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06001B86 RID: 7046 RVA: 0x00093DCF File Offset: 0x00091FCF
		public bool HasNext
		{
			get
			{
				return this.Next != null;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06001B87 RID: 7047 RVA: 0x00093DDA File Offset: 0x00091FDA
		public bool HasPrev
		{
			get
			{
				return this.Prev != null;
			}
		}

		// Token: 0x040016EF RID: 5871
		public AdvancingFrontNode Next;

		// Token: 0x040016F0 RID: 5872
		public AdvancingFrontNode Prev;

		// Token: 0x040016F1 RID: 5873
		public double Value;

		// Token: 0x040016F2 RID: 5874
		public TriangulationPoint Point;

		// Token: 0x040016F3 RID: 5875
		public DelaunayTriangle Triangle;
	}
}
