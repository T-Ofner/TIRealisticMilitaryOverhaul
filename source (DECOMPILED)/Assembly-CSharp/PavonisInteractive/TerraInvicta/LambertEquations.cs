using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000788 RID: 1928
	public struct LambertEquations
	{
		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06003D52 RID: 15698 RVA: 0x00180F9C File Offset: 0x0017F19C
		// (set) Token: 0x06003D53 RID: 15699 RVA: 0x00180FA4 File Offset: 0x0017F1A4
		public Vector3d initialVelocity { readonly get; private set; }

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06003D54 RID: 15700 RVA: 0x00180FAD File Offset: 0x0017F1AD
		// (set) Token: 0x06003D55 RID: 15701 RVA: 0x00180FB5 File Offset: 0x0017F1B5
		public Vector3d finalVelocity { readonly get; private set; }

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06003D56 RID: 15702 RVA: 0x00180FBE File Offset: 0x0017F1BE
		// (set) Token: 0x06003D57 RID: 15703 RVA: 0x00180FC6 File Offset: 0x0017F1C6
		public Vector3d burn0 { readonly get; private set; }

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06003D58 RID: 15704 RVA: 0x00180FCF File Offset: 0x0017F1CF
		// (set) Token: 0x06003D59 RID: 15705 RVA: 0x00180FD7 File Offset: 0x0017F1D7
		public Vector3d burn1 { readonly get; private set; }

		// Token: 0x06003D5A RID: 15706 RVA: 0x00180FE0 File Offset: 0x0017F1E0
		public double SolveLambert(double TransitTimeSeconds, CartesianState InitialState, CartesianState EndState, double barycenterMu, bool bRetrograde = false, bool bFastPass = false)
		{
			Vector3d position = InitialState.position;
			Vector3d position2 = EndState.position;
			double magnitude = position.magnitude;
			double magnitude2 = position2.magnitude;
			double num = Mathd.Sqrt(magnitude * magnitude + magnitude2 * magnitude2 - 2.0 * Vector3d.Dot(in position, in position2));
			double num2 = (num + magnitude + magnitude2) / 2.0;
			Vector3d normalized = position.normalized;
			Vector3d normalized2 = position2.normalized;
			Vector3d vector3d = Vector3d.Cross(normalized, normalized2).normalized;
			if (vector3d.sqrMagnitude < 0.5)
			{
				Vector3d normalized3 = Vector3d.Cross(InitialState.position, InitialState.velocity).normalized;
				Vector3d normalized4 = Vector3d.Cross(EndState.position, EndState.velocity).normalized;
				vector3d = (normalized3 + normalized4).normalized;
			}
			this.lambda2 = Mathd.Max(1.0 - num / num2, 0.0);
			this.lambda = Mathd.Sqrt(this.lambda2);
			Vector3d vector3d2;
			Vector3d vector3d3;
			if (vector3d.z < 0.0)
			{
				this.lambda = -this.lambda;
				vector3d2 = Vector3d.Cross(normalized, vector3d);
				vector3d3 = Vector3d.Cross(normalized2, vector3d);
			}
			else
			{
				vector3d2 = Vector3d.Cross(vector3d, normalized);
				vector3d3 = Vector3d.Cross(vector3d, normalized2);
			}
			if (bRetrograde)
			{
				this.lambda = -this.lambda;
				vector3d2 = -vector3d2;
				vector3d3 = -vector3d3;
			}
			this.lambda3 = this.lambda * this.lambda2;
			double num3 = Mathd.Sqrt(2.0 * barycenterMu / Mathd.Pow(num2, 3.0)) * TransitTimeSeconds;
			double num4 = Mathd.Acos(this.lambda) + this.lambda * Mathd.Sqrt(1.0 - this.lambda2);
			double num5 = 0.6666666666666666 * (1.0 - this.lambda3);
			double num6;
			if (num3 >= num4)
			{
				num6 = -(num3 - num4) / (num3 - num4 + 4.0);
			}
			else if (num3 <= num5)
			{
				num6 = num5 * (num5 - num3) / (0.4 * (1.0 - this.lambda2 * this.lambda3) * num3) + 1.0;
			}
			else
			{
				num6 = Mathd.Pow(num3 / num4, 0.6931471805599453 / Mathd.Log(num5 / num4)) - 1.0;
			}
			double num7 = this.householder(num3, num6, 1E-11, 15);
			if (double.IsNaN(num7) || double.IsInfinity(num7))
			{
				Log.Warn("Lambert solver householder failed: trajectory is nearly parabolic.", Array.Empty<object>());
				num7 = num6;
			}
			double num8 = Mathd.Sqrt(barycenterMu * num2 / 2.0);
			double num9 = (magnitude - magnitude2) / num;
			double num10 = Mathd.Sqrt(1.0 - num9 * num9);
			double num11 = Mathd.Sqrt(1.0 - this.lambda2 + this.lambda2 * num7 * num7);
			double num12 = num8 * (this.lambda * num11 - num7 - num9 * (this.lambda * num11 + num7)) / magnitude;
			double num13 = -num8 * (this.lambda * num11 - num7 + num9 * (this.lambda * num11 + num7)) / magnitude2;
			double num14 = num8 * num10 * (num11 + this.lambda * num7);
			double num15 = num14 / magnitude;
			double num16 = num14 / magnitude2;
			this.initialVelocity = num12 * normalized + num15 * vector3d2;
			this.finalVelocity = num13 * normalized2 + num16 * vector3d3;
			this.burn0 = this.initialVelocity - InitialState.velocity;
			this.burn1 = EndState.velocity - this.finalVelocity;
			return this.burn0.magnitude + this.burn1.magnitude;
		}

		// Token: 0x06003D5B RID: 15707 RVA: 0x001813E8 File Offset: 0x0017F5E8
		private double householder(double T, double x0, double allowedError, int maxIterations)
		{
			int num = 0;
			double num2 = 1.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			while (num2 > allowedError && num < maxIterations)
			{
				double num6 = this.xToTimeOfTransit(x0);
				this.dTdx(ref num3, ref num4, ref num5, x0, num6);
				double num7 = num6 - T;
				double num8 = num3 * num3;
				double num9 = x0 - num7 * (num8 - num7 * num4 / 2.0) / (num3 * (num8 - num7 * num4) + num5 * num7 * num7 / 6.0);
				num2 = Mathd.Abs(x0 - num9);
				x0 = num9;
				num++;
			}
			return x0;
		}

		// Token: 0x06003D5C RID: 15708 RVA: 0x00181498 File Offset: 0x0017F698
		private double xToTimeOfTransit(double x)
		{
			double num = 1.0 / (1.0 - Mathd.Pow(x, 2.0));
			if (num > 0.0)
			{
				double num2 = 2.0 * Mathd.Acos(x);
				double num3 = 2.0 * Mathd.Asin(Mathd.Sqrt(this.lambda2 / num));
				if (this.lambda < 0.0)
				{
					num3 = -num3;
				}
				return num * Mathd.Sqrt(num) * (num2 - Mathd.Sin(num2) - (num3 - Mathd.Sin(num3))) / 2.0;
			}
			double num4 = 2.0 * Mathd.ACosh(x);
			double num5 = 2.0 * Mathd.ASinh(Mathd.Sqrt(-this.lambda2 / num));
			if (this.lambda < 0.0)
			{
				num5 = -num5;
			}
			return -num * Mathd.Sqrt(-num) * (num5 - Mathd.Sinh(num5) - (num4 - Mathd.Sinh(num4))) / 2.0;
		}

		// Token: 0x06003D5D RID: 15709 RVA: 0x001815AC File Offset: 0x0017F7AC
		private double xToTimeOfTransit_Lagrange(double x)
		{
			double num = 1.0 / (1.0 - Mathd.Pow(x, 2.0));
			if (num > 0.0)
			{
				double num2 = 2.0 * Mathd.Acos(x);
				double num3 = 2.0 * Mathd.Asin(Mathd.Sqrt(this.lambda2 / num));
				if (this.lambda < 0.0)
				{
					num3 = -num3;
				}
				return num * Mathd.Sqrt(num) * (num2 - Mathd.Sin(num2) - (num3 - Mathd.Sin(num3))) / 2.0;
			}
			double num4 = 2.0 * Mathd.ACosh(x);
			double num5 = 2.0 * Mathd.ASinh(Mathd.Sqrt(-this.lambda2 / num));
			if (this.lambda < 0.0)
			{
				num5 = -num5;
			}
			return -num * Mathd.Sqrt(-num) * (num5 - Mathd.Sinh(num5) - (num4 - Mathd.Sinh(num4))) / 2.0;
		}

		// Token: 0x06003D5E RID: 15710 RVA: 0x001816C0 File Offset: 0x0017F8C0
		private double xToTimeOfTransit_Lancaster(double x)
		{
			double num = Mathd.Pow(x, 2.0) - 1.0;
			double num2 = Mathd.Abs(num);
			double num3 = Mathd.Sqrt(1.0 + this.lambda2 * num);
			double num4 = Mathd.Sqrt(num2);
			double num5 = x * num3 - this.lambda;
			double num6;
			if (num < 0.0)
			{
				num6 = Mathd.Acos(num5);
			}
			else
			{
				num6 = Mathd.Log(num4 * (num3 - this.lambda * x) + num5);
			}
			return (x - this.lambda * num3 - num6 / num4) / num;
		}

		// Token: 0x06003D5F RID: 15711 RVA: 0x00181754 File Offset: 0x0017F954
		private double xToTimeOfTransit_Battin(double x)
		{
			double num = Mathd.Pow(x, 2.0) - 1.0;
			double num2 = Mathd.Sqrt(1.0 + this.lambda2 * num) - this.lambda * x;
			double num3 = (1.0 - this.lambda - x * num2) / 2.0;
			double num4 = this.hypergeometricF(num3, 1E-11);
			num4 = 1.3333333333333333 * num4;
			return (Mathd.Pow(num2, 3.0) * num4 + 4.0 * this.lambda * num2) / 2.0;
		}

		// Token: 0x06003D60 RID: 15712 RVA: 0x00181808 File Offset: 0x0017FA08
		private double hypergeometricF(double z, double tol)
		{
			double num = 1.0;
			double num2 = 1.0;
			double num3 = 1.0;
			int num4 = 0;
			while (num3 > tol)
			{
				double num5 = num2 * (3.0 + (double)num4) * (1.0 + (double)num4) / (2.5 + (double)num4) * z / ((double)num4 + 1.0);
				double num6 = num + num5;
				num3 = Mathd.Abs(num5);
				num = num6;
				num2 = num5;
				num4++;
			}
			return num;
		}

		// Token: 0x06003D61 RID: 15713 RVA: 0x00181898 File Offset: 0x0017FA98
		private void dTdx(ref double DT, ref double DDT, ref double DDDT, double x, double T)
		{
			double num = 1.0 - x * x;
			double num2 = 1.0 - this.lambda2 * num;
			double num3 = Mathd.Sqrt(num2);
			double num4 = num2 * num3;
			DT = 1.0 / num * (3.0 * T * x - 2.0 + 2.0 * this.lambda3 * x / num3);
			DDT = 1.0 / num * (3.0 * T + 5.0 * x * DT + 2.0 * (1.0 - this.lambda2) * this.lambda3 / num4);
			DDDT = 1.0 / num * (7.0 * x * DDT + 8.0 * DT - 6.0 * (1.0 - this.lambda2) * this.lambda2 * this.lambda3 * x / num4 / num2);
		}

		// Token: 0x04002624 RID: 9764
		private double lambda;

		// Token: 0x04002625 RID: 9765
		private double lambda2;

		// Token: 0x04002626 RID: 9766
		private double lambda3;
	}
}
