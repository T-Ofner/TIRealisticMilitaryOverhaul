using System;
using UnityEngine;

// Token: 0x02000443 RID: 1091
[Serializable]
public class BezierCurve
{
	// Token: 0x17000334 RID: 820
	// (get) Token: 0x060016DE RID: 5854 RVA: 0x0007676E File Offset: 0x0007496E
	public double Length
	{
		get
		{
			this.RefreshCache();
			return this.cachedLength;
		}
	}

	// Token: 0x17000335 RID: 821
	// (get) Token: 0x060016DF RID: 5855 RVA: 0x0007677C File Offset: 0x0007497C
	public double FastLength
	{
		get
		{
			if (this.cachedLength < 0.0)
			{
				this.cachedLength = this.ComputeLength(10);
			}
			return this.cachedLength;
		}
	}

	// Token: 0x060016E0 RID: 5856 RVA: 0x000767A4 File Offset: 0x000749A4
	public void RefreshCache()
	{
		if (this.cacheType == this.Type && (in this.cacheA) == (in this.A) && (in this.cacheB) == (in this.B) && (in this.cacheControlPointA) == (in this.ControlPointA) && (in this.cacheControlPointB) == (in this.ControlPointB))
		{
			return;
		}
		this.cachedLength = this.ComputeLength(10);
		this.cacheType = this.Type;
		this.cacheA = this.A;
		this.cacheB = this.B;
		this.cacheControlPointA = this.ControlPointA;
		this.cacheControlPointB = this.ControlPointB;
	}

	// Token: 0x060016E1 RID: 5857 RVA: 0x00076858 File Offset: 0x00074A58
	public double ComputeLength(int resolution = 10)
	{
		double num = 0.0;
		for (int i = 0; i < resolution; i++)
		{
			double num2 = (double)i / (double)resolution;
			double num3 = (double)(i + 1) / (double)resolution;
			double num4 = num;
			Vector3d position = this.GetPosition(num2);
			Vector3d position2 = this.GetPosition(num3);
			num = num4 + Vector3d.Distance(in position, in position2);
		}
		return num;
	}

	// Token: 0x060016E2 RID: 5858 RVA: 0x000768A8 File Offset: 0x00074AA8
	public Vector3d GetPosition(double t)
	{
		switch (this.Type)
		{
		case BezierCurveType.Linear:
			return Vector3d.Lerp(this.A, this.B, t);
		case BezierCurveType.Quadratic:
			return Mathd.Pow(1.0 - t, 2.0) * this.A + 2.0 * (1.0 - t) * t * this.ControlPointA + t * t * this.B;
		case BezierCurveType.Cubic:
			return Mathd.Pow(1.0 - t, 3.0) * this.A + 3.0 * Mathd.Pow(1.0 - t, 2.0) * t * this.ControlPointA + 3.0 * (1.0 - t) * t * t * this.ControlPointB + t * t * t * this.B;
		default:
			return Vector3d.zero;
		}
	}

	// Token: 0x0400151A RID: 5402
	public Vector3d A;

	// Token: 0x0400151B RID: 5403
	public Vector3d B;

	// Token: 0x0400151C RID: 5404
	public Vector3d ControlPointA;

	// Token: 0x0400151D RID: 5405
	public Vector3d ControlPointB;

	// Token: 0x0400151E RID: 5406
	public BezierCurveType Type;

	// Token: 0x0400151F RID: 5407
	private Vector3d cacheA;

	// Token: 0x04001520 RID: 5408
	private Vector3d cacheB;

	// Token: 0x04001521 RID: 5409
	private Vector3d cacheControlPointA;

	// Token: 0x04001522 RID: 5410
	private Vector3d cacheControlPointB;

	// Token: 0x04001523 RID: 5411
	private BezierCurveType cacheType;

	// Token: 0x04001524 RID: 5412
	private double cachedLength = -1.0;
}
