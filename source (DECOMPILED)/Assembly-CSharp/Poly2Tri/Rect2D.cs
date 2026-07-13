using System;

namespace Poly2Tri
{
	// Token: 0x020004E3 RID: 1251
	public class Rect2D
	{
		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001DB3 RID: 7603 RVA: 0x0009C23E File Offset: 0x0009A43E
		// (set) Token: 0x06001DB4 RID: 7604 RVA: 0x0009C246 File Offset: 0x0009A446
		public double MinX
		{
			get
			{
				return this.mMinX;
			}
			set
			{
				this.mMinX = value;
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001DB5 RID: 7605 RVA: 0x0009C24F File Offset: 0x0009A44F
		// (set) Token: 0x06001DB6 RID: 7606 RVA: 0x0009C257 File Offset: 0x0009A457
		public double MaxX
		{
			get
			{
				return this.mMaxX;
			}
			set
			{
				this.mMaxX = value;
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001DB7 RID: 7607 RVA: 0x0009C260 File Offset: 0x0009A460
		// (set) Token: 0x06001DB8 RID: 7608 RVA: 0x0009C268 File Offset: 0x0009A468
		public double MinY
		{
			get
			{
				return this.mMinY;
			}
			set
			{
				this.mMinY = value;
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001DB9 RID: 7609 RVA: 0x0009C271 File Offset: 0x0009A471
		// (set) Token: 0x06001DBA RID: 7610 RVA: 0x0009C279 File Offset: 0x0009A479
		public double MaxY
		{
			get
			{
				return this.mMaxY;
			}
			set
			{
				this.mMaxY = value;
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001DBB RID: 7611 RVA: 0x0009C282 File Offset: 0x0009A482
		// (set) Token: 0x06001DBC RID: 7612 RVA: 0x0009C28A File Offset: 0x0009A48A
		public double Left
		{
			get
			{
				return this.mMinX;
			}
			set
			{
				this.mMinX = value;
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001DBD RID: 7613 RVA: 0x0009C293 File Offset: 0x0009A493
		// (set) Token: 0x06001DBE RID: 7614 RVA: 0x0009C29B File Offset: 0x0009A49B
		public double Right
		{
			get
			{
				return this.mMaxX;
			}
			set
			{
				this.mMaxX = value;
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06001DBF RID: 7615 RVA: 0x0009C2A4 File Offset: 0x0009A4A4
		// (set) Token: 0x06001DC0 RID: 7616 RVA: 0x0009C2AC File Offset: 0x0009A4AC
		public double Top
		{
			get
			{
				return this.mMaxY;
			}
			set
			{
				this.mMaxY = value;
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06001DC1 RID: 7617 RVA: 0x0009C2B5 File Offset: 0x0009A4B5
		// (set) Token: 0x06001DC2 RID: 7618 RVA: 0x0009C2BD File Offset: 0x0009A4BD
		public double Bottom
		{
			get
			{
				return this.mMinY;
			}
			set
			{
				this.mMinY = value;
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06001DC3 RID: 7619 RVA: 0x0009C2C6 File Offset: 0x0009A4C6
		public double Width
		{
			get
			{
				return this.Right - this.Left;
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06001DC4 RID: 7620 RVA: 0x0009C2D5 File Offset: 0x0009A4D5
		public double Height
		{
			get
			{
				return this.Top - this.Bottom;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06001DC5 RID: 7621 RVA: 0x0009C2E4 File Offset: 0x0009A4E4
		public bool Empty
		{
			get
			{
				return this.Left == this.Right || this.Top == this.Bottom;
			}
		}

		// Token: 0x06001DC6 RID: 7622 RVA: 0x0009C304 File Offset: 0x0009A504
		public Rect2D()
		{
			this.Clear();
		}

		// Token: 0x06001DC7 RID: 7623 RVA: 0x0009C312 File Offset: 0x0009A512
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06001DC8 RID: 7624 RVA: 0x0009C31C File Offset: 0x0009A51C
		public override bool Equals(object obj)
		{
			Rect2D rect2D = obj as Rect2D;
			if (rect2D != null)
			{
				return this.Equals(rect2D);
			}
			return base.Equals(obj);
		}

		// Token: 0x06001DC9 RID: 7625 RVA: 0x0009C342 File Offset: 0x0009A542
		public bool Equals(Rect2D r)
		{
			return this.Equals(r, MathUtil.EPSILON);
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x0009C350 File Offset: 0x0009A550
		public bool Equals(Rect2D r, double epsilon)
		{
			return MathUtil.AreValuesEqual(this.MinX, r.MinX, epsilon) && MathUtil.AreValuesEqual(this.MaxX, r.MaxX) && MathUtil.AreValuesEqual(this.MinY, r.MinY, epsilon) && MathUtil.AreValuesEqual(this.MaxY, r.MaxY, epsilon);
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x0009C3B5 File Offset: 0x0009A5B5
		public void Clear()
		{
			this.MinX = double.MaxValue;
			this.MaxX = double.MinValue;
			this.MinY = double.MaxValue;
			this.MaxY = double.MinValue;
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x0009C3F3 File Offset: 0x0009A5F3
		public void Set(double xmin, double xmax, double ymin, double ymax)
		{
			this.MinX = xmin;
			this.MaxX = xmax;
			this.MinY = ymin;
			this.MaxY = ymax;
			this.Normalize();
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x0009C418 File Offset: 0x0009A618
		public void Set(Rect2D b)
		{
			this.MinX = b.MinX;
			this.MaxX = b.MaxX;
			this.MinY = b.MinY;
			this.MaxY = b.MaxY;
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x0009C44A File Offset: 0x0009A64A
		public void SetSize(double w, double h)
		{
			this.Right = this.Left + w;
			this.Top = this.Bottom + h;
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x0009C468 File Offset: 0x0009A668
		public bool Contains(double x, double y)
		{
			return x > this.Left && y > this.Bottom && x < this.Right && y < this.Top;
		}

		// Token: 0x06001DD0 RID: 7632 RVA: 0x0009C490 File Offset: 0x0009A690
		public bool Contains(Point2D p)
		{
			return this.Contains(p.X, p.Y);
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x0009C4A4 File Offset: 0x0009A6A4
		public bool Contains(Rect2D r)
		{
			return this.Left < r.Left && this.Right > r.Right && this.Top < r.Top && this.Bottom > r.Bottom;
		}

		// Token: 0x06001DD2 RID: 7634 RVA: 0x0009C4E0 File Offset: 0x0009A6E0
		public bool ContainsInclusive(double x, double y)
		{
			return x >= this.Left && y >= this.Top && x <= this.Right && y <= this.Bottom;
		}

		// Token: 0x06001DD3 RID: 7635 RVA: 0x0009C50B File Offset: 0x0009A70B
		public bool ContainsInclusive(double x, double y, double epsilon)
		{
			return x + epsilon >= this.Left && y + epsilon >= this.Top && x - epsilon <= this.Right && y - epsilon <= this.Bottom;
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x0009C53E File Offset: 0x0009A73E
		public bool ContainsInclusive(Point2D p)
		{
			return this.ContainsInclusive(p.X, p.Y);
		}

		// Token: 0x06001DD5 RID: 7637 RVA: 0x0009C552 File Offset: 0x0009A752
		public bool ContainsInclusive(Point2D p, double epsilon)
		{
			return this.ContainsInclusive(p.X, p.Y, epsilon);
		}

		// Token: 0x06001DD6 RID: 7638 RVA: 0x0009C567 File Offset: 0x0009A767
		public bool ContainsInclusive(Rect2D r)
		{
			return this.Left <= r.Left && this.Right >= r.Right && this.Top <= r.Top && this.Bottom >= r.Bottom;
		}

		// Token: 0x06001DD7 RID: 7639 RVA: 0x0009C5A8 File Offset: 0x0009A7A8
		public bool ContainsInclusive(Rect2D r, double epsilon)
		{
			return this.Left - epsilon <= r.Left && this.Right + epsilon >= r.Right && this.Top - epsilon <= r.Top && this.Bottom + epsilon >= r.Bottom;
		}

		// Token: 0x06001DD8 RID: 7640 RVA: 0x0009C5FA File Offset: 0x0009A7FA
		public bool Intersects(Rect2D r)
		{
			return this.Right > r.Left && this.Left < r.Right && this.Bottom < r.Top && this.Top > r.Bottom;
		}

		// Token: 0x06001DD9 RID: 7641 RVA: 0x0009C636 File Offset: 0x0009A836
		public Point2D GetCenter()
		{
			return new Point2D((this.Left + this.Right) / 2.0, (this.Bottom + this.Top) / 2.0);
		}

		// Token: 0x06001DDA RID: 7642 RVA: 0x0009C66B File Offset: 0x0009A86B
		public bool IsNormalized()
		{
			return this.Right >= this.Left && this.Bottom <= this.Top;
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x0009C68E File Offset: 0x0009A88E
		public void Normalize()
		{
			if (this.Left > this.Right)
			{
				MathUtil.Swap<double>(ref this.mMinX, ref this.mMaxX);
			}
			if (this.Bottom < this.Top)
			{
				MathUtil.Swap<double>(ref this.mMinY, ref this.mMaxY);
			}
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x0009C6D0 File Offset: 0x0009A8D0
		public void AddPoint(Point2D p)
		{
			this.MinX = Math.Min(this.MinX, p.X);
			this.MaxX = Math.Max(this.MaxX, p.X);
			this.MinY = Math.Min(this.MinY, p.Y);
			this.MaxY = Math.Max(this.MaxY, p.Y);
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x0009C739 File Offset: 0x0009A939
		public void Inflate(double w, double h)
		{
			this.Left -= w;
			this.Top += h;
			this.Right += w;
			this.Bottom -= h;
		}

		// Token: 0x06001DDE RID: 7646 RVA: 0x0009C773 File Offset: 0x0009A973
		public void Inflate(double left, double top, double right, double bottom)
		{
			this.Left -= left;
			this.Top += top;
			this.Right += right;
			this.Bottom -= bottom;
		}

		// Token: 0x06001DDF RID: 7647 RVA: 0x0009C7AE File Offset: 0x0009A9AE
		public void Offset(double w, double h)
		{
			this.Left += w;
			this.Top += h;
			this.Right += w;
			this.Bottom += h;
		}

		// Token: 0x06001DE0 RID: 7648 RVA: 0x0009C7E8 File Offset: 0x0009A9E8
		public void SetPosition(double x, double y)
		{
			double num = this.Right - this.Left;
			double num2 = this.Bottom - this.Top;
			this.Left = x;
			this.Bottom = y;
			this.Right = x + num;
			this.Top = y + num2;
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x0009C834 File Offset: 0x0009AA34
		public bool Intersection(Rect2D r1, Rect2D r2)
		{
			if (!TriangulationUtil.RectsIntersect(r1, r2))
			{
				this.Left = (this.Right = (this.Top = (this.Bottom = 0.0)));
				return false;
			}
			this.Left = ((r1.Left > r2.Left) ? r1.Left : r2.Left);
			this.Top = ((r1.Top < r2.Top) ? r1.Top : r2.Top);
			this.Right = ((r1.Right < r2.Right) ? r1.Right : r2.Right);
			this.Bottom = ((r1.Bottom > r2.Bottom) ? r1.Bottom : r2.Bottom);
			return true;
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x0009C900 File Offset: 0x0009AB00
		public void Union(Rect2D r1, Rect2D r2)
		{
			if (r2.Right == r2.Left || r2.Bottom == r2.Top)
			{
				this.Set(r1);
				return;
			}
			if (r1.Right == r1.Left || r1.Bottom == r1.Top)
			{
				this.Set(r2);
				return;
			}
			this.Left = ((r1.Left < r2.Left) ? r1.Left : r2.Left);
			this.Top = ((r1.Top > r2.Top) ? r1.Top : r2.Top);
			this.Right = ((r1.Right > r2.Right) ? r1.Right : r2.Right);
			this.Bottom = ((r1.Bottom < r2.Bottom) ? r1.Bottom : r2.Bottom);
		}

		// Token: 0x04001765 RID: 5989
		private double mMinX;

		// Token: 0x04001766 RID: 5990
		private double mMaxX;

		// Token: 0x04001767 RID: 5991
		private double mMinY;

		// Token: 0x04001768 RID: 5992
		private double mMaxY;
	}
}
