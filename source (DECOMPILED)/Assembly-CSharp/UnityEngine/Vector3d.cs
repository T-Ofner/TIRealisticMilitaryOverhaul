using System;
using Unity.Burst;

namespace UnityEngine
{
	// Token: 0x020004ED RID: 1261
	[BurstCompile]
	[Serializable]
	public struct Vector3d
	{
		// Token: 0x06001ED4 RID: 7892 RVA: 0x000A084D File Offset: 0x0009EA4D
		[BurstDiscard]
		public static explicit operator Vector3(Vector3d v)
		{
			return new Vector3((float)v.x, (float)v.y, (float)v.z);
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x000A0869 File Offset: 0x0009EA69
		[BurstDiscard]
		public static implicit operator Vector3d(Vector3 v)
		{
			return new Vector3d(v.x, v.y, v.z);
		}

		// Token: 0x17000456 RID: 1110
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
				default:
					throw new IndexOutOfRangeException("Invalid Vector3d index!");
				}
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001ED8 RID: 7896 RVA: 0x000A08FF File Offset: 0x0009EAFF
		public readonly Vector3d xzy
		{
			get
			{
				return Vector3d.SwapYZ(this);
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06001ED9 RID: 7897 RVA: 0x000A090C File Offset: 0x0009EB0C
		public readonly Vector3d normalized
		{
			get
			{
				return Vector3d.Normalize(this);
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06001EDA RID: 7898 RVA: 0x000A0919 File Offset: 0x0009EB19
		public readonly double magnitude
		{
			get
			{
				return Vector3d.Magnitude(in this);
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06001EDB RID: 7899 RVA: 0x000A0921 File Offset: 0x0009EB21
		public readonly double sqrMagnitude
		{
			get
			{
				return Vector3d.SqrMagnitude(in this);
			}
		}

		// Token: 0x06001EDC RID: 7900 RVA: 0x000A0929 File Offset: 0x0009EB29
		public Vector3d(double x, double y, double z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		// Token: 0x06001EDD RID: 7901 RVA: 0x000A0940 File Offset: 0x0009EB40
		public Vector3d(float x, float y, float z)
		{
			this.x = (double)x;
			this.y = (double)y;
			this.z = (double)z;
		}

		// Token: 0x06001EDE RID: 7902 RVA: 0x000A095A File Offset: 0x0009EB5A
		public Vector3d(Vector3d v3)
		{
			this.x = v3.x;
			this.y = v3.y;
			this.z = v3.z;
		}

		// Token: 0x06001EDF RID: 7903 RVA: 0x000A0980 File Offset: 0x0009EB80
		public Vector3d(double x, double y)
		{
			this.x = x;
			this.y = y;
			this.z = 0.0;
		}

		// Token: 0x06001EE0 RID: 7904 RVA: 0x000A099F File Offset: 0x0009EB9F
		public static Vector3d operator +(Vector3d a, Vector3d b)
		{
			return new Vector3d(a.x + b.x, a.y + b.y, a.z + b.z);
		}

		// Token: 0x06001EE1 RID: 7905 RVA: 0x000A09CD File Offset: 0x0009EBCD
		public static Vector3d operator -(Vector3d a, Vector3d b)
		{
			return new Vector3d(a.x - b.x, a.y - b.y, a.z - b.z);
		}

		// Token: 0x06001EE2 RID: 7906 RVA: 0x000A09FB File Offset: 0x0009EBFB
		public static Vector3d operator -(Vector3d a)
		{
			return new Vector3d(-a.x, -a.y, -a.z);
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x000A0A17 File Offset: 0x0009EC17
		public static Vector3d operator *(Vector3d a, double d)
		{
			return new Vector3d(a.x * d, a.y * d, a.z * d);
		}

		// Token: 0x06001EE4 RID: 7908 RVA: 0x000A0A36 File Offset: 0x0009EC36
		public static Vector3d operator *(double d, Vector3d a)
		{
			return new Vector3d(a.x * d, a.y * d, a.z * d);
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x000A0A55 File Offset: 0x0009EC55
		public static Vector3d operator *(Quaternion q, Vector3d v)
		{
			return new Quaterniond(q) * v;
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x000A0A68 File Offset: 0x0009EC68
		public static Vector3d operator /(Vector3d a, double d)
		{
			return new Vector3d(a.x / d, a.y / d, a.z / d);
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x000A0A88 File Offset: 0x0009EC88
		[BurstCompile]
		public static bool operator ==(in Vector3d lhs, in Vector3d rhs)
		{
			return Mathd.Abs(lhs.x - rhs.x) < 9.999999747378752E-06 && Mathd.Abs(lhs.y - rhs.y) < 9.999999747378752E-06 && Mathd.Abs(lhs.z - rhs.z) < 9.999999747378752E-06;
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x000A0AEE File Offset: 0x0009ECEE
		[BurstCompile]
		public static bool operator !=(in Vector3d lhs, in Vector3d rhs)
		{
			return !((in lhs) == (in rhs));
		}

		// Token: 0x06001EE9 RID: 7913 RVA: 0x000A0AFC File Offset: 0x0009ECFC
		public override readonly bool Equals(object other)
		{
			if (other is Vector3d)
			{
				Vector3d vector3d = (Vector3d)other;
				return (in this) == (in vector3d);
			}
			return false;
		}

		// Token: 0x06001EEA RID: 7914 RVA: 0x000A0B24 File Offset: 0x0009ED24
		public override readonly int GetHashCode()
		{
			double num = this.x;
			int hashCode = num.GetHashCode();
			num = this.y;
			int num2 = hashCode ^ (num.GetHashCode() << 2);
			num = this.z;
			return num2 ^ (num.GetHashCode() >> 2);
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x000A0B61 File Offset: 0x0009ED61
		public void Set(double new_x, double new_y, double new_z)
		{
			this.x = new_x;
			this.y = new_y;
			this.z = new_z;
		}

		// Token: 0x06001EEC RID: 7916 RVA: 0x000A0B78 File Offset: 0x0009ED78
		public static Vector3d Lerp(Vector3d from, Vector3d to, double t)
		{
			t = Mathd.Clamp01(t);
			return new Vector3d(from.x + (to.x - from.x) * t, from.y + (to.y - from.y) * t, from.z + (to.z - from.z) * t);
		}

		// Token: 0x06001EED RID: 7917 RVA: 0x000A0BD4 File Offset: 0x0009EDD4
		public static Vector3d MoveTowards(Vector3d current, Vector3d target, double maxDistanceDelta)
		{
			Vector3d vector3d = target - current;
			double magnitude = vector3d.magnitude;
			if (magnitude <= maxDistanceDelta || magnitude == 0.0)
			{
				return target;
			}
			return current + vector3d / magnitude * maxDistanceDelta;
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x000A0C16 File Offset: 0x0009EE16
		public static Vector3d Scale(Vector3d a, Vector3d b)
		{
			return new Vector3d(a.x * b.x, a.y * b.y, a.z * b.z);
		}

		// Token: 0x06001EEF RID: 7919 RVA: 0x000A0C44 File Offset: 0x0009EE44
		public void Scale(Vector3d scale)
		{
			this.x *= scale.x;
			this.y *= scale.y;
			this.z *= scale.z;
		}

		// Token: 0x06001EF0 RID: 7920 RVA: 0x000A0C80 File Offset: 0x0009EE80
		public static Vector3d SmoothDamp(Vector3d current, Vector3d target, ref Vector3d currentVelocity, double smoothTime, double maxSpeed)
		{
			double num = (double)Time.deltaTime;
			return Vector3d.SmoothDamp(current, target, ref currentVelocity, smoothTime, maxSpeed, num);
		}

		// Token: 0x06001EF1 RID: 7921 RVA: 0x000A0CA0 File Offset: 0x0009EEA0
		public static Vector3d SmoothDamp(Vector3d current, Vector3d target, ref Vector3d currentVelocity, double smoothTime)
		{
			double num = (double)Time.deltaTime;
			double positiveInfinity = double.PositiveInfinity;
			return Vector3d.SmoothDamp(current, target, ref currentVelocity, smoothTime, positiveInfinity, num);
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x000A0CCC File Offset: 0x0009EECC
		public static Vector3d SmoothDamp(Vector3d current, Vector3d target, ref Vector3d currentVelocity, double smoothTime, double maxSpeed, double deltaTime)
		{
			smoothTime = Mathd.Max(0.0001, smoothTime);
			double num = 2.0 / smoothTime;
			double num2 = num * deltaTime;
			double num3 = 1.0 / (1.0 + num2 + 0.479999989271164 * num2 * num2 + 0.234999999403954 * num2 * num2 * num2);
			Vector3d vector3d = current - target;
			Vector3d vector3d2 = target;
			double num4 = maxSpeed * smoothTime;
			Vector3d vector3d3 = Vector3d.ClampMagnitude(vector3d, num4);
			target = current - vector3d3;
			Vector3d vector3d4 = (currentVelocity + num * vector3d3) * deltaTime;
			currentVelocity = (currentVelocity - num * vector3d4) * num3;
			Vector3d vector3d5 = target + (vector3d3 + vector3d4) * num3;
			Vector3d vector3d6 = vector3d2 - current;
			Vector3d vector3d7 = vector3d5 - vector3d2;
			if (Vector3d.Dot(in vector3d6, in vector3d7) > 0.0)
			{
				vector3d5 = vector3d2;
				currentVelocity = (vector3d5 - vector3d2) / deltaTime;
			}
			return vector3d5;
		}

		// Token: 0x06001EF3 RID: 7923 RVA: 0x000A0DE4 File Offset: 0x0009EFE4
		public static Vector3d Cross(Vector3d lhs, Vector3d rhs)
		{
			return new Vector3d(lhs.y * rhs.z - lhs.z * rhs.y, lhs.z * rhs.x - lhs.x * rhs.z, lhs.x * rhs.y - lhs.y * rhs.x);
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x000A0E47 File Offset: 0x0009F047
		[BurstCompile]
		public static double Dot(in Vector3d lhs, in Vector3d rhs)
		{
			return lhs.x * rhs.x + lhs.y * rhs.y + lhs.z * rhs.z;
		}

		// Token: 0x06001EF5 RID: 7925 RVA: 0x000A0E74 File Offset: 0x0009F074
		public static Vector3d Normalize(Vector3d v)
		{
			double num = Vector3d.Magnitude(in v);
			if (num <= 9.999999747378752E-06)
			{
				return Vector3d.zero;
			}
			return v / num;
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x000A0EA2 File Offset: 0x0009F0A2
		public void Normalize()
		{
			this = Vector3d.Normalize(this);
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x000A0EB5 File Offset: 0x0009F0B5
		public static Vector3d Reflect(Vector3d inDirection, Vector3d inNormal)
		{
			return -2.0 * Vector3d.Dot(in inNormal, in inDirection) * inNormal + inDirection;
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x000A0ED8 File Offset: 0x0009F0D8
		public static Vector3d Project(Vector3d vector, Vector3d onNormal)
		{
			double num = Vector3d.Dot(in onNormal, in onNormal);
			if (num < 9.999999747378752E-06)
			{
				return Vector3d.zero;
			}
			return onNormal * Vector3d.Dot(in vector, in onNormal) / num;
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x000A0F16 File Offset: 0x0009F116
		public static Vector3d Exclude(Vector3d excludeThis, Vector3d fromThat)
		{
			return fromThat - Vector3d.Project(fromThat, excludeThis);
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x000A0F28 File Offset: 0x0009F128
		[BurstCompile]
		public static double Angle(in Vector3d from, in Vector3d to)
		{
			Vector3d normalized = from.normalized;
			Vector3d normalized2 = to.normalized;
			return Mathd.Acos(Mathd.Clamp(Vector3d.Dot(in normalized, in normalized2), -1.0, 1.0)) * 57.29577951308232;
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x000A0F74 File Offset: 0x0009F174
		[BurstCompile]
		public static double SignedAngle(in Vector3d from, in Vector3d to, in Vector3d axis)
		{
			double num = Vector3d.Angle(in from, in to);
			Vector3d vector3d = Vector3d.Cross(from.normalized, to.normalized);
			return num * Mathd.Sign(Vector3d.Dot(in axis, in vector3d));
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x000A0FA8 File Offset: 0x0009F1A8
		[BurstCompile]
		public static double Distance(in Vector3d a, in Vector3d b)
		{
			Vector3d vector3d = a - b;
			return Vector3d.Magnitude(in vector3d);
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x000A0FCE File Offset: 0x0009F1CE
		public static Vector3d ClampMagnitude(Vector3d vector, double maxLength)
		{
			if (vector.sqrMagnitude > maxLength * maxLength)
			{
				return vector.normalized * maxLength;
			}
			return vector;
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x000A0FEB File Offset: 0x0009F1EB
		[BurstCompile]
		public static double Magnitude(in Vector3d a)
		{
			return Math.Sqrt(a.x * a.x + a.y * a.y + a.z * a.z);
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x000A101B File Offset: 0x0009F21B
		[BurstCompile]
		public static double SqrMagnitude(in Vector3d a)
		{
			return a.x * a.x + a.y * a.y + a.z * a.z;
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x000A1046 File Offset: 0x0009F246
		public static Vector3d Min(Vector3d lhs, Vector3d rhs)
		{
			return new Vector3d(Mathd.Min(lhs.x, rhs.x), Mathd.Min(lhs.y, rhs.y), Mathd.Min(lhs.z, rhs.z));
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x000A1080 File Offset: 0x0009F280
		public static Vector3d Max(Vector3d lhs, Vector3d rhs)
		{
			return new Vector3d(Mathd.Max(lhs.x, rhs.x), Mathd.Max(lhs.y, rhs.y), Mathd.Max(lhs.z, rhs.z));
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x000A10BC File Offset: 0x0009F2BC
		public static Vector3d RotateAround(Vector3d vector, Vector3d axis, double radians)
		{
			Vector3d vector3d = Vector3d.Normalize(axis);
			double num = Mathd.Sin(radians);
			double num2 = Mathd.Cos(radians);
			return vector * num2 + Vector3d.Cross(vector3d, vector) * num + axis * (Vector3d.Dot(in vector3d, in vector) * (1.0 - num2));
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x000A1117 File Offset: 0x0009F317
		public static Vector3d Flatten(Vector3d vector, Vector3d normalVector)
		{
			if (normalVector.sqrMagnitude != 1.0)
			{
				normalVector = normalVector.normalized;
			}
			return vector - Vector3d.Dot(in vector, in normalVector) * normalVector;
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x000A1149 File Offset: 0x0009F349
		public static Vector3d SwapYZ(Vector3d v)
		{
			return new Vector3d(v.x, v.z, v.y);
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x000A1162 File Offset: 0x0009F362
		[BurstCompile]
		public static bool Approximately(in Vector3d a, in Vector3d b)
		{
			return Mathd.Approximately(a.x, b.x) && Mathd.Approximately(a.y, b.y) && Mathd.Approximately(a.z, b.z);
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x000A11A0 File Offset: 0x0009F3A0
		public override readonly string ToString()
		{
			return string.Format("x {0}, y {1}, z {2}, m {3}", new object[] { this.x, this.y, this.z, this.magnitude });
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x000A11F5 File Offset: 0x0009F3F5
		[BurstDiscard]
		public static Vector3d FromVector3(Vector3 v)
		{
			return new Vector3d(v.x, v.y, v.z);
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x000A120E File Offset: 0x0009F40E
		[BurstDiscard]
		public static Vector3d Slerp(Vector3d a, Vector3d b, double t)
		{
			return Vector3.Slerp((Vector3)a, (Vector3)b, (float)t);
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x000A1228 File Offset: 0x0009F428
		[BurstDiscard]
		public static Vector3d RotateTowards(Vector3d a, Vector3d b, double maxRadians, double maxMag)
		{
			return Vector3.RotateTowards((Vector3)a, (Vector3)b, (float)maxRadians, (float)maxMag);
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x000A1244 File Offset: 0x0009F444
		[BurstDiscard]
		public static void OrthoNormalize(ref Vector3d normal, ref Vector3d tangent)
		{
			Vector3 vector = (Vector3)normal;
			Vector3 vector2 = (Vector3)tangent;
			Vector3.OrthoNormalize(ref vector, ref vector2);
			normal = new Vector3d(vector);
			tangent = new Vector3d(vector2);
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x000A1294 File Offset: 0x0009F494
		[BurstDiscard]
		public static void OrthoNormalize(ref Vector3d normal, ref Vector3d tangent, ref Vector3d binormal)
		{
			Vector3 vector = (Vector3)normal;
			Vector3 vector2 = (Vector3)tangent;
			Vector3 vector3 = (Vector3)binormal;
			Vector3.OrthoNormalize(ref vector, ref vector2, ref vector3);
			normal = new Vector3d(vector);
			tangent = new Vector3d(vector2);
			binormal = new Vector3d(vector3);
		}

		// Token: 0x0400179E RID: 6046
		public const double kEpsilon = 9.999999747378752E-06;

		// Token: 0x0400179F RID: 6047
		public double x;

		// Token: 0x040017A0 RID: 6048
		public double y;

		// Token: 0x040017A1 RID: 6049
		public double z;

		// Token: 0x040017A2 RID: 6050
		public static readonly Vector3d zero = new Vector3d(0.0, 0.0, 0.0);

		// Token: 0x040017A3 RID: 6051
		public static readonly Vector3d one = new Vector3d(1.0, 1.0, 1.0);

		// Token: 0x040017A4 RID: 6052
		public static readonly Vector3d forward = new Vector3d(0.0, 0.0, 1.0);

		// Token: 0x040017A5 RID: 6053
		public static readonly Vector3d back = new Vector3d(0.0, 0.0, -1.0);

		// Token: 0x040017A6 RID: 6054
		public static readonly Vector3d up = new Vector3d(0.0, 1.0, 0.0);

		// Token: 0x040017A7 RID: 6055
		public static readonly Vector3d down = new Vector3d(0.0, -1.0, 0.0);

		// Token: 0x040017A8 RID: 6056
		public static readonly Vector3d left = new Vector3d(-1.0, 0.0, 0.0);

		// Token: 0x040017A9 RID: 6057
		public static readonly Vector3d right = new Vector3d(1.0, 0.0, 0.0);
	}
}
