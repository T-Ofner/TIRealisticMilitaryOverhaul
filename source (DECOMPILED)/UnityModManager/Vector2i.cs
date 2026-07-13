using System;
using System.Globalization;
using UnityEngine;

namespace UnityModManagerNet
{
	/// <summary>
	/// Analog of Vector2Int for UMM [0.29.0]
	/// </summary>
	// Token: 0x02000025 RID: 37
	public struct Vector2i : IEquatable<Vector2i>, IFormattable
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00007247 File Offset: 0x00005447
		// (set) Token: 0x06000093 RID: 147 RVA: 0x0000724F File Offset: 0x0000544F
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00007258 File Offset: 0x00005458
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00007260 File Offset: 0x00005460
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

		// Token: 0x1700000F RID: 15
		public int this[int index]
		{
			get
			{
				int num;
				if (index != 0)
				{
					if (index != 1)
					{
						throw new IndexOutOfRangeException(string.Format("Invalid Vector2i index addressed: {0}!", index));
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
					throw new IndexOutOfRangeException(string.Format("Invalid Vector2i index addressed: {0}!", index));
				}
				this.y = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000098 RID: 152 RVA: 0x000072DB File Offset: 0x000054DB
		public float magnitude
		{
			get
			{
				return Mathf.Sqrt((float)(this.x * this.x + this.y * this.y));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000072FE File Offset: 0x000054FE
		public int sqrMagnitude
		{
			get
			{
				return this.x * this.x + this.y * this.y;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600009A RID: 154 RVA: 0x0000731B File Offset: 0x0000551B
		public static Vector2i zero
		{
			get
			{
				return Vector2i.s_Zero;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00007322 File Offset: 0x00005522
		public static Vector2i one
		{
			get
			{
				return Vector2i.s_One;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00007329 File Offset: 0x00005529
		public static Vector2i up
		{
			get
			{
				return Vector2i.s_Up;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00007330 File Offset: 0x00005530
		public static Vector2i down
		{
			get
			{
				return Vector2i.s_Down;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00007337 File Offset: 0x00005537
		public static Vector2i left
		{
			get
			{
				return Vector2i.s_Left;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600009F RID: 159 RVA: 0x0000733E File Offset: 0x0000553E
		public static Vector2i right
		{
			get
			{
				return Vector2i.s_Right;
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00007345 File Offset: 0x00005545
		public Vector2i(int x, int y)
		{
			this.m_X = x;
			this.m_Y = y;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00007355 File Offset: 0x00005555
		public void Set(int x, int y)
		{
			this.m_X = x;
			this.m_Y = y;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00007368 File Offset: 0x00005568
		public static float Distance(Vector2i a, Vector2i b)
		{
			float num = (float)(a.x - b.x);
			float num2 = (float)(a.y - b.y);
			return (float)Math.Sqrt((double)(num * num + num2 * num2));
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000073A3 File Offset: 0x000055A3
		public static Vector2i Min(Vector2i lhs, Vector2i rhs)
		{
			return new Vector2i(Mathf.Min(lhs.x, rhs.x), Mathf.Min(lhs.y, rhs.y));
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000073D0 File Offset: 0x000055D0
		public static Vector2i Max(Vector2i lhs, Vector2i rhs)
		{
			return new Vector2i(Mathf.Max(lhs.x, rhs.x), Mathf.Max(lhs.y, rhs.y));
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000073FD File Offset: 0x000055FD
		public static Vector2i Scale(Vector2i a, Vector2i b)
		{
			return new Vector2i(a.x * b.x, a.y * b.y);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00007422 File Offset: 0x00005622
		public void Scale(Vector2i scale)
		{
			this.x *= scale.x;
			this.y *= scale.y;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000744C File Offset: 0x0000564C
		public void Clamp(Vector2i min, Vector2i max)
		{
			this.x = Math.Max(min.x, this.x);
			this.x = Math.Min(max.x, this.x);
			this.y = Math.Max(min.y, this.y);
			this.y = Math.Min(max.y, this.y);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000074B9 File Offset: 0x000056B9
		public static implicit operator Vector2(Vector2i v)
		{
			return new Vector2((float)v.x, (float)v.y);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000074D0 File Offset: 0x000056D0
		public static implicit operator Vector3(Vector2i v)
		{
			return new Vector3((float)v.x, (float)v.y, 0f);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000074EC File Offset: 0x000056EC
		public static explicit operator Vector3i(Vector2i v)
		{
			return new Vector3i(v.x, v.y, 0);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00007502 File Offset: 0x00005702
		public static Vector2i FloorToInt(Vector2 v)
		{
			return new Vector2i(Mathf.FloorToInt(v.x), Mathf.FloorToInt(v.y));
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000751F File Offset: 0x0000571F
		public static Vector2i CeilToInt(Vector2 v)
		{
			return new Vector2i(Mathf.CeilToInt(v.x), Mathf.CeilToInt(v.y));
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000753C File Offset: 0x0000573C
		public static Vector2i RoundToInt(Vector2 v)
		{
			return new Vector2i(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y));
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00007559 File Offset: 0x00005759
		public static Vector2i operator -(Vector2i v)
		{
			return new Vector2i(-v.x, -v.y);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00007570 File Offset: 0x00005770
		public static Vector2i operator +(Vector2i a, Vector2i b)
		{
			return new Vector2i(a.x + b.x, a.y + b.y);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00007595 File Offset: 0x00005795
		public static Vector2i operator -(Vector2i a, Vector2i b)
		{
			return new Vector2i(a.x - b.x, a.y - b.y);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000075BA File Offset: 0x000057BA
		public static Vector2i operator *(Vector2i a, Vector2i b)
		{
			return new Vector2i(a.x * b.x, a.y * b.y);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000075DF File Offset: 0x000057DF
		public static Vector2i operator *(int a, Vector2i b)
		{
			return new Vector2i(a * b.x, a * b.y);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000075F8 File Offset: 0x000057F8
		public static Vector2i operator *(Vector2i a, int b)
		{
			return new Vector2i(a.x * b, a.y * b);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00007611 File Offset: 0x00005811
		public static Vector2i operator /(Vector2i a, int b)
		{
			return new Vector2i(a.x / b, a.y / b);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000762A File Offset: 0x0000582A
		public static bool operator ==(Vector2i lhs, Vector2i rhs)
		{
			return lhs.x == rhs.x && lhs.y == rhs.y;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000764E File Offset: 0x0000584E
		public static bool operator !=(Vector2i lhs, Vector2i rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000765A File Offset: 0x0000585A
		public override bool Equals(object other)
		{
			return other is Vector2i && this.Equals((Vector2i)other);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00007672 File Offset: 0x00005872
		public bool Equals(Vector2i other)
		{
			return this.x == other.x && this.y == other.y;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00007694 File Offset: 0x00005894
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ (this.y.GetHashCode() << 2);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000076C0 File Offset: 0x000058C0
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000076CA File Offset: 0x000058CA
		public string ToString(string format)
		{
			return this.ToString(format, null);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000076D4 File Offset: 0x000058D4
		public string ToString(string format, IFormatProvider formatProvider)
		{
			if (formatProvider == null)
			{
				formatProvider = CultureInfo.InvariantCulture.NumberFormat;
			}
			return string.Format("({0}, {1})", this.x.ToString(format, formatProvider), this.y.ToString(format, formatProvider));
		}

		// Token: 0x0400007A RID: 122
		private int m_X;

		// Token: 0x0400007B RID: 123
		private int m_Y;

		// Token: 0x0400007C RID: 124
		private static readonly Vector2i s_Zero = new Vector2i(0, 0);

		// Token: 0x0400007D RID: 125
		private static readonly Vector2i s_One = new Vector2i(1, 1);

		// Token: 0x0400007E RID: 126
		private static readonly Vector2i s_Up = new Vector2i(0, 1);

		// Token: 0x0400007F RID: 127
		private static readonly Vector2i s_Down = new Vector2i(0, -1);

		// Token: 0x04000080 RID: 128
		private static readonly Vector2i s_Left = new Vector2i(-1, 0);

		// Token: 0x04000081 RID: 129
		private static readonly Vector2i s_Right = new Vector2i(1, 0);
	}
}
