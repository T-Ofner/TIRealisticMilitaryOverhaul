using System;

namespace Poly2Tri
{
	// Token: 0x020004C0 RID: 1216
	public class DTSweepContext : TriangulationContext
	{
		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06001BAC RID: 7084 RVA: 0x00095390 File Offset: 0x00093590
		// (set) Token: 0x06001BAD RID: 7085 RVA: 0x00095398 File Offset: 0x00093598
		public TriangulationPoint Head { get; set; }

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06001BAE RID: 7086 RVA: 0x000953A1 File Offset: 0x000935A1
		// (set) Token: 0x06001BAF RID: 7087 RVA: 0x000953A9 File Offset: 0x000935A9
		public TriangulationPoint Tail { get; set; }

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06001BB0 RID: 7088 RVA: 0x000953B2 File Offset: 0x000935B2
		public override TriangulationAlgorithm Algorithm
		{
			get
			{
				return TriangulationAlgorithm.DTSweep;
			}
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x000953B5 File Offset: 0x000935B5
		public DTSweepContext()
		{
			this.Clear();
		}

		// Token: 0x06001BB2 RID: 7090 RVA: 0x000953EF File Offset: 0x000935EF
		public void RemoveFromList(DelaunayTriangle triangle)
		{
			this.Triangles.Remove(triangle);
		}

		// Token: 0x06001BB3 RID: 7091 RVA: 0x000953FE File Offset: 0x000935FE
		public void MeshClean(DelaunayTriangle triangle)
		{
			this.MeshCleanReq(triangle);
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x00095408 File Offset: 0x00093608
		private void MeshCleanReq(DelaunayTriangle triangle)
		{
			if (triangle != null && !triangle.IsInterior)
			{
				triangle.IsInterior = true;
				base.Triangulatable.AddTriangle(triangle);
				for (int i = 0; i < 3; i++)
				{
					if (!triangle.EdgeIsConstrained[i])
					{
						this.MeshCleanReq(triangle.Neighbors[i]);
					}
				}
			}
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x00095462 File Offset: 0x00093662
		public override void Clear()
		{
			base.Clear();
			this.Triangles.Clear();
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x00095475 File Offset: 0x00093675
		public void AddNode(AdvancingFrontNode node)
		{
			this.Front.AddNode(node);
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x00095483 File Offset: 0x00093683
		public void RemoveNode(AdvancingFrontNode node)
		{
			this.Front.RemoveNode(node);
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x00095491 File Offset: 0x00093691
		public AdvancingFrontNode LocateNode(TriangulationPoint point)
		{
			return this.Front.LocateNode(point);
		}

		// Token: 0x06001BB9 RID: 7097 RVA: 0x000954A0 File Offset: 0x000936A0
		public void CreateAdvancingFront()
		{
			DelaunayTriangle delaunayTriangle = new DelaunayTriangle(this.Points[0], this.Tail, this.Head);
			this.Triangles.Add(delaunayTriangle);
			AdvancingFrontNode advancingFrontNode = new AdvancingFrontNode(delaunayTriangle.Points[1]);
			advancingFrontNode.Triangle = delaunayTriangle;
			AdvancingFrontNode advancingFrontNode2 = new AdvancingFrontNode(delaunayTriangle.Points[0]);
			advancingFrontNode2.Triangle = delaunayTriangle;
			AdvancingFrontNode advancingFrontNode3 = new AdvancingFrontNode(delaunayTriangle.Points[2]);
			this.Front = new AdvancingFront(advancingFrontNode, advancingFrontNode3);
			this.Front.AddNode(advancingFrontNode2);
			this.Front.Head.Next = advancingFrontNode2;
			advancingFrontNode2.Next = this.Front.Tail;
			advancingFrontNode2.Prev = this.Front.Head;
			this.Front.Tail.Prev = advancingFrontNode2;
		}

		// Token: 0x06001BBA RID: 7098 RVA: 0x00095578 File Offset: 0x00093778
		public void MapTriangleToNodes(DelaunayTriangle t)
		{
			for (int i = 0; i < 3; i++)
			{
				if (t.Neighbors[i] == null)
				{
					AdvancingFrontNode advancingFrontNode = this.Front.LocatePoint(t.PointCWFrom(t.Points[i]));
					if (advancingFrontNode != null)
					{
						advancingFrontNode.Triangle = t;
					}
				}
			}
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x000955C8 File Offset: 0x000937C8
		public override void PrepareTriangulation(ITriangulatable t)
		{
			base.PrepareTriangulation(t);
			double num2;
			double num = (num2 = this.Points[0].X);
			double num4;
			double num3 = (num4 = this.Points[0].Y);
			foreach (TriangulationPoint triangulationPoint in this.Points)
			{
				if (triangulationPoint.X > num2)
				{
					num2 = triangulationPoint.X;
				}
				if (triangulationPoint.X < num)
				{
					num = triangulationPoint.X;
				}
				if (triangulationPoint.Y > num4)
				{
					num4 = triangulationPoint.Y;
				}
				if (triangulationPoint.Y < num3)
				{
					num3 = triangulationPoint.Y;
				}
			}
			double num5 = (double)this.ALPHA * (num2 - num);
			double num6 = (double)this.ALPHA * (num4 - num3);
			TriangulationPoint triangulationPoint2 = new TriangulationPoint(num2 + num5, num3 - num6);
			TriangulationPoint triangulationPoint3 = new TriangulationPoint(num - num5, num3 - num6);
			this.Head = triangulationPoint2;
			this.Tail = triangulationPoint3;
			this.Points.Sort(this._comparator);
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x000956E8 File Offset: 0x000938E8
		public void FinalizeTriangulation()
		{
			base.Triangulatable.AddTriangles(this.Triangles);
			this.Triangles.Clear();
		}

		// Token: 0x06001BBD RID: 7101 RVA: 0x00095706 File Offset: 0x00093906
		public override TriangulationConstraint NewConstraint(TriangulationPoint a, TriangulationPoint b)
		{
			return new DTSweepConstraint(a, b);
		}

		// Token: 0x040016FB RID: 5883
		private readonly float ALPHA = 0.3f;

		// Token: 0x040016FC RID: 5884
		public AdvancingFront Front;

		// Token: 0x040016FF RID: 5887
		public DTSweepBasin Basin = new DTSweepBasin();

		// Token: 0x04001700 RID: 5888
		public DTSweepEdgeEvent EdgeEvent = new DTSweepEdgeEvent();

		// Token: 0x04001701 RID: 5889
		private DTSweepPointComparator _comparator = new DTSweepPointComparator();
	}
}
