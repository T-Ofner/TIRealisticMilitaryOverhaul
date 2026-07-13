using System;
using System.Globalization;
using UnityEngine;

namespace UnityModManagerNet
{
	/// <summary>
	/// Analog of Vector3Int for UMM [0.29.0]
	/// </summary>
	// Token: 0x02000026 RID: 38
	public struct Vector3i : IEquatable<Vector3i>, IFormattable
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00007771 File Offset: 0x00005971
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00007779 File Offset: 0x00005979
		public int x
		{
			get
			{
				return this.m_X;
			}
			set
			{
				this.m_X = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00007782 File Offset: 0x00005982
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x0000778A File Offset: 0x0000598A
		public int y
		{
			get
			{
				return this.m_Y;
			}
			set
			{
				this.m_Y = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00007793 File Offset: 0x00005993
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x0000779B File Offset: 0x0000599B
		public int z
		{
			get
			{
				return this.m_Z;
			}
			set
			{
				this.m_Z = value;
			}
		}

		// Token: 0x1700001B RID: 27
		public int this[int index]
		{
			get
			{
				int num;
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
					throw new IndexOutOfRangeException(string.Format("Invalid Vector3i index addressed: {0}!", index));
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
					throw new IndexOutOfRangeException(string.Format("Invalid Vector3i index addressed: {0}!", index));
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00007846 File Offset: 0x00005A46
		public float magnitude
		{
			get
			{
				return Mathf.Sqrt((float)(this.x * this.x + this.y * this.y + this.z * this.z));
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00007877 File Offset: 0x00005A77
		public int sqrMagnitude
		{
			get
			{
				return this.x * this.x + this.y * this.y + this.z * this.z;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x000078A2 File Offset: 0x00005AA2
		public static Vector3i zero
		{
			get
			{
				return Vector3i.s_Zero;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x000078A9 File Offset: 0x00005AA9
		public static Vector3i one
		{
			get
			{
				return Vector3i.s_One;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000CA RID: 202 RVA: 0x000078B0 File Offset: 0x00005AB0
		public static Vector3i up
		{
			get
			{
				return Vector3i.s_Up;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000CB RID: 203 RVA: 0x000078B7 File Offset: 0x00005AB7
		public static Vector3i down
		{
			get
			{
				return Vector3i.s_Down;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000CC RID: 204 RVA: 0x000078BE File Offset: 0x00005ABE
		public static Vector3i left
		{
			get
			{
				return Vector3i.s_Left;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000CD RID: 205 RVA: 0x000078C5 File Offset: 0x00005AC5
		public static Vector3i right
		{
			get
			{
				return Vector3i.s_Right;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000CE RID: 206 RVA: 0x000078CC File Offset: 0x00005ACC
		public static Vector3i forward
		{
			get
			{
				return Vector3i.s_Forward;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000CF RID: 207 RVA: 0x000078D3 File Offset: 0x00005AD3
		public static Vector3i back
		{
			get
			{
				return Vector3i.s_Back;
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000078DA File Offset: 0x00005ADA
		public Vector3i(int x, int y)
		{
			this.m_X = x;
			this.m_Y = y;
			this.m_Z = 0;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000078F1 File Offset: 0x00005AF1
		public Vector3i(int x, int y, int z)
		{
			this.m_X = x;
			this.m_Y = y;
			this.m_Z = z;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00007908 File Offset: 0x00005B08
		public void Set(int x, int y, int z)
		{
			this.m_X = x;
			this.m_Y = y;
			this.m_Z = z;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00007920 File Offset: 0x00005B20
		public static float Distance(Vector3i a, Vector3i b)
		{
			return (a - b).magnitude;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000793C File Offset: 0x00005B3C
		public static Vector3i Min(Vector3i lhs, Vector3i rhs)
		{
			return new Vector3i(Mathf.Min(lhs.x, rhs.x), Mathf.Min(lhs.y, rhs.y), Mathf.Min(lhs.z, rhs.z));
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000797C File Offset: 0x00005B7C
		public static Vector3i Max(Vector3i lhs, Vector3i rhs)
		{
			return new Vector3i(Mathf.Max(lhs.x, rhs.x), Mathf.Max(lhs.y, rhs.y), Mathf.Max(lhs.z, rhs.z));
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000079BC File Offset: 0x00005BBC
		public static Vector3i Scale(Vector3i a, Vector3i b)
		{
			return new Vector3i(a.x * b.x, a.y * b.y, a.z * b.z);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000079F0 File Offset: 0x00005BF0
		public void Scale(Vector3i scale)
		{
			this.x *= scale.x;
			this.y *= scale.y;
			this.z *= scale.z;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00007A30 File Offset: 0x00005C30
		public void Clamp(Vector3i min, Vector3i max)
		{
			this.x = Math.Max(min.x, this.x);
			this.x = Math.Min(max.x, this.x);
			this.y = Math.Max(min.y, this.y);
			this.y = Math.Min(max.y, this.y);
			this.z = Math.Max(min.z, this.z);
			this.z = Math.Min(max.z, this.z);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00007ACD File Offset: 0x00005CCD
		public static implicit operator Vector2(Vector3i v)
		{
			return new Vector2((float)v.x, (float)v.y);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00007AE4 File Offset: 0x00005CE4
		public static implicit operator Vector3(Vector3i v)
		{
			return new Vector3((float)v.x, (float)v.y, (float)v.z);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00007B03 File Offset: 0x00005D03
		public static explicit operator Vector2i(Vector3i v)
		{
			return new Vector2i(v.x, v.y);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00007B18 File Offset: 0x00005D18
		public static Vector3i FloorToInt(Vector3 v)
		{
			return new Vector3i(Mathf.FloorToInt(v.x), Mathf.FloorToInt(v.y), Mathf.FloorToInt(v.z));
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00007B40 File Offset: 0x00005D40
		public static Vector3i CeilToInt(Vector3 v)
		{
			return new Vector3i(Mathf.CeilToInt(v.x), Mathf.CeilToInt(v.y), Mathf.CeilToInt(v.z));
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00007B68 File Offset: 0x00005D68
		public static Vector3i RoundToInt(Vector3 v)
		{
			return new Vector3i(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y), Mathf.RoundToInt(v.z));
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00007B90 File Offset: 0x00005D90
		public static Vector3i operator +(Vector3i a, Vector3i b)
		{
			return new Vector3i(a.x + b.x, a.y + b.y, a.z + b.z);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00007BC4 File Offset: 0x00005DC4
		public static Vector3i operator -(Vector3i a, Vector3i b)
		{
			return new Vector3i(a.x - b.x, a.y - b.y, a.z - b.z);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00007BF8 File Offset: 0x00005DF8
		public static Vector3i operator *(Vector3i a, Vector3i b)
		{
			return new Vector3i(a.x * b.x, a.y * b.y, a.z * b.z);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00007C2C File Offset: 0x00005E2C
		public static Vector3i operator -(Vector3i a)
		{
			return new Vector3i(-a.x, -a.y, -a.z);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00007C4B File Offset: 0x00005E4B
		public static Vector3i operator *(Vector3i a, int b)
		{
			return new Vector3i(a.x * b, a.y * b, a.z * b);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00007C6D File Offset: 0x00005E6D
		public static Vector3i operator *(int a, Vector3i b)
		{
			return new Vector3i(a * b.x, a * b.y, a * b.z);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00007C8F File Offset: 0x00005E8F
		public static Vector3i operator /(Vector3i a, int b)
		{
			return new Vector3i(a.x / b, a.y / b, a.z / b);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00007CB1 File Offset: 0x00005EB1
		public static bool operator ==(Vector3i lhs, Vector3i rhs)
		{
			return lhs.x == rhs.x && lhs.y == rhs.y && lhs.z == rhs.z;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00007CE5 File Offset: 0x00005EE5
		public static bool operator !=(Vector3i lhs, Vector3i rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00007CF1 File Offset: 0x00005EF1
		public override bool Equals(object other)
		{
			return other is Vector3i && this.Equals((Vector3i)other);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00007D09 File Offset: 0x00005F09
		public bool Equals(Vector3i other)
		{
			return this == other;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00007D18 File Offset: 0x00005F18
		public override int GetHashCode()
		{
			int hashCode = this.y.GetHashCode();
			int hashCode2 = this.z.GetHashCode();
			return this.x.GetHashCode() ^ (hashCode << 4) ^ (hashCode >> 28) ^ (hashCode2 >> 4) ^ (hashCode2 << 28);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00007D63 File Offset: 0x00005F63
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00007D6D File Offset: 0x00005F6D
		public string ToString(string format)
		{
			return this.ToString(format, null);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00007D78 File Offset: 0x00005F78
		public string ToString(string format, IFormatProvider formatProvider)
		{
			if (formatProvider == null)
			{
				formatProvider = CultureInfo.InvariantCulture.NumberFormat;
			}
			return string.Format("({0}, {1}, {2})", this.x.ToString(format, formatProvider), this.y.ToString(format, formatProvider), this.z.ToString(format, formatProvider));
		}

		// Token: 0x04000082 RID: 130
		private int m_X;

		// Token: 0x04000083 RID: 131
		private int m_Y;

		// Token: 0x04000084 RID: 132
		private int m_Z;

		// Token: 0x04000085 RID: 133
		private static readonly Vector3i s_Zero = new Vector3i(0, 0, 0);

		// Token: 0x04000086 RID: 134
		private static readonly Vector3i s_One = new Vector3i(1, 1, 1);

		// Token: 0x04000087 RID: 135
		private static readonly Vector3i s_Up = new Vector3i(0, 1, 0);

		// Token: 0x04000088 RID: 136
		private static readonly Vector3i s_Down = new Vector3i(0, -1, 0);

		// Token: 0x04000089 RID: 137
		private static readonly Vector3i s_Left = new Vector3i(-1, 0, 0);

		// Token: 0x0400008A RID: 138
		private static readonly Vector3i s_Right = new Vector3i(1, 0, 0);

		// Token: 0x0400008B RID: 139
		private static readonly Vector3i s_Forward = new Vector3i(0, 0, 1);

		// Token: 0x0400008C RID: 140
		private static readonly Vector3i s_Back = new Vector3i(0, 0, -1);
	}
}
