using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using Unity.Burst;

namespace UnityEngine
{
	// Token: 0x020004E8 RID: 1256
	[BurstCompile]
	public struct Mathd
	{
		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001E0A RID: 7690 RVA: 0x0009DB61 File Offset: 0x0009BD61
		public static double G
		{
			get
			{
				return 6.67384E-11;
			}
		}

		// Token: 0x06001E0B RID: 7691 RVA: 0x0009DB6C File Offset: 0x0009BD6C
		[BurstCompile]
		public static double Sinh(double d)
		{
			return Math.Sinh(d);
		}

		// Token: 0x06001E0C RID: 7692 RVA: 0x0009DB74 File Offset: 0x0009BD74
		[BurstCompile]
		public static double Cosh(double d)
		{
			return Math.Cosh(d);
		}

		// Token: 0x06001E0D RID: 7693 RVA: 0x0009DB7C File Offset: 0x0009BD7C
		[BurstCompile]
		public static double Tanh(double x)
		{
			return Math.Sinh(x) / Math.Cosh(x);
		}

		// Token: 0x06001E0E RID: 7694 RVA: 0x0009DB8B File Offset: 0x0009BD8B
		[BurstCompile]
		public static double ACosh(double x)
		{
			return Math.Log(x + Math.Sqrt(x * x - 1.0));
		}

		// Token: 0x06001E0F RID: 7695 RVA: 0x0009DBA6 File Offset: 0x0009BDA6
		[BurstCompile]
		public static double ASinh(double x)
		{
			return Math.Log(x + Math.Sqrt(x * x + 1.0));
		}

		// Token: 0x06001E10 RID: 7696 RVA: 0x0009DBC1 File Offset: 0x0009BDC1
		[BurstCompile]
		public static double Sin(double d)
		{
			return Math.Sin(d);
		}

		// Token: 0x06001E11 RID: 7697 RVA: 0x0009DBC9 File Offset: 0x0009BDC9
		[BurstCompile]
		public static double Cos(double d)
		{
			return Math.Cos(d);
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x0009DBD1 File Offset: 0x0009BDD1
		[BurstCompile]
		public static double Tan(double d)
		{
			return Math.Tan(d);
		}

		// Token: 0x06001E13 RID: 7699 RVA: 0x0009DBD9 File Offset: 0x0009BDD9
		[BurstCompile]
		public static double Asin(double d)
		{
			return Math.Asin(d);
		}

		// Token: 0x06001E14 RID: 7700 RVA: 0x0009DBE1 File Offset: 0x0009BDE1
		[BurstCompile]
		public static double Acos(double d)
		{
			return Math.Acos(d);
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x0009DBE9 File Offset: 0x0009BDE9
		[BurstCompile]
		public static double Atan(double d)
		{
			return Math.Atan(d);
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x0009DBF1 File Offset: 0x0009BDF1
		[BurstCompile]
		public static double Atan2(double y, double x)
		{
			return Math.Atan2(y, x);
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x0009DBFA File Offset: 0x0009BDFA
		[BurstCompile]
		public static double Atanh(double d)
		{
			return Math.Log((1.0 + d) / (1.0 - d)) / 2.0;
		}

		// Token: 0x06001E18 RID: 7704 RVA: 0x0009DC22 File Offset: 0x0009BE22
		[BurstCompile]
		public static double Sqrt(double d)
		{
			return Math.Sqrt(d);
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x0009DC2A File Offset: 0x0009BE2A
		public static double Abs(double d)
		{
			return Math.Abs(d);
		}

		// Token: 0x06001E1A RID: 7706 RVA: 0x0009DC32 File Offset: 0x0009BE32
		public static int Abs(int value)
		{
			return Math.Abs(value);
		}

		// Token: 0x06001E1B RID: 7707 RVA: 0x0009DC3A File Offset: 0x0009BE3A
		[BurstCompile]
		public static double Normalize_Rad(double angle)
		{
			return angle - 6.283185307179586 * Mathd.Floor((angle + 3.141592653589793) / 6.283185307179586);
		}

		// Token: 0x06001E1C RID: 7708 RVA: 0x0009DC62 File Offset: 0x0009BE62
		public static double Min(double a, double b)
		{
			if (a < b)
			{
				return a;
			}
			return b;
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x0009DC6C File Offset: 0x0009BE6C
		public static double Min(params double[] values)
		{
			int num = values.Length;
			if (num == 0)
			{
				return 0.0;
			}
			double num2 = values[0];
			for (int i = 1; i < num; i++)
			{
				if (values[i] < num2)
				{
					num2 = values[i];
				}
			}
			return num2;
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x0009DCA5 File Offset: 0x0009BEA5
		public static int Min(int a, int b)
		{
			if (a < b)
			{
				return a;
			}
			return b;
		}

		// Token: 0x06001E1F RID: 7711 RVA: 0x0009DCB0 File Offset: 0x0009BEB0
		public static int Min(params int[] values)
		{
			int num = values.Length;
			if (num == 0)
			{
				return 0;
			}
			int num2 = values[0];
			for (int i = 1; i < num; i++)
			{
				if (values[i] < num2)
				{
					num2 = values[i];
				}
			}
			return num2;
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x0009DCE1 File Offset: 0x0009BEE1
		public static double Max(double a, double b)
		{
			if (a > b)
			{
				return a;
			}
			return b;
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x0009DCEC File Offset: 0x0009BEEC
		public static double Max(params double[] values)
		{
			int num = values.Length;
			if (num == 0)
			{
				return 0.0;
			}
			double num2 = values[0];
			for (int i = 1; i < num; i++)
			{
				if (values[i] > num2)
				{
					num2 = values[i];
				}
			}
			return num2;
		}

		// Token: 0x06001E22 RID: 7714 RVA: 0x0009DD27 File Offset: 0x0009BF27
		public static int Max(int a, int b)
		{
			if (a > b)
			{
				return a;
			}
			return b;
		}

		// Token: 0x06001E23 RID: 7715 RVA: 0x0009DD30 File Offset: 0x0009BF30
		public static int Max(params int[] values)
		{
			int num = values.Length;
			if (num == 0)
			{
				return 0;
			}
			int num2 = values[0];
			for (int i = 1; i < num; i++)
			{
				if (values[i] > num2)
				{
					num2 = values[i];
				}
			}
			return num2;
		}

		// Token: 0x06001E24 RID: 7716 RVA: 0x0009DD61 File Offset: 0x0009BF61
		[BurstCompile]
		public static double Pow(double d, double p)
		{
			return Math.Pow(d, p);
		}

		// Token: 0x06001E25 RID: 7717 RVA: 0x0009DD6A File Offset: 0x0009BF6A
		[BurstCompile]
		public static double Exp(double power)
		{
			return Math.Exp(power);
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x0009DD72 File Offset: 0x0009BF72
		[BurstCompile]
		public static double Log(double d, double p)
		{
			return Math.Log(d, p);
		}

		// Token: 0x06001E27 RID: 7719 RVA: 0x0009DD7B File Offset: 0x0009BF7B
		[BurstCompile]
		public static double Log(double d)
		{
			return Math.Log(d);
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x0009DD83 File Offset: 0x0009BF83
		[BurstCompile]
		public static double Log10(double d)
		{
			return Math.Log10(d);
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x0009DD8B File Offset: 0x0009BF8B
		[BurstCompile]
		public static double Ceil(double d)
		{
			return Math.Ceiling(d);
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x0009DD93 File Offset: 0x0009BF93
		[BurstCompile]
		public static double Floor(double d)
		{
			return Math.Floor(d);
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x0009DD9B File Offset: 0x0009BF9B
		[BurstCompile]
		public static double Round(double d)
		{
			return Math.Round(d);
		}

		// Token: 0x06001E2C RID: 7724 RVA: 0x0009DDA3 File Offset: 0x0009BFA3
		[BurstCompile]
		public static int CeilToInt(double d)
		{
			return (int)Math.Ceiling(d);
		}

		// Token: 0x06001E2D RID: 7725 RVA: 0x0009DDAC File Offset: 0x0009BFAC
		[BurstCompile]
		public static int FloorToInt(double d)
		{
			return (int)Math.Floor(d);
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x0009DDB5 File Offset: 0x0009BFB5
		[BurstCompile]
		public static int RoundToInt(double d)
		{
			return (int)Math.Round(d);
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x0009DDBE File Offset: 0x0009BFBE
		[BurstCompile]
		public static double Sign(double d)
		{
			if (d < 0.0)
			{
				return -1.0;
			}
			return 1.0;
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x0009DDDF File Offset: 0x0009BFDF
		public static double Clamp(double value, double min, double max)
		{
			if (value < min)
			{
				value = min;
			}
			else if (value > max)
			{
				value = max;
			}
			return value;
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x0009DDF2 File Offset: 0x0009BFF2
		public static int Clamp(int value, int min, int max)
		{
			if (value < min)
			{
				value = min;
			}
			else if (value > max)
			{
				value = max;
			}
			return value;
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x0009DE05 File Offset: 0x0009C005
		[BurstCompile]
		public static double Clamp01(double value)
		{
			if (value < 0.0)
			{
				return 0.0;
			}
			if (value > 1.0)
			{
				return 1.0;
			}
			return value;
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x0009DE34 File Offset: 0x0009C034
		[BurstCompile]
		public static double ClampRadiansTwoPI(double angle)
		{
			angle %= 6.283185307179586;
			if (angle < 0.0)
			{
				angle += 6.283185307179586;
			}
			return angle;
		}

		// Token: 0x06001E34 RID: 7732 RVA: 0x0009DE5D File Offset: 0x0009C05D
		[BurstCompile]
		public static double ClampRadiansPI(double angle)
		{
			angle = Mathd.ClampRadiansTwoPI(angle);
			if (angle > 3.141592653589793)
			{
				angle -= 6.283185307179586;
			}
			return angle;
		}

		// Token: 0x06001E35 RID: 7733 RVA: 0x0009DE81 File Offset: 0x0009C081
		[BurstCompile]
		public static double Lerp(double from, double to, double t)
		{
			return from + (to - from) * Mathd.Clamp01(t);
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x0009DE90 File Offset: 0x0009C090
		[BurstCompile]
		public static double LerpAngle(double a, double b, double t)
		{
			double num = Mathd.Repeat(b - a, 360.0);
			if (num > 180.0)
			{
				num -= 360.0;
			}
			return a + num * Mathd.Clamp01(t);
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x0009DED4 File Offset: 0x0009C0D4
		[BurstCompile]
		public static double LerpRadians(double a, double b, double t)
		{
			double num = Mathd.Repeat(b - a, 6.283185307179586);
			if (num > 3.141592653589793)
			{
				num -= 6.283185307179586;
			}
			return a + num * Mathd.Clamp01(t);
		}

		// Token: 0x06001E38 RID: 7736 RVA: 0x0009DF18 File Offset: 0x0009C118
		[BurstCompile]
		public static double Berp(double a, double b, double t)
		{
			return a * ((2.0 * t - 3.0) * t * t + 1.0) + b * (3.0 - 2.0 * t) * t * t;
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x0009DF68 File Offset: 0x0009C168
		[BurstCompile]
		public static double BerpRadians(double a, double b, double t)
		{
			double num = Mathd.Repeat(b - a, 6.283185307179586);
			if (num > 3.141592653589793)
			{
				num -= 6.283185307179586;
			}
			return Mathd.Berp(a, a + num, t);
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x0009DFA9 File Offset: 0x0009C1A9
		[BurstCompile]
		public static double MoveTowards(double current, double target, double maxDelta)
		{
			if (Mathd.Abs(target - current) <= maxDelta)
			{
				return target;
			}
			return current + Mathd.Sign(target - current) * maxDelta;
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x0009DFC4 File Offset: 0x0009C1C4
		[BurstCompile]
		public static double MoveTowardsAngle(double current, double target, double maxDelta)
		{
			target = current + Mathd.DeltaAngle(current, target);
			return Mathd.MoveTowards(current, target, maxDelta);
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x0009DFD9 File Offset: 0x0009C1D9
		[BurstCompile]
		public static double SmoothStep(double from, double to, double t)
		{
			t = Mathd.Clamp01(t);
			t = -2.0 * t * t * t + 3.0 * t * t;
			return to * t + from * (1.0 - t);
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x0009E014 File Offset: 0x0009C214
		[BurstCompile]
		public static double Gamma(double value, double absmax, double gamma)
		{
			bool flag = false;
			if (value < 0.0)
			{
				flag = true;
			}
			double num = Mathd.Abs(value);
			if (num > absmax)
			{
				if (flag)
				{
					return -num;
				}
				return num;
			}
			else
			{
				double num2 = Mathd.Pow(num / absmax, gamma) * absmax;
				if (flag)
				{
					return -num2;
				}
				return num2;
			}
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x0009E057 File Offset: 0x0009C257
		[BurstCompile]
		public static bool Approximately(double a, double b)
		{
			return Mathd.Abs(b - a) < Mathd.Max(1E-06 * Mathd.Max(Mathd.Abs(a), Mathd.Abs(b)), 1.121039E-44);
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x0009E08C File Offset: 0x0009C28C
		public static double SmoothDamp(double current, double target, ref double currentVelocity, double smoothTime, double maxSpeed)
		{
			double num = (double)Time.deltaTime;
			return Mathd.SmoothDamp(current, target, ref currentVelocity, smoothTime, maxSpeed, num);
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x0009E0AC File Offset: 0x0009C2AC
		public static double SmoothDamp(double current, double target, ref double currentVelocity, double smoothTime)
		{
			double num = (double)Time.deltaTime;
			double positiveInfinity = double.PositiveInfinity;
			return Mathd.SmoothDamp(current, target, ref currentVelocity, smoothTime, positiveInfinity, num);
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x0009E0D8 File Offset: 0x0009C2D8
		[BurstCompile]
		public static double SmoothDamp(double current, double target, ref double currentVelocity, double smoothTime, double maxSpeed, double deltaTime)
		{
			smoothTime = Mathd.Max(0.0001, smoothTime);
			double num = 2.0 / smoothTime;
			double num2 = num * deltaTime;
			double num3 = 1.0 / (1.0 + num2 + 0.479999989271164 * num2 * num2 + 0.234999999403954 * num2 * num2 * num2);
			double num4 = current - target;
			double num5 = target;
			double num6 = maxSpeed * smoothTime;
			double num7 = Mathd.Clamp(num4, -num6, num6);
			target = current - num7;
			double num8 = (currentVelocity + num * num7) * deltaTime;
			currentVelocity = (currentVelocity - num * num8) * num3;
			double num9 = target + (num7 + num8) * num3;
			if (num5 - current > 0.0 == num9 > num5)
			{
				num9 = num5;
				currentVelocity = (num9 - num5) / deltaTime;
			}
			return num9;
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x0009E1A0 File Offset: 0x0009C3A0
		public static double SmoothDampAngle(double current, double target, ref double currentVelocity, double smoothTime, double maxSpeed)
		{
			double num = (double)Time.deltaTime;
			return Mathd.SmoothDampAngle(current, target, ref currentVelocity, smoothTime, maxSpeed, num);
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x0009E1C0 File Offset: 0x0009C3C0
		public static double SmoothDampAngle(double current, double target, ref double currentVelocity, double smoothTime)
		{
			double num = (double)Time.deltaTime;
			double positiveInfinity = double.PositiveInfinity;
			return Mathd.SmoothDampAngle(current, target, ref currentVelocity, smoothTime, positiveInfinity, num);
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x0009E1E9 File Offset: 0x0009C3E9
		[BurstCompile]
		public static double SmoothDampAngle(double current, double target, ref double currentVelocity, double smoothTime, double maxSpeed, double deltaTime)
		{
			target = current + Mathd.DeltaAngle(current, target);
			return Mathd.SmoothDamp(current, target, ref currentVelocity, smoothTime, maxSpeed, deltaTime);
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x0009E203 File Offset: 0x0009C403
		[BurstCompile]
		public static double Repeat(double t, double length)
		{
			return t - Mathd.Floor(t / length) * length;
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x0009E211 File Offset: 0x0009C411
		[BurstCompile]
		public static double PingPong(double t, double length)
		{
			t = Mathd.Repeat(t, length * 2.0);
			return length - Mathd.Abs(t - length);
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x0009E230 File Offset: 0x0009C430
		[BurstCompile]
		public static double InverseLerp(double from, double to, double value)
		{
			if (from < to)
			{
				if (value < from)
				{
					return 0.0;
				}
				if (value > to)
				{
					return 1.0;
				}
				value -= from;
				value /= to - from;
				return value;
			}
			else
			{
				if (from <= to)
				{
					return 0.0;
				}
				if (value < to)
				{
					return 1.0;
				}
				if (value > from)
				{
					return 0.0;
				}
				return 1.0 - (value - to) / (from - to);
			}
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x0009E2A8 File Offset: 0x0009C4A8
		[BurstCompile]
		public static double DeltaAngle(double current, double target)
		{
			double num = Mathd.Repeat(target - current, 360.0);
			if (num > 180.0)
			{
				num -= 360.0;
			}
			return num;
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x0009E2E0 File Offset: 0x0009C4E0
		[BurstCompile]
		internal static bool LineIntersection(in Vector2d p1, in Vector2d p2, in Vector2d p3, in Vector2d p4, ref Vector2d result)
		{
			double num = p2.x - p1.x;
			double num2 = p2.y - p1.y;
			double num3 = p4.x - p3.x;
			double num4 = p4.y - p3.y;
			double num5 = num * num4 - num2 * num3;
			if (num5 == 0.0)
			{
				return false;
			}
			double num6 = p3.x - p1.x;
			double num7 = p3.y - p1.y;
			double num8 = (num6 * num4 - num7 * num3) / num5;
			result = new Vector2d(p1.x + num8 * num, p1.y + num8 * num2);
			return true;
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x0009E388 File Offset: 0x0009C588
		[BurstCompile]
		internal static bool LineSegmentIntersection(in Vector2d p1, in Vector2d p2, in Vector2d p3, in Vector2d p4, ref Vector2d result)
		{
			double num = p2.x - p1.x;
			double num2 = p2.y - p1.y;
			double num3 = p4.x - p3.x;
			double num4 = p4.y - p3.y;
			double num5 = num * num4 - num2 * num3;
			if (num5 == 0.0)
			{
				return false;
			}
			double num6 = p3.x - p1.x;
			double num7 = p3.y - p1.y;
			double num8 = (num6 * num4 - num7 * num3) / num5;
			if (num8 < 0.0 || num8 > 1.0)
			{
				return false;
			}
			double num9 = (num6 * num2 - num7 * num) / num5;
			if (num9 < 0.0 || num9 > 1.0)
			{
				return false;
			}
			result = new Vector2d(p1.x + num8 * num, p1.y + num8 * num2);
			return true;
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x0009E47A File Offset: 0x0009C67A
		public static int d100()
		{
			return TIUtilities.RandomRange(1, 101);
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x0009E484 File Offset: 0x0009C684
		[BurstCompile]
		public static double AngularRadiusOfSphere_Rad(double radius, double distance)
		{
			return Mathd.Asin(radius / distance);
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x0009E48E File Offset: 0x0009C68E
		[BurstCompile]
		public static double AngularDiameterOfSphere(double radius, double distance)
		{
			return 2.0 * Mathd.Asin(radius / distance) * 57.29577951308232;
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x0009E4AC File Offset: 0x0009C6AC
		[BurstCompile]
		public static double AngularDiameterOfPlane(double radius, double distance)
		{
			return 2.0 * Mathd.Atan(radius / distance) * 57.29577951308232;
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x0009E4CC File Offset: 0x0009C6CC
		public static double SumProduct(double[] list1, double[] list2)
		{
			double num = 0.0;
			for (int i = 0; i < list1.Length; i++)
			{
				num += list1[i] * list2[i];
			}
			return num;
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x0009E4FC File Offset: 0x0009C6FC
		public static double WeightedMean(double[] list1, double[] weights)
		{
			return Mathd.SumProduct(list1, weights) / weights.Sum();
		}

		// Token: 0x04001780 RID: 6016
		public const double HALFPI = 1.5707963267948966;

		// Token: 0x04001781 RID: 6017
		public const double PI = 3.141592653589793;

		// Token: 0x04001782 RID: 6018
		public const double TWOPI = 6.283185307179586;

		// Token: 0x04001783 RID: 6019
		public const double Infinity = double.PositiveInfinity;

		// Token: 0x04001784 RID: 6020
		public const double NegativeInfinity = double.NegativeInfinity;

		// Token: 0x04001785 RID: 6021
		public const double Deg2Rad = 0.017453292519943295;

		// Token: 0x04001786 RID: 6022
		public const double Rad2Deg = 57.29577951308232;

		// Token: 0x04001787 RID: 6023
		public const double Epsilon = 1.401298E-45;

		// Token: 0x04001788 RID: 6024
		public const float TWOPIf = 6.2831855f;

		// Token: 0x04001789 RID: 6025
		public const float Log10Two = 0.30103f;

		// Token: 0x0400178A RID: 6026
		public const float LnTwo = 0.6931472f;
	}
}
