using System;
using System.Collections.Generic;

namespace Poly2Tri
{
	// Token: 0x020004D7 RID: 1239
	public class TriangulationPoint : Point2D
	{
		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06001CEB RID: 7403 RVA: 0x00099959 File Offset: 0x00097B59
		// (set) Token: 0x06001CEC RID: 7404 RVA: 0x00099961 File Offset: 0x00097B61
		public override double X
		{
			get
			{
				return this.mX;
			}
			set
			{
				if (value != this.mX)
				{
					this.mX = value;
					this.mVertexCode = TriangulationPoint.CreateVertexCode(this.mX, this.mY, TriangulationPoint.kVertexCodeDefaultPrecision);
				}
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x0009998F File Offset: 0x00097B8F
		// (set) Token: 0x06001CEE RID: 7406 RVA: 0x00099997 File Offset: 0x00097B97
		public override double Y
		{
			get
			{
				return this.mY;
			}
			set
			{
				if (value != this.mY)
				{
					this.mY = value;
					this.mVertexCode = TriangulationPoint.CreateVertexCode(this.mX, this.mY, TriangulationPoint.kVertexCodeDefaultPrecision);
				}
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06001CEF RID: 7407 RVA: 0x000999C5 File Offset: 0x00097BC5
		public uint VertexCode
		{
			get
			{
				return this.mVertexCode;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001CF0 RID: 7408 RVA: 0x000999CD File Offset: 0x00097BCD
		// (set) Token: 0x06001CF1 RID: 7409 RVA: 0x000999D5 File Offset: 0x00097BD5
		public List<DTSweepConstraint> Edges { get; private set; }

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001CF2 RID: 7410 RVA: 0x000999DE File Offset: 0x00097BDE
		public bool HasEdges
		{
			get
			{
				return this.Edges != null;
			}
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x000999E9 File Offset: 0x00097BE9
		public TriangulationPoint(double x, double y)
			: this(x, y, 0f, TriangulationPoint.kVertexCodeDefaultPrecision)
		{
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x000999FD File Offset: 0x00097BFD
		public TriangulationPoint(double x, double y, float z)
			: this(x, y, z, TriangulationPoint.kVertexCodeDefaultPrecision)
		{
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x00099A0D File Offset: 0x00097C0D
		public TriangulationPoint(double x, double y, float z, double precision)
			: base(x, y, z)
		{
			this.mVertexCode = TriangulationPoint.CreateVertexCode(x, y, precision);
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x00099A27 File Offset: 0x00097C27
		public override string ToString()
		{
			return base.ToString() + ":{" + this.mVertexCode.ToString() + "}";
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x00099A49 File Offset: 0x00097C49
		public override int GetHashCode()
		{
			return (int)this.mVertexCode;
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x00099A54 File Offset: 0x00097C54
		public override bool Equals(object obj)
		{
			TriangulationPoint triangulationPoint = obj as TriangulationPoint;
			if (triangulationPoint != null)
			{
				return this.mVertexCode == triangulationPoint.VertexCode;
			}
			return base.Equals(obj);
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x00099A81 File Offset: 0x00097C81
		public override void Set(double x, double y)
		{
			if (x != this.mX || y != this.mY)
			{
				this.mX = x;
				this.mY = y;
				this.mVertexCode = TriangulationPoint.CreateVertexCode(this.mX, this.mY, TriangulationPoint.kVertexCodeDefaultPrecision);
			}
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x00099AC0 File Offset: 0x00097CC0
		public static uint CreateVertexCode(double x, double y, double precision)
		{
			float num = (float)MathUtil.RoundWithPrecision(x, precision);
			float num2 = (float)MathUtil.RoundWithPrecision(y, precision);
			uint num3 = MathUtil.Jenkins32Hash(BitConverter.GetBytes(num), 0U);
			return MathUtil.Jenkins32Hash(BitConverter.GetBytes(num2), num3);
		}

		// Token: 0x06001CFB RID: 7419 RVA: 0x00099AF8 File Offset: 0x00097CF8
		public void AddEdge(DTSweepConstraint e)
		{
			if (this.Edges == null)
			{
				this.Edges = new List<DTSweepConstraint>();
			}
			this.Edges.Add(e);
		}

		// Token: 0x06001CFC RID: 7420 RVA: 0x00099B1C File Offset: 0x00097D1C
		public bool HasEdge(TriangulationPoint p)
		{
			DTSweepConstraint dtsweepConstraint = null;
			return this.GetEdge(p, out dtsweepConstraint);
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x00099B34 File Offset: 0x00097D34
		public bool GetEdge(TriangulationPoint p, out DTSweepConstraint edge)
		{
			edge = null;
			if (this.Edges == null || this.Edges.Count < 1 || p == null || p.Equals(this))
			{
				return false;
			}
			foreach (DTSweepConstraint dtsweepConstraint in this.Edges)
			{
				if ((dtsweepConstraint.P.Equals(this) && dtsweepConstraint.Q.Equals(p)) || (dtsweepConstraint.P.Equals(p) && dtsweepConstraint.Q.Equals(this)))
				{
					edge = dtsweepConstraint;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001CFE RID: 7422 RVA: 0x00099BEC File Offset: 0x00097DEC
		public static Point2D ToPoint2D(TriangulationPoint p)
		{
			return p;
		}

		// Token: 0x06001CFF RID: 7423 RVA: 0x00099BEF File Offset: 0x00097DEF
		public void Reset()
		{
			this.Edges = null;
		}

		// Token: 0x0400174A RID: 5962
		public static readonly double kVertexCodeDefaultPrecision = 8.0;

		// Token: 0x0400174B RID: 5963
		protected uint mVertexCode;
	}
}
