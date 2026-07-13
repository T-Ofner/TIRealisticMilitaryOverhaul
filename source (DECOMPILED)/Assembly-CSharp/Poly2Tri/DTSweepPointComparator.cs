using System;
using System.Collections.Generic;

namespace Poly2Tri
{
	// Token: 0x020004C3 RID: 1219
	public class DTSweepPointComparator : IComparer<TriangulationPoint>
	{
		// Token: 0x06001BCC RID: 7116 RVA: 0x000957F0 File Offset: 0x000939F0
		public int Compare(TriangulationPoint p1, TriangulationPoint p2)
		{
			if (p1.Y < p2.Y)
			{
				return -1;
			}
			if (p1.Y > p2.Y)
			{
				return 1;
			}
			if (p1.X < p2.X)
			{
				return -1;
			}
			if (p1.X > p2.X)
			{
				return 1;
			}
			return 0;
		}
	}
}
