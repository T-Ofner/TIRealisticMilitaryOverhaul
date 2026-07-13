using System;
using System.Collections.Generic;
using Poly2Tri;
using UnityEngine;
using UnityEngine.Rendering;
using Vectrosity;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200055E RID: 1374
	public static class RegionUtility
	{
		// Token: 0x0600245B RID: 9307 RVA: 0x000C2BE4 File Offset: 0x000C0DE4
		public static List<List<Vector3>> CreateSegmentedPolysAsVector3(TIRegionOutline region, Transform parent = null, float? overrideQuality = null)
		{
			List<List<Vector3>> list = new List<List<Vector3>>(region.poly2DList.Count);
			foreach (CurvedPolygon curvedPolygon in region.poly2DList)
			{
				List<Vector3> list2 = RegionUtility.DrawRegionSpline(RegionUtility.Scale2DPoly(curvedPolygon.data, 1f, 1f, 0f), overrideQuality);
				list.Add(list2);
			}
			return list;
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x000C2C68 File Offset: 0x000C0E68
		public static List<VectorLine> CreateSegmentedPolysAsVectorLine(TIRegionOutline region, float xScale = 6.2831855f, float yscale = 3.1415927f, Transform parent = null, float? overrideQuality = null)
		{
			int num = 0;
			List<VectorLine> list = new List<VectorLine>(region.poly2DList.Count);
			foreach (CurvedPolygon curvedPolygon in region.poly2DList)
			{
				List<CurvedPolyPoint> list2 = RegionUtility.Scale2DPoly(curvedPolygon.data, xScale, yscale, 0f);
				VectorLine vectorLine = new VectorLine(region.regionName + num++.ToString(), new List<Vector3>(RegionUtility.GetNumRegionPoints(list2, null)), 1f, LineType.Continuous, Joins.Fill);
				RegionUtility.DrawRegionSpline(vectorLine, list2, overrideQuality);
				if (parent != null)
				{
					vectorLine.rectTransform.SetParent(parent, false);
				}
				list.Add(vectorLine);
			}
			return list;
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x000C2D44 File Offset: 0x000C0F44
		public static List<CurvedPolyPoint> Scale2DPoly(CurvedPolyPoint[] inPoints, float xScale = 6.2831855f, float yScale = 3.1415927f, float zOffset = 0f)
		{
			List<CurvedPolyPoint> list = new List<CurvedPolyPoint>();
			foreach (CurvedPolyPoint curvedPolyPoint in inPoints)
			{
				list.Add(curvedPolyPoint.Scale(xScale, yScale, 1f));
			}
			return list;
		}

		// Token: 0x0600245E RID: 9310 RVA: 0x000C2D84 File Offset: 0x000C0F84
		public static List<Vector3> DrawRegionSpline(List<CurvedPolyPoint> points, float? overrideQuality = null)
		{
			int num = 0;
			int numRegionPoints = RegionUtility.GetNumRegionPoints(points, overrideQuality);
			List<Vector3> list = new List<Vector3>(numRegionPoints);
			for (int i = 0; i < numRegionPoints; i++)
			{
				list.Add(Vector3.zero);
			}
			for (int j = 0; j < points.Count - 1; j++)
			{
				CurvedPolyPoint curvedPolyPoint = points[j];
				CurvedPolyPoint curvedPolyPoint2 = points[j + 1];
				int numRegionSegments = RegionUtility.GetNumRegionSegments(curvedPolyPoint, curvedPolyPoint2, overrideQuality);
				Vector3 vector = curvedPolyPoint.anchor;
				Vector3 vector2 = curvedPolyPoint2.anchor;
				Vector3 vector3 = (curvedPolyPoint2.bezier ? curvedPolyPoint2.bezier1 : curvedPolyPoint.anchor);
				Vector3 vector4 = (curvedPolyPoint2.bezier ? curvedPolyPoint2.bezier2 : curvedPolyPoint2.anchor);
				RegionUtility.MakeCurve(list, vector, vector3, vector2, vector4, numRegionSegments, num);
				num += numRegionSegments;
			}
			list[list.Count - 1] = list[0];
			return list;
		}

		// Token: 0x0600245F RID: 9311 RVA: 0x000C2E80 File Offset: 0x000C1080
		public static void DrawRegionSpline(VectorLine line, List<CurvedPolyPoint> points, float? overrideQuality = null)
		{
			int num = 0;
			for (int i = 0; i < points.Count - 1; i++)
			{
				CurvedPolyPoint curvedPolyPoint = points[i];
				CurvedPolyPoint curvedPolyPoint2 = points[i + 1];
				int numRegionSegments = RegionUtility.GetNumRegionSegments(curvedPolyPoint, curvedPolyPoint2, overrideQuality);
				Vector3 vector = curvedPolyPoint.anchor;
				Vector3 vector2 = curvedPolyPoint2.anchor;
				Vector3 vector3 = (curvedPolyPoint2.bezier ? curvedPolyPoint2.bezier1 : curvedPolyPoint.anchor);
				Vector3 vector4 = (curvedPolyPoint2.bezier ? curvedPolyPoint2.bezier2 : curvedPolyPoint2.anchor);
				line.MakeCurve(vector, vector3, vector2, vector4, numRegionSegments, num);
				num += numRegionSegments;
			}
		}

		// Token: 0x06002460 RID: 9312 RVA: 0x000C2F30 File Offset: 0x000C1130
		public static int GetNumRegionPoints(List<CurvedPolyPoint> points, float? overrideQuality = null)
		{
			int num = 1;
			for (int i = 0; i < points.Count - 1; i++)
			{
				num += RegionUtility.GetNumRegionSegments(points[i], points[i + 1], overrideQuality);
			}
			return num;
		}

		// Token: 0x06002461 RID: 9313 RVA: 0x000C2F6C File Offset: 0x000C116C
		public static int GetNumRegionSegments(CurvedPolyPoint p1, CurvedPolyPoint p2, float? overrideQuality = null)
		{
			float value = RegionUtility.segmentationQuality;
			float num = RegionUtility.BezierCurveLength(p1, p2);
			if (overrideQuality != null)
			{
				value = overrideQuality.Value;
			}
			float num2 = RegionUtility.maxSegLength - value * (RegionUtility.maxSegLength - RegionUtility.minSegLength) / 10f;
			return Mathf.Max(Mathf.RoundToInt(num / num2), p2.bezier ? 2 : 1);
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x000C2FCC File Offset: 0x000C11CC
		public static float BezierCurveLength(CurvedPolyPoint point1, CurvedPolyPoint point2)
		{
			Vector2 anchor = point1.anchor;
			Vector2 anchor2 = point2.anchor;
			float magnitude = (anchor2 - anchor).magnitude;
			if (point2.bezier)
			{
				Vector2 bezier = point2.bezier1;
				Vector2 bezier2 = point2.bezier2;
				return ((anchor - bezier).magnitude + (bezier2 - bezier).magnitude + (anchor2 - bezier2).magnitude + magnitude) / 2f;
			}
			return magnitude;
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x000C304C File Offset: 0x000C124C
		public static void MakeCurve(List<Vector3> m_points3, Vector3 anchor1, Vector3 control1, Vector3 anchor2, Vector3 control2, int segments, int index)
		{
			for (int i = 0; i < segments; i++)
			{
				m_points3[index + i] = RegionUtility.GetBezierPoint3D(ref anchor1, ref control1, ref anchor2, ref control2, (float)i / (float)segments);
			}
		}

		// Token: 0x06002464 RID: 9316 RVA: 0x000C3084 File Offset: 0x000C1284
		private static Vector3 GetBezierPoint3D(ref Vector3 anchor1, ref Vector3 control1, ref Vector3 anchor2, ref Vector3 control2, float t)
		{
			float num = 3f * (control1.x - anchor1.x);
			float num2 = 3f * (control2.x - control1.x) - num;
			float num3 = anchor2.x - anchor1.x - num - num2;
			float num4 = 3f * (control1.y - anchor1.y);
			float num5 = 3f * (control2.y - control1.y) - num4;
			float num6 = anchor2.y - anchor1.y - num4 - num5;
			float num7 = 3f * (control1.z - anchor1.z);
			float num8 = 3f * (control2.z - control1.z) - num7;
			float num9 = anchor2.z - anchor1.z - num7 - num8;
			return new Vector3(num3 * (t * t * t) + num2 * (t * t) + num * t + anchor1.x, num6 * (t * t * t) + num5 * (t * t) + num4 * t + anchor1.y, num9 * (t * t * t) + num8 * (t * t) + num7 * t + anchor1.z);
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x000C31B0 File Offset: 0x000C13B0
		public static List<Polygon> VectorLineListToPolygonList(List<VectorLine> vlList)
		{
			List<Polygon> list = new List<Polygon>();
			foreach (VectorLine vectorLine in vlList)
			{
				list.Add(RegionUtility.VectorLineToPolygon(vectorLine));
			}
			return list;
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x000C320C File Offset: 0x000C140C
		public static List<Polygon> VectorListToPolygonList(List<List<Vector3>> vList, string polyName = "foo")
		{
			List<Polygon> list = new List<Polygon>();
			int num = 0;
			foreach (List<Vector3> list2 in vList)
			{
				list.Add(RegionUtility.VectorListToPolygon(list2, polyName + num++.ToString()));
			}
			return list;
		}

		// Token: 0x06002467 RID: 9319 RVA: 0x000C327C File Offset: 0x000C147C
		public static Polygon VectorLineToPolygon(VectorLine vl)
		{
			int num = 0;
			PolygonPoint[] array = new PolygonPoint[vl.points3.Count];
			foreach (Vector3 vector in vl.points3)
			{
				array[num++] = new PolygonPoint((double)vector.x, (double)vector.y);
			}
			return new Polygon(array)
			{
				FileName = vl.name
			};
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x000C3308 File Offset: 0x000C1508
		public static Polygon VectorListToPolygon(List<Vector3> vl, string polyName = "")
		{
			int num = 0;
			PolygonPoint[] array = new PolygonPoint[vl.Count];
			foreach (Vector3 vector in vl)
			{
				array[num++] = new PolygonPoint((double)vector.x, (double)vector.y);
			}
			return new Polygon(array)
			{
				FileName = polyName
			};
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x000C3384 File Offset: 0x000C1584
		public static void TriangulatePolygon(Polygon poly, float? overrideQuality = null)
		{
			if (poly == null)
			{
				return;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			List<Vector2> list = RegionUtility.Create2DFibonacciSpherePoints(RegionUtility.NumberFibonacciSpherePointsFromQuality(overrideQuality), poly.MinY, poly.MaxY, poly.MinX, poly.MaxX);
			List<TriangulationPoint> list2 = new List<TriangulationPoint>();
			foreach (Vector2 vector in list)
			{
				if (poly.IsPointInside(new TriangulationPoint((double)vector.x, (double)vector.y)))
				{
					list2.Add(new TriangulationPoint((double)vector.x, (double)vector.y));
				}
			}
			poly.AddSteinerPoints(list2);
			RegionController.timeAddInteriorPoints += Time.realtimeSinceStartup - realtimeSinceStartup;
			P2T.Triangulate(poly);
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x000C3450 File Offset: 0x000C1650
		private static int NumberFibonacciSpherePointsFromQuality(float? overrideQuality = null)
		{
			float value = RegionUtility.segmentationQuality;
			if (overrideQuality != null)
			{
				value = overrideQuality.Value;
			}
			return (int)((float)RegionUtility.minFibonacciPoints + value * (float)(RegionUtility.maxFibonacciPoints - RegionUtility.minFibonacciPoints) / 10f);
		}

		// Token: 0x0600246B RID: 9323 RVA: 0x000C3490 File Offset: 0x000C1690
		public static List<Vector2> Create2DFibonacciSpherePoints(int numPoints, double minLat, double maxLat, double minLon, double maxLon)
		{
			float num = 6.2831855f;
			int num2 = (int)((double)numPoints / 2.0 * (1.0 + Mathd.Sin(minLat)));
			int num3 = (int)((double)numPoints / 2.0 * (1.0 + Mathd.Sin(maxLat))) + 1;
			List<Vector2> list = new List<Vector2>(Mathf.Abs(num3 - num2) + 1);
			for (int i = num2; i < num3; i++)
			{
				float num4 = (float)i;
				float num5 = Mathf.Asin(-1f + 2f * num4 / (float)numPoints);
				float num6;
				for (num6 = num * 0.618034f * num4 % num; num6 > 3.1415927f; num6 -= num)
				{
				}
				if ((double)num5 >= minLat && (double)num5 <= maxLat && (double)num6 >= minLon && (double)num6 <= maxLon)
				{
					list.Add(new Vector2(num6, num5));
				}
			}
			return list;
		}

		// Token: 0x0600246C RID: 9324 RVA: 0x000C3568 File Offset: 0x000C1768
		public static List<Vector2> Create2DFibonacciSpherePoints(int numPoints, bool display = false)
		{
			float num = 6.2831855f;
			List<Vector2> list = new List<Vector2>(numPoints);
			for (int i = 0; i < numPoints; i++)
			{
				float num2 = (float)i;
				float num3 = Mathf.Asin(-1f + 2f * num2 / (float)numPoints);
				float num4;
				for (num4 = num * 0.618034f * num2 % num; num4 > 3.1415927f; num4 -= num)
				{
				}
				list.Add(new Vector2(num4, num3));
			}
			if (display)
			{
				GameObject gameObject = new GameObject("Fibonacci Container");
				gameObject.transform.position = GameObject.Find("FlatMap").transform.position;
				foreach (Vector2 vector in list)
				{
					GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject2.transform.SetParent(gameObject.transform, false);
					Vector3 vector2 = new Vector3(vector.x * 60f / num, vector.y * 30f / 3.1415927f, 0f);
					gameObject2.transform.localPosition = vector2;
					gameObject2.transform.localScale = 0.2f * Vector3.one;
				}
			}
			return list;
		}

		// Token: 0x0600246D RID: 9325 RVA: 0x000C36B4 File Offset: 0x000C18B4
		public static void ConvertVectorLineTo3DInPlace(VectorLine vl, float radius = 20.005f)
		{
			for (int i = 0; i < vl.points3.Count; i++)
			{
				vl.points3[i] = RegionUtility.ThreeDimFromTwoDimCartesian((double)vl.points3[i].x, (double)vl.points3[i].y, radius);
			}
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x000C3710 File Offset: 0x000C1910
		public static VectorLine ConvertVectorLineTo3D(VectorLine vl, float radius = 20.005f)
		{
			VectorLine vectorLine = new VectorLine(vl.name, new List<Vector3>(vl.points3.Count), 1f, LineType.Continuous, Joins.Fill);
			int num = 0;
			foreach (Vector3 vector in vl.points3)
			{
				vectorLine.points3[num++] = RegionUtility.ThreeDimFromTwoDimCartesian((double)vector.x, (double)vector.y, radius);
			}
			return vectorLine;
		}

		// Token: 0x0600246F RID: 9327 RVA: 0x000C37A8 File Offset: 0x000C19A8
		public static void ConvertVectorListTo3DInPlace(List<Vector3> vList, float radius = 20.005f)
		{
			for (int i = 0; i < vList.Count; i++)
			{
				vList[i] = RegionUtility.ThreeDimFromTwoDimCartesian((double)vList[i].x, (double)vList[i].y, radius);
			}
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x000C37F0 File Offset: 0x000C19F0
		public static List<Vector3List> ConvertVector3List(List<List<Vector3>> list)
		{
			List<Vector3List> list2 = new List<Vector3List>(list.Count);
			foreach (List<Vector3> list3 in list)
			{
				Vector3List vector3List = new Vector3List
				{
					data = list3
				};
				list2.Add(vector3List);
			}
			return list2;
		}

		// Token: 0x06002471 RID: 9329 RVA: 0x000C3860 File Offset: 0x000C1A60
		public static List<List<Vector3>> ConvertVector3List(List<Vector3List> list)
		{
			List<List<Vector3>> list2 = new List<List<Vector3>>(list.Count);
			foreach (Vector3List vector3List in list)
			{
				List<Vector3> list3 = new List<Vector3>(vector3List.data.Count);
				foreach (Vector3 vector in vector3List.data)
				{
					list3.Add(vector);
				}
				list2.Add(list3);
			}
			return list2;
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x000C3910 File Offset: 0x000C1B10
		public static List<Vector3Array> ConvertVector3Array(List<Vector3[]> list)
		{
			List<Vector3Array> list2 = new List<Vector3Array>(list.Count);
			foreach (Vector3[] array in list)
			{
				Vector3Array vector3Array = new Vector3Array
				{
					data = array
				};
				list2.Add(vector3Array);
			}
			return list2;
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x000C3980 File Offset: 0x000C1B80
		public static List<Vector3[]> ConvertVector3Array(List<Vector3Array> list)
		{
			List<Vector3[]> list2 = new List<Vector3[]>(list.Count);
			foreach (Vector3Array vector3Array in list)
			{
				list2.Add(vector3Array.data);
			}
			return list2;
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x000C39E0 File Offset: 0x000C1BE0
		public static Vector2 RotatePoint(Vector2 pointToRotate, Vector2 centerPoint, float angleInDegrees)
		{
			float num = angleInDegrees * 0.017453292f;
			float num2 = Mathf.Cos(num);
			float num3 = Mathf.Sin(num);
			return new Vector2(num2 * (pointToRotate.x - centerPoint.x) - num3 * (pointToRotate.y - centerPoint.y) + centerPoint.x, num3 * (pointToRotate.x - centerPoint.x) + num2 * (pointToRotate.y - centerPoint.y) + centerPoint.y);
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x000C3A54 File Offset: 0x000C1C54
		public static Vector2 TwoDimFromThreeDimCartesian(Vector3 p)
		{
			float num = 1.25f - (Mathf.Atan2(p.z, -p.x) / 6.2831855f + 0.5f);
			if (num > 1f)
			{
				num -= 1f;
			}
			float num2 = Mathf.Asin(p.y * 2f) / 3.1415927f;
			return new Vector2(num * 2f - 1f, num2) * 100f;
		}

		// Token: 0x06002476 RID: 9334 RVA: 0x000C3ACC File Offset: 0x000C1CCC
		public static PolygonPoint LatLonFromSpherePoint(Vector3 pIn)
		{
			Vector3 normalized = pIn.normalized;
			double num = (double)Mathf.Asin(normalized.y);
			double num2 = (double)Mathf.Atan2(normalized.x, normalized.z);
			return new PolygonPoint(num, -num2);
		}

		// Token: 0x06002477 RID: 9335 RVA: 0x000C3B08 File Offset: 0x000C1D08
		public static Vector2d LatLonVector2FromSpherePoint(Vector3 pIn)
		{
			Vector3 normalized = pIn.normalized;
			double num = (double)Mathf.Asin(normalized.y);
			double num2 = (double)Mathf.Atan2(normalized.x, normalized.z);
			return new Vector2d(num, -num2);
		}

		// Token: 0x06002478 RID: 9336 RVA: 0x000C3B43 File Offset: 0x000C1D43
		public static Vector3 ScaledTwoDimCartesian(double x, double y, float xScale, float yScale)
		{
			return new Vector3(xScale * (float)x, yScale * (float)y, 0f);
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x000C3B58 File Offset: 0x000C1D58
		public static void ThreeDimFromTwoDimCartesian(Vector3 v, float radius = 20.005f)
		{
			float num = Mathf.Cos(v.y);
			float num2 = -Mathf.Sin(v.x) * num;
			float num3 = Mathf.Cos(v.x) * num;
			float num4 = Mathf.Sin(v.y);
			v.x = num2 * radius;
			v.y = num4 * radius;
			v.z = num3 * radius;
		}

		// Token: 0x0600247A RID: 9338 RVA: 0x000C3BB8 File Offset: 0x000C1DB8
		public static Vector3 ThreeDimFromTwoDimCartesian(double x, double y, float radius = 20.005f)
		{
			double num = Mathd.Cos(y);
			float num2 = (float)(-(float)Mathd.Sin(x) * num);
			double num3 = Mathd.Cos(x) * num;
			double num4 = Mathd.Sin(y);
			return new Vector3(num2, (float)num4, (float)num3) * radius;
		}

		// Token: 0x0600247B RID: 9339 RVA: 0x000C3BF5 File Offset: 0x000C1DF5
		public static bool ContainsPoint2D(PolygonPoint[] polyPoints, double x, double y)
		{
			return PolygonUtil.PointInPolygon2D(polyPoints, new Point2D(x, y));
		}

		// Token: 0x0600247C RID: 9340 RVA: 0x000C3C04 File Offset: 0x000C1E04
		public static void Draw2DRegionPolyOutlines(List<VectorLine> polys, float mapOffset = -0.01f, Transform parent = null)
		{
			foreach (VectorLine vectorLine in polys)
			{
				vectorLine.SetWidth(0.1f);
				vectorLine.SetColor(Color.black);
				vectorLine.Draw3D();
				if (parent != null)
				{
					vectorLine.rectTransform.SetParent(parent, false);
				}
				vectorLine.rectTransform.localPosition = new Vector3(0f, 0f, mapOffset);
			}
		}

		// Token: 0x0600247D RID: 9341 RVA: 0x000C3C98 File Offset: 0x000C1E98
		public static void DisplayRegionOutline3D(List<VectorLine> polys, Transform parent = null)
		{
			foreach (VectorLine vectorLine in polys)
			{
				vectorLine.SetWidth(10f);
				vectorLine.SetColor(Color.black);
				vectorLine.Draw3D();
				vectorLine.rectTransform.position = new Vector3(0f, 0f, 0f);
				if (parent != null)
				{
					vectorLine.rectTransform.SetParent(parent, false);
				}
			}
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x000C3D30 File Offset: 0x000C1F30
		public static List<VectorLine> DisplayRegionOutline3D(List<List<Vector3>> polys, string polyName, Transform parent = null)
		{
			List<VectorLine> list = new List<VectorLine>(polys.Count);
			foreach (List<Vector3> list2 in polys)
			{
				VectorLine vectorLine = new VectorLine(polyName, list2, 1f, LineType.Continuous, Joins.Fill);
				vectorLine.SetWidth(10f);
				vectorLine.SetColor(Color.black);
				vectorLine.Draw3D();
				vectorLine.rectTransform.position = new Vector3(0f, 0f, 0f);
				if (parent != null)
				{
					vectorLine.rectTransform.SetParent(parent, false);
				}
				list.Add(vectorLine);
			}
			return list;
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x000C3DEC File Offset: 0x000C1FEC
		public static Vector3[] MeshFromPolygon(Polygon poly, bool is3D = false, float offset = -0.0025f)
		{
			int num = 2;
			int num2 = 1;
			Vector3[] array = new Vector3[poly.Triangles.Count * 3];
			for (int i = 0; i < poly.Triangles.Count; i++)
			{
				DelaunayTriangle delaunayTriangle = poly.Triangles[i];
				if (is3D)
				{
					array[i * 3] = RegionUtility.ThreeDimFromTwoDimCartesian(delaunayTriangle.Points[0].X, delaunayTriangle.Points[0].Y, 20.005f);
					array[i * 3 + num] = RegionUtility.ThreeDimFromTwoDimCartesian(delaunayTriangle.Points[1].X, delaunayTriangle.Points[1].Y, 20.005f);
					array[i * 3 + num2] = RegionUtility.ThreeDimFromTwoDimCartesian(delaunayTriangle.Points[2].X, delaunayTriangle.Points[2].Y, 20.005f);
				}
				else
				{
					array[i * 3] = RegionUtility.ScaledTwoDimCartesian(delaunayTriangle.Points[0].X, delaunayTriangle.Points[0].Y, 1f, 1f);
					array[i * 3 + num] = RegionUtility.ScaledTwoDimCartesian(delaunayTriangle.Points[1].X, delaunayTriangle.Points[1].Y, 1f, 1f);
					array[i * 3 + num2] = RegionUtility.ScaledTwoDimCartesian(delaunayTriangle.Points[2].X, delaunayTriangle.Points[2].Y, 1f, 1f);
				}
			}
			return array;
		}

		// Token: 0x06002480 RID: 9344 RVA: 0x000C3FA8 File Offset: 0x000C21A8
		public static List<Vector3[]> MeshFromPolygon(List<Polygon> polyList, bool is3D = false, float offset = -0.0025f)
		{
			List<Vector3[]> list = new List<Vector3[]>(polyList.Count);
			foreach (Polygon polygon in polyList)
			{
				list.Add(RegionUtility.MeshFromPolygon(polygon, is3D, offset));
			}
			return list;
		}

		// Token: 0x06002481 RID: 9345 RVA: 0x000C400C File Offset: 0x000C220C
		public static Mesh CreateSurfaceMesh(Vector3[] surfPoints)
		{
			int num = surfPoints.Length - 1;
			int num2 = num + 1;
			int[] array = new int[num2];
			List<Vector3> list = new List<Vector3>(num2);
			List<Vector3> list2 = new List<Vector3>(num2);
			int num3 = -1;
			if (RegionUtility.s_vectorCache == null)
			{
				RegionUtility.s_vectorCache = new Dictionary<Vector3, int>(2000);
			}
			else
			{
				RegionUtility.s_vectorCache.Clear();
			}
			for (int i = 0; i <= num; i++)
			{
				Vector3 vector = surfPoints[i];
				if (RegionUtility.s_vectorCache.ContainsKey(vector))
				{
					array[i] = RegionUtility.s_vectorCache[vector];
				}
				else
				{
					list.Add(vector);
					list2.Add(vector.normalized);
					RegionUtility.s_vectorCache.Add(vector, ++num3);
					array[i] = num3;
				}
			}
			return new Mesh
			{
				vertices = list.ToArray(),
				normals = list2.ToArray(),
				triangles = array
			};
		}

		// Token: 0x06002482 RID: 9346 RVA: 0x000C40E8 File Offset: 0x000C22E8
		public static GameObject CreateSurface(string name, Vector3[] surfPoints, Material material)
		{
			GameObject gameObject = new GameObject(name, new Type[]
			{
				typeof(MeshRenderer),
				typeof(MeshFilter)
			});
			gameObject.hideFlags = HideFlags.DontSave;
			Mesh mesh = RegionUtility.CreateSurfaceMesh(surfPoints);
			mesh.name = "Mesh - " + name;
			mesh.hideFlags = HideFlags.DontSave;
			gameObject.GetComponent<MeshFilter>().mesh = mesh;
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.sharedMaterial = material;
				component.receiveShadows = false;
				component.shadowCastingMode = ShadowCastingMode.Off;
				component.lightProbeUsage = LightProbeUsage.Off;
				component.reflectionProbeUsage = ReflectionProbeUsage.Off;
			}
			return gameObject;
		}

		// Token: 0x04001B1D RID: 6941
		private const float PI = 3.1415927f;

		// Token: 0x04001B1E RID: 6942
		private const float TWOPI = 6.2831855f;

		// Token: 0x04001B1F RID: 6943
		public static float segmentationQuality = 0f;

		// Token: 0x04001B20 RID: 6944
		public static float maxSegLength = 0.02f;

		// Token: 0x04001B21 RID: 6945
		public static float minSegLength = 0.002f;

		// Token: 0x04001B22 RID: 6946
		public static int minFibonacciPoints = 40000;

		// Token: 0x04001B23 RID: 6947
		public static int maxFibonacciPoints = 200000;

		// Token: 0x04001B24 RID: 6948
		private const float SQRT_5 = 2.236068f;

		// Token: 0x04001B25 RID: 6949
		private const float phi = 0.618034f;

		// Token: 0x04001B26 RID: 6950
		private static Dictionary<Vector3, int> s_vectorCache;
	}
}
