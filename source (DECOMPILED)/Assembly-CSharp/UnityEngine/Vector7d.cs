using System;

namespace UnityEngine
{
	// Token: 0x020004EF RID: 1263
	public class Vector7d
	{
		// Token: 0x17000461 RID: 1121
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

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06001F37 RID: 7991 RVA: 0x000A1EDE File Offset: 0x000A00DE
		public Vector7d normalized
		{
			get
			{
				return Vector7d.Normalize(this);
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06001F38 RID: 7992 RVA: 0x000A1EE6 File Offset: 0x000A00E6
		public double magnitude
		{
			get
			{
				return Math.Sqrt(this.sqrMagnitude);
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06001F39 RID: 7993 RVA: 0x000A1EF4 File Offset: 0x000A00F4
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

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06001F3A RID: 7994 RVA: 0x000A1F34 File Offset: 0x000A0134
		public static Vector7d zero
		{
			get
			{
				return new Vector7d(0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0);
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001F3B RID: 7995 RVA: 0x000A1F88 File Offset: 0x000A0188
		public static Vector7d one
		{
			get
			{
				return new Vector7d(1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0);
			}
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x000A1FDC File Offset: 0x000A01DC
		public Vector7d(double x, double y, double z, double i, double j, double k, double w)
		{
			this.v[0] = x;
			this.v[1] = y;
			this.v[2] = z;
			this.v[3] = i;
			this.v[4] = j;
			this.v[5] = k;
			this.v[6] = w;
		}

		// Token: 0x06001F3D RID: 7997 RVA: 0x000A2040 File Offset: 0x000A0240
		public Vector7d(float x, float y, float z, float i, float j, float k, float w)
		{
			this.v[0] = (double)x;
			this.v[1] = (double)y;
			this.v[2] = (double)z;
			this.v[3] = (double)i;
			this.v[4] = (double)j;
			this.v[5] = (double)k;
			this.v[6] = (double)w;
		}

		// Token: 0x06001F3E RID: 7998 RVA: 0x000A20AC File Offset: 0x000A02AC
		public Vector7d(Vector3 v3, Vector3 i3, float w)
		{
			this.v[0] = (double)v3.x;
			this.v[1] = (double)v3.y;
			this.v[2] = (double)v3.z;
			this.v[3] = (double)i3.x;
			this.v[4] = (double)i3.y;
			this.v[5] = (double)i3.z;
			this.v[6] = (double)w;
		}

		// Token: 0x06001F3F RID: 7999 RVA: 0x000A2130 File Offset: 0x000A0330
		public Vector7d(Vector3d v3, Vector3d i3, double w)
		{
			this.v[0] = v3.x;
			this.v[1] = v3.y;
			this.v[2] = v3.z;
			this.v[3] = i3.x;
			this.v[4] = i3.y;
			this.v[5] = i3.z;
			this.v[6] = w;
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x000A21AC File Offset: 0x000A03AC
		public Vector7d(Vector7d v7)
		{
			this.v[0] = v7.v[0];
			this.v[1] = v7.v[1];
			this.v[2] = v7.v[2];
			this.v[3] = v7.v[3];
			this.v[4] = v7.v[4];
			this.v[5] = v7.v[5];
			this.v[6] = v7.v[6];
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x000A223C File Offset: 0x000A043C
		public static Vector7d operator +(Vector7d a, Vector7d b)
		{
			Vector7d zero = Vector7d.zero;
			for (int i = 0; i < a.v.Length; i++)
			{
				zero.v[i] = a.v[i] + b.v[i];
			}
			return zero;
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x000A227C File Offset: 0x000A047C
		public static Vector7d operator -(Vector7d a, Vector7d b)
		{
			Vector7d zero = Vector7d.zero;
			for (int i = 0; i < a.v.Length; i++)
			{
				zero.v[i] = a.v[i] - b.v[i];
			}
			return zero;
		}

		// Token: 0x06001F43 RID: 8003 RVA: 0x000A22BC File Offset: 0x000A04BC
		public static Vector7d operator -(Vector7d a)
		{
			Vector7d zero = Vector7d.zero;
			for (int i = 0; i < a.v.Length; i++)
			{
				zero.v[i] = -a.v[i];
			}
			return zero;
		}

		// Token: 0x06001F44 RID: 8004 RVA: 0x000A22F4 File Offset: 0x000A04F4
		public static Vector7d operator *(Vector7d a, double d)
		{
			Vector7d zero = Vector7d.zero;
			for (int i = 0; i < a.v.Length; i++)
			{
				zero.v[i] = a.v[i] * d;
			}
			return zero;
		}

		// Token: 0x06001F45 RID: 8005 RVA: 0x000A2330 File Offset: 0x000A0530
		public static Vector7d operator *(double d, Vector7d a)
		{
			Vector7d zero = Vector7d.zero;
			for (int i = 0; i < a.v.Length; i++)
			{
				zero.v[i] = a.v[i] * d;
			}
			return zero;
		}

		// Token: 0x06001F46 RID: 8006 RVA: 0x000A236C File Offset: 0x000A056C
		public static Vector7d operator /(Vector7d a, double d)
		{
			Vector7d zero = Vector7d.zero;
			for (int i = 0; i < a.v.Length; i++)
			{
				zero.v[i] = a.v[i] / d;
			}
			return zero;
		}

		// Token: 0x06001F47 RID: 8007 RVA: 0x000A23A5 File Offset: 0x000A05A5
		public static bool operator ==(Vector7d lhs, Vector7d rhs)
		{
			return Vector7d.SqrMagnitude(lhs - rhs) < 0.0;
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x000A23BF File Offset: 0x000A05BF
		public static bool operator !=(Vector7d lhs, Vector7d rhs)
		{
			return Vector7d.SqrMagnitude(lhs - rhs) >= 0.0;
		}

		// Token: 0x06001F49 RID: 8009 RVA: 0x000A23DC File Offset: 0x000A05DC
		public static Vector7d Lerp(Vector7d from, Vector7d to, double t)
		{
			t = Mathd.Clamp01(t);
			Vector7d zero = Vector7d.zero;
			for (int i = 0; i < from.v.Length; i++)
			{
				zero.v[i] = from.v[i] + (to.v[i] - from.v[i]) * t;
			}
			return zero;
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x000A2430 File Offset: 0x000A0630
		public void Set(double new_x, double new_y, double new_z, double new_i, double new_j, double new_k, double new_w)
		{
			this.v[0] = new_x;
			this.v[1] = new_y;
			this.v[2] = new_z;
			this.v[3] = new_i;
			this.v[4] = new_j;
			this.v[5] = new_k;
			this.v[6] = new_w;
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x000A2480 File Offset: 0x000A0680
		public static Vector7d Scale(Vector7d a, Vector7d b)
		{
			Vector7d zero = Vector7d.zero;
			for (int i = 0; i < a.v.Length; i++)
			{
				zero.v[i] = a.v[i] * b.v[i];
			}
			return zero;
		}

		// Token: 0x06001F4C RID: 8012 RVA: 0x000A24C0 File Offset: 0x000A06C0
		public void Scale(Vector7d scale)
		{
			this.v[0] *= scale.v[0];
			this.v[1] *= scale.v[1];
			this.v[2] *= scale.v[2];
			this.v[3] *= scale.v[3];
			this.v[4] *= scale.v[4];
			this.v[5] *= scale.v[5];
			this.v[6] *= scale.v[6];
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x000A2578 File Offset: 0x000A0778
		public override int GetHashCode()
		{
			return this.v[0].GetHashCode() ^ (this.v[1].GetHashCode() << 2) ^ (this.v[2].GetHashCode() >> 2) ^ (this.v[3].GetHashCode() >> 4) ^ (this.v[4].GetHashCode() << 4) ^ (this.v[5].GetHashCode() >> 6) ^ (this.v[6].GetHashCode() << 6);
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x000A2610 File Offset: 0x000A0810
		public override bool Equals(object other)
		{
			if (!(other is Vector7d))
			{
				return false;
			}
			Vector7d vector7d = (Vector7d)other;
			for (int i = 0; i < this.v.Length; i++)
			{
				if (!this.v[i].Equals(vector7d.v[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x000A2660 File Offset: 0x000A0860
		public static Vector7d Normalize(Vector7d value)
		{
			double num = Vector7d.Magnitude(value);
			if (num > 9.99999974737875E-06)
			{
				return value / num;
			}
			return Vector7d.zero;
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x000A2690 File Offset: 0x000A0890
		public void Normalize()
		{
			double num = Vector7d.Magnitude(this);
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

		// Token: 0x06001F51 RID: 8017 RVA: 0x000A26FC File Offset: 0x000A08FC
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
				", ",
				this.v[6].ToString(),
				")"
			});
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x000A27E8 File Offset: 0x000A09E8
		public static double Dot(Vector7d lhs, Vector7d rhs)
		{
			double num = 0.0;
			for (int i = 0; i < lhs.v.Length; i++)
			{
				num += lhs.v[i] + rhs.v[i];
			}
			return num;
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x000A2828 File Offset: 0x000A0A28
		public static Vector7d Project(Vector7d vector, Vector7d onNormal)
		{
			double num = Vector7d.Dot(onNormal, onNormal);
			if (num < 1.40129846432482E-45)
			{
				return Vector7d.zero;
			}
			return onNormal * Vector7d.Dot(vector, onNormal) / num;
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x000A2862 File Offset: 0x000A0A62
		public static Vector7d Exclude(Vector7d excludeThis, Vector7d fromThat)
		{
			return fromThat - Vector7d.Project(fromThat, excludeThis);
		}

		// Token: 0x06001F55 RID: 8021 RVA: 0x000A2871 File Offset: 0x000A0A71
		public static double Angle(Vector7d from, Vector7d to)
		{
			return Mathd.Acos(Mathd.Clamp(Vector7d.Dot(from.normalized, to.normalized), -1.0, 1.0)) * 57.29578;
		}

		// Token: 0x06001F56 RID: 8022 RVA: 0x000A28AA File Offset: 0x000A0AAA
		public static double Distance(Vector7d a, Vector7d b)
		{
			return (a - b).magnitude;
		}

		// Token: 0x06001F57 RID: 8023 RVA: 0x000A28B8 File Offset: 0x000A0AB8
		public static Vector7d ClampMagnitude(Vector7d vector, double maxLength)
		{
			if (vector.sqrMagnitude > maxLength * maxLength)
			{
				return vector.normalized * maxLength;
			}
			return vector;
		}

		// Token: 0x06001F58 RID: 8024 RVA: 0x000A28D3 File Offset: 0x000A0AD3
		public static double Magnitude(Vector7d a)
		{
			return Math.Sqrt(a.sqrMagnitude);
		}

		// Token: 0x06001F59 RID: 8025 RVA: 0x000A28E0 File Offset: 0x000A0AE0
		public static double SqrMagnitude(Vector7d a)
		{
			double num = 0.0;
			for (int i = 0; i < a.v.Length; i++)
			{
				num += a.v[i] + a.v[i];
			}
			return num;
		}

		// Token: 0x06001F5A RID: 8026 RVA: 0x000A2920 File Offset: 0x000A0B20
		public static Vector7d Min(Vector7d lhs, Vector7d rhs)
		{
			Vector7d zero = Vector7d.zero;
			for (int i = 0; i < lhs.v.Length; i++)
			{
				zero.v[i] += Mathd.Min(lhs.v[i], rhs.v[i]);
			}
			return zero;
		}

		// Token: 0x06001F5B RID: 8027 RVA: 0x000A296C File Offset: 0x000A0B6C
		public static Vector7d Max(Vector7d lhs, Vector7d rhs)
		{
			Vector7d zero = Vector7d.zero;
			for (int i = 0; i < lhs.v.Length; i++)
			{
				zero.v[i] += Mathd.Max(lhs.v[i], rhs.v[i]);
			}
			return zero;
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x000A29B8 File Offset: 0x000A0BB8
		[Obsolete("Use Vector7d.Angle instead. AngleBetween uses radians instead of degrees and was deprecated for this reason")]
		public static double AngleBetween(Vector7d from, Vector7d to)
		{
			return Mathd.Acos(Mathd.Clamp(Vector7d.Dot(from.normalized, to.normalized), -1.0, 1.0));
		}

		// Token: 0x040017AC RID: 6060
		public double[] v = new double[7];

		// Token: 0x040017AD RID: 6061
		public const float kEpsilon = 1E-05f;
	}
}
