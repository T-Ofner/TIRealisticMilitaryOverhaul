using System;

namespace Poly2Tri
{
	// Token: 0x020004D2 RID: 1234
	public class Edge
	{
		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06001CCA RID: 7370 RVA: 0x00099692 File Offset: 0x00097892
		// (set) Token: 0x06001CCB RID: 7371 RVA: 0x0009969A File Offset: 0x0009789A
		public Point2D EdgeStart
		{
			get
			{
				return this.mP;
			}
			set
			{
				this.mP = value;
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06001CCC RID: 7372 RVA: 0x000996A3 File Offset: 0x000978A3
		// (set) Token: 0x06001CCD RID: 7373 RVA: 0x000996AB File Offset: 0x000978AB
		public Point2D EdgeEnd
		{
			get
			{
				return this.mQ;
			}
			set
			{
				this.mQ = value;
			}
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x000996B4 File Offset: 0x000978B4
		public Edge()
		{
			this.mP = null;
			this.mQ = null;
		}

		// Token: 0x06001CCF RID: 7375 RVA: 0x000996CA File Offset: 0x000978CA
		public Edge(Point2D edgeStart, Point2D edgeEnd)
		{
			this.mP = edgeStart;
			this.mQ = edgeEnd;
		}

		// Token: 0x0400173C RID: 5948
		protected Point2D mP;

		// Token: 0x0400173D RID: 5949
		protected Point2D mQ;
	}
}
