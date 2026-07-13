using System;
using UnityEngine;

// Token: 0x0200044A RID: 1098
public struct SVector3
{
	// Token: 0x06001732 RID: 5938 RVA: 0x00078A7F File Offset: 0x00076C7F
	public SVector3(float radius, float polar, float azimuth)
	{
		this.radius = radius;
		this.polar = polar;
		this.azimuth = azimuth;
	}

	// Token: 0x06001733 RID: 5939 RVA: 0x00078A98 File Offset: 0x00076C98
	public Vector3 ToCartesian()
	{
		float num = (float)((double)this.radius * Mathd.Cos((double)this.azimuth) * Mathd.Sin((double)this.polar));
		double num2 = (double)this.radius * Mathd.Sin((double)this.azimuth) * Mathd.Sin((double)this.polar);
		double num3 = (double)this.radius * Mathd.Cos((double)this.polar);
		return new Vector3(num, (float)num2, (float)num3);
	}

	// Token: 0x06001734 RID: 5940 RVA: 0x00078B08 File Offset: 0x00076D08
	public static SVector3 ToSpherical(Vector3 v)
	{
		if (v.x == 0f)
		{
			v.x = Mathf.Epsilon;
		}
		float num = Mathf.Sqrt(v.x * v.x + v.y * v.y + v.z * v.z);
		float num2 = Mathf.Atan2(v.z, v.x);
		if (v.x < 0f)
		{
			num2 += 3.1415927f;
		}
		float num3 = Mathf.Asin(v.y / num);
		return new SVector3(num, num2, num3);
	}

	// Token: 0x04001543 RID: 5443
	public float radius;

	// Token: 0x04001544 RID: 5444
	public float polar;

	// Token: 0x04001545 RID: 5445
	public float azimuth;
}
