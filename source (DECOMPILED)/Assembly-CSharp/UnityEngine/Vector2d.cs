using System;
using Unity.Burst;

namespace UnityEngine
{
	// Token: 0x020004EC RID: 1260
	[BurstCompile]
	[Serializable]
	public struct Vector2d
	{
		// Token: 0x06001EAF RID: 7855 RVA: 0x000A02C7 File Offset: 0x0009E4C7
		[BurstDiscard]
		public static explicit operator Vector2(Vector2d v)
		{
			return new Vector2((float)v.x, (float)v.y);
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x000A02DC File Offset: 0x0009E4DC
		[BurstDiscard]
		public static explicit operator Vector3(Vector2d v)
		{
			return new Vector3((float)v.x, (float)v.y, 0f);
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x000A02F6 File Offset: 0x0009E4F6
		[BurstDiscard]
		public static implicit operator Vector2d(Vector3d v)
		{
			return new Vector2d(v.x, v.y);
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x000A0309 File Offset: 0x0009E509
		[BurstDiscard]
		public static implicit operator Vector3d(Vector2d v)
		{
			return new Vector3d(v.x, v.y, 0.0);
		}

		// Token: 0x17000452 RID: 1106
		public double this[int index]
		{
			readonly get
			{
				double num;
				if (index != 0)
				{
					if (index != 1)
					{
						throw new IndexOutOfRangeException("Invalid Vector2d index!");
					}
					num = this.y;
				}
				else
				{
					num = this.x;
				}
				return num;
			}
			set
			{
				if (index == 0)
				{
					this.x = value;
					return;
				}
				if (index != 1)
				{
					throw new IndexOutOfRangeException("Invalid Vector2d index!");
				}
				this.y = value;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001EB5 RID: 7861 RVA: 0x000A0381 File Offset: 0x0009E581
		public readonly Vector2d normalized
		{
			get
			{
				return Vector2d.Normalize(this);
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001EB6 RID: 7862 RVA: 0x000A038E File Offset: 0x0009E58E
		public readonly double magnitude
		{
			get
			{
				return Vector2d.Magnitude(in this);
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001EB7 RID: 7863 RVA: 0x000A0396 File Offset: 0x0009E596
		public readonly double sqrMagnitude
		{
			get
			{
				return Vector2d.SqrMagnitude(in this);
			}
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x000A039E File Offset: 0x0009E59E
		public Vector2d(double x, double y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x000A03AE File Offset: 0x0009E5AE
		public static Vector2d operator +(Vector2d a, Vector2d b)
		{
			return new Vector2d(a.x + b.x, a.y + b.y);
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x000A03CF File Offset: 0x0009E5CF
		public static Vector2d operator -(Vector2d a, Vector2d b)
		{
			return new Vector2d(a.x - b.x, a.y - b.y);
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x000A03F0 File Offset: 0x0009E5F0
		public static Vector2d operator -(Vector2d a)
		{
			return new Vector2d(-a.x, -a.y);
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x000A0405 File Offset: 0x0009E605
		public static Vector2d operator *(Vector2d a, double d)
		{
			return new Vector2d(a.x * d, a.y * d);
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x000A041C File Offset: 0x0009E61C
		public static Vector2d operator *(double d, Vector2d a)
		{
			return new Vector2d(a.x * d, a.y * d);
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x000A0433 File Offset: 0x0009E633
		public static Vector2d operator /(Vector2d a, double d)
		{
			return new Vector2d(a.x / d, a.y / d);
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x000A044A File Offset: 0x0009E64A
		[BurstCompile]
		public static bool operator ==(in Vector2d lhs, in Vector2d rhs)
		{
			return Mathd.Abs(lhs.x - rhs.x) < 1E-05 && Mathd.Abs(lhs.y - rhs.y) < 1E-05;
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x000A0488 File Offset: 0x0009E688
		[BurstCompile]
		public static bool operator !=(in Vector2d lhs, in Vector2d rhs)
		{
			return !((in lhs) == (in rhs));
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x000A0494 File Offset: 0x0009E694
		public override readonly bool Equals(object other)
		{
			if (other is Vector2d)
			{
				Vector2d vector2d = (Vector2d)other;
				return (in this) == (in vector2d);
			}
			return false;
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x000A04BC File Offset: 0x0009E6BC
		public override readonly int GetHashCode()
		{
			double num = this.x;
			int hashCode = num.GetHashCode();
			num = this.y;
			return hashCode ^ (num.GetHashCode() << 2);
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x000A04E8 File Offset: 0x0009E6E8
		public void Set(double new_x, double new_y)
		{
			this.x = new_x;
			this.y = new_y;
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x000A04F8 File Offset: 0x0009E6F8
		public static Vector2d Lerp(Vector2d from, Vector2d to, double t)
		{
			t = Mathd.Clamp01(t);
			return new Vector2d(from.x + (to.x - from.x) * t, from.y + (to.y - from.y) * t);
		}

		// Token: 0x06001EC5 RID: 7877 RVA: 0x000A0534 File Offset: 0x0009E734
		public static Vector2d MoveTowards(Vector2d current, Vector2d target, double maxDistanceDelta)
		{
			Vector2d vector2d = target - current;
			double magnitude = vector2d.magnitude;
			if (magnitude <= maxDistanceDelta || magnitude == 0.0)
			{
				return target;
			}
			return current + vector2d / magnitude * maxDistanceDelta;
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x000A0576 File Offset: 0x0009E776
		public static Vector2d Scale(Vector2d a, Vector2d b)
		{
			return new Vector2d(a.x * b.x, a.y * b.y);
		}

		// Token: 0x06001EC7 RID: 7879 RVA: 0x000A0597 File Offset: 0x0009E797
		public void Scale(Vector2d scale)
		{
			this.x *= scale.x;
			this.y *= scale.y;
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x000A05BF File Offset: 0x0009E7BF
		[BurstCompile]
		public static double Dot(in Vector2d lhs, in Vector2d rhs)
		{
			return lhs.x * rhs.x + lhs.y * rhs.y;
		}

		// Token: 0x06001EC9 RID: 7881 RVA: 0x000A05DC File Offset: 0x0009E7DC
		public static Vector2d Normalize(Vector2d v)
		{
			double num = Vector2d.Magnitude(in v);
			if (num <= 1E-05)
			{
				return Vector2d.zero;
			}
			return v / num;
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x000A060C File Offset: 0x0009E80C
		public void Normalize()
		{
			double magnitude = this.magnitude;
			this = ((magnitude > 1E-05) ? (this / magnitude) : Vector2d.zero);
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x000A0648 File Offset: 0x0009E848
		[BurstCompile]
		public static double Angle(in Vector2d from, in Vector2d to)
		{
			Vector2d normalized = from.normalized;
			Vector2d normalized2 = to.normalized;
			return Mathd.Acos(Mathd.Clamp(Vector2d.Dot(in normalized, in normalized2), -1.0, 1.0)) * 57.29577951308232;
		}

		// Token: 0x06001ECC RID: 7884 RVA: 0x000A0694 File Offset: 0x0009E894
		[BurstCompile]
		public static double Distance(in Vector2d a, in Vector2d b)
		{
			return (a - b).magnitude;
		}

		// Token: 0x06001ECD RID: 7885 RVA: 0x000A06BA File Offset: 0x0009E8BA
		public static Vector2d ClampMagnitude(Vector2d vector, double maxLength)
		{
			if (vector.sqrMagnitude > maxLength * maxLength)
			{
				return vector.normalized * maxLength;
			}
			return vector;
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x000A06D7 File Offset: 0x0009E8D7
		[BurstCompile]
		public static double Magnitude(in Vector2d a)
		{
			return Mathd.Sqrt(a.x * a.x + a.y * a.y);
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x000A06F9 File Offset: 0x0009E8F9
		[BurstCompile]
		public static double SqrMagnitude(in Vector2d a)
		{
			return a.x * a.x + a.y * a.y;
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x000A0716 File Offset: 0x0009E916
		public static Vector2d Min(Vector2d lhs, Vector2d rhs)
		{
			return new Vector2d(Mathd.Min(lhs.x, rhs.x), Mathd.Min(lhs.y, rhs.y));
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x000A073F File Offset: 0x0009E93F
		public static Vector2d Max(Vector2d lhs, Vector2d rhs)
		{
			return new Vector2d(Mathd.Max(lhs.x, rhs.x), Mathd.Max(lhs.y, rhs.y));
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x000A0768 File Offset: 0x0009E968
		public override readonly string ToString()
		{
			return string.Format("x {0}, y {1}, m {2}", this.x, this.y, this.magnitude);
		}

		// Token: 0x04001795 RID: 6037
		public const double kEpsilon = 1E-05;

		// Token: 0x04001796 RID: 6038
		public double x;

		// Token: 0x04001797 RID: 6039
		public double y;

		// Token: 0x04001798 RID: 6040
		public static readonly Vector2d zero = new Vector2d(0.0, 0.0);

		// Token: 0x04001799 RID: 6041
		public static readonly Vector2d one = new Vector2d(1.0, 1.0);

		// Token: 0x0400179A RID: 6042
		public static readonly Vector2d up = new Vector2d(0.0, 1.0);

		// Token: 0x0400179B RID: 6043
		public static readonly Vector2d down = new Vector2d(0.0, -1.0);

		// Token: 0x0400179C RID: 6044
		public static readonly Vector2d right = new Vector2d(1.0, 0.0);

		// Token: 0x0400179D RID: 6045
		public static readonly Vector2d left = new Vector2d(-1.0, 0.0);
	}
}
