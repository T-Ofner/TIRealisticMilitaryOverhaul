using System;
using System.Collections.Generic;

namespace Poly2Tri
{
	// Token: 0x020004CA RID: 1226
	public class PolygonSet
	{
		// Token: 0x06001C4C RID: 7244 RVA: 0x00096A37 File Offset: 0x00094C37
		public PolygonSet()
		{
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x00096A4A File Offset: 0x00094C4A
		public PolygonSet(Polygon poly)
		{
			this._polygons.Add(poly);
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x00096A69 File Offset: 0x00094C69
		public void Add(Polygon p)
		{
			this._polygons.Add(p);
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06001C4F RID: 7247 RVA: 0x00096A77 File Offset: 0x00094C77
		public IEnumerable<Polygon> Polygons
		{
			get
			{
				return this._polygons;
			}
		}

		// Token: 0x04001720 RID: 5920
		protected List<Polygon> _polygons = new List<Polygon>();
	}
}
