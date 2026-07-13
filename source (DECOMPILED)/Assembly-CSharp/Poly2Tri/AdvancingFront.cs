using System;
using System.Text;

namespace Poly2Tri
{
	// Token: 0x020004BB RID: 1211
	public class AdvancingFront
	{
		// Token: 0x06001B7D RID: 7037 RVA: 0x00093BFD File Offset: 0x00091DFD
		public AdvancingFront(AdvancingFrontNode head, AdvancingFrontNode tail)
		{
			this.Head = head;
			this.Tail = tail;
			this.Search = head;
			this.AddNode(head);
			this.AddNode(tail);
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x00093C28 File Offset: 0x00091E28
		public void AddNode(AdvancingFrontNode node)
		{
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x00093C2A File Offset: 0x00091E2A
		public void RemoveNode(AdvancingFrontNode node)
		{
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x00093C2C File Offset: 0x00091E2C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (AdvancingFrontNode advancingFrontNode = this.Head; advancingFrontNode != this.Tail; advancingFrontNode = advancingFrontNode.Next)
			{
				stringBuilder.Append(advancingFrontNode.Point.X).Append("->");
			}
			stringBuilder.Append(this.Tail.Point.X);
			return stringBuilder.ToString();
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x00093C91 File Offset: 0x00091E91
		private AdvancingFrontNode FindSearchNode(double x)
		{
			return this.Search;
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x00093C99 File Offset: 0x00091E99
		public AdvancingFrontNode LocateNode(TriangulationPoint point)
		{
			return this.LocateNode(point.X);
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x00093CA8 File Offset: 0x00091EA8
		private AdvancingFrontNode LocateNode(double x)
		{
			AdvancingFrontNode advancingFrontNode = this.FindSearchNode(x);
			if (x < advancingFrontNode.Value)
			{
				while ((advancingFrontNode = advancingFrontNode.Prev) != null)
				{
					if (x >= advancingFrontNode.Value)
					{
						this.Search = advancingFrontNode;
						return advancingFrontNode;
					}
				}
			}
			else
			{
				while ((advancingFrontNode = advancingFrontNode.Next) != null)
				{
					if (x < advancingFrontNode.Value)
					{
						this.Search = advancingFrontNode.Prev;
						return advancingFrontNode.Prev;
					}
				}
			}
			return null;
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x00093D10 File Offset: 0x00091F10
		public AdvancingFrontNode LocatePoint(TriangulationPoint point)
		{
			double x = point.X;
			AdvancingFrontNode advancingFrontNode = this.FindSearchNode(x);
			double x2 = advancingFrontNode.Point.X;
			if (x == x2)
			{
				if (point != advancingFrontNode.Point)
				{
					if (point == advancingFrontNode.Prev.Point)
					{
						advancingFrontNode = advancingFrontNode.Prev;
					}
					else
					{
						if (point != advancingFrontNode.Next.Point)
						{
							throw new Exception("Failed to find Node for given afront point");
						}
						advancingFrontNode = advancingFrontNode.Next;
					}
				}
			}
			else if (x < x2)
			{
				while ((advancingFrontNode = advancingFrontNode.Prev) != null)
				{
					if (point == advancingFrontNode.Point)
					{
						break;
					}
				}
			}
			else
			{
				while ((advancingFrontNode = advancingFrontNode.Next) != null && point != advancingFrontNode.Point)
				{
				}
			}
			this.Search = advancingFrontNode;
			return advancingFrontNode;
		}

		// Token: 0x040016EC RID: 5868
		public AdvancingFrontNode Head;

		// Token: 0x040016ED RID: 5869
		public AdvancingFrontNode Tail;

		// Token: 0x040016EE RID: 5870
		protected AdvancingFrontNode Search;
	}
}
