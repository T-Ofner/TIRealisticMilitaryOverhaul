using System;
using System.Collections.Generic;

namespace Poly2Tri
{
	// Token: 0x020004C5 RID: 1221
	public interface ITriangulatable
	{
		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06001BCF RID: 7119
		IList<DelaunayTriangle> Triangles { get; }

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06001BD0 RID: 7120
		TriangulationMode TriangulationMode { get; }

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06001BD1 RID: 7121
		// (set) Token: 0x06001BD2 RID: 7122
		string FileName { get; set; }

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06001BD3 RID: 7123
		// (set) Token: 0x06001BD4 RID: 7124
		bool DisplayFlipX { get; set; }

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001BD5 RID: 7125
		// (set) Token: 0x06001BD6 RID: 7126
		bool DisplayFlipY { get; set; }

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06001BD7 RID: 7127
		// (set) Token: 0x06001BD8 RID: 7128
		float DisplayRotate { get; set; }

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06001BD9 RID: 7129
		// (set) Token: 0x06001BDA RID: 7130
		double Precision { get; set; }

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06001BDB RID: 7131
		double MinX { get; }

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06001BDC RID: 7132
		double MaxX { get; }

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06001BDD RID: 7133
		double MinY { get; }

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06001BDE RID: 7134
		double MaxY { get; }

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06001BDF RID: 7135
		Rect2D Bounds { get; }

		// Token: 0x06001BE0 RID: 7136
		void Prepare(TriangulationContext tcx);

		// Token: 0x06001BE1 RID: 7137
		void AddTriangle(DelaunayTriangle t);

		// Token: 0x06001BE2 RID: 7138
		void AddTriangles(IEnumerable<DelaunayTriangle> list);

		// Token: 0x06001BE3 RID: 7139
		void ClearTriangles();
	}
}
