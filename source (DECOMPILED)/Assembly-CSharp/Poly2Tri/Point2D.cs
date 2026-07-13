using System;

namespace Poly2Tri
{
	// Token: 0x020004E0 RID: 1248
	public class Point2D : IComparable<Point2D>
	{
		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06001D38 RID: 7480 RVA: 0x0009A952 File Offset: 0x00098B52
		// (set) Token: 0x06001D39 RID: 7481 RVA: 0x0009A95A File Offset: 0x00098B5A
		public virtual double X
		{
			get
			{
				return this.mX;
			}
			set
			{
				this.mX = value;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06001D3A RID: 7482 RVA: 0x0009A963 File Offset: 0x00098B63
		// (set) Token: 0x06001D3B RID: 7483 RVA: 0x0009A96B File Offset: 0x00098B6B
		public virtual double Y
		{
			get
			{
				return this.mY;
			}
			set
			{
				this.mY = value;
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06001D3C RID: 7484 RVA: 0x0009A974 File Offset: 0x00098B74
		// (set) Token: 0x06001D3D RID: 7485 RVA: 0x0009A97C File Offset: 0x00098B7C
		public virtual float Zf
		{
			get
			{
				return this.mZf;
			}
			set
			{
				this.mZf = value;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06001D3E RID: 7486 RVA: 0x0009A985 File Offset: 0x00098B85
		public float Xf
		{
			get
			{
				return (float)this.X;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06001D3F RID: 7487 RVA: 0x0009A98E File Offset: 0x00098B8E
		public float Yf
		{
			get
			{
				return (float)this.Y;
			}
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x0009A997 File Offset: 0x00098B97
		public Point2D()
		{
			this.mX = 0.0;
			this.mY = 0.0;
			this.mZf = 0f;
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x0009A9C8 File Offset: 0x00098BC8
		public Point2D(double x, double y)
		{
			this.mX = x;
			this.mY = y;
			this.mZf = 0f;
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x0009A9E9 File Offset: 0x00098BE9
		public Point2D(double x, double y, float z)
		{
			this.mX = x;
			this.mY = y;
			this.mZf = z;
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x0009AA06 File Offset: 0x00098C06
		public Point2D(Point2D p)
		{
			this.mX = p.X;
			this.mY = p.Y;
			this.mZf = p.Zf;
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x0009AA34 File Offset: 0x00098C34
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"[",
				this.X.ToString(),
				",",
				this.Y.ToString(),
				",",
				this.Zf.ToString(),
				"]"
			});
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x0009AA9F File Offset: 0x00098C9F
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x0009AAA8 File Offset: 0x00098CA8
		public override bool Equals(object obj)
		{
			Point2D point2D = obj as Point2D;
			if (point2D != null)
			{
				return this.Equals(point2D);
			}
			return base.Equals(obj);
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x0009AACE File Offset: 0x00098CCE
		public bool Equals(Point2D p)
		{
			return this.Equals(p, TriangulationPoint.kVertexCodeDefaultPrecision);
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x0009AADC File Offset: 0x00098CDC
		public bool Equals(Point2D p, double epsilon)
		{
			return p != null && MathUtil.AreValuesEqual(this.X, p.X, epsilon) && MathUtil.AreValuesEqual(this.Y, p.Y, epsilon);
		}

		// Token: 0x06001D49 RID: 7497 RVA: 0x0009AB0C File Offset: 0x00098D0C
		public int CompareTo(Point2D other)
		{
			if (this.Y < other.Y)
			{
				return -1;
			}
			if (this.Y > other.Y)
			{
				return 1;
			}
			if (this.X < other.X)
			{
				return -1;
			}
			if (this.X > other.X)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001D4A RID: 7498 RVA: 0x0009AB5A File Offset: 0x00098D5A
		public virtual void Set(double x, double y)
		{
			this.X = x;
			this.Y = y;
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x0009AB6A File Offset: 0x00098D6A
		public virtual void Set(Point2D p)
		{
			this.X = p.X;
			this.Y = p.Y;
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x0009AB84 File Offset: 0x00098D84
		public void Add(Point2D p)
		{
			this.X += p.X;
			this.Y += p.Y;
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x0009ABAC File Offset: 0x00098DAC
		public void Add(double scalar)
		{
			this.X += scalar;
			this.Y += scalar;
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x0009ABCA File Offset: 0x00098DCA
		public void Subtract(Point2D p)
		{
			this.X -= p.X;
			this.Y -= p.Y;
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x0009ABF2 File Offset: 0x00098DF2
		public void Subtract(double scalar)
		{
			this.X -= scalar;
			this.Y -= scalar;
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x0009AC10 File Offset: 0x00098E10
		public void Multiply(Point2D p)
		{
			this.X *= p.X;
			this.Y *= p.Y;
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x0009AC38 File Offset: 0x00098E38
		public void Multiply(double scalar)
		{
			this.X *= scalar;
			this.Y *= scalar;
		}

		// Token: 0x06001D52 RID: 7506 RVA: 0x0009AC56 File Offset: 0x00098E56
		public void Divide(Point2D p)
		{
			this.X /= p.X;
			this.Y /= p.Y;
		}

		// Token: 0x06001D53 RID: 7507 RVA: 0x0009AC7E File Offset: 0x00098E7E
		public void Divide(double scalar)
		{
			this.X /= scalar;
			this.Y /= scalar;
		}

		// Token: 0x06001D54 RID: 7508 RVA: 0x0009AC9C File Offset: 0x00098E9C
		public void Negate()
		{
			this.X = -this.X;
			this.Y = -this.Y;
		}

		// Token: 0x06001D55 RID: 7509 RVA: 0x0009ACB8 File Offset: 0x00098EB8
		public double Magnitude()
		{
			return Math.Sqrt(this.X * this.X + this.Y * this.Y);
		}

		// Token: 0x06001D56 RID: 7510 RVA: 0x0009ACDA File Offset: 0x00098EDA
		public double MagnitudeSquared()
		{
			return this.X * this.X + this.Y * this.Y;
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x0009ACF7 File Offset: 0x00098EF7
		public double MagnitudeReciprocal()
		{
			return 1.0 / this.Magnitude();
		}

		// Token: 0x06001D58 RID: 7512 RVA: 0x0009AD09 File Offset: 0x00098F09
		public void Normalize()
		{
			this.Multiply(this.MagnitudeReciprocal());
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x0009AD17 File Offset: 0x00098F17
		public double Dot(Point2D p)
		{
			return this.X * p.X + this.Y * p.Y;
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x0009AD34 File Offset: 0x00098F34
		public double Cross(Point2D p)
		{
			return this.X * p.Y - this.Y * p.X;
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x0009AD54 File Offset: 0x00098F54
		public void Clamp(Point2D low, Point2D high)
		{
			this.X = Math.Max(low.X, Math.Min(this.X, high.X));
			this.Y = Math.Max(low.Y, Math.Min(this.Y, high.Y));
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x0009ADA5 File Offset: 0x00098FA5
		public void Abs()
		{
			this.X = Math.Abs(this.X);
			this.Y = Math.Abs(this.Y);
		}

		// Token: 0x06001D5D RID: 7517 RVA: 0x0009ADCC File Offset: 0x00098FCC
		public void Reciprocal()
		{
			if (this.X != 0.0 && this.Y != 0.0)
			{
				this.X = 1.0 / this.X;
				this.Y = 1.0 / this.Y;
			}
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x0009AE27 File Offset: 0x00099027
		public void Translate(Point2D vector)
		{
			this.Add(vector);
		}

		// Token: 0x06001D5F RID: 7519 RVA: 0x0009AE30 File Offset: 0x00099030
		public void Translate(double x, double y)
		{
			this.X += x;
			this.Y += y;
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x0009AE4E File Offset: 0x0009904E
		public void Scale(Point2D vector)
		{
			this.Multiply(vector);
		}

		// Token: 0x06001D61 RID: 7521 RVA: 0x0009AE57 File Offset: 0x00099057
		public void Scale(double scalar)
		{
			this.Multiply(scalar);
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x0009AE60 File Offset: 0x00099060
		public void Scale(double x, double y)
		{
			this.X *= x;
			this.Y *= y;
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x0009AE80 File Offset: 0x00099080
		public void Rotate(double radians)
		{
			double num = Math.Cos(radians);
			double num2 = Math.Sin(radians);
			double x = this.X;
			double y = this.Y;
			this.X = x * num - y * num2;
			this.Y = x * num2 + y * num;
		}

		// Token: 0x06001D64 RID: 7524 RVA: 0x0009AEC4 File Offset: 0x000990C4
		public void RotateDegrees(double degrees)
		{
			double num = degrees * 3.141592653589793 / 180.0;
			this.Rotate(num);
		}

		// Token: 0x06001D65 RID: 7525 RVA: 0x0009AEEE File Offset: 0x000990EE
		public static double Dot(Point2D lhs, Point2D rhs)
		{
			return lhs.X * rhs.X + lhs.Y * rhs.Y;
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x0009AF0B File Offset: 0x0009910B
		public static double Cross(Point2D lhs, Point2D rhs)
		{
			return lhs.X * rhs.Y - lhs.Y * rhs.X;
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x0009AF28 File Offset: 0x00099128
		public static Point2D Clamp(Point2D a, Point2D low, Point2D high)
		{
			Point2D point2D = new Point2D(a);
			point2D.Clamp(low, high);
			return point2D;
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x0009AF38 File Offset: 0x00099138
		public static Point2D Min(Point2D a, Point2D b)
		{
			return new Point2D
			{
				X = Math.Min(a.X, b.X),
				Y = Math.Min(a.Y, b.Y)
			};
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x0009AF6D File Offset: 0x0009916D
		public static Point2D Max(Point2D a, Point2D b)
		{
			return new Point2D
			{
				X = Math.Max(a.X, b.X),
				Y = Math.Max(a.Y, b.Y)
			};
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x0009AFA2 File Offset: 0x000991A2
		public static Point2D Abs(Point2D a)
		{
			return new Point2D(Math.Abs(a.X), Math.Abs(a.Y));
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x0009AFBF File Offset: 0x000991BF
		public static Point2D Reciprocal(Point2D a)
		{
			return new Point2D(1.0 / a.X, 1.0 / a.Y);
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x0009AFE6 File Offset: 0x000991E6
		public static Point2D Perpendicular(Point2D lhs, double scalar)
		{
			return new Point2D(lhs.Y * scalar, lhs.X * -scalar);
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x0009AFFE File Offset: 0x000991FE
		public static Point2D Perpendicular(double scalar, Point2D rhs)
		{
			return new Point2D(-scalar * rhs.Y, scalar * rhs.X);
		}

		// Token: 0x06001D6E RID: 7534 RVA: 0x0009B016 File Offset: 0x00099216
		public static Point2D operator +(Point2D lhs, Point2D rhs)
		{
			Point2D point2D = new Point2D(lhs);
			point2D.Add(rhs);
			return point2D;
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x0009B025 File Offset: 0x00099225
		public static Point2D operator +(Point2D lhs, double scalar)
		{
			Point2D point2D = new Point2D(lhs);
			point2D.Add(scalar);
			return point2D;
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x0009B034 File Offset: 0x00099234
		public static Point2D operator -(Point2D lhs, Point2D rhs)
		{
			Point2D point2D = new Point2D(lhs);
			point2D.Subtract(rhs);
			return point2D;
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x0009B043 File Offset: 0x00099243
		public static Point2D operator -(Point2D lhs, double scalar)
		{
			Point2D point2D = new Point2D(lhs);
			point2D.Subtract(scalar);
			return point2D;
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x0009B052 File Offset: 0x00099252
		public static Point2D operator *(Point2D lhs, Point2D rhs)
		{
			Point2D point2D = new Point2D(lhs);
			point2D.Multiply(rhs);
			return point2D;
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x0009B061 File Offset: 0x00099261
		public static Point2D operator *(Point2D lhs, double scalar)
		{
			Point2D point2D = new Point2D(lhs);
			point2D.Multiply(scalar);
			return point2D;
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x0009B070 File Offset: 0x00099270
		public static Point2D operator *(double scalar, Point2D lhs)
		{
			Point2D point2D = new Point2D(lhs);
			point2D.Multiply(scalar);
			return point2D;
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x0009B07F File Offset: 0x0009927F
		public static Point2D operator /(Point2D lhs, Point2D rhs)
		{
			Point2D point2D = new Point2D(lhs);
			point2D.Divide(rhs);
			return point2D;
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x0009B08E File Offset: 0x0009928E
		public static Point2D operator /(Point2D lhs, double scalar)
		{
			Point2D point2D = new Point2D(lhs);
			point2D.Divide(scalar);
			return point2D;
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x0009B09D File Offset: 0x0009929D
		public static Point2D operator -(Point2D p)
		{
			Point2D point2D = new Point2D(p);
			point2D.Negate();
			return point2D;
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x0009B0AB File Offset: 0x000992AB
		public static bool operator <(Point2D lhs, Point2D rhs)
		{
			return lhs.CompareTo(rhs) == -1;
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x0009B0BA File Offset: 0x000992BA
		public static bool operator >(Point2D lhs, Point2D rhs)
		{
			return lhs.CompareTo(rhs) == 1;
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x0009B0C9 File Offset: 0x000992C9
		public static bool operator <=(Point2D lhs, Point2D rhs)
		{
			return lhs.CompareTo(rhs) <= 0;
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x0009B0D8 File Offset: 0x000992D8
		public static bool operator >=(Point2D lhs, Point2D rhs)
		{
			return lhs.CompareTo(rhs) >= 0;
		}

		// Token: 0x04001759 RID: 5977
		protected double mX;

		// Token: 0x0400175A RID: 5978
		protected double mY;

		// Token: 0x0400175B RID: 5979
		protected float mZf;
	}
}
