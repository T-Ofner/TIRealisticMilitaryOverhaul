using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000446 RID: 1094
public class BezierPath
{
	// Token: 0x060016E9 RID: 5865 RVA: 0x00076C68 File Offset: 0x00074E68
	public BezierPath(IEnumerable<BezierCurve> curves = null)
	{
		if (curves != null)
		{
			this.Segments.AddRange(curves);
		}
	}

	// Token: 0x060016EA RID: 5866 RVA: 0x00076C8C File Offset: 0x00074E8C
	public int GetIndex(double t, out double lerpFactor)
	{
		double num = this.Segments.Sum<BezierCurve>((BezierCurve x) => x.FastLength) * t;
		for (int i = 0; i < this.Segments.Count; i++)
		{
			if (num <= this.Segments[i].FastLength)
			{
				lerpFactor = num / this.Segments[i].FastLength;
				return i;
			}
			num -= this.Segments[i].FastLength;
		}
		lerpFactor = 1.0;
		return this.Segments.Count - 1;
	}

	// Token: 0x060016EB RID: 5867 RVA: 0x00076D34 File Offset: 0x00074F34
	public Vector3d GetPosition(double t)
	{
		double num;
		int index = this.GetIndex(t, out num);
		return this.Segments[index].GetPosition(num);
	}

	// Token: 0x060016EC RID: 5868 RVA: 0x00076D60 File Offset: 0x00074F60
	public double GetValue(double t, Func<int, double> GetValueAtIndex)
	{
		double num;
		int index = this.GetIndex(t, out num);
		return Mathd.Lerp(GetValueAtIndex(index), GetValueAtIndex(index + 1), num);
	}

	// Token: 0x060016ED RID: 5869 RVA: 0x00076D90 File Offset: 0x00074F90
	public double GetValue<T>(double t, IEnumerable<T> elements, Func<T, double> GetElementValue)
	{
		List<T> elementList = elements as List<T>;
		if (elementList == null)
		{
			elementList = elements.ToList<T>();
		}
		if (elementList.Count != this.Segments.Count + 1)
		{
			throw new NotSupportedException();
		}
		return this.GetValue(t, (int i) => GetElementValue(elementList[i]));
	}

	// Token: 0x060016EE RID: 5870 RVA: 0x00076E00 File Offset: 0x00075000
	public double GetPartialVisualLength(Vector3d eye, double t0, double t1, Func<Vector3d, Vector3d> GetTransformedPosition = null, int resolution = 5)
	{
		if (GetTransformedPosition == null)
		{
			GetTransformedPosition = (Vector3d position) => position;
		}
		double num = 0.0;
		Vector3d vector3d = GetTransformedPosition(this.GetPosition(t0));
		for (int i = 0; i < resolution; i++)
		{
			double num2 = t0 + (t1 - t0) * (double)(i + 1) / (double)resolution;
			Vector3d vector3d2 = GetTransformedPosition(this.GetPosition(num2));
			Vector3d vector3d3 = vector3d;
			vector3d = vector3d2;
			double num3 = num;
			Vector3d vector3d4 = vector3d3 - eye;
			Vector3d vector3d5 = vector3d2 - eye;
			num = num3 + Vector3d.Angle(in vector3d4, in vector3d5);
		}
		return num;
	}

	// Token: 0x060016EF RID: 5871 RVA: 0x00076E9E File Offset: 0x0007509E
	public double GetVisualLength(Vector3d eye, Func<Vector3d, Vector3d> GetTransformedPosition = null, int resolution = 5)
	{
		return this.GetPartialVisualLength(eye, 0.0, 1.0, GetTransformedPosition, resolution);
	}

	// Token: 0x060016F0 RID: 5872 RVA: 0x00076EBC File Offset: 0x000750BC
	public double GetMiddleX(Func<double, double, double> Function, double x0, double x1, double toleranceFraction = 0.05000000074505806)
	{
		double num = Function(0.0, x0);
		double num2 = num + Function(x0, x1);
		double num3 = num + (num2 - num) * 0.5;
		double num4 = (num2 - num) * toleranceFraction;
		double num5 = x0 + (x1 - x0) * 0.5;
		int num6 = 1;
		for (;;)
		{
			double num7 = num + Function(x0, num5);
			if (num7 > num3 - num4 && num7 < num3 + num4)
			{
				return num5;
			}
			if (num6 > 30)
			{
				break;
			}
			double num8 = (x1 - x0) / (double)Mathf.Pow(2f, (float)(++num6));
			if (num7 < num3 - num4)
			{
				num5 += num8;
			}
			else
			{
				num5 -= num8;
			}
		}
		return x0 + (x1 - x0) * 0.5;
	}

	// Token: 0x060016F1 RID: 5873 RVA: 0x00076F75 File Offset: 0x00075175
	public List<double> Subdivide(Func<double, double, double> Function, int steps, bool fast = true)
	{
		return this.Subdivide(Function, 0.0, 1.0, steps, fast).ToList<double>();
	}

	// Token: 0x060016F2 RID: 5874 RVA: 0x00076F98 File Offset: 0x00075198
	public IEnumerable<double> Subdivide(Func<double, double, double> Function, double x0, double x1, int steps, bool fast = true)
	{
		double middleX = this.GetMiddleX(Function, x0, x1, 0.05000000074505806);
		if (steps == 1)
		{
			return Enumerable.Empty<double>().Append(middleX);
		}
		double num = (middleX - x0) / (x1 - x0);
		bool flag = num < 0.20000000298023224 || num > 0.800000011920929;
		if (fast && !flag)
		{
			Function = (double x0_, double x1_) => x0;
		}
		return this.Subdivide(Function, x0, middleX, steps - 1, true).Append(middleX).Concat<double>(this.Subdivide(Function, middleX, x1, steps - 1, true));
	}

	// Token: 0x060016F3 RID: 5875 RVA: 0x0007704C File Offset: 0x0007524C
	public List<double> GetEqualVisualLengthSudvision(Vector3d eye, Func<Vector3d, Vector3d> GetTransformedPosition, int subdivisionCount = 7)
	{
		double totalLength = this.GetPartialVisualLength(eye, 0.0, 1.0, GetTransformedPosition, 20);
		return this.Subdivide((double x0, double x1) => this.GetPartialVisualLength(eye, x0, x1, GetTransformedPosition, 5) / totalLength, subdivisionCount, true);
	}

	// Token: 0x060016F4 RID: 5876 RVA: 0x000770B4 File Offset: 0x000752B4
	public double GetVisualLengthOfSubdivisionSegment(List<double> subdivision, int index, Vector3d eye, Func<Vector3d, Vector3d> GetTransformedPosition)
	{
		double num = 0.0;
		if (index > 0)
		{
			num = subdivision[index - 1];
		}
		double num2 = 1.0;
		if (index < subdivision.Count)
		{
			num2 = subdivision[index];
		}
		Vector3d vector3d = GetTransformedPosition(this.GetPosition(num)) - eye;
		Vector3d vector3d2 = GetTransformedPosition(this.GetPosition(num2)) - eye;
		return Vector3d.Angle(in vector3d, in vector3d2);
	}

	// Token: 0x060016F5 RID: 5877 RVA: 0x00077128 File Offset: 0x00075328
	public List<double> GetTransformedLengthOfSubdivisionSegments(List<double> subdivision, Vector3d eye, Func<Vector3d, Vector3d> GetTransformedPosition = null)
	{
		if (GetTransformedPosition == null)
		{
			GetTransformedPosition = (Vector3d position) => position;
		}
		List<double> list = new List<double>();
		Vector3d vector3d = GetTransformedPosition(this.GetPosition(subdivision.First<double>()));
		for (int i = 0; i < subdivision.Count - 1; i++)
		{
			Vector3d vector3d2 = GetTransformedPosition(this.GetPosition(subdivision[i + 1]));
			Vector3d vector3d3 = vector3d;
			vector3d = vector3d2;
			List<double> list2 = list;
			Vector3d vector3d4 = vector3d3 - eye;
			Vector3d vector3d5 = vector3d2 - eye;
			list2.Add(Vector3d.Angle(in vector3d4, in vector3d5));
		}
		return list;
	}

	// Token: 0x060016F6 RID: 5878 RVA: 0x000771C4 File Offset: 0x000753C4
	public Func<double, double> GetBakedVisualTFunction(Vector3d eye, Func<Vector3d, Vector3d> GetTransformedPosition = null, int resolution = 10)
	{
		if (resolution < 2)
		{
			resolution = 2;
		}
		List<double> equalVisualLengthSudvision = this.GetEqualVisualLengthSudvision(eye, GetTransformedPosition, 7);
		List<double> transformedLengthOfSubdivisionSegments = this.GetTransformedLengthOfSubdivisionSegments(equalVisualLengthSudvision, eye, GetTransformedPosition);
		List<double> visualTs = new List<double>();
		for (int i = 0; i <= resolution; i++)
		{
			visualTs.Add(this.GetVisualT((double)i / (double)resolution, eye, GetTransformedPosition, equalVisualLengthSudvision, transformedLengthOfSubdivisionSegments));
		}
		return delegate(double t)
		{
			if (t >= 1.0)
			{
				return 1.0;
			}
			int num = (int)(t * (double)resolution);
			double num2 = (t - (double)num / (double)resolution) / ((double)(num + 1) / (double)resolution - (double)num / (double)resolution);
			return Mathd.Lerp(visualTs[num], visualTs[num + 1], num2);
		};
	}

	// Token: 0x060016F7 RID: 5879 RVA: 0x0007724C File Offset: 0x0007544C
	public double GetVisualT(double t, Vector3d eye, Func<Vector3d, Vector3d> GetTransformedPosition = null, List<double> subdivision = null, List<double> transformedLengths = null)
	{
		if (t == 0.0)
		{
			return 0.0;
		}
		if (t == 1.0)
		{
			return 1.0;
		}
		if (GetTransformedPosition == null)
		{
			GetTransformedPosition = (Vector3d position) => position;
		}
		if (subdivision == null)
		{
			subdivision = this.GetEqualVisualLengthSudvision(eye, GetTransformedPosition, 7);
		}
		if (transformedLengths == null)
		{
			transformedLengths = this.GetTransformedLengthOfSubdivisionSegments(subdivision, eye, GetTransformedPosition);
		}
		double num = transformedLengths.Sum();
		double num2 = 0.0;
		for (int i = 0; i < transformedLengths.Count; i++)
		{
			double num3 = transformedLengths[i] / num;
			if (num3 + num2 > t)
			{
				double num4 = 0.0;
				if (i > 0)
				{
					num4 = subdivision[i - 1];
				}
				double num5 = (t - num2) / num3;
				num2 = num4 + (subdivision[i] - num4) * num5;
				break;
			}
			num2 += num3;
		}
		return num2;
	}

	// Token: 0x060016F8 RID: 5880 RVA: 0x00077338 File Offset: 0x00075538
	public void Smooth()
	{
		for (int i = 0; i < this.Segments.Count - 1; i++)
		{
			Vector3d a = this.Segments[i].A;
			Vector3d b = this.Segments[i].B;
			Vector3d b2 = this.Segments[i + 1].B;
			Vector3d vector3d = (b - a).normalized + (b - b2).normalized;
			Vector3d normalized = Vector3d.Cross(Vector3d.Cross(vector3d, b - a), vector3d).normalized;
			Vector3d vector3d2 = b - normalized * Vector3d.Distance(in b, in a) * 0.30000001192092896;
			Vector3d vector3d3 = b + normalized * Vector3d.Distance(in b, in b2) * 0.30000001192092896;
			if (i == 0)
			{
				this.Segments[i].ControlPointA = a + (vector3d2 - a) * 0.5;
			}
			this.Segments[i].ControlPointB = vector3d2;
			this.Segments[i].Type = BezierCurveType.Cubic;
			this.Segments[i + 1].A = b;
			this.Segments[i + 1].B = b2;
			this.Segments[i + 1].ControlPointA = vector3d3;
			if (i == this.Segments.Count - 2)
			{
				this.Segments[i + 1].ControlPointB = b2 + (vector3d3 - b2) * 0.5;
			}
			this.Segments[i + 1].Type = BezierCurveType.Cubic;
		}
	}

	// Token: 0x04001530 RID: 5424
	public List<BezierCurve> Segments = new List<BezierCurve>();
}
