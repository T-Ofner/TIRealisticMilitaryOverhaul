using System;
using UnityEngine;

// Token: 0x0200044B RID: 1099
public struct SVector3d
{
	// Token: 0x06001735 RID: 5941 RVA: 0x00078B9A File Offset: 0x00076D9A
	public SVector3d(double radius, double polar, double azimuth)
	{
		this.radius = radius;
		this.polar = polar;
		this.azimuth = azimuth;
	}

	// Token: 0x06001736 RID: 5942 RVA: 0x00078BB4 File Offset: 0x00076DB4
	public Vector3d ToCartesian()
	{
		double num = this.radius * Mathd.Cos(this.azimuth) * Mathd.Sin(this.polar);
		double num2 = this.radius * Mathd.Sin(this.azimuth) * Mathd.Sin(this.polar);
		double num3 = this.radius * Mathd.Cos(this.polar);
		return new Vector3d(num, num2, num3);
	}

	// Token: 0x06001737 RID: 5943 RVA: 0x00078C18 File Offset: 0x00076E18
	public static SVector3d ToSpherical(Vector3d v)
	{
		if (v.x == 0.0)
		{
			v.x = 1.401298E-45;
		}
		double num = Mathd.Sqrt(v.x * v.x + v.y * v.y + v.z * v.z);
		double num2 = Mathd.Atan(v.z / v.x);
		if (v.x < 0.0)
		{
			num2 += 3.141592653589793;
		}
		double num3 = Mathd.Asin(v.y / num);
		return new SVector3d(num, num2, num3);
	}

	// Token: 0x04001546 RID: 5446
	public double radius;

	// Token: 0x04001547 RID: 5447
	public double polar;

	// Token: 0x04001548 RID: 5448
	public double azimuth;
}
