using System;

namespace Poly2Tri
{
	// Token: 0x020004C4 RID: 1220
	public class PointOnEdgeException : NotImplementedException
	{
		// Token: 0x06001BCE RID: 7118 RVA: 0x00095846 File Offset: 0x00093A46
		public PointOnEdgeException(string message, TriangulationPoint a, TriangulationPoint b, TriangulationPoint c)
			: base(message)
		{
			this.A = a;
			this.B = b;
			this.C = c;
		}

		// Token: 0x04001709 RID: 5897
		public readonly TriangulationPoint A;

		// Token: 0x0400170A RID: 5898
		public readonly TriangulationPoint B;

		// Token: 0x0400170B RID: 5899
		public readonly TriangulationPoint C;
	}
}
