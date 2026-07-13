using System;

namespace Poly2Tri
{
	// Token: 0x020004C9 RID: 1225
	public class PolygonPoint : TriangulationPoint
	{
		// Token: 0x06001C43 RID: 7235 RVA: 0x000969DC File Offset: 0x00094BDC
		public PolygonPoint(double x, double y)
			: base(x, y)
		{
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x000969E6 File Offset: 0x00094BE6
		public PolygonPoint(double x, double y, float z)
			: base(x, y, z)
		{
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06001C45 RID: 7237 RVA: 0x000969F1 File Offset: 0x00094BF1
		// (set) Token: 0x06001C46 RID: 7238 RVA: 0x000969F9 File Offset: 0x00094BF9
		public PolygonPoint Next { get; set; }

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001C47 RID: 7239 RVA: 0x00096A02 File Offset: 0x00094C02
		// (set) Token: 0x06001C48 RID: 7240 RVA: 0x00096A0A File Offset: 0x00094C0A
		public PolygonPoint Previous { get; set; }

		// Token: 0x06001C49 RID: 7241 RVA: 0x00096A13 File Offset: 0x00094C13
		public static Point2D ToBasePoint(PolygonPoint p)
		{
			return p;
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x00096A16 File Offset: 0x00094C16
		public static TriangulationPoint ToTriangulationPoint(PolygonPoint p)
		{
			return p;
		}

		// Token: 0x0400171D RID: 5917
		public static PolygonPoint zero = new PolygonPoint(0.0, 0.0);
	}
}
