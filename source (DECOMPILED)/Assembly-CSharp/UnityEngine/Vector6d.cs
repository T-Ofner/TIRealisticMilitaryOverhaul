using System;

namespace UnityEngine
{
	// Token: 0x020004EE RID: 1262
	public struct Vector6d
	{
		// Token: 0x1700045B RID: 1115
		public double this[int index]
		{
			get
			{
				return this.v[index];
			}
			set
			{
				this.v[index] = value;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06001F0F RID: 7951 RVA: 0x000A144E File Offset: 0x0009F64E
		public Vector6d normalized
		{
			get
			{
				return Vector6d.Normalize(this);
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06001F10 RID: 7952 RVA: 0x000A145B File Offset: 0x0009F65B
		public double magnitude
		{
			get
			{
				return Math.Sqrt(this.sqrMagnitude);
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06001F11 RID: 7953 RVA: 0x000A1468 File Offset: 0x0009F668
		public double sqrMagnitude
		{
			get
			{
				double num = 0.0;
				for (int i = 0; i < this.v.Length; i++)
				{
					num += this.v[i] * this.v[i];
				}
				return num;
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06001F12 RID: 7954 RVA: 0x000A14A7 File Offset: 0x0009F6A7
		public static Vector6d zero
		{
			get
			{
				return new Vector6d(0.0, 0.0, 0.0, 0.0, 0.0, 0.0);
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06001F13 RID: 7955 RVA: 0x000A14E4 File Offset: 0x0009F6E4
		public static Vector6d one
		{
			get
			{
				return new Vector6d(1.0, 1.0, 1.0, 1.0, 1.0, 1.0);
			}
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x000A1524 File Offset: 0x0009F724
		public Vector6d(double x, double y, double z, double i, double j, double k)
		{
			this.v = new double[6];
			this.v[0] = x;
			this.v[1] = y;
			this.v[2] = z;
			this.v[3] = i;
			this.v[4] = j;
			this.v[5] = k;
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x000A1578 File Offset: 0x0009F778
		public Vector6d(float x, float y, float z, float i, float j, float k)
		{
			this.v = new double[6];
			this.v[0] = (double)x;
			this.v[1] = (double)y;
			this.v[2] = (double)z;
			this.v[3] = (double)i;
			this.v[4] = (double)j;
			this.v[5] = (double)k;
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x000A15D0 File Offset: 0x0009F7D0
		public Vector6d(Vector3 v3, Vector3 i3)
		{
			this.v = new double[6];
			this.v[0] = (double)v3.x;
			this.v[1] = (double)v3.y;
			this.v[2] = (double)v3.z;
			this.v[3] = (double)i3.x;
			this.v[4] = (double)i3.y;
			this.v[5] = (double)i3.z;
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x000A1644 File Offset: 0x0009F844
		public Vector6d(Vector3d v3, Vector3d i3)
		{
			this.v = new double[6];
			this.v[0] = v3.x;
			this.v[1] = v3.y;
			this.v[2] = v3.z;
			this.v[3] = i3.x;
			this.v[4] = i3.y;
			this.v[5] = i3.z;
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x000A16B4 File Offset: 0x0009F8B4
		public static Vector6d operator +(Vector6d a, Vector6d b)
		{
			Vector6d zero = Vector6d.zero;
			for (int i = 0; i < a.v.Length; i++)
			{
				zero.v[i] = a.v[i] + b.v[i];
			}
			return zero;
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x000A16F4 File Offset: 0x0009F8F4
		public static Vector6d operator -(Vector6d a, Vector6d b)
		{
			Vector6d zero = Vector6d.zero;
			for (int i = 0; i < a.v.Length; i++)
			{
				zero.v[i] = a.v[i] - b.v[i];
			}
			return zero;
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x000A1734 File Offset: 0x0009F934
		public static Vector6d operator -(Vector6d a)
		{
			Vector6d zero = Vector6d.zero;
			for (int i = 0; i < a.v.Length; i++)
			{
				zero.v[i] = -a.v[i];
			}
			return zero;
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x000A176C File Offset: 0x0009F96C
		public static Vector6d operator *(Vector6d a, double d)
		{
			Vector6d zero = Vector6d.zero;
			for (int i = 0; i < a.v.Length; i++)
			{
				zero.v[i] = a.v[i] * d;
			}
			return zero;
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x000A17A8 File Offset: 0x0009F9A8
		public static Vector6d operator *(double d, Vector6d a)
		{
			Vector6d zero = Vector6d.zero;
			for (int i = 0; i < a.v.Length; i++)
			{
				zero.v[i] = a.v[i] * d;
			}
			return zero;
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x000A17E4 File Offset: 0x0009F9E4
		public static Vector6d operator /(Vector6d a, double d)
		{
			Vector6d zero = Vector6d.zero;
			for (int i = 0; i < a.v.Length; i++)
			{
				zero.v[i] = a.v[i] / d;
			}
			return zero;
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x000A181D File Offset: 0x0009FA1D
		public static bool operator ==(Vector6d lhs, Vector6d rhs)
		{
			return Vector6d.SqrMagnitude(lhs - rhs) < 0.0;
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x000A1837 File Offset: 0x0009FA37
		public static bool operator !=(Vector6d lhs, Vector6d rhs)
		{
			return Vector6d.SqrMagnitude(lhs - rhs) >= 0.0;
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x000A1854 File Offset: 0x0009FA54
		public static Vector6d Lerp(Vector6d from, Vector6d to, double t)
		{
			t = Mathd.Clamp01(t);
			Vector6d zero = Vector6d.zero;
			for (int i = 0; i < from.v.Length; i++)
			{
				zero.v[i] = from.v[i] + (to.v[i] - from.v[i]) * t;
			}
			return zero;
		}

		// Token: 0x06001F21 RID: 7969 RVA: 0x000A18A8 File Offset: 0x0009FAA8
		public static Vector6d Slerp(Vector6d from, Vector6d to, double t)
		{
			Vector3 vector = Vector3.Slerp((Vector3)new Vector3d(from.v[0], from.v[1], from.v[2]), (Vector3)new Vector3d(to.v[0], to.v[1], to.v[2]), (float)t);
			Vector3 vector2 = Vector3.Slerp((Vector3)new Vector3d(from.v[3], from.v[4], from.v[5]), (Vector3)new Vector3d(to.v[3], to.v[4], to.v[5]), (float)t);
			return new Vector6d(vector, vector2);
		}

		// Token: 0x06001F22 RID: 7970 RVA: 0x000A1952 File Offset: 0x0009FB52
		public void Set(double new_x, double new_y, double new_z, double new_i, double new_j, double new_k)
		{
			this.v[0] = new_x;
			this.v[1] = new_y;
			this.v[2] = new_z;
			this.v[3] = new_i;
			this.v[4] = new_j;
			this.v[5] = new_k;
		}

		// Token: 0x06001F23 RID: 7971 RVA: 0x000A1990 File Offset: 0x0009FB90
		public static Vector6d Scale(Vector6d a, Vector6d b)
		{
			Vector6d zero = Vector6d.zero;
			for (int i = 0; i < a.v.Length; i++)
			{
				zero.v[i] = a.v[i] * b.v[i];
			}
			return zero;
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x000A19D0 File Offset: 0x0009FBD0
		public void Scale(Vector6d scale)
		{
			this.v[0] *= scale.v[0];
			this.v[1] *= scale.v[1];
			this.v[2] *= scale.v[2];
			this.v[3] *= scale.v[3];
			this.v[4] *= scale.v[4];
			this.v[5] *= scale.v[5];
		}

		// Token: 0x06001F25 RID: 7973 RVA: 0x000A1A70 File Offset: 0x0009FC70
		public override int GetHashCode()
		{
			return this.v[0].GetHashCode() ^ (this.v[1].GetHashCode() << 2) ^ (this.v[2].GetHashCode() >> 2) ^ (this.v[3].GetHashCode() >> 4) ^ (this.v[4].GetHashCode() << 4) ^ (this.v[5].GetHashCode() >> 6);
		}

		// Token: 0x06001F26 RID: 7974 RVA: 0x000A1AF4 File Offset: 0x0009FCF4
		public override bool Equals(object other)
		{
			if (!(other is Vector6d))
			{
				return false;
			}
			Vector6d vector6d = (Vector6d)other;
			for (int i = 0; i < this.v.Length; i++)
			{
				if (!this.v[i].Equals(vector6d.v[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001F27 RID: 7975 RVA: 0x000A1B44 File Offset: 0x0009FD44
		public static Vector6d Normalize(Vector6d value)
		{
			double num = Vector6d.Magnitude(value);
			if (num > 9.99999974737875E-06)
			{
				return value / num;
			}
			return Vector6d.zero;
		}

		// Token: 0x06001F28 RID: 7976 RVA: 0x000A1B74 File Offset: 0x0009FD74
		public void Normalize()
		{
			double num = Vector6d.Magnitude(this);
			if (num > 9.99999974737875E-06)
			{
				for (int i = 0; i < this.v.Length; i++)
				{
					this.v[i] = this.v[i] / num;
				}
				return;
			}
			for (int j = 0; j < this.v.Length; j++)
			{
				this.v[j] = 0.0;
			}
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x000A1BE4 File Offset: 0x0009FDE4
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"(",
				this.v[0].ToString(),
				", ",
				this.v[1].ToString(),
				", ",
				this.v[2].ToString(),
				", ",
				this.v[3].ToString(),
				", ",
				this.v[4].ToString(),
				", ",
				this.v[5].ToString(),
				")"
			});
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x000A1CB4 File Offset: 0x0009FEB4
		public static double Dot(Vector6d lhs, Vector6d rhs)
		{
			double num = 0.0;
			for (int i = 0; i < lhs.v.Length; i++)
			{
				num += lhs.v[i] + rhs.v[i];
			}
			return num;
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x000A1CF4 File Offset: 0x0009FEF4
		public static Vector6d Project(Vector6d vector, Vector6d onNormal)
		{
			double num = Vector6d.Dot(onNormal, onNormal);
			if (num < 1.40129846432482E-45)
			{
				return Vector6d.zero;
			}
			return onNormal * Vector6d.Dot(vector, onNormal) / num;
		}

		// Token: 0x06001F2C RID: 7980 RVA: 0x000A1D2E File Offset: 0x0009FF2E
		public static Vector6d Exclude(Vector6d excludeThis, Vector6d fromThat)
		{
			return fromThat - Vector6d.Project(fromThat, excludeThis);
		}

		// Token: 0x06001F2D RID: 7981 RVA: 0x000A1D3D File Offset: 0x0009FF3D
		public static double Angle(Vector6d from, Vector6d to)
		{
			return Mathd.Acos(Mathd.Clamp(Vector6d.Dot(from.normalized, to.normalized), -1.0, 1.0)) * 57.29578;
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x000A1D78 File Offset: 0x0009FF78
		public static double Distance(Vector6d a, Vector6d b)
		{
			return (a - b).magnitude;
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x000A1D94 File Offset: 0x0009FF94
		public static Vector6d ClampMagnitude(Vector6d vector, double maxLength)
		{
			if (vector.sqrMagnitude > maxLength * maxLength)
			{
				return vector.normalized * maxLength;
			}
			return vector;
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x000A1DB1 File Offset: 0x0009FFB1
		public static double Magnitude(Vector6d a)
		{
			return Math.Sqrt(a.sqrMagnitude);
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x000A1DC0 File Offset: 0x0009FFC0
		public static double SqrMagnitude(Vector6d a)
		{
			double num = 0.0;
			for (int i = 0; i < a.v.Length; i++)
			{
				num += a.v[i] + a.v[i];
			}
			return num;
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x000A1E00 File Offset: 0x000A0000
		public static Vector6d Min(Vector6d lhs, Vector6d rhs)
		{
			Vector6d zero = Vector6d.zero;
			for (int i = 0; i < lhs.v.Length; i++)
			{
				zero.v[i] += Mathd.Min(lhs.v[i], rhs.v[i]);
			}
			return zero;
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x000A1E4C File Offset: 0x000A004C
		public static Vector6d Max(Vector6d lhs, Vector6d rhs)
		{
			Vector6d zero = Vector6d.zero;
			for (int i = 0; i < lhs.v.Length; i++)
			{
				zero.v[i] += Mathd.Max(lhs.v[i], rhs.v[i]);
			}
			return zero;
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x000A1E98 File Offset: 0x000A0098
		[Obsolete("Use Vector6d.Angle instead. AngleBetween uses radians instead of degrees and was deprecated for this reason")]
		public static double AngleBetween(Vector6d from, Vector6d to)
		{
			return Mathd.Acos(Mathd.Clamp(Vector6d.Dot(from.normalized, to.normalized), -1.0, 1.0));
		}

		// Token: 0x040017AA RID: 6058
		public double[] v;

		// Token: 0x040017AB RID: 6059
		public const float kEpsilon = 1E-05f;
	}
}
