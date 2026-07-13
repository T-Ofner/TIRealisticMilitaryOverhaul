using System;

namespace Poly2Tri
{
	// Token: 0x020004B9 RID: 1209
	public static class P2T
	{
		// Token: 0x06001B45 RID: 6981 RVA: 0x0009320C File Offset: 0x0009140C
		public static void Triangulate(PolygonSet ps)
		{
			foreach (Polygon polygon in ps.Polygons)
			{
				P2T.Triangulate(polygon);
			}
		}

		// Token: 0x06001B46 RID: 6982 RVA: 0x00093258 File Offset: 0x00091458
		public static void Triangulate(Polygon p)
		{
			P2T.Triangulate(P2T._defaultAlgorithm, p);
		}

		// Token: 0x06001B47 RID: 6983 RVA: 0x00093265 File Offset: 0x00091465
		public static void Triangulate(ConstrainedPointSet cps)
		{
			P2T.Triangulate(P2T._defaultAlgorithm, cps);
		}

		// Token: 0x06001B48 RID: 6984 RVA: 0x00093272 File Offset: 0x00091472
		public static void Triangulate(PointSet ps)
		{
			P2T.Triangulate(P2T._defaultAlgorithm, ps);
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x0009327F File Offset: 0x0009147F
		public static TriangulationContext CreateContext(TriangulationAlgorithm algorithm)
		{
			return new DTSweepContext();
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x00093288 File Offset: 0x00091488
		public static void Triangulate(TriangulationAlgorithm algorithm, ITriangulatable t)
		{
			TriangulationContext triangulationContext = P2T.CreateContext(algorithm);
			triangulationContext.PrepareTriangulation(t);
			P2T.Triangulate(triangulationContext);
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x0009329C File Offset: 0x0009149C
		public static void Triangulate(TriangulationContext tcx)
		{
			TriangulationAlgorithm algorithm = tcx.Algorithm;
			DTSweep.Triangulate((DTSweepContext)tcx);
		}

		// Token: 0x040016E6 RID: 5862
		private static TriangulationAlgorithm _defaultAlgorithm;
	}
}
