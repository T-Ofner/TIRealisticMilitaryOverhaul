using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009F5 RID: 2549
	public class Polar
	{
		// Token: 0x060061DA RID: 25050 RVA: 0x002D6584 File Offset: 0x002D4784
		public static Vector3d ToCartesian(double radius, double inclination, double azimuth)
		{
			double num = radius * Mathd.Sin(inclination * 0.01745329238474369) * Mathd.Cos(azimuth * 0.01745329238474369);
			double num2 = radius * Mathd.Cos(inclination * 0.01745329238474369);
			double num3 = radius * Mathd.Sin(inclination * 0.01745329238474369) * Mathd.Sin(azimuth * 0.01745329238474369);
			return new Vector3d(num, num2, num3);
		}

		// Token: 0x060061DB RID: 25051 RVA: 0x002D65F2 File Offset: 0x002D47F2
		public Polar(double radius, double inclination, double azimuth)
		{
			this.radius = radius;
			this.inclination = inclination;
			this.azimuth = azimuth;
		}

		// Token: 0x060061DC RID: 25052 RVA: 0x002D660F File Offset: 0x002D480F
		public Vector3d ToCartesian()
		{
			return Polar.ToCartesian(this.radius, this.inclination, this.azimuth);
		}

		// Token: 0x0400447D RID: 17533
		public double radius;

		// Token: 0x0400447E RID: 17534
		public double inclination;

		// Token: 0x0400447F RID: 17535
		public double azimuth;
	}
}
