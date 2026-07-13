using System;
using UnityEngine;

namespace Poly2Tri
{
	// Token: 0x020004DF RID: 1247
	public class MathUtil
	{
		// Token: 0x06001D2E RID: 7470 RVA: 0x0009A7E9 File Offset: 0x000989E9
		public static bool AreValuesEqual(double val1, double val2)
		{
			return MathUtil.AreValuesEqual(val1, val2, MathUtil.EPSILON);
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x0009A7F7 File Offset: 0x000989F7
		public static bool AreValuesEqual(double val1, double val2, double tolerance)
		{
			return val1 >= val2 - tolerance && val1 <= val2 + tolerance;
		}

		// Token: 0x06001D30 RID: 7472 RVA: 0x0009A808 File Offset: 0x00098A08
		public static bool IsValueBetween(double val, double min, double max, double tolerance)
		{
			if (min > max)
			{
				double num = min;
				min = max;
				max = num;
			}
			return val + tolerance >= min && val - tolerance <= max;
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x0009A824 File Offset: 0x00098A24
		public static double RoundWithPrecision(double f, double precision)
		{
			if (precision < 0.0)
			{
				return f;
			}
			double num = Math.Pow(10.0, precision);
			return Math.Floor(f * num) / num;
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x0009A859 File Offset: 0x00098A59
		public static double Clamp(double a, double low, double high)
		{
			return Math.Max(low, Math.Min(a, high));
		}

		// Token: 0x06001D33 RID: 7475 RVA: 0x0009A868 File Offset: 0x00098A68
		public static void Swap<T>(ref T a, ref T b)
		{
			T t = a;
			a = b;
			b = t;
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x0009A890 File Offset: 0x00098A90
		public static uint Jenkins32Hash(byte[] data, uint nInitialValue)
		{
			foreach (byte b in data)
			{
				nInitialValue += (uint)b;
				nInitialValue += nInitialValue << 10;
				nInitialValue += nInitialValue >> 6;
			}
			nInitialValue += nInitialValue << 3;
			nInitialValue ^= nInitialValue >> 11;
			nInitialValue += nInitialValue << 15;
			return nInitialValue;
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x0009A8E0 File Offset: 0x00098AE0
		public static Vector3d GetSphericalPosition(double latitude, double longitude, Quaterniond parentRotation, float parentRadius, Vector3d parentPosition)
		{
			return parentRotation * Quaterniond.AngleAxis(longitude, -Vector3.up) * Quaterniond.AngleAxis(latitude, -Vector3.right) * Vector3.forward * (double)parentRadius + parentPosition;
		}

		// Token: 0x04001758 RID: 5976
		public static double EPSILON = 1E-12;
	}
}
