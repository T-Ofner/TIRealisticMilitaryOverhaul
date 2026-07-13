using System;
using System.Collections.Generic;

namespace Poly2Tri
{
	// Token: 0x020004BA RID: 1210
	public class DelaunayTriangle
	{
		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06001B4D RID: 6989 RVA: 0x000932B2 File Offset: 0x000914B2
		public FixedBitArray3 EdgeIsConstrained
		{
			get
			{
				return this.mEdgeIsConstrained;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06001B4E RID: 6990 RVA: 0x000932BA File Offset: 0x000914BA
		// (set) Token: 0x06001B4F RID: 6991 RVA: 0x000932C2 File Offset: 0x000914C2
		public bool IsInterior { get; set; }

		// Token: 0x06001B50 RID: 6992 RVA: 0x000932CB File Offset: 0x000914CB
		public DelaunayTriangle(TriangulationPoint p1, TriangulationPoint p2, TriangulationPoint p3)
		{
			this.Points[0] = p1;
			this.Points[1] = p2;
			this.Points[2] = p3;
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x000932FA File Offset: 0x000914FA
		public int IndexOf(TriangulationPoint p)
		{
			int num = this.Points.IndexOf(p);
			if (num == -1)
			{
				throw new Exception("Calling index with a point that doesn't exist in triangle");
			}
			return num;
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x00093317 File Offset: 0x00091517
		public int IndexCWFrom(TriangulationPoint p)
		{
			return (this.IndexOf(p) + 2) % 3;
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x00093324 File Offset: 0x00091524
		public int IndexCCWFrom(TriangulationPoint p)
		{
			return (this.IndexOf(p) + 1) % 3;
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x00093331 File Offset: 0x00091531
		public bool Contains(TriangulationPoint p)
		{
			return this.Points.Contains(p);
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x00093340 File Offset: 0x00091540
		private void MarkNeighbor(TriangulationPoint p1, TriangulationPoint p2, DelaunayTriangle t)
		{
			int num = this.EdgeIndex(p1, p2);
			if (num == -1)
			{
				throw new Exception("Error marking neighbors -- t doesn't contain edge p1-p2!");
			}
			this.Neighbors[num] = t;
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x00093374 File Offset: 0x00091574
		public void MarkNeighbor(DelaunayTriangle t)
		{
			bool flag = t.Contains(this.Points[0]);
			bool flag2 = t.Contains(this.Points[1]);
			bool flag3 = t.Contains(this.Points[2]);
			if (flag2 && flag3)
			{
				this.Neighbors[0] = t;
				t.MarkNeighbor(this.Points[1], this.Points[2], this);
				return;
			}
			if (flag && flag3)
			{
				this.Neighbors[1] = t;
				t.MarkNeighbor(this.Points[0], this.Points[2], this);
				return;
			}
			if (flag && flag2)
			{
				this.Neighbors[2] = t;
				t.MarkNeighbor(this.Points[0], this.Points[1], this);
				return;
			}
			throw new Exception("Failed to mark neighbor, doesn't share an edge!");
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x0009345C File Offset: 0x0009165C
		public void ClearNeighbors()
		{
			this.Neighbors[0] = (this.Neighbors[1] = (this.Neighbors[2] = null));
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x00093494 File Offset: 0x00091694
		public void ClearNeighbor(DelaunayTriangle triangle)
		{
			if (this.Neighbors[0] == triangle)
			{
				this.Neighbors[0] = null;
				return;
			}
			if (this.Neighbors[1] == triangle)
			{
				this.Neighbors[1] = null;
				return;
			}
			if (this.Neighbors[2] == triangle)
			{
				this.Neighbors[2] = null;
			}
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x000934F8 File Offset: 0x000916F8
		public void Clear()
		{
			for (int i = 0; i < 3; i++)
			{
				DelaunayTriangle delaunayTriangle = this.Neighbors[i];
				if (delaunayTriangle != null)
				{
					delaunayTriangle.ClearNeighbor(this);
				}
			}
			this.ClearNeighbors();
			this.Points[0] = (this.Points[1] = (this.Points[2] = null));
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x00093559 File Offset: 0x00091759
		public TriangulationPoint OppositePoint(DelaunayTriangle t, TriangulationPoint p)
		{
			return this.PointCWFrom(t.PointCWFrom(p));
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x00093568 File Offset: 0x00091768
		public DelaunayTriangle NeighborCWFrom(TriangulationPoint point)
		{
			return this.Neighbors[(this.Points.IndexOf(point) + 1) % 3];
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x00093585 File Offset: 0x00091785
		public DelaunayTriangle NeighborCCWFrom(TriangulationPoint point)
		{
			return this.Neighbors[(this.Points.IndexOf(point) + 2) % 3];
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x000935A2 File Offset: 0x000917A2
		public DelaunayTriangle NeighborAcrossFrom(TriangulationPoint point)
		{
			return this.Neighbors[this.Points.IndexOf(point)];
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x000935BB File Offset: 0x000917BB
		public TriangulationPoint PointCCWFrom(TriangulationPoint point)
		{
			return this.Points[(this.IndexOf(point) + 1) % 3];
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x000935D3 File Offset: 0x000917D3
		public TriangulationPoint PointCWFrom(TriangulationPoint point)
		{
			return this.Points[(this.IndexOf(point) + 2) % 3];
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x000935EC File Offset: 0x000917EC
		private void RotateCW()
		{
			TriangulationPoint triangulationPoint = this.Points[2];
			this.Points[2] = this.Points[1];
			this.Points[1] = this.Points[0];
			this.Points[0] = triangulationPoint;
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x00093643 File Offset: 0x00091843
		public void Legalize(TriangulationPoint oPoint, TriangulationPoint nPoint)
		{
			this.RotateCW();
			this.Points[this.IndexCCWFrom(oPoint)] = nPoint;
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x00093660 File Offset: 0x00091860
		public override string ToString()
		{
			string[] array = new string[5];
			int num = 0;
			TriangulationPoint triangulationPoint = this.Points[0];
			array[num] = ((triangulationPoint != null) ? triangulationPoint.ToString() : null);
			array[1] = ",";
			int num2 = 2;
			TriangulationPoint triangulationPoint2 = this.Points[1];
			array[num2] = ((triangulationPoint2 != null) ? triangulationPoint2.ToString() : null);
			array[3] = ",";
			int num3 = 4;
			TriangulationPoint triangulationPoint3 = this.Points[2];
			array[num3] = ((triangulationPoint3 != null) ? triangulationPoint3.ToString() : null);
			return string.Concat(array);
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x000936DC File Offset: 0x000918DC
		public void MarkNeighborEdges()
		{
			for (int i = 0; i < 3; i++)
			{
				if (this.EdgeIsConstrained[i] && this.Neighbors[i] != null)
				{
					this.Neighbors[i].MarkConstrainedEdge(this.Points[(i + 1) % 3], this.Points[(i + 2) % 3]);
				}
			}
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x00093748 File Offset: 0x00091948
		public void MarkEdge(DelaunayTriangle triangle)
		{
			for (int i = 0; i < 3; i++)
			{
				if (this.EdgeIsConstrained[i])
				{
					triangle.MarkConstrainedEdge(this.Points[(i + 1) % 3], this.Points[(i + 2) % 3]);
				}
			}
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x00093798 File Offset: 0x00091998
		public void MarkEdge(List<DelaunayTriangle> tList)
		{
			foreach (DelaunayTriangle delaunayTriangle in tList)
			{
				for (int i = 0; i < 3; i++)
				{
					if (delaunayTriangle.EdgeIsConstrained[i])
					{
						this.MarkConstrainedEdge(delaunayTriangle.Points[(i + 1) % 3], delaunayTriangle.Points[(i + 2) % 3]);
					}
				}
			}
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x00093824 File Offset: 0x00091A24
		public void MarkConstrainedEdge(int index)
		{
			this.mEdgeIsConstrained[index] = true;
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x00093833 File Offset: 0x00091A33
		public void MarkConstrainedEdge(DTSweepConstraint edge)
		{
			this.MarkConstrainedEdge(edge.P, edge.Q);
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x00093848 File Offset: 0x00091A48
		public void MarkConstrainedEdge(TriangulationPoint p, TriangulationPoint q)
		{
			int num = this.EdgeIndex(p, q);
			if (num != -1)
			{
				this.mEdgeIsConstrained[num] = true;
			}
		}

		// Token: 0x06001B69 RID: 7017 RVA: 0x00093870 File Offset: 0x00091A70
		public double Area()
		{
			double num = this.Points[0].X - this.Points[1].X;
			double num2 = this.Points[2].Y - this.Points[1].Y;
			return Math.Abs(num * num2 * 0.5);
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x000938D8 File Offset: 0x00091AD8
		public TriangulationPoint Centroid()
		{
			double num = (this.Points[0].X + this.Points[1].X + this.Points[2].X) / 3.0;
			double num2 = (this.Points[0].Y + this.Points[1].Y + this.Points[2].Y) / 3.0;
			return new TriangulationPoint(num, num2);
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x0009396C File Offset: 0x00091B6C
		public int EdgeIndex(TriangulationPoint p1, TriangulationPoint p2)
		{
			int num = this.Points.IndexOf(p1);
			int num2 = this.Points.IndexOf(p2);
			bool flag = num == 0 || num2 == 0;
			bool flag2 = num == 1 || num2 == 1;
			bool flag3 = num == 2 || num2 == 2;
			if (flag2 && flag3)
			{
				return 0;
			}
			if (flag && flag3)
			{
				return 1;
			}
			if (flag && flag2)
			{
				return 2;
			}
			return -1;
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x000939CC File Offset: 0x00091BCC
		public bool GetConstrainedEdgeCCW(TriangulationPoint p)
		{
			return this.EdgeIsConstrained[(this.IndexOf(p) + 2) % 3];
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x000939F4 File Offset: 0x00091BF4
		public bool GetConstrainedEdgeCW(TriangulationPoint p)
		{
			return this.EdgeIsConstrained[(this.IndexOf(p) + 1) % 3];
		}

		// Token: 0x06001B6E RID: 7022 RVA: 0x00093A1C File Offset: 0x00091C1C
		public bool GetConstrainedEdgeAcross(TriangulationPoint p)
		{
			return this.EdgeIsConstrained[this.IndexOf(p)];
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x00093A3E File Offset: 0x00091C3E
		protected void SetConstrainedEdge(int idx, bool ce)
		{
			this.mEdgeIsConstrained[idx] = ce;
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x00093A50 File Offset: 0x00091C50
		public void SetConstrainedEdgeCCW(TriangulationPoint p, bool ce)
		{
			int num = (this.IndexOf(p) + 2) % 3;
			this.SetConstrainedEdge(num, ce);
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x00093A74 File Offset: 0x00091C74
		public void SetConstrainedEdgeCW(TriangulationPoint p, bool ce)
		{
			int num = (this.IndexOf(p) + 1) % 3;
			this.SetConstrainedEdge(num, ce);
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x00093A98 File Offset: 0x00091C98
		public void SetConstrainedEdgeAcross(TriangulationPoint p, bool ce)
		{
			int num = this.IndexOf(p);
			this.SetConstrainedEdge(num, ce);
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x00093AB5 File Offset: 0x00091CB5
		public bool GetDelaunayEdgeCCW(TriangulationPoint p)
		{
			return this.EdgeIsDelaunay[(this.IndexOf(p) + 2) % 3];
		}

		// Token: 0x06001B74 RID: 7028 RVA: 0x00093ACD File Offset: 0x00091CCD
		public bool GetDelaunayEdgeCW(TriangulationPoint p)
		{
			return this.EdgeIsDelaunay[(this.IndexOf(p) + 1) % 3];
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x00093AE5 File Offset: 0x00091CE5
		public bool GetDelaunayEdgeAcross(TriangulationPoint p)
		{
			return this.EdgeIsDelaunay[this.IndexOf(p)];
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x00093AF9 File Offset: 0x00091CF9
		public void SetDelaunayEdgeCCW(TriangulationPoint p, bool ce)
		{
			this.EdgeIsDelaunay[(this.IndexOf(p) + 2) % 3] = ce;
		}

		// Token: 0x06001B77 RID: 7031 RVA: 0x00093B12 File Offset: 0x00091D12
		public void SetDelaunayEdgeCW(TriangulationPoint p, bool ce)
		{
			this.EdgeIsDelaunay[(this.IndexOf(p) + 1) % 3] = ce;
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x00093B2B File Offset: 0x00091D2B
		public void SetDelaunayEdgeAcross(TriangulationPoint p, bool ce)
		{
			this.EdgeIsDelaunay[this.IndexOf(p)] = ce;
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x00093B40 File Offset: 0x00091D40
		public bool GetEdge(int idx, out DTSweepConstraint edge)
		{
			edge = null;
			if (idx < 0 || idx > 2)
			{
				return false;
			}
			TriangulationPoint triangulationPoint = this.Points[(idx + 1) % 3];
			TriangulationPoint triangulationPoint2 = this.Points[(idx + 2) % 3];
			return triangulationPoint.GetEdge(triangulationPoint2, out edge) || triangulationPoint2.GetEdge(triangulationPoint, out edge);
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x00093B98 File Offset: 0x00091D98
		public bool GetEdgeCCW(TriangulationPoint p, out DTSweepConstraint edge)
		{
			int num = (this.IndexOf(p) + 2) % 3;
			return this.GetEdge(num, out edge);
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x00093BBC File Offset: 0x00091DBC
		public bool GetEdgeCW(TriangulationPoint p, out DTSweepConstraint edge)
		{
			int num = (this.IndexOf(p) + 1) % 3;
			return this.GetEdge(num, out edge);
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x00093BE0 File Offset: 0x00091DE0
		public bool GetEdgeAcross(TriangulationPoint p, out DTSweepConstraint edge)
		{
			int num = this.IndexOf(p);
			return this.GetEdge(num, out edge);
		}

		// Token: 0x040016E7 RID: 5863
		public FixedArray3<TriangulationPoint> Points;

		// Token: 0x040016E8 RID: 5864
		public FixedArray3<DelaunayTriangle> Neighbors;

		// Token: 0x040016E9 RID: 5865
		private FixedBitArray3 mEdgeIsConstrained;

		// Token: 0x040016EA RID: 5866
		public FixedBitArray3 EdgeIsDelaunay;
	}
}
