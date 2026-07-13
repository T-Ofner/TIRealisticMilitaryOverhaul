using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001AF RID: 431
	[Il2CppEagerStaticClassConstruction]
	[UsedByNativeCode]
	public struct Vector3Int : IEquatable<Vector3Int>, IFormattable
	{
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x060013A7 RID: 5031 RVA: 0x0001F73C File Offset: 0x0001D93C
		// (set) Token: 0x060013A8 RID: 5032 RVA: 0x0001F754 File Offset: 0x0001D954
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

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x060013A9 RID: 5033 RVA: 0x0001F760 File Offset: 0x0001D960
		// (set) Token: 0x060013AA RID: 5034 RVA: 0x0001F778 File Offset: 0x0001D978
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

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x060013AB RID: 5035 RVA: 0x0001F784 File Offset: 0x0001D984
		// (set) Token: 0x060013AC RID: 5036 RVA: 0x0001F79C File Offset: 0x0001D99C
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

		// Token: 0x060013AD RID: 5037 RVA: 0x0001F7A6 File Offset: 0x0001D9A6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Vector3Int(int x, int y, int z)
		{
			this.m_X = x;
			this.m_Y = y;
			this.m_Z = z;
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x0001F7A6 File Offset: 0x0001D9A6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Set(int x, int y, int z)
		{
			this.m_X = x;
			this.m_Y = y;
			this.m_Z = z;
		}

		// Token: 0x170003FC RID: 1020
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
					throw new IndexOutOfRangeException(UnityString.Format("Invalid Vector3Int index addressed: {0}!", new object[] { index }));
				}
				return num;
			}
			set
			{
				switch (index)
				{
				case 0:
					this.x = value;
					break;
				case 1:
					this.y = value;
					break;
				case 2:
					this.z = value;
					break;
				default:
					throw new IndexOutOfRangeException(UnityString.Format("Invalid Vector3Int index addressed: {0}!", new object[] { index }));
				}
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x060013B1 RID: 5041 RVA: 0x0001F888 File Offset: 0x0001DA88
		public float magnitude
		{
			get
			{
				return Mathf.Sqrt((float)(this.x * this.x + this.y * this.y + this.z * this.z));
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x060013B2 RID: 5042 RVA: 0x0001F8CC File Offset: 0x0001DACC
		public int sqrMagnitude
		{
			get
			{
				return this.x * this.x + this.y * this.y + this.z * this.z;
			}
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x0001F908 File Offset: 0x0001DB08
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Distance(Vector3Int a, Vector3Int b)
		{
			return (a - b).magnitude;
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x0001F92C File Offset: 0x0001DB2C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3Int Min(Vector3Int lhs, Vector3Int rhs)
		{
			return new Vector3Int(Mathf.Min(lhs.x, rhs.x), Mathf.Min(lhs.y, rhs.y), Mathf.Min(lhs.z, rhs.z));
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x0001F97C File Offset: 0x0001DB7C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3Int Max(Vector3Int lhs, Vector3Int rhs)
		{
			return new Vector3Int(Mathf.Max(lhs.x, rhs.x), Mathf.Max(lhs.y, rhs.y), Mathf.Max(lhs.z, rhs.z));
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x0001F9CC File Offset: 0x0001DBCC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3Int Scale(Vector3Int a, Vector3Int b)
		{
			return new Vector3Int(a.x * b.x, a.y * b.y, a.z * b.z);
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x0001FA10 File Offset: 0x0001DC10
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Scale(Vector3Int scale)
		{
			this.x *= scale.x;
			this.y *= scale.y;
			this.z *= scale.z;
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x0001FA60 File Offset: 0x0001DC60
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Clamp(Vector3Int min, Vector3Int max)
		{
			this.x = Math.Max(min.x, this.x);
			this.x = Math.Min(max.x, this.x);
			this.y = Math.Max(min.y, this.y);
			this.y = Math.Min(max.y, this.y);
			this.z = Math.Max(min.z, this.z);
			this.z = Math.Min(max.z, this.z);
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x0001FB04 File Offset: 0x0001DD04
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static implicit operator Vector3(Vector3Int v)
		{
			return new Vector3((float)v.x, (float)v.y, (float)v.z);
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x0001FB34 File Offset: 0x0001DD34
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static explicit operator Vector2Int(Vector3Int v)
		{
			return new Vector2Int(v.x, v.y);
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x0001FB5C File Offset: 0x0001DD5C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3Int FloorToInt(Vector3 v)
		{
			return new Vector3Int(Mathf.FloorToInt(v.x), Mathf.FloorToInt(v.y), Mathf.FloorToInt(v.z));
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x0001FB94 File Offset: 0x0001DD94
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3Int CeilToInt(Vector3 v)
		{
			return new Vector3Int(Mathf.CeilToInt(v.x), Mathf.CeilToInt(v.y), Mathf.CeilToInt(v.z));
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x0001FBCC File Offset: 0x0001DDCC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3Int RoundToInt(Vector3 v)
		{
			return new Vector3Int(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y), Mathf.RoundToInt(v.z));
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x0001FC04 File Offset: 0x0001DE04
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3Int operator +(Vector3Int a, Vector3Int b)
		{
			return new Vector3Int(a.x + b.x, a.y + b.y, a.z + b.z);
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x0001FC48 File Offset: 0x0001DE48
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3Int operator -(Vector3Int a, Vector3Int b)
		{
			return new Vector3Int(a.x - b.x, a.y - b.y, a.z - b.z);
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x0001FC8C File Offset: 0x0001DE8C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3Int operator *(Vector3Int a, Vector3Int b)
		{
			return new Vector3Int(a.x * b.x, a.y * b.y, a.z * b.z);
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x0001FCD0 File Offset: 0x0001DED0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3Int operator -(Vector3Int a)
		{
			return new Vector3Int(-a.x, -a.y, -a.z);
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x0001FD00 File Offset: 0x0001DF00
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3Int operator *(Vector3Int a, int b)
		{
			return new Vector3Int(a.x * b, a.y * b, a.z * b);
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x0001FD34 File Offset: 0x0001DF34
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3Int operator *(int a, Vector3Int b)
		{
			return new Vector3Int(a * b.x, a * b.y, a * b.z);
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x0001FD68 File Offset: 0x0001DF68
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3Int operator /(Vector3Int a, int b)
		{
			return new Vector3Int(a.x / b, a.y / b, a.z / b);
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x0001FD9C File Offset: 0x0001DF9C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator ==(Vector3Int lhs, Vector3Int rhs)
		{
			return lhs.x == rhs.x && lhs.y == rhs.y && lhs.z == rhs.z;
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x0001FDE4 File Offset: 0x0001DFE4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator !=(Vector3Int lhs, Vector3Int rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x0001FE00 File Offset: 0x0001E000
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override bool Equals(object other)
		{
			bool flag = !(other is Vector3Int);
			return !flag && this.Equals((Vector3Int)other);
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x0001FE34 File Offset: 0x0001E034
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(Vector3Int other)
		{
			return this == other;
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x0001FE54 File Offset: 0x0001E054
		public override int GetHashCode()
		{
			int hashCode = this.y.GetHashCode();
			int hashCode2 = this.z.GetHashCode();
			return this.x.GetHashCode() ^ (hashCode << 4) ^ (hashCode >> 28) ^ (hashCode2 >> 4) ^ (hashCode2 << 28);
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x0001FEA4 File Offset: 0x0001E0A4
		public override string ToString()
		{
			return this.ToString(null, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x0001FEC8 File Offset: 0x0001E0C8
		public string ToString(string format)
		{
			return this.ToString(format, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x0001FEEC File Offset: 0x0001E0EC
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return UnityString.Format("({0}, {1}, {2})", new object[]
			{
				this.x.ToString(format, formatProvider),
				this.y.ToString(format, formatProvider),
				this.z.ToString(format, formatProvider)
			});
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x060013CD RID: 5069 RVA: 0x0001FF48 File Offset: 0x0001E148
		public static Vector3Int zero
		{
			get
			{
				return Vector3Int.s_Zero;
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x060013CE RID: 5070 RVA: 0x0001FF60 File Offset: 0x0001E160
		public static Vector3Int one
		{
			get
			{
				return Vector3Int.s_One;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x060013CF RID: 5071 RVA: 0x0001FF78 File Offset: 0x0001E178
		public static Vector3Int up
		{
			get
			{
				return Vector3Int.s_Up;
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x060013D0 RID: 5072 RVA: 0x0001FF90 File Offset: 0x0001E190
		public static Vector3Int down
		{
			get
			{
				return Vector3Int.s_Down;
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x060013D1 RID: 5073 RVA: 0x0001FFA8 File Offset: 0x0001E1A8
		public static Vector3Int left
		{
			get
			{
				return Vector3Int.s_Left;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x0001FFC0 File Offset: 0x0001E1C0
		public static Vector3Int right
		{
			get
			{
				return Vector3Int.s_Right;
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x060013D3 RID: 5075 RVA: 0x0001FFD8 File Offset: 0x0001E1D8
		public static Vector3Int forward
		{
			get
			{
				return Vector3Int.s_Forward;
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x060013D4 RID: 5076 RVA: 0x0001FFF0 File Offset: 0x0001E1F0
		public static Vector3Int back
		{
			get
			{
				return Vector3Int.s_Back;
			}
		}

		// Token: 0x04000707 RID: 1799
		private int m_X;

		// Token: 0x04000708 RID: 1800
		private int m_Y;

		// Token: 0x04000709 RID: 1801
		private int m_Z;

		// Token: 0x0400070A RID: 1802
		private static readonly Vector3Int s_Zero = new Vector3Int(0, 0, 0);

		// Token: 0x0400070B RID: 1803
		private static readonly Vector3Int s_One = new Vector3Int(1, 1, 1);

		// Token: 0x0400070C RID: 1804
		private static readonly Vector3Int s_Up = new Vector3Int(0, 1, 0);

		// Token: 0x0400070D RID: 1805
		private static readonly Vector3Int s_Down = new Vector3Int(0, -1, 0);

		// Token: 0x0400070E RID: 1806
		private static readonly Vector3Int s_Left = new Vector3Int(-1, 0, 0);

		// Token: 0x0400070F RID: 1807
		private static readonly Vector3Int s_Right = new Vector3Int(1, 0, 0);

		// Token: 0x04000710 RID: 1808
		private static readonly Vector3Int s_Forward = new Vector3Int(0, 0, 1);

		// Token: 0x04000711 RID: 1809
		private static readonly Vector3Int s_Back = new Vector3Int(0, 0, -1);
	}
}
