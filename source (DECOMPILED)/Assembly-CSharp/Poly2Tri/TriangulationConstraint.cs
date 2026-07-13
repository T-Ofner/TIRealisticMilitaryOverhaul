using System;

namespace Poly2Tri
{
	// Token: 0x020004D3 RID: 1235
	public class TriangulationConstraint : Edge
	{
		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06001CD0 RID: 7376 RVA: 0x000996E0 File Offset: 0x000978E0
		// (set) Token: 0x06001CD1 RID: 7377 RVA: 0x000996ED File Offset: 0x000978ED
		public TriangulationPoint P
		{
			get
			{
				return this.mP as TriangulationPoint;
			}
			set
			{
				if (value != null && this.mP != value)
				{
					this.mP = value;
					this.CalculateContraintCode();
				}
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06001CD2 RID: 7378 RVA: 0x00099708 File Offset: 0x00097908
		// (set) Token: 0x06001CD3 RID: 7379 RVA: 0x00099715 File Offset: 0x00097915
		public TriangulationPoint Q
		{
			get
			{
				return this.mQ as TriangulationPoint;
			}
			set
			{
				if (value != null && this.mQ != value)
				{
					this.mQ = value;
					this.CalculateContraintCode();
				}
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06001CD4 RID: 7380 RVA: 0x00099730 File Offset: 0x00097930
		public uint ConstraintCode
		{
			get
			{
				return this.mContraintCode;
			}
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x00099738 File Offset: 0x00097938
		public TriangulationConstraint(TriangulationPoint p1, TriangulationPoint p2)
		{
			this.mP = p1;
			this.mQ = p2;
			if (p1.Y > p2.Y)
			{
				this.mQ = p1;
				this.mP = p2;
			}
			else if (p1.Y == p2.Y)
			{
				if (p1.X > p2.X)
				{
					this.mQ = p1;
					this.mP = p2;
				}
				else
				{
					double x = p1.X;
					double x2 = p2.X;
				}
			}
			this.CalculateContraintCode();
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x000997B8 File Offset: 0x000979B8
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"[P=",
				this.P.ToString(),
				", Q=",
				this.Q.ToString(),
				" : {",
				this.mContraintCode.ToString(),
				"}]"
			});
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x0009981A File Offset: 0x00097A1A
		public void CalculateContraintCode()
		{
			this.mContraintCode = TriangulationConstraint.CalculateContraintCode(this.P, this.Q);
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x00099834 File Offset: 0x00097A34
		public static uint CalculateContraintCode(TriangulationPoint p, TriangulationPoint q)
		{
			if (p == null || p == null)
			{
				throw new ArgumentNullException();
			}
			uint num = MathUtil.Jenkins32Hash(BitConverter.GetBytes(p.VertexCode), 0U);
			return MathUtil.Jenkins32Hash(BitConverter.GetBytes(q.VertexCode), num);
		}

		// Token: 0x0400173E RID: 5950
		private uint mContraintCode;
	}
}
