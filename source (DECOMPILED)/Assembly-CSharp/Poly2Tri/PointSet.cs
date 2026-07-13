using System;
using System.Collections;
using System.Collections.Generic;

namespace Poly2Tri
{
	// Token: 0x020004D0 RID: 1232
	public class PointSet : Point2DList, ITriangulatable, IEnumerable<TriangulationPoint>, IEnumerable, IList<TriangulationPoint>, ICollection<TriangulationPoint>
	{
		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06001C9D RID: 7325 RVA: 0x00099185 File Offset: 0x00097385
		// (set) Token: 0x06001C9E RID: 7326 RVA: 0x00099188 File Offset: 0x00097388
		public IList<TriangulationPoint> Points
		{
			get
			{
				return this;
			}
			private set
			{
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06001C9F RID: 7327 RVA: 0x0009918A File Offset: 0x0009738A
		// (set) Token: 0x06001CA0 RID: 7328 RVA: 0x00099192 File Offset: 0x00097392
		public IList<DelaunayTriangle> Triangles { get; private set; }

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06001CA1 RID: 7329 RVA: 0x0009919B File Offset: 0x0009739B
		// (set) Token: 0x06001CA2 RID: 7330 RVA: 0x000991A3 File Offset: 0x000973A3
		public string FileName { get; set; }

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06001CA3 RID: 7331 RVA: 0x000991AC File Offset: 0x000973AC
		// (set) Token: 0x06001CA4 RID: 7332 RVA: 0x000991B4 File Offset: 0x000973B4
		public bool DisplayFlipX { get; set; }

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06001CA5 RID: 7333 RVA: 0x000991BD File Offset: 0x000973BD
		// (set) Token: 0x06001CA6 RID: 7334 RVA: 0x000991C5 File Offset: 0x000973C5
		public bool DisplayFlipY { get; set; }

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06001CA7 RID: 7335 RVA: 0x000991CE File Offset: 0x000973CE
		// (set) Token: 0x06001CA8 RID: 7336 RVA: 0x000991D6 File Offset: 0x000973D6
		public float DisplayRotate { get; set; }

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06001CA9 RID: 7337 RVA: 0x000991DF File Offset: 0x000973DF
		// (set) Token: 0x06001CAA RID: 7338 RVA: 0x000991E7 File Offset: 0x000973E7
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

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06001CAB RID: 7339 RVA: 0x000991F0 File Offset: 0x000973F0
		public double MinX
		{
			get
			{
				return this.mBoundingBox.MinX;
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06001CAC RID: 7340 RVA: 0x000991FD File Offset: 0x000973FD
		public double MaxX
		{
			get
			{
				return this.mBoundingBox.MaxX;
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06001CAD RID: 7341 RVA: 0x0009920A File Offset: 0x0009740A
		public double MinY
		{
			get
			{
				return this.mBoundingBox.MinY;
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06001CAE RID: 7342 RVA: 0x00099217 File Offset: 0x00097417
		public double MaxY
		{
			get
			{
				return this.mBoundingBox.MaxY;
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06001CAF RID: 7343 RVA: 0x00099224 File Offset: 0x00097424
		public Rect2D Bounds
		{
			get
			{
				return this.mBoundingBox;
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06001CB0 RID: 7344 RVA: 0x0009922C File Offset: 0x0009742C
		public virtual TriangulationMode TriangulationMode
		{
			get
			{
				return TriangulationMode.Unconstrained;
			}
		}

		// Token: 0x1700040D RID: 1037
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

		// Token: 0x06001CB3 RID: 7347 RVA: 0x00099254 File Offset: 0x00097454
		public PointSet(List<TriangulationPoint> bounds)
		{
			foreach (TriangulationPoint triangulationPoint in bounds)
			{
				this.Add(triangulationPoint, -1, false);
				this.mBoundingBox.AddPoint(triangulationPoint);
			}
			this.mEpsilon = base.CalculateEpsilon();
			this.mWindingOrder = Point2DList.WindingOrderType.Unknown;
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x000992E0 File Offset: 0x000974E0
		IEnumerator<TriangulationPoint> IEnumerable<TriangulationPoint>.GetEnumerator()
		{
			return new TriangulationPointEnumerator(this.mPoints);
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x000992ED File Offset: 0x000974ED
		public int IndexOf(TriangulationPoint p)
		{
			return this.mPoints.IndexOf(p);
		}

		// Token: 0x06001CB6 RID: 7350 RVA: 0x000992FB File Offset: 0x000974FB
		public override void Add(Point2D p)
		{
			this.Add(p as TriangulationPoint, -1, false);
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x0009930C File Offset: 0x0009750C
		public virtual void Add(TriangulationPoint p)
		{
			this.Add(p, -1, false);
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x00099318 File Offset: 0x00097518
		protected override void Add(Point2D p, int idx, bool constrainToBounds)
		{
			this.Add(p as TriangulationPoint, idx, constrainToBounds);
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x0009932C File Offset: 0x0009752C
		protected bool Add(TriangulationPoint p, int idx, bool constrainToBounds)
		{
			if (p == null)
			{
				return false;
			}
			if (constrainToBounds)
			{
				this.ConstrainPointToBounds(p);
			}
			if (this.mPointMap.ContainsKey(p.VertexCode))
			{
				return true;
			}
			this.mPointMap.Add(p.VertexCode, p);
			if (idx < 0)
			{
				this.mPoints.Add(p);
			}
			else
			{
				this.mPoints.Insert(idx, p);
			}
			return true;
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x00099390 File Offset: 0x00097590
		public override void AddRange(IEnumerator<Point2D> iter, Point2DList.WindingOrderType windingOrder)
		{
			if (iter == null)
			{
				return;
			}
			iter.Reset();
			while (iter.MoveNext())
			{
				Point2D point2D = iter.Current;
				this.Add(point2D);
			}
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x000993B4 File Offset: 0x000975B4
		public virtual bool AddRange(List<TriangulationPoint> points)
		{
			bool flag = true;
			foreach (TriangulationPoint triangulationPoint in points)
			{
				flag = this.Add(triangulationPoint, -1, false) && flag;
			}
			return flag;
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x0009940C File Offset: 0x0009760C
		public bool TryGetPoint(double x, double y, out TriangulationPoint p)
		{
			uint num = TriangulationPoint.CreateVertexCode(x, y, this.Precision);
			return this.mPointMap.TryGetValue(num, out p);
		}

		// Token: 0x06001CBD RID: 7357 RVA: 0x00099439 File Offset: 0x00097639
		public void Insert(int idx, TriangulationPoint item)
		{
			this.mPoints.Insert(idx, item);
		}

		// Token: 0x06001CBE RID: 7358 RVA: 0x00099448 File Offset: 0x00097648
		public override bool Remove(Point2D p)
		{
			return this.mPoints.Remove(p);
		}

		// Token: 0x06001CBF RID: 7359 RVA: 0x00099456 File Offset: 0x00097656
		public bool Remove(TriangulationPoint p)
		{
			return this.mPoints.Remove(p);
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x00099464 File Offset: 0x00097664
		public override void RemoveAt(int idx)
		{
			if (idx < 0 || idx >= base.Count)
			{
				return;
			}
			this.mPoints.RemoveAt(idx);
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x00099480 File Offset: 0x00097680
		public bool Contains(TriangulationPoint p)
		{
			return this.mPoints.Contains(p);
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x00099490 File Offset: 0x00097690
		public void CopyTo(TriangulationPoint[] array, int arrayIndex)
		{
			int num = Math.Min(base.Count, array.Length - arrayIndex);
			for (int i = 0; i < num; i++)
			{
				array[arrayIndex + i] = this.mPoints[i] as TriangulationPoint;
			}
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x000994D0 File Offset: 0x000976D0
		protected bool ConstrainPointToBounds(Point2D p)
		{
			double x = p.X;
			double y = p.Y;
			p.X = Math.Max(this.MinX, p.X);
			p.X = Math.Min(this.MaxX, p.X);
			p.Y = Math.Max(this.MinY, p.Y);
			p.Y = Math.Min(this.MaxY, p.Y);
			return p.X != x || p.Y != y;
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x00099560 File Offset: 0x00097760
		protected bool ConstrainPointToBounds(TriangulationPoint p)
		{
			double x = p.X;
			double y = p.Y;
			p.X = Math.Max(this.MinX, p.X);
			p.X = Math.Min(this.MaxX, p.X);
			p.Y = Math.Max(this.MinY, p.Y);
			p.Y = Math.Min(this.MaxY, p.Y);
			return p.X != x || p.Y != y;
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x000995EE File Offset: 0x000977EE
		public virtual void AddTriangle(DelaunayTriangle t)
		{
			this.Triangles.Add(t);
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x000995FC File Offset: 0x000977FC
		public void AddTriangles(IEnumerable<DelaunayTriangle> list)
		{
			foreach (DelaunayTriangle delaunayTriangle in list)
			{
				this.AddTriangle(delaunayTriangle);
			}
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x00099644 File Offset: 0x00097844
		public void ClearTriangles()
		{
			this.Triangles.Clear();
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x00099651 File Offset: 0x00097851
		public virtual bool Initialize()
		{
			return true;
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x00099654 File Offset: 0x00097854
		public virtual void Prepare(TriangulationContext tcx)
		{
			if (this.Triangles == null)
			{
				this.Triangles = new List<DelaunayTriangle>(this.Points.Count);
			}
			else
			{
				this.Triangles.Clear();
			}
			tcx.Points.AddRange(this.Points);
		}

		// Token: 0x04001733 RID: 5939
		protected Dictionary<uint, TriangulationPoint> mPointMap = new Dictionary<uint, TriangulationPoint>();

		// Token: 0x04001739 RID: 5945
		protected double mPrecision = TriangulationPoint.kVertexCodeDefaultPrecision;
	}
}
