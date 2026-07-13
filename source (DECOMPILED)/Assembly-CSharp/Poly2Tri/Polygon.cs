using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Poly2Tri
{
	// Token: 0x020004C8 RID: 1224
	public class Polygon : Point2DList, ITriangulatable, IEnumerable<TriangulationPoint>, IEnumerable, IList<TriangulationPoint>, ICollection<TriangulationPoint>
	{
		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06001C15 RID: 7189 RVA: 0x000963A8 File Offset: 0x000945A8
		public IList<TriangulationPoint> Points
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06001C16 RID: 7190 RVA: 0x000963AB File Offset: 0x000945AB
		public IList<DelaunayTriangle> Triangles
		{
			get
			{
				return this.mTriangles;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001C17 RID: 7191 RVA: 0x000963B3 File Offset: 0x000945B3
		public TriangulationMode TriangulationMode
		{
			get
			{
				return TriangulationMode.Polygon;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06001C18 RID: 7192 RVA: 0x000963B6 File Offset: 0x000945B6
		// (set) Token: 0x06001C19 RID: 7193 RVA: 0x000963BE File Offset: 0x000945BE
		public string FileName { get; set; }

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06001C1A RID: 7194 RVA: 0x000963C7 File Offset: 0x000945C7
		// (set) Token: 0x06001C1B RID: 7195 RVA: 0x000963CF File Offset: 0x000945CF
		public bool DisplayFlipX { get; set; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06001C1C RID: 7196 RVA: 0x000963D8 File Offset: 0x000945D8
		// (set) Token: 0x06001C1D RID: 7197 RVA: 0x000963E0 File Offset: 0x000945E0
		public bool DisplayFlipY { get; set; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06001C1E RID: 7198 RVA: 0x000963E9 File Offset: 0x000945E9
		// (set) Token: 0x06001C1F RID: 7199 RVA: 0x000963F1 File Offset: 0x000945F1
		public float DisplayRotate { get; set; }

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06001C20 RID: 7200 RVA: 0x000963FA File Offset: 0x000945FA
		// (set) Token: 0x06001C21 RID: 7201 RVA: 0x00096402 File Offset: 0x00094602
		public double Precision
		{
			get
			{
				return this.mPrecision;
			}
			set
			{
				this.mPrecision = value;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06001C22 RID: 7202 RVA: 0x0009640B File Offset: 0x0009460B
		public double MinX
		{
			get
			{
				return this.mBoundingBox.MinX;
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001C23 RID: 7203 RVA: 0x00096418 File Offset: 0x00094618
		public double MaxX
		{
			get
			{
				return this.mBoundingBox.MaxX;
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001C24 RID: 7204 RVA: 0x00096425 File Offset: 0x00094625
		public double MinY
		{
			get
			{
				return this.mBoundingBox.MinY;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001C25 RID: 7205 RVA: 0x00096432 File Offset: 0x00094632
		public double MaxY
		{
			get
			{
				return this.mBoundingBox.MaxY;
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06001C26 RID: 7206 RVA: 0x0009643F File Offset: 0x0009463F
		public Rect2D Bounds
		{
			get
			{
				return this.mBoundingBox;
			}
		}

		// Token: 0x170003F1 RID: 1009
		public TriangulationPoint this[int index]
		{
			get
			{
				return this.mPoints[index] as TriangulationPoint;
			}
			set
			{
				this.mPoints[index] = value;
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06001C29 RID: 7209 RVA: 0x00096469 File Offset: 0x00094669
		public IList<Polygon> Holes
		{
			get
			{
				return this.mHoles;
			}
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x00096471 File Offset: 0x00094671
		public Polygon(IList<PolygonPoint> points)
		{
			if (points.Count < 3)
			{
				throw new ArgumentException("List has fewer than 3 points", "points");
			}
			this.AddRange(points, Point2DList.WindingOrderType.Unknown);
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x000964B0 File Offset: 0x000946B0
		public Polygon(IEnumerable<PolygonPoint> points)
			: this((points as IList<PolygonPoint>) ?? points.ToArray<PolygonPoint>())
		{
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x000964C8 File Offset: 0x000946C8
		public Polygon(params PolygonPoint[] points)
			: this(points)
		{
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x000964D1 File Offset: 0x000946D1
		IEnumerator<TriangulationPoint> IEnumerable<TriangulationPoint>.GetEnumerator()
		{
			return new TriangulationPointEnumerator(this.mPoints);
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x000964DE File Offset: 0x000946DE
		public int IndexOf(TriangulationPoint p)
		{
			return this.mPoints.IndexOf(p);
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x000964EC File Offset: 0x000946EC
		public override void Add(Point2D p)
		{
			this.Add(p, -1, true);
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x000964F7 File Offset: 0x000946F7
		public void Add(TriangulationPoint p)
		{
			this.Add(p, -1, true);
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x00096502 File Offset: 0x00094702
		public void Add(PolygonPoint p)
		{
			this.Add(p, -1, true);
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x00096510 File Offset: 0x00094710
		protected override void Add(Point2D p, int idx, bool bCalcWindingOrderAndEpsilon)
		{
			TriangulationPoint triangulationPoint = p as TriangulationPoint;
			if (triangulationPoint == null)
			{
				return;
			}
			if (this.mPointMap.ContainsKey(triangulationPoint.VertexCode))
			{
				return;
			}
			this.mPointMap.Add(triangulationPoint.VertexCode, triangulationPoint);
			base.Add(p, idx, bCalcWindingOrderAndEpsilon);
			PolygonPoint polygonPoint = p as PolygonPoint;
			if (polygonPoint != null)
			{
				polygonPoint.Previous = this._last;
				if (this._last != null)
				{
					polygonPoint.Next = this._last.Next;
					this._last.Next = polygonPoint;
				}
				this._last = polygonPoint;
			}
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x0009659C File Offset: 0x0009479C
		public void AddRange(IList<PolygonPoint> points, Point2DList.WindingOrderType windingOrder)
		{
			if (points == null || points.Count < 1)
			{
				return;
			}
			if (this.mWindingOrder == Point2DList.WindingOrderType.Unknown && base.Count == 0)
			{
				this.mWindingOrder = windingOrder;
			}
			int count = points.Count;
			bool flag = base.WindingOrder != Point2DList.WindingOrderType.Unknown && windingOrder != Point2DList.WindingOrderType.Unknown && base.WindingOrder != windingOrder;
			for (int i = 0; i < count; i++)
			{
				int num = i;
				if (flag)
				{
					num = points.Count - i - 1;
				}
				this.Add(points[num], -1, false);
			}
			if (this.mWindingOrder == Point2DList.WindingOrderType.Unknown)
			{
				this.mWindingOrder = base.CalculateWindingOrder();
			}
			this.mEpsilon = base.CalculateEpsilon();
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x00096640 File Offset: 0x00094840
		public void AddRange(IList<TriangulationPoint> points, Point2DList.WindingOrderType windingOrder)
		{
			if (points == null || points.Count < 1)
			{
				return;
			}
			if (this.mWindingOrder == Point2DList.WindingOrderType.Unknown && base.Count == 0)
			{
				this.mWindingOrder = windingOrder;
			}
			int count = points.Count;
			bool flag = base.WindingOrder != Point2DList.WindingOrderType.Unknown && windingOrder != Point2DList.WindingOrderType.Unknown && base.WindingOrder != windingOrder;
			for (int i = 0; i < count; i++)
			{
				int num = i;
				if (flag)
				{
					num = points.Count - i - 1;
				}
				this.Add(points[num], -1, false);
			}
			if (this.mWindingOrder == Point2DList.WindingOrderType.Unknown)
			{
				this.mWindingOrder = base.CalculateWindingOrder();
			}
			this.mEpsilon = base.CalculateEpsilon();
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x000966E2 File Offset: 0x000948E2
		public void Insert(int idx, TriangulationPoint p)
		{
			this.Add(p, idx, true);
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x000966ED File Offset: 0x000948ED
		public bool Remove(TriangulationPoint p)
		{
			return base.Remove(p);
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x000966F8 File Offset: 0x000948F8
		public void RemovePoint(PolygonPoint p)
		{
			PolygonPoint next = p.Next;
			PolygonPoint previous = p.Previous;
			previous.Next = next;
			next.Previous = previous;
			this.mPoints.Remove(p);
			this.mBoundingBox.Clear();
			foreach (Point2D point2D in this.mPoints)
			{
				PolygonPoint polygonPoint = (PolygonPoint)point2D;
				this.mBoundingBox.AddPoint(polygonPoint);
			}
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x0009678C File Offset: 0x0009498C
		public bool Contains(TriangulationPoint p)
		{
			return this.mPoints.Contains(p);
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x0009679C File Offset: 0x0009499C
		public void CopyTo(TriangulationPoint[] array, int arrayIndex)
		{
			int num = Math.Min(base.Count, array.Length - arrayIndex);
			for (int i = 0; i < num; i++)
			{
				array[arrayIndex + i] = this.mPoints[i] as TriangulationPoint;
			}
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x000967DC File Offset: 0x000949DC
		public void AddSteinerPoint(TriangulationPoint point)
		{
			if (this.mSteinerPoints == null)
			{
				this.mSteinerPoints = new List<TriangulationPoint>();
			}
			this.mSteinerPoints.Add(point);
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x000967FD File Offset: 0x000949FD
		public void AddSteinerPoints(List<TriangulationPoint> points)
		{
			if (this.mSteinerPoints == null)
			{
				this.mSteinerPoints = new List<TriangulationPoint>();
			}
			this.mSteinerPoints.AddRange(points);
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x0009681E File Offset: 0x00094A1E
		public void ClearSteinerPoints()
		{
			if (this.mSteinerPoints != null)
			{
				this.mSteinerPoints.Clear();
			}
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x00096833 File Offset: 0x00094A33
		public void AddHole(Polygon poly)
		{
			if (this.mHoles == null)
			{
				this.mHoles = new List<Polygon>();
			}
			this.mHoles.Add(poly);
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x00096854 File Offset: 0x00094A54
		public void AddTriangle(DelaunayTriangle t)
		{
			this.mTriangles.Add(t);
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x00096862 File Offset: 0x00094A62
		public void AddTriangles(IEnumerable<DelaunayTriangle> list)
		{
			this.mTriangles.AddRange(list);
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x00096870 File Offset: 0x00094A70
		public void ClearTriangles()
		{
			if (this.mTriangles != null)
			{
				this.mTriangles.Clear();
			}
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x00096885 File Offset: 0x00094A85
		public bool IsPointInside(TriangulationPoint p)
		{
			return PolygonUtil.PointInPolygon2D(this, p);
		}

		// Token: 0x06001C42 RID: 7234 RVA: 0x00096890 File Offset: 0x00094A90
		public void Prepare(TriangulationContext tcx)
		{
			if (this.mTriangles == null)
			{
				this.mTriangles = new List<DelaunayTriangle>(this.mPoints.Count);
			}
			else
			{
				this.mTriangles.Clear();
			}
			for (int i = 0; i < this.mPoints.Count - 1; i++)
			{
				tcx.NewConstraint(this[i], this[i + 1]);
			}
			tcx.NewConstraint(this[base.Count - 1], this[0]);
			tcx.Points.AddRange(this);
			if (this.mHoles != null)
			{
				foreach (Polygon polygon in this.mHoles)
				{
					for (int j = 0; j < polygon.mPoints.Count - 1; j++)
					{
						tcx.NewConstraint(polygon[j], polygon[j + 1]);
					}
					tcx.NewConstraint(polygon[polygon.Count - 1], polygon[0]);
					tcx.Points.AddRange(polygon);
				}
			}
			if (this.mSteinerPoints != null)
			{
				tcx.Points.AddRange(this.mSteinerPoints);
			}
		}

		// Token: 0x04001713 RID: 5907
		protected Dictionary<uint, TriangulationPoint> mPointMap = new Dictionary<uint, TriangulationPoint>();

		// Token: 0x04001714 RID: 5908
		protected List<DelaunayTriangle> mTriangles;

		// Token: 0x04001719 RID: 5913
		private double mPrecision = TriangulationPoint.kVertexCodeDefaultPrecision;

		// Token: 0x0400171A RID: 5914
		protected List<Polygon> mHoles;

		// Token: 0x0400171B RID: 5915
		protected List<TriangulationPoint> mSteinerPoints;

		// Token: 0x0400171C RID: 5916
		protected PolygonPoint _last;
	}
}
