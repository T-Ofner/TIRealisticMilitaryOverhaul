using System;

namespace Poly2Tri
{
	// Token: 0x020004BF RID: 1215
	public class DTSweepConstraint : TriangulationConstraint
	{
		// Token: 0x06001BAB RID: 7083 RVA: 0x0009537A File Offset: 0x0009357A
		public DTSweepConstraint(TriangulationPoint p1, TriangulationPoint p2)
			: base(p1, p2)
		{
			base.Q.AddEdge(this);
		}
	}
}
