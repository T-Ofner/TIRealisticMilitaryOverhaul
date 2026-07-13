using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Poly2Tri
{
	// Token: 0x020004E2 RID: 1250
	public class Point2DList : IEnumerable<Point2D>, IEnumerable, IList<Point2D>, ICollection<Point2D>
	{
		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06001D82 RID: 7554 RVA: 0x0009B164 File Offset: 0x00099364
		public Rect2D BoundingBox
		{
			get
			{
				return this.mBoundingBox;
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06001D83 RID: 7555 RVA: 0x0009B16C File Offset: 0x0009936C
		// (set) Token: 0x06001D84 RID: 7556 RVA: 0x0009B174 File Offset: 0x00099374
		public Point2DList.WindingOrderType WindingOrder
		{
			get
			{
				return this.mWindingOrder;
			}
			set
			{
				if (this.mWindingOrder == Point2DList.WindingOrderType.Unknown)
				{
					this.mWindingOrder = this.CalculateWindingOrder();
				}
				if (value != this.mWindingOrder)
				{
					this.mPoints.Reverse();
					this.mWindingOrder = value;
				}
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001D85 RID: 7557 RVA: 0x0009B1A6 File Offset: 0x000993A6
		public double Epsilon
		{
			get
			{
				return this.mEpsilon;
			}
		}

		// Token: 0x1700042C RID: 1068
		public Point2D this[int index]
		{
			get
			{
				return this.mPoints[index];
			}
			set
			{
				this.mPoints[index] = value;
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001D88 RID: 7560 RVA: 0x0009B1CB File Offset: 0x000993CB
		public int Count
		{
			get
			{
				return this.mPoints.Count;
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001D89 RID: 7561 RVA: 0x0009B1D8 File Offset: 0x000993D8
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x0009B1DB File Offset: 0x000993DB
		public Point2DList()
		{
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x0009B20B File Offset: 0x0009940B
		public Point2DList(int capacity)
		{
			this.mPoints.Capacity = capacity;
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x0009B247 File Offset: 0x00099447
		public Point2DList(IList<Point2D> l)
		{
			this.AddRange(l.GetEnumerator(), Point2DList.WindingOrderType.Unknown);
		}

		// Token: 0x06001D8D RID: 7565 RVA: 0x0009B284 File Offset: 0x00099484
		public Point2DList(Point2DList l)
		{
			int count = l.Count;
			for (int i = 0; i < count; i++)
			{
				this.mPoints.Add(l[i]);
			}
			this.mBoundingBox.Set(l.BoundingBox);
			this.mEpsilon = l.Epsilon;
			this.mWindingOrder = l.WindingOrder;
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x0009B310 File Offset: 0x00099510
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.Count; i++)
			{
				stringBuilder.Append(this[i].ToString());
				if (i < this.Count - 1)
				{
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x0009B364 File Offset: 0x00099564
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.mPoints.GetEnumerator();
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x0009B376 File Offset: 0x00099576
		IEnumerator<Point2D> IEnumerable<Point2D>.GetEnumerator()
		{
			return new Point2DEnumerator(this.mPoints);
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x0009B383 File Offset: 0x00099583
		public void Clear()
		{
			this.mPoints.Clear();
			this.mBoundingBox.Clear();
			this.mEpsilon = MathUtil.EPSILON;
			this.mWindingOrder = Point2DList.WindingOrderType.Unknown;
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x0009B3AD File Offset: 0x000995AD
		public int IndexOf(Point2D p)
		{
			return this.mPoints.IndexOf(p);
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x0009B3BB File Offset: 0x000995BB
		public virtual void Add(Point2D p)
		{
			this.Add(p, -1, true);
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x0009B3C8 File Offset: 0x000995C8
		protected virtual void Add(Point2D p, int idx, bool bCalcWindingOrderAndEpsilon)
		{
			if (idx < 0)
			{
				this.mPoints.Add(p);
			}
			else
			{
				this.mPoints.Insert(idx, p);
			}
			this.mBoundingBox.AddPoint(p);
			if (bCalcWindingOrderAndEpsilon)
			{
				if (this.mWindingOrder == Point2DList.WindingOrderType.Unknown)
				{
					this.mWindingOrder = this.CalculateWindingOrder();
				}
				this.mEpsilon = this.CalculateEpsilon();
			}
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x0009B424 File Offset: 0x00099624
		public virtual void AddRange(Point2DList l)
		{
			this.AddRange(l.mPoints.GetEnumerator(), l.WindingOrder);
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x0009B444 File Offset: 0x00099644
		public virtual void AddRange(IEnumerator<Point2D> iter, Point2DList.WindingOrderType windingOrder)
		{
			if (iter == null)
			{
				return;
			}
			if (this.mWindingOrder == Point2DList.WindingOrderType.Unknown && this.Count == 0)
			{
				this.mWindingOrder = windingOrder;
			}
			bool flag = this.WindingOrder != Point2DList.WindingOrderType.Unknown && windingOrder != Point2DList.WindingOrderType.Unknown && this.WindingOrder != windingOrder;
			bool flag2 = true;
			int count = this.mPoints.Count;
			iter.Reset();
			while (iter.MoveNext())
			{
				if (!flag2)
				{
					flag2 = true;
					this.mPoints.Add(iter.Current);
				}
				else if (flag)
				{
					this.mPoints.Insert(count, iter.Current);
				}
				else
				{
					this.mPoints.Add(iter.Current);
				}
				this.mBoundingBox.AddPoint(iter.Current);
			}
			if (this.mWindingOrder == Point2DList.WindingOrderType.Unknown && windingOrder == Point2DList.WindingOrderType.Unknown)
			{
				this.mWindingOrder = this.CalculateWindingOrder();
			}
			this.mEpsilon = this.CalculateEpsilon();
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x0009B51E File Offset: 0x0009971E
		public virtual void Insert(int idx, Point2D item)
		{
			this.Add(item, idx, true);
		}

		// Token: 0x06001D98 RID: 7576 RVA: 0x0009B529 File Offset: 0x00099729
		public virtual bool Remove(Point2D p)
		{
			if (this.mPoints.Remove(p))
			{
				this.CalculateBounds();
				this.mEpsilon = this.CalculateEpsilon();
				return true;
			}
			return false;
		}

		// Token: 0x06001D99 RID: 7577 RVA: 0x0009B54E File Offset: 0x0009974E
		public virtual void RemoveAt(int idx)
		{
			if (idx < 0 || idx >= this.Count)
			{
				return;
			}
			this.mPoints.RemoveAt(idx);
			this.CalculateBounds();
			this.mEpsilon = this.CalculateEpsilon();
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x0009B57C File Offset: 0x0009977C
		public virtual void RemoveRange(int idxStart, int count)
		{
			if (idxStart < 0 || idxStart >= this.Count)
			{
				return;
			}
			if (count == 0)
			{
				return;
			}
			this.mPoints.RemoveRange(idxStart, count);
			this.CalculateBounds();
			this.mEpsilon = this.CalculateEpsilon();
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x0009B5AF File Offset: 0x000997AF
		public bool Contains(Point2D p)
		{
			return this.mPoints.Contains(p);
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x0009B5C0 File Offset: 0x000997C0
		public void CopyTo(Point2D[] array, int arrayIndex)
		{
			int num = Math.Min(this.Count, array.Length - arrayIndex);
			for (int i = 0; i < num; i++)
			{
				array[arrayIndex + i] = this.mPoints[i];
			}
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x0009B5FC File Offset: 0x000997FC
		public void CalculateBounds()
		{
			this.mBoundingBox.Clear();
			foreach (Point2D point2D in this.mPoints)
			{
				this.mBoundingBox.AddPoint(point2D);
			}
		}

		// Token: 0x06001D9E RID: 7582 RVA: 0x0009B660 File Offset: 0x00099860
		public double CalculateEpsilon()
		{
			return Math.Max(Math.Min(this.mBoundingBox.Width, this.mBoundingBox.Height) * 0.0010000000474974513, MathUtil.EPSILON);
		}

		// Token: 0x06001D9F RID: 7583 RVA: 0x0009B694 File Offset: 0x00099894
		public Point2DList.WindingOrderType CalculateWindingOrder()
		{
			double signedArea = this.GetSignedArea();
			if (signedArea < 0.0)
			{
				return Point2DList.WindingOrderType.CW;
			}
			if (signedArea > 0.0)
			{
				return Point2DList.WindingOrderType.CCW;
			}
			return Point2DList.WindingOrderType.Unknown;
		}

		// Token: 0x06001DA0 RID: 7584 RVA: 0x0009B6C5 File Offset: 0x000998C5
		public int NextIndex(int index)
		{
			if (index == this.Count - 1)
			{
				return 0;
			}
			return index + 1;
		}

		// Token: 0x06001DA1 RID: 7585 RVA: 0x0009B6D7 File Offset: 0x000998D7
		public int PreviousIndex(int index)
		{
			if (index == 0)
			{
				return this.Count - 1;
			}
			return index - 1;
		}

		// Token: 0x06001DA2 RID: 7586 RVA: 0x0009B6E8 File Offset: 0x000998E8
		public double GetSignedArea()
		{
			double num = 0.0;
			for (int i = 0; i < this.Count; i++)
			{
				int num2 = (i + 1) % this.Count;
				num += this[i].X * this[num2].Y;
				num -= this[i].Y * this[num2].X;
			}
			return num / 2.0;
		}

		// Token: 0x06001DA3 RID: 7587 RVA: 0x0009B760 File Offset: 0x00099960
		public double GetArea()
		{
			double num = 0.0;
			for (int i = 0; i < this.Count; i++)
			{
				int num2 = (i + 1) % this.Count;
				num += this[i].X * this[num2].Y;
				num -= this[i].Y * this[num2].X;
			}
			num /= 2.0;
			if (num >= 0.0)
			{
				return num;
			}
			return -num;
		}

		// Token: 0x06001DA4 RID: 7588 RVA: 0x0009B7E8 File Offset: 0x000999E8
		public Point2D GetCentroid()
		{
			Point2D point2D = new Point2D();
			double num = 0.0;
			Point2D point2D2 = new Point2D();
			for (int i = 0; i < this.Count; i++)
			{
				Point2D point2D3 = point2D2;
				Point2D point2D4 = this[i];
				Point2D point2D5 = ((i + 1 < this.Count) ? this[i + 1] : this[0]);
				Point2D point2D6 = point2D4 - point2D3;
				Point2D point2D7 = point2D5 - point2D3;
				double num2 = Point2D.Cross(point2D6, point2D7);
				double num3 = 0.5 * num2;
				num += num3;
				point2D += num3 * 0.3333333333333333 * (point2D3 + point2D4 + point2D5);
			}
			return point2D * (1.0 / num);
		}

		// Token: 0x06001DA5 RID: 7589 RVA: 0x0009B8B8 File Offset: 0x00099AB8
		public void Translate(Point2D vector)
		{
			for (int i = 0; i < this.Count; i++)
			{
				int num = i;
				this[num] += vector;
			}
		}

		// Token: 0x06001DA6 RID: 7590 RVA: 0x0009B8EC File Offset: 0x00099AEC
		public void Scale(Point2D value)
		{
			for (int i = 0; i < this.Count; i++)
			{
				int num = i;
				this[num] *= value;
			}
		}

		// Token: 0x06001DA7 RID: 7591 RVA: 0x0009B920 File Offset: 0x00099B20
		public void Rotate(double radians)
		{
			double num = Math.Cos(radians);
			double num2 = Math.Sin(radians);
			foreach (Point2D point2D in this.mPoints)
			{
				double x = point2D.X;
				point2D.X = x * num - point2D.Y * num2;
				point2D.Y = x * num2 + point2D.Y * num;
			}
		}

		// Token: 0x06001DA8 RID: 7592 RVA: 0x0009B9A8 File Offset: 0x00099BA8
		public bool IsDegenerate()
		{
			if (this.Count < 3)
			{
				return false;
			}
			if (this.Count < 3)
			{
				return false;
			}
			for (int i = 0; i < this.Count; i++)
			{
				int num = this.PreviousIndex(i);
				if (this.mPoints[num].Equals(this.mPoints[i], this.Epsilon))
				{
					return true;
				}
				int num2 = this.PreviousIndex(num);
				if (TriangulationUtil.Orient2d(this.mPoints[num2], this.mPoints[num], this.mPoints[i]) == Orientation.Collinear)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x0009BA44 File Offset: 0x00099C44
		public bool IsConvex()
		{
			bool flag = false;
			for (int i = 0; i < this.Count; i++)
			{
				int num = ((i == 0) ? (this.Count - 1) : (i - 1));
				int num2 = i;
				int num3 = ((i == this.Count - 1) ? 0 : (i + 1));
				double num4 = this[num2].X - this[num].X;
				double num5 = this[num2].Y - this[num].Y;
				double num6 = this[num3].X - this[num2].X;
				double num7 = this[num3].Y - this[num2].Y;
				bool flag2 = num4 * num7 - num6 * num5 >= 0.0;
				if (i == 0)
				{
					flag = flag2;
				}
				else if (flag != flag2)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001DAA RID: 7594 RVA: 0x0009BB28 File Offset: 0x00099D28
		public bool IsSimple()
		{
			for (int i = 0; i < this.Count; i++)
			{
				int num = this.NextIndex(i);
				for (int j = i + 1; j < this.Count; j++)
				{
					int num2 = this.NextIndex(j);
					Point2D point2D = null;
					if (TriangulationUtil.LinesIntersect2D(this.mPoints[i], this.mPoints[num], this.mPoints[j], this.mPoints[num2], ref point2D, this.mEpsilon))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06001DAB RID: 7595 RVA: 0x0009BBB0 File Offset: 0x00099DB0
		public Point2DList.PolygonError CheckPolygon()
		{
			Point2DList.PolygonError polygonError = Point2DList.PolygonError.None;
			if (this.Count < 3 || this.Count > Point2DList.kMaxPolygonVertices)
			{
				return polygonError | Point2DList.PolygonError.NotEnoughVertices;
			}
			if (this.IsDegenerate())
			{
				polygonError |= Point2DList.PolygonError.Degenerate;
			}
			if (!this.IsSimple())
			{
				polygonError |= Point2DList.PolygonError.NotSimple;
			}
			if (this.GetArea() < MathUtil.EPSILON)
			{
				polygonError |= Point2DList.PolygonError.AreaTooSmall;
			}
			if ((polygonError & Point2DList.PolygonError.NotSimple) != Point2DList.PolygonError.NotSimple)
			{
				bool flag = false;
				Point2DList.WindingOrderType windingOrderType = Point2DList.WindingOrderType.CCW;
				Point2DList.WindingOrderType windingOrderType2 = Point2DList.WindingOrderType.CW;
				if (this.WindingOrder == windingOrderType2)
				{
					this.WindingOrder = windingOrderType;
					flag = true;
				}
				Point2D[] array = new Point2D[this.Count];
				Point2DList point2DList = new Point2DList(this.Count);
				for (int i = 0; i < this.Count; i++)
				{
					point2DList.Add(new Point2D(this[i].X, this[i].Y));
					int num = i;
					int num2 = this.NextIndex(i);
					Point2D point2D = new Point2D(this[num2].X - this[num].X, this[num2].Y - this[num].Y);
					array[i] = Point2D.Perpendicular(point2D, 1.0);
					array[i].Normalize();
				}
				for (int j = 0; j < this.Count; j++)
				{
					int num3 = this.PreviousIndex(j);
					if ((double)Math.Abs((float)Math.Asin(MathUtil.Clamp(Point2D.Cross(array[num3], array[j]), -1.0, 1.0))) <= Point2DList.kAngularSlop)
					{
						polygonError |= Point2DList.PolygonError.SidesTooCloseToParallel;
						break;
					}
				}
				if (flag)
				{
					this.WindingOrder = windingOrderType2;
				}
			}
			return polygonError;
		}

		// Token: 0x06001DAC RID: 7596 RVA: 0x0009BD58 File Offset: 0x00099F58
		public static string GetErrorString(Point2DList.PolygonError error)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			if (error == Point2DList.PolygonError.None)
			{
				stringBuilder.AppendFormat("No errors.\n", Array.Empty<object>());
			}
			else
			{
				if ((error & Point2DList.PolygonError.NotEnoughVertices) == Point2DList.PolygonError.NotEnoughVertices)
				{
					stringBuilder.AppendFormat("NotEnoughVertices: must have between 3 and {0} vertices.\n", Point2DList.kMaxPolygonVertices);
				}
				if ((error & Point2DList.PolygonError.NotConvex) == Point2DList.PolygonError.NotConvex)
				{
					stringBuilder.AppendFormat("NotConvex: Polygon is not convex.\n", Array.Empty<object>());
				}
				if ((error & Point2DList.PolygonError.NotSimple) == Point2DList.PolygonError.NotSimple)
				{
					stringBuilder.AppendFormat("NotSimple: Polygon is not simple (i.e. it intersects itself).\n", Array.Empty<object>());
				}
				if ((error & Point2DList.PolygonError.AreaTooSmall) == Point2DList.PolygonError.AreaTooSmall)
				{
					stringBuilder.AppendFormat("AreaTooSmall: Polygon's area is too small.\n", Array.Empty<object>());
				}
				if ((error & Point2DList.PolygonError.SidesTooCloseToParallel) == Point2DList.PolygonError.SidesTooCloseToParallel)
				{
					stringBuilder.AppendFormat("SidesTooCloseToParallel: Polygon's sides are too close to parallel.\n", Array.Empty<object>());
				}
				if ((error & Point2DList.PolygonError.TooThin) == Point2DList.PolygonError.TooThin)
				{
					stringBuilder.AppendFormat("TooThin: Polygon is too thin or core shape generation would move edge past centroid.\n", Array.Empty<object>());
				}
				if ((error & Point2DList.PolygonError.Degenerate) == Point2DList.PolygonError.Degenerate)
				{
					stringBuilder.AppendFormat("Degenerate: Polygon is degenerate (contains collinear points or duplicate coincident points).\n", Array.Empty<object>());
				}
				if ((error & Point2DList.PolygonError.Unknown) == Point2DList.PolygonError.Unknown)
				{
					stringBuilder.AppendFormat("Unknown: Unknown Polygon error!.\n", Array.Empty<object>());
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001DAD RID: 7597 RVA: 0x0009BE5C File Offset: 0x0009A05C
		public void RemoveDuplicateNeighborPoints()
		{
			int num = this.Count;
			int num2 = num - 1;
			int num3 = 0;
			while (num > 1 && num3 < num)
			{
				if (this.mPoints[num2].Equals(this.mPoints[num3]))
				{
					int num4 = Math.Max(num2, num3);
					this.mPoints.RemoveAt(num4);
					num--;
					if (num2 >= num)
					{
						num2 = num - 1;
					}
				}
				else
				{
					num2 = this.NextIndex(num2);
					num3++;
				}
			}
		}

		// Token: 0x06001DAE RID: 7598 RVA: 0x0009BECD File Offset: 0x0009A0CD
		public void Simplify()
		{
			this.Simplify(0.0);
		}

		// Token: 0x06001DAF RID: 7599 RVA: 0x0009BEE0 File Offset: 0x0009A0E0
		public void Simplify(double bias)
		{
			if (this.Count < 3)
			{
				return;
			}
			int num = 0;
			int num2 = this.Count;
			double num3 = bias * bias;
			while (num < num2 && num2 >= 3)
			{
				int num4 = this.PreviousIndex(num);
				int num5 = this.NextIndex(num);
				Point2D point2D = this[num4];
				Point2D point2D2 = this[num];
				Point2D point2D3 = this[num5];
				if ((point2D - point2D2).MagnitudeSquared() <= num3)
				{
					this.RemoveAt(num);
					num2--;
				}
				else if (TriangulationUtil.Orient2d(point2D, point2D2, point2D3) == Orientation.Collinear)
				{
					this.RemoveAt(num);
					num2--;
				}
				else
				{
					num++;
				}
			}
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x0009BF78 File Offset: 0x0009A178
		public void MergeParallelEdges(double tolerance)
		{
			if (this.Count <= 3)
			{
				return;
			}
			bool[] array = new bool[this.Count];
			int num = this.Count;
			for (int i = 0; i < this.Count; i++)
			{
				int num2 = ((i == 0) ? (this.Count - 1) : (i - 1));
				int num3 = i;
				int num4 = ((i == this.Count - 1) ? 0 : (i + 1));
				double num5 = this[num3].X - this[num2].X;
				double num6 = this[num3].Y - this[num2].Y;
				double num7 = this[num4].Y - this[num3].X;
				double num8 = this[num4].Y - this[num3].Y;
				double num9 = Math.Sqrt(num5 * num5 + num6 * num6);
				double num10 = Math.Sqrt(num7 * num7 + num8 * num8);
				if ((num9 <= 0.0 || num10 <= 0.0) && num > 3)
				{
					array[i] = true;
					num--;
				}
				double num11 = num5 / num9;
				num6 /= num9;
				num7 /= num10;
				num8 /= num10;
				double num12 = num11 * num8 - num7 * num6;
				double num13 = num11 * num7 + num6 * num8;
				if (Math.Abs(num12) < tolerance && num13 > 0.0 && num > 3)
				{
					array[i] = true;
					num--;
				}
				else
				{
					array[i] = false;
				}
			}
			if (num == this.Count || num == 0)
			{
				return;
			}
			int num14 = 0;
			Point2DList point2DList = new Point2DList(this);
			this.Clear();
			for (int j = 0; j < point2DList.Count; j++)
			{
				if (!array[j] && num != 0 && num14 != num)
				{
					if (num14 >= num)
					{
						throw new Exception(string.Concat(new string[]
						{
							"Point2DList::MergeParallelEdges - currIndex[ ",
							num14.ToString(),
							"] >= newNVertices[",
							num.ToString(),
							"]"
						}));
					}
					this.mPoints.Add(point2DList[j]);
					this.mBoundingBox.AddPoint(point2DList[j]);
					num14++;
				}
			}
			this.mWindingOrder = this.CalculateWindingOrder();
			this.mEpsilon = this.CalculateEpsilon();
		}

		// Token: 0x06001DB1 RID: 7601 RVA: 0x0009C1C4 File Offset: 0x0009A3C4
		public void ProjectToAxis(Point2D axis, out double min, out double max)
		{
			double num = Point2D.Dot(axis, this[0]);
			min = num;
			max = num;
			for (int i = 0; i < this.Count; i++)
			{
				num = Point2D.Dot(this[i], axis);
				if (num < min)
				{
					min = num;
				}
				else if (num > max)
				{
					max = num;
				}
			}
		}

		// Token: 0x0400175E RID: 5982
		public static readonly int kMaxPolygonVertices = 100000;

		// Token: 0x0400175F RID: 5983
		public static readonly double kLinearSlop = 0.005;

		// Token: 0x04001760 RID: 5984
		public static readonly double kAngularSlop = 0.0035367765131532297;

		// Token: 0x04001761 RID: 5985
		protected List<Point2D> mPoints = new List<Point2D>();

		// Token: 0x04001762 RID: 5986
		protected Rect2D mBoundingBox = new Rect2D();

		// Token: 0x04001763 RID: 5987
		protected Point2DList.WindingOrderType mWindingOrder = Point2DList.WindingOrderType.Unknown;

		// Token: 0x04001764 RID: 5988
		protected double mEpsilon = MathUtil.EPSILON;

		// Token: 0x02000C60 RID: 3168
		public enum WindingOrderType
		{
			// Token: 0x04004DB7 RID: 19895
			CW,
			// Token: 0x04004DB8 RID: 19896
			CCW,
			// Token: 0x04004DB9 RID: 19897
			Unknown,
			// Token: 0x04004DBA RID: 19898
			Default = 1
		}

		// Token: 0x02000C61 RID: 3169
		[Flags]
		public enum PolygonError : uint
		{
			// Token: 0x04004DBC RID: 19900
			None = 0U,
			// Token: 0x04004DBD RID: 19901
			NotEnoughVertices = 1U,
			// Token: 0x04004DBE RID: 19902
			NotConvex = 2U,
			// Token: 0x04004DBF RID: 19903
			NotSimple = 4U,
			// Token: 0x04004DC0 RID: 19904
			AreaTooSmall = 8U,
			// Token: 0x04004DC1 RID: 19905
			SidesTooCloseToParallel = 16U,
			// Token: 0x04004DC2 RID: 19906
			TooThin = 32U,
			// Token: 0x04004DC3 RID: 19907
			Degenerate = 64U,
			// Token: 0x04004DC4 RID: 19908
			Unknown = 1073741824U
		}
	}
}
