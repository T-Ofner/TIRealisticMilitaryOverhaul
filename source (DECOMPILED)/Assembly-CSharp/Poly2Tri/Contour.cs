using System;
using System.Collections;
using System.Collections.Generic;

namespace Poly2Tri
{
	// Token: 0x020004C7 RID: 1223
	public class Contour : Point2DList, ITriangulatable, IEnumerable<TriangulationPoint>, IEnumerable, IList<TriangulationPoint>, ICollection<TriangulationPoint>
	{
		// Token: 0x170003D6 RID: 982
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

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001BE6 RID: 7142 RVA: 0x00095887 File Offset: 0x00093A87
		// (set) Token: 0x06001BE7 RID: 7143 RVA: 0x0009588F File Offset: 0x00093A8F
		public string Name
		{
			get
			{
				return this.mName;
			}
			set
			{
				this.mName = value;
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06001BE8 RID: 7144 RVA: 0x00095898 File Offset: 0x00093A98
		// (set) Token: 0x06001BE9 RID: 7145 RVA: 0x000958A4 File Offset: 0x00093AA4
		public IList<DelaunayTriangle> Triangles
		{
			get
			{
				throw new NotImplementedException("PolyHole.Triangles should never get called");
			}
			private set
			{
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06001BEA RID: 7146 RVA: 0x000958A6 File Offset: 0x00093AA6
		public TriangulationMode TriangulationMode
		{
			get
			{
				return this.mParent.TriangulationMode;
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001BEB RID: 7147 RVA: 0x000958B3 File Offset: 0x00093AB3
		// (set) Token: 0x06001BEC RID: 7148 RVA: 0x000958C0 File Offset: 0x00093AC0
		public string FileName
		{
			get
			{
				return this.mParent.FileName;
			}
			set
			{
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001BED RID: 7149 RVA: 0x000958C2 File Offset: 0x00093AC2
		// (set) Token: 0x06001BEE RID: 7150 RVA: 0x000958CF File Offset: 0x00093ACF
		public bool DisplayFlipX
		{
			get
			{
				return this.mParent.DisplayFlipX;
			}
			set
			{
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06001BEF RID: 7151 RVA: 0x000958D1 File Offset: 0x00093AD1
		// (set) Token: 0x06001BF0 RID: 7152 RVA: 0x000958DE File Offset: 0x00093ADE
		public bool DisplayFlipY
		{
			get
			{
				return this.mParent.DisplayFlipY;
			}
			set
			{
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06001BF1 RID: 7153 RVA: 0x000958E0 File Offset: 0x00093AE0
		// (set) Token: 0x06001BF2 RID: 7154 RVA: 0x000958ED File Offset: 0x00093AED
		public float DisplayRotate
		{
			get
			{
				return this.mParent.DisplayRotate;
			}
			set
			{
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06001BF3 RID: 7155 RVA: 0x000958EF File Offset: 0x00093AEF
		// (set) Token: 0x06001BF4 RID: 7156 RVA: 0x000958FC File Offset: 0x00093AFC
		public double Precision
		{
			get
			{
				return this.mParent.Precision;
			}
			set
			{
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001BF5 RID: 7157 RVA: 0x000958FE File Offset: 0x00093AFE
		public double MinX
		{
			get
			{
				return this.mBoundingBox.MinX;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06001BF6 RID: 7158 RVA: 0x0009590B File Offset: 0x00093B0B
		public double MaxX
		{
			get
			{
				return this.mBoundingBox.MaxX;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06001BF7 RID: 7159 RVA: 0x00095918 File Offset: 0x00093B18
		public double MinY
		{
			get
			{
				return this.mBoundingBox.MinY;
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06001BF8 RID: 7160 RVA: 0x00095925 File Offset: 0x00093B25
		public double MaxY
		{
			get
			{
				return this.mBoundingBox.MaxY;
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06001BF9 RID: 7161 RVA: 0x00095932 File Offset: 0x00093B32
		public Rect2D Bounds
		{
			get
			{
				return this.mBoundingBox;
			}
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x0009593A File Offset: 0x00093B3A
		public Contour(ITriangulatable parent)
		{
			this.mParent = parent;
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x0009595F File Offset: 0x00093B5F
		public Contour(ITriangulatable parent, IList<TriangulationPoint> points, Point2DList.WindingOrderType windingOrder)
		{
			this.mParent = parent;
			this.AddRange(points, windingOrder);
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x0009598C File Offset: 0x00093B8C
		public override string ToString()
		{
			return this.mName + " : " + base.ToString();
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x000959A4 File Offset: 0x00093BA4
		IEnumerator<TriangulationPoint> IEnumerable<TriangulationPoint>.GetEnumerator()
		{
			return new TriangulationPointEnumerator(this.mPoints);
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x000959B1 File Offset: 0x00093BB1
		public int IndexOf(TriangulationPoint p)
		{
			return this.mPoints.IndexOf(p);
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x000959BF File Offset: 0x00093BBF
		public void Add(TriangulationPoint p)
		{
			this.Add(p, -1, true);
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x000959CC File Offset: 0x00093BCC
		protected override void Add(Point2D p, int idx, bool bCalcWindingOrderAndEpsilon)
		{
			TriangulationPoint triangulationPoint;
			if (p is TriangulationPoint)
			{
				triangulationPoint = p as TriangulationPoint;
			}
			else
			{
				triangulationPoint = new TriangulationPoint(p.X, p.Y);
			}
			if (idx < 0)
			{
				this.mPoints.Add(triangulationPoint);
			}
			else
			{
				this.mPoints.Insert(idx, triangulationPoint);
			}
			this.mBoundingBox.AddPoint(triangulationPoint);
			if (bCalcWindingOrderAndEpsilon)
			{
				if (this.mWindingOrder == Point2DList.WindingOrderType.Unknown)
				{
					this.mWindingOrder = base.CalculateWindingOrder();
				}
				this.mEpsilon = base.CalculateEpsilon();
			}
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x00095A50 File Offset: 0x00093C50
		public override void AddRange(IEnumerator<Point2D> iter, Point2DList.WindingOrderType windingOrder)
		{
			if (iter == null)
			{
				return;
			}
			if (this.mWindingOrder == Point2DList.WindingOrderType.Unknown && base.Count == 0)
			{
				this.mWindingOrder = windingOrder;
			}
			bool flag = base.WindingOrder != Point2DList.WindingOrderType.Unknown && windingOrder != Point2DList.WindingOrderType.Unknown && base.WindingOrder != windingOrder;
			bool flag2 = true;
			int count = this.mPoints.Count;
			iter.Reset();
			while (iter.MoveNext())
			{
				TriangulationPoint triangulationPoint;
				if (iter.Current is TriangulationPoint)
				{
					triangulationPoint = iter.Current as TriangulationPoint;
				}
				else
				{
					triangulationPoint = new TriangulationPoint(iter.Current.X, iter.Current.Y);
				}
				if (!flag2)
				{
					flag2 = true;
					this.mPoints.Add(triangulationPoint);
				}
				else if (flag)
				{
					this.mPoints.Insert(count, triangulationPoint);
				}
				else
				{
					this.mPoints.Add(triangulationPoint);
				}
				this.mBoundingBox.AddPoint(iter.Current);
			}
			if (this.mWindingOrder == Point2DList.WindingOrderType.Unknown && windingOrder == Point2DList.WindingOrderType.Unknown)
			{
				this.mWindingOrder = base.CalculateWindingOrder();
			}
			this.mEpsilon = base.CalculateEpsilon();
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x00095B58 File Offset: 0x00093D58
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

		// Token: 0x06001C03 RID: 7171 RVA: 0x00095BFA File Offset: 0x00093DFA
		public void Insert(int idx, TriangulationPoint p)
		{
			this.Add(p, idx, true);
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x00095C05 File Offset: 0x00093E05
		public bool Remove(TriangulationPoint p)
		{
			return this.Remove(p);
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x00095C0E File Offset: 0x00093E0E
		public bool Contains(TriangulationPoint p)
		{
			return this.mPoints.Contains(p);
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x00095C1C File Offset: 0x00093E1C
		public void CopyTo(TriangulationPoint[] array, int arrayIndex)
		{
			int num = Math.Min(base.Count, array.Length - arrayIndex);
			for (int i = 0; i < num; i++)
			{
				array[arrayIndex + i] = this.mPoints[i] as TriangulationPoint;
			}
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x00095C5C File Offset: 0x00093E5C
		protected void AddHole(Contour c)
		{
			c.mParent = this;
			this.mHoles.Add(c);
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x00095C74 File Offset: 0x00093E74
		public int GetNumHoles(bool parentIsHole)
		{
			int num = (parentIsHole ? 0 : 1);
			foreach (Contour contour in this.mHoles)
			{
				num += contour.GetNumHoles(!parentIsHole);
			}
			return num;
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x00095CD8 File Offset: 0x00093ED8
		public int GetNumHoles()
		{
			return this.mHoles.Count;
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x00095CE5 File Offset: 0x00093EE5
		public Contour GetHole(int idx)
		{
			if (idx < 0 || idx >= this.mHoles.Count)
			{
				return null;
			}
			return this.mHoles[idx];
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x00095D08 File Offset: 0x00093F08
		public void GetActualHoles(bool parentIsHole, ref List<Contour> holes)
		{
			if (parentIsHole)
			{
				holes.Add(this);
			}
			foreach (Contour contour in this.mHoles)
			{
				contour.GetActualHoles(!parentIsHole, ref holes);
			}
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x00095D68 File Offset: 0x00093F68
		public List<Contour>.Enumerator GetHoleEnumerator()
		{
			return this.mHoles.GetEnumerator();
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x00095D78 File Offset: 0x00093F78
		public void InitializeHoles(ConstrainedPointSet cps)
		{
			Contour.InitializeHoles(this.mHoles, this, cps);
			foreach (Contour contour in this.mHoles)
			{
				contour.InitializeHoles(cps);
			}
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x00095DD8 File Offset: 0x00093FD8
		public static void InitializeHoles(List<Contour> holes, ITriangulatable parent, ConstrainedPointSet cps)
		{
			int num = holes.Count;
			int i;
			for (i = 0; i < num; i++)
			{
				int j = i + 1;
				while (j < num)
				{
					if (PolygonUtil.PolygonsAreSame2D(holes[i], holes[j]))
					{
						holes.RemoveAt(j);
						num--;
					}
					else
					{
						j++;
					}
				}
			}
			i = 0;
			while (i < num)
			{
				bool flag = true;
				int k = i + 1;
				while (k < num)
				{
					if (PolygonUtil.PolygonContainsPolygon(holes[i], holes[i].Bounds, holes[k], holes[k].Bounds, false))
					{
						holes[i].AddHole(holes[k]);
						holes.RemoveAt(k);
						num--;
					}
					else
					{
						if (PolygonUtil.PolygonContainsPolygon(holes[k], holes[k].Bounds, holes[i], holes[i].Bounds, false))
						{
							holes[k].AddHole(holes[i]);
							holes.RemoveAt(i);
							num--;
							flag = false;
							break;
						}
						if (PolygonUtil.PolygonsIntersect2D(holes[i], holes[i].Bounds, holes[k], holes[k].Bounds))
						{
							PolygonOperationContext polygonOperationContext = new PolygonOperationContext();
							if (!polygonOperationContext.Init(PolygonUtil.PolyOperation.Union | PolygonUtil.PolyOperation.Intersect, holes[i], holes[k]))
							{
								if (polygonOperationContext.mError == PolygonUtil.PolyUnionError.Poly1InsidePoly2)
								{
									holes[k].AddHole(holes[i]);
									holes.RemoveAt(i);
									num--;
									flag = false;
									break;
								}
								throw new Exception("PolygonOperationContext.Init had an error during initialization");
							}
							else
							{
								if (PolygonUtil.PolygonOperation(polygonOperationContext) != PolygonUtil.PolyUnionError.None)
								{
									throw new Exception("PolygonOperation had an error!");
								}
								Point2DList union = polygonOperationContext.Union;
								Point2DList intersect = polygonOperationContext.Intersect;
								Contour contour = new Contour(parent);
								contour.AddRange(union);
								contour.Name = string.Concat(new string[]
								{
									"(",
									holes[i].Name,
									" UNION ",
									holes[k].Name,
									")"
								});
								contour.WindingOrder = Point2DList.WindingOrderType.CCW;
								int num2 = holes[i].GetNumHoles();
								for (int l = 0; l < num2; l++)
								{
									contour.AddHole(holes[i].GetHole(l));
								}
								num2 = holes[k].GetNumHoles();
								for (int m = 0; m < num2; m++)
								{
									contour.AddHole(holes[k].GetHole(m));
								}
								Contour contour2 = new Contour(contour);
								contour2.AddRange(intersect);
								contour2.Name = string.Concat(new string[]
								{
									"(",
									holes[i].Name,
									" INTERSECT ",
									holes[k].Name,
									")"
								});
								contour2.WindingOrder = Point2DList.WindingOrderType.CCW;
								contour.AddHole(contour2);
								holes[i] = contour;
								holes.RemoveAt(k);
								num--;
								k = i + 1;
							}
						}
						else
						{
							k++;
						}
					}
				}
				if (flag)
				{
					i++;
				}
			}
			num = holes.Count;
			for (i = 0; i < num; i++)
			{
				int count = holes[i].Count;
				for (int n = 0; n < count; n++)
				{
					int num3 = holes[i].NextIndex(n);
					uint num4 = TriangulationConstraint.CalculateContraintCode(holes[i][n], holes[i][num3]);
					TriangulationConstraint triangulationConstraint = null;
					if (!cps.TryGetConstraint(num4, out triangulationConstraint))
					{
						triangulationConstraint = new TriangulationConstraint(holes[i][n], holes[i][num3]);
						cps.AddConstraint(triangulationConstraint);
					}
					if (holes[i][n].VertexCode == triangulationConstraint.P.VertexCode)
					{
						holes[i][n] = triangulationConstraint.P;
					}
					else if (holes[i][num3].VertexCode == triangulationConstraint.P.VertexCode)
					{
						holes[i][num3] = triangulationConstraint.P;
					}
					if (holes[i][n].VertexCode == triangulationConstraint.Q.VertexCode)
					{
						holes[i][n] = triangulationConstraint.Q;
					}
					else if (holes[i][num3].VertexCode == triangulationConstraint.Q.VertexCode)
					{
						holes[i][num3] = triangulationConstraint.Q;
					}
				}
			}
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x00096294 File Offset: 0x00094494
		public void Prepare(TriangulationContext tcx)
		{
			throw new NotImplementedException("PolyHole.Prepare should never get called");
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x000962A0 File Offset: 0x000944A0
		public void AddTriangle(DelaunayTriangle t)
		{
			throw new NotImplementedException("PolyHole.AddTriangle should never get called");
		}

		// Token: 0x06001C11 RID: 7185 RVA: 0x000962AC File Offset: 0x000944AC
		public void AddTriangles(IEnumerable<DelaunayTriangle> list)
		{
			throw new NotImplementedException("PolyHole.AddTriangles should never get called");
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x000962B8 File Offset: 0x000944B8
		public void ClearTriangles()
		{
			throw new NotImplementedException("PolyHole.ClearTriangles should never get called");
		}

		// Token: 0x06001C13 RID: 7187 RVA: 0x000962C4 File Offset: 0x000944C4
		public Point2D FindPointInContour()
		{
			if (base.Count < 3)
			{
				return null;
			}
			Point2D centroid = base.GetCentroid();
			if (this.IsPointInsideContour(centroid))
			{
				return centroid;
			}
			Random random = new Random();
			do
			{
				centroid.X = random.NextDouble() * (this.MaxX - this.MinX) + this.MinX;
				centroid.Y = random.NextDouble() * (this.MaxY - this.MinY) + this.MinY;
			}
			while (!this.IsPointInsideContour(centroid));
			return centroid;
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x00096340 File Offset: 0x00094540
		public bool IsPointInsideContour(Point2D p)
		{
			if (PolygonUtil.PointInPolygon2D(this, p))
			{
				using (List<Contour>.Enumerator enumerator = this.mHoles.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsPointInsideContour(p))
						{
							return false;
						}
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x04001710 RID: 5904
		private List<Contour> mHoles = new List<Contour>();

		// Token: 0x04001711 RID: 5905
		private ITriangulatable mParent;

		// Token: 0x04001712 RID: 5906
		private string mName = "";
	}
}
