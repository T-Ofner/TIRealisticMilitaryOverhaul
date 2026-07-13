using System;
using Unity.Burst;

namespace UnityEngine
{
	// Token: 0x020004EB RID: 1259
	[BurstCompile]
	[Serializable]
	public struct Quaterniond
	{
		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x0009F734 File Offset: 0x0009D934
		public static Quaterniond identity
		{
			get
			{
				return new Quaterniond(0.0, 0.0, 0.0, 1.0);
			}
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x0009F75F File Offset: 0x0009D95F
		[BurstDiscard]
		public static explicit operator Quaternion(Quaterniond q)
		{
			return new Quaternion((float)q.x, (float)q.y, (float)q.z, (float)q.w);
		}

		// Token: 0x06001E83 RID: 7811 RVA: 0x0009F782 File Offset: 0x0009D982
		[BurstDiscard]
		public static implicit operator Quaterniond(Quaternion q)
		{
			return new Quaterniond(q.x, q.y, q.z, q.w);
		}

		// Token: 0x17000451 RID: 1105
		public double this[int index]
		{
			readonly get
			{
				double num;
				switch (index)
				{
				case 0:
					num = this.x;
					break;
				case 1:
					num = this.y;
					break;
				case 2:
					num = this.z;
					break;
				case 3:
					num = this.w;
					break;
				default:
					throw new IndexOutOfRangeException();
				}
				return num;
			}
			set
			{
				switch (index)
				{
				case 0:
					this.x = value;
					return;
				case 1:
					this.y = value;
					return;
				case 2:
					this.z = value;
					return;
				case 3:
					this.w = value;
					return;
				default:
					throw new IndexOutOfRangeException();
				}
			}
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x0009F833 File Offset: 0x0009DA33
		public Quaterniond(double x, double y, double z, double w)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = w;
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x0009F852 File Offset: 0x0009DA52
		public Quaterniond(float x, float y, float z, float w)
		{
			this.x = (double)x;
			this.y = (double)y;
			this.z = (double)z;
			this.w = (double)w;
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x0009F875 File Offset: 0x0009DA75
		public Quaterniond(Quaterniond q)
		{
			this.x = q.x;
			this.y = q.y;
			this.z = q.z;
			this.w = q.w;
		}

		// Token: 0x06001E89 RID: 7817 RVA: 0x0009F8A7 File Offset: 0x0009DAA7
		public static Quaterniond operator +(Quaterniond a, Quaterniond b)
		{
			return new Quaterniond(a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);
		}

		// Token: 0x06001E8A RID: 7818 RVA: 0x0009F8E2 File Offset: 0x0009DAE2
		public static Quaterniond operator -(Quaterniond a, Quaterniond b)
		{
			return new Quaterniond(a.x - b.x, a.y - b.y, a.z - b.z, a.w - b.w);
		}

		// Token: 0x06001E8B RID: 7819 RVA: 0x0009F91D File Offset: 0x0009DB1D
		public static Quaterniond operator -(Quaterniond a)
		{
			return new Quaterniond(-a.x, -a.y, -a.z, -a.w);
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x0009F940 File Offset: 0x0009DB40
		public static Quaterniond operator *(double d, Quaterniond a)
		{
			return new Quaterniond(a.x * d, a.y * d, a.z * d, a.w * d);
		}

		// Token: 0x06001E8D RID: 7821 RVA: 0x0009F967 File Offset: 0x0009DB67
		public static Quaterniond operator *(Quaterniond a, double d)
		{
			return new Quaterniond(a.x * d, a.y * d, a.z * d, a.w * d);
		}

		// Token: 0x06001E8E RID: 7822 RVA: 0x0009F98E File Offset: 0x0009DB8E
		public static Quaterniond operator /(Quaterniond a, double d)
		{
			return new Quaterniond(a.x / d, a.y / d, a.z / d, a.w / d);
		}

		// Token: 0x06001E8F RID: 7823 RVA: 0x0009F9B8 File Offset: 0x0009DBB8
		public static Quaterniond operator *(Quaterniond a, Quaterniond b)
		{
			return new Quaterniond(a.w * b.x + a.x * b.w + a.y * b.z + a.z * b.y, a.w * b.y - a.x * b.z + a.y * b.w + a.z * b.x, a.w * b.z + a.x * b.y - a.y * b.x + a.z * b.w, a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z);
		}

		// Token: 0x06001E90 RID: 7824 RVA: 0x0009FAA8 File Offset: 0x0009DCA8
		public static Vector3d operator *(Quaterniond a, Vector3d b)
		{
			double num = a.x * 2.0;
			double num2 = a.y * 2.0;
			double num3 = a.z * 2.0;
			double num4 = a.x * num;
			double num5 = a.y * num2;
			double num6 = a.z * num3;
			double num7 = a.x * num2;
			double num8 = a.x * num3;
			double num9 = a.y * num3;
			double num10 = a.w * num;
			double num11 = a.w * num2;
			double num12 = a.w * num3;
			return new Vector3d((1.0 - (num5 + num6)) * b.x + (num7 - num12) * b.y + (num8 + num11) * b.z, (num7 + num12) * b.x + (1.0 - (num4 + num6)) * b.y + (num9 - num10) * b.z, (num8 - num11) * b.x + (num9 + num10) * b.y + (1.0 - (num4 + num5)) * b.z);
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x0009FBD4 File Offset: 0x0009DDD4
		[BurstDiscard]
		public static Vector3d operator *(Quaterniond a, Vector3 b)
		{
			return a * b;
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x0009FBE4 File Offset: 0x0009DDE4
		[BurstCompile]
		public static bool operator ==(in Quaterniond lhs, in Quaterniond rhs)
		{
			return Math.Abs(lhs.x - rhs.x) < 1E-05 && Math.Abs(lhs.y - rhs.y) < 1E-05 && Math.Abs(lhs.z - rhs.z) < 1E-05 && Math.Abs(lhs.w - rhs.w) < 1E-05;
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x0009FC67 File Offset: 0x0009DE67
		[BurstCompile]
		public static bool operator !=(in Quaterniond lhs, in Quaterniond rhs)
		{
			return !((in lhs) == (in rhs));
		}

		// Token: 0x06001E94 RID: 7828 RVA: 0x0009FC74 File Offset: 0x0009DE74
		public override readonly bool Equals(object other)
		{
			if (other is Quaterniond)
			{
				Quaterniond quaterniond = (Quaterniond)other;
				return (in this) == (in quaterniond);
			}
			return false;
		}

		// Token: 0x06001E95 RID: 7829 RVA: 0x0009FC9C File Offset: 0x0009DE9C
		public override readonly int GetHashCode()
		{
			double num = this.x;
			int hashCode = num.GetHashCode();
			num = this.y;
			int num2 = hashCode ^ (num.GetHashCode() << 2);
			num = this.z;
			int num3 = num2 ^ (num.GetHashCode() >> 2);
			num = this.w;
			return num3 ^ (num.GetHashCode() << 1);
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x0009FCEA File Offset: 0x0009DEEA
		public readonly double Angle(Quaterniond a, Quaterniond b)
		{
			return Mathd.Acos(Mathd.Clamp(Quaterniond.Dot(in a, in b), -1.0, 1.0)) * 57.29577951308232 * 2.0;
		}

		// Token: 0x06001E97 RID: 7831 RVA: 0x0009FD28 File Offset: 0x0009DF28
		public static Quaterniond AngleAxis(double angle, Vector3d axis)
		{
			double num = Mathd.Sin(angle * 0.017453292519943295 * 0.5);
			Vector3d normalized = axis.normalized;
			return new Quaterniond(num * normalized.x, num * normalized.y, num * normalized.z, Mathd.Cos(angle * 0.017453292519943295 * 0.5)).Normalized();
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x0009FD98 File Offset: 0x0009DF98
		public static Quaterniond AngleAxis(float angle, Vector3d axis)
		{
			double num = Mathd.Sin((double)angle * 0.017453292519943295 * 0.5);
			Vector3d normalized = axis.normalized;
			return new Quaterniond(num * normalized.x, num * normalized.y, num * normalized.z, Mathd.Cos((double)angle * 0.017453292519943295 * 0.5)).Normalized();
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x0009FE09 File Offset: 0x0009E009
		[BurstCompile]
		public static double Dot(in Quaterniond lhs, in Quaterniond rhs)
		{
			return lhs.x * rhs.x + lhs.y * rhs.y + lhs.z * rhs.z + lhs.w * rhs.w;
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x0009FE42 File Offset: 0x0009E042
		public static Quaterniond Inverse(Quaterniond q)
		{
			return new Quaterniond(-q.x, -q.y, -q.z, q.w);
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x0009FE64 File Offset: 0x0009E064
		public static Quaterniond Lerp(Quaterniond from, Quaterniond to, double t)
		{
			t = Mathd.Clamp01(t);
			return new Quaterniond(from.x + (to.x - from.x) * t, from.y + (to.y - from.y) * t, from.z + (to.z - from.z) * t, from.w + (to.w - from.w) * t);
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x0009FED6 File Offset: 0x0009E0D6
		public void Set(double new_w, double new_x, double new_y, double new_z)
		{
			this.x = new_x;
			this.y = new_y;
			this.z = new_z;
			this.w = new_w;
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x0009FEF8 File Offset: 0x0009E0F8
		public override readonly string ToString()
		{
			return string.Format("({0}, {1}, {2}, {3})", new object[] { this.x, this.y, this.z, this.w });
		}

		// Token: 0x06001E9E RID: 7838 RVA: 0x0009FF50 File Offset: 0x0009E150
		internal readonly Quaterniond Normalized()
		{
			double num = Quaterniond.Magnitude(in this);
			if (num <= 1E-05)
			{
				return Quaterniond.identity;
			}
			return this / num;
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x0009FF82 File Offset: 0x0009E182
		[BurstCompile]
		internal static double Magnitude(in Quaterniond a)
		{
			return Mathd.Sqrt(a.x * a.x + a.y * a.y + a.z * a.z + a.w * a.w);
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x0009FFC0 File Offset: 0x0009E1C0
		[BurstCompile]
		internal static double SqrMagnitude(in Quaterniond a)
		{
			return a.x * a.x + a.y * a.y + a.z * a.z + a.w * a.w;
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x0009FFFC File Offset: 0x0009E1FC
		[BurstDiscard]
		public static Quaterniond Euler(double x, double y, double z)
		{
			Quaternion quaternion = Quaternion.Euler((float)x, (float)y, (float)z);
			return new Quaterniond(quaternion.x, quaternion.y, quaternion.z, quaternion.w);
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x000A0034 File Offset: 0x0009E234
		[BurstDiscard]
		public static Quaterniond Euler(float x, float y, float z)
		{
			Quaternion quaternion = Quaternion.Euler(x, y, z);
			return new Quaterniond(quaternion.x, quaternion.y, quaternion.z, quaternion.w);
		}

		// Token: 0x06001EA3 RID: 7843 RVA: 0x000A0067 File Offset: 0x0009E267
		[BurstDiscard]
		public static Quaterniond Euler(Vector3d v)
		{
			return Quaterniond.Euler(v.x, v.y, v.z);
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x000A0080 File Offset: 0x0009E280
		[BurstDiscard]
		public static Quaterniond Euler(Vector3 v)
		{
			return Quaterniond.Euler(v.x, v.y, v.z);
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x000A009C File Offset: 0x0009E29C
		[BurstDiscard]
		public static Quaterniond FromToRotation(Vector3d from, Vector3d to)
		{
			Quaternion quaternion = Quaternion.FromToRotation((Vector3)from, (Vector3)to);
			return new Quaterniond(quaternion.x, quaternion.y, quaternion.z, quaternion.w);
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x000A00D8 File Offset: 0x0009E2D8
		[BurstDiscard]
		public static Quaterniond FromToRotation(Vector3 from, Vector3 to)
		{
			Quaternion quaternion = Quaternion.FromToRotation(from, to);
			return new Quaterniond(quaternion.x, quaternion.y, quaternion.z, quaternion.w);
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x000A010C File Offset: 0x0009E30C
		[BurstDiscard]
		public static Quaterniond LookRotation(Vector3d forward, Vector3d upwards)
		{
			Quaternion quaternion = Quaternion.LookRotation((Vector3)forward, (Vector3)upwards);
			return new Quaterniond(quaternion.x, quaternion.y, quaternion.z, quaternion.w);
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x000A0148 File Offset: 0x0009E348
		[BurstDiscard]
		public static Quaterniond LookRotation(Vector3d forward)
		{
			Quaternion quaternion = Quaternion.LookRotation((Vector3)forward, Vector3.up);
			return new Quaterniond(quaternion.x, quaternion.y, quaternion.z, quaternion.w);
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x000A0183 File Offset: 0x0009E383
		[BurstDiscard]
		public static Quaterniond RotateTowards(Quaterniond from, Quaterniond to, double maxDegreesDelta)
		{
			return new Quaterniond(Quaternion.RotateTowards((Quaternion)from, (Quaternion)to, (float)maxDegreesDelta));
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x000A01A2 File Offset: 0x0009E3A2
		[BurstDiscard]
		public static Quaterniond Slerp(Quaterniond from, Quaterniond to, double t)
		{
			return new Quaterniond(Quaternion.Slerp((Quaternion)from, (Quaternion)to, (float)t));
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x000A01C4 File Offset: 0x0009E3C4
		[BurstDiscard]
		public static Quaterniond SetFromToRotation(Vector3d fromDirection, Vector3d toDirection)
		{
			Quaternion quaternion = default(Quaternion);
			quaternion.SetFromToRotation((Vector3)fromDirection, (Vector3)toDirection);
			return new Quaterniond(quaternion.x, quaternion.y, quaternion.z, quaternion.w);
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x000A020C File Offset: 0x0009E40C
		[BurstDiscard]
		public static Quaterniond SetLookRotation(Vector3d view)
		{
			Quaternion quaternion = default(Quaternion);
			quaternion.SetLookRotation((Vector3)view, Vector3.up);
			return new Quaterniond(quaternion.x, quaternion.y, quaternion.z, quaternion.w);
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x000A0250 File Offset: 0x0009E450
		[BurstDiscard]
		public static Quaterniond SetLookRotation(Vector3d view, Vector3d up)
		{
			Quaternion quaternion = default(Quaternion);
			quaternion.SetLookRotation((Vector3)view, (Vector3)up);
			return new Quaterniond(quaternion.x, quaternion.y, quaternion.z, quaternion.w);
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x000A0298 File Offset: 0x0009E498
		[BurstDiscard]
		public static void ToAngleAxis(Quaterniond qd, out double angle, out Vector3d axis)
		{
			float num;
			Vector3 vector;
			((Quaternion)qd).ToAngleAxis(out num, out vector);
			angle = (double)num;
			axis = vector;
		}

		// Token: 0x04001790 RID: 6032
		public const double kEpsilon = 1E-05;

		// Token: 0x04001791 RID: 6033
		public double w;

		// Token: 0x04001792 RID: 6034
		public double x;

		// Token: 0x04001793 RID: 6035
		public double y;

		// Token: 0x04001794 RID: 6036
		public double z;
	}
}
