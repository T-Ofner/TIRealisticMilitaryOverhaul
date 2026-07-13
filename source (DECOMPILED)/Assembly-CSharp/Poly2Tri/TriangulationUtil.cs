using System;

namespace Poly2Tri
{
	// Token: 0x020004DC RID: 1244
	public class TriangulationUtil
	{
		// Token: 0x06001D10 RID: 7440 RVA: 0x00099FB8 File Offset: 0x000981B8
		public static bool SmartIncircle(Point2D pa, Point2D pb, Point2D pc, Point2D pd)
		{
			double x = pd.X;
			double y = pd.Y;
			double num = pa.X - x;
			double num2 = pa.Y - y;
			double num3 = pb.X - x;
			double num4 = pb.Y - y;
			double num5 = num * num4;
			double num6 = num3 * num2;
			double num7 = num5 - num6;
			if (num7 <= 0.0)
			{
				return false;
			}
			double num8 = pc.X - x;
			double num9 = pc.Y - y;
			double num10 = num8 * num2;
			double num11 = num * num9;
			double num12 = num10 - num11;
			if (num12 <= 0.0)
			{
				return false;
			}
			double num13 = num3 * num9;
			double num14 = num8 * num4;
			double num15 = num * num + num2 * num2;
			double num16 = num3 * num3 + num4 * num4;
			double num17 = num8 * num8 + num9 * num9;
			return num15 * (num13 - num14) + num16 * num12 + num17 * num7 > 0.0;
		}

		// Token: 0x06001D11 RID: 7441 RVA: 0x0009A098 File Offset: 0x00098298
		public static bool InScanArea(Point2D pa, Point2D pb, Point2D pc, Point2D pd)
		{
			double x = pd.X;
			double y = pd.Y;
			double num = pa.X - x;
			double num2 = pa.Y - y;
			double num3 = pb.X - x;
			double num4 = pb.Y - y;
			double num5 = num * num4;
			double num6 = num3 * num2;
			if (num5 - num6 <= 0.0)
			{
				return false;
			}
			double num7 = pc.X - x;
			double num8 = pc.Y - y;
			double num9 = num7 * num2;
			double num10 = num * num8;
			return num9 - num10 > 0.0;
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x0009A120 File Offset: 0x00098320
		public static Orientation Orient2d(Point2D pa, Point2D pb, Point2D pc)
		{
			double num = (pa.X - pc.X) * (pb.Y - pc.Y);
			double num2 = (pa.Y - pc.Y) * (pb.X - pc.X);
			double num3 = num - num2;
			if (num3 > -MathUtil.EPSILON && num3 < MathUtil.EPSILON)
			{
				return Orientation.Collinear;
			}
			if (num3 > 0.0)
			{
				return Orientation.CCW;
			}
			return Orientation.CW;
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x0009A189 File Offset: 0x00098389
		public static bool PointInBoundingBox(double xmin, double xmax, double ymin, double ymax, Point2D p)
		{
			return p.X > xmin && p.X < xmax && p.Y > ymin && p.Y < ymax;
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x0009A1B5 File Offset: 0x000983B5
		public static bool PointOnLineSegment2D(Point2D lineStart, Point2D lineEnd, Point2D p, double epsilon)
		{
			return TriangulationUtil.PointOnLineSegment2D(lineStart.X, lineStart.Y, lineEnd.X, lineEnd.Y, p.X, p.Y, epsilon);
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x0009A1E4 File Offset: 0x000983E4
		public static bool PointOnLineSegment2D(double x1, double y1, double x2, double y2, double x, double y, double epsilon)
		{
			if (!MathUtil.IsValueBetween(x, x1, x2, epsilon) || !MathUtil.IsValueBetween(y, y1, y2, epsilon))
			{
				return false;
			}
			if (MathUtil.AreValuesEqual(x2 - x1, 0.0, epsilon))
			{
				return true;
			}
			double num = (y2 - y1) / (x2 - x1);
			double num2 = -(num * x1) + y1;
			return MathUtil.AreValuesEqual(y - (num * x + num2), 0.0, epsilon);
		}

		// Token: 0x06001D16 RID: 7446 RVA: 0x0009A24C File Offset: 0x0009844C
		public static bool RectsIntersect(Rect2D r1, Rect2D r2)
		{
			return r1.Right > r2.Left && r1.Left < r2.Right && r1.Bottom > r2.Top && r1.Top < r2.Bottom;
		}

		// Token: 0x06001D17 RID: 7447 RVA: 0x0009A288 File Offset: 0x00098488
		public static bool LinesIntersect2D(Point2D ptStart0, Point2D ptEnd0, Point2D ptStart1, Point2D ptEnd1, bool firstIsSegment, bool secondIsSegment, bool coincidentEndPointCollisions, ref Point2D pIntersectionPt, double epsilon)
		{
			double num = (ptEnd0.X - ptStart0.X) * (ptStart1.Y - ptEnd1.Y) - (ptStart1.X - ptEnd1.X) * (ptEnd0.Y - ptStart0.Y);
			if (Math.Abs(num) < epsilon)
			{
				return false;
			}
			double num2 = (ptStart1.X - ptStart0.X) * (ptStart1.Y - ptEnd1.Y) - (ptStart1.X - ptEnd1.X) * (ptStart1.Y - ptStart0.Y);
			double num3 = (ptEnd0.X - ptStart0.X) * (ptStart1.Y - ptStart0.Y) - (ptStart1.X - ptStart0.X) * (ptEnd0.Y - ptStart0.Y);
			double num4 = 1.0 / num;
			double num5 = num2 * num4;
			double num6 = num3 * num4;
			if ((!firstIsSegment || (num5 >= 0.0 && num5 <= 1.0)) && (!secondIsSegment || (num6 >= 0.0 && num6 <= 1.0)) && (coincidentEndPointCollisions || (!MathUtil.AreValuesEqual(0.0, num5, epsilon) && !MathUtil.AreValuesEqual(0.0, num6, epsilon))))
			{
				if (pIntersectionPt != null)
				{
					pIntersectionPt.X = ptStart0.X + num5 * (ptEnd0.X - ptStart0.X);
					pIntersectionPt.Y = ptStart0.Y + num5 * (ptEnd0.Y - ptStart0.Y);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x0009A40C File Offset: 0x0009860C
		public static bool LinesIntersect2D(Point2D ptStart0, Point2D ptEnd0, Point2D ptStart1, Point2D ptEnd1, ref Point2D pIntersectionPt, double epsilon)
		{
			return TriangulationUtil.LinesIntersect2D(ptStart0, ptEnd0, ptStart1, ptEnd1, true, true, false, ref pIntersectionPt, epsilon);
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x0009A429 File Offset: 0x00098629
		public static double LI2DDotProduct(Point2D v0, Point2D v1)
		{
			return v0.X * v1.X + v0.Y * v1.Y;
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x0009A448 File Offset: 0x00098648
		public static bool RaysIntersect2D(Point2D ptRayOrigin0, Point2D ptRayVector0, Point2D ptRayOrigin1, Point2D ptRayVector1, ref Point2D ptIntersection)
		{
			double num = 0.01;
			if (ptIntersection == null)
			{
				return Math.Abs(ptRayVector1.X - ptRayVector0.X) > num && Math.Abs(ptRayVector1.Y - ptRayVector0.Y) > num;
			}
			Point2D point2D = new Point2D(ptRayOrigin1.X - ptRayOrigin0.X, ptRayOrigin1.Y - ptRayOrigin0.Y);
			Point2D point2D2 = new Point2D(-ptRayVector1.Y, ptRayVector1.X);
			double num2 = TriangulationUtil.LI2DDotProduct(ptRayVector0, point2D2);
			if (Math.Abs(num2) < num)
			{
				return false;
			}
			double num3 = TriangulationUtil.LI2DDotProduct(point2D, point2D2) / num2;
			ptIntersection.X = ptRayOrigin0.X + ptRayVector0.X * num3;
			ptIntersection.Y = ptRayOrigin0.Y + ptRayVector0.Y * num3;
			return true;
		}
	}
}
