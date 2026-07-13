using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001AE RID: 430
	[UsedByNativeCode]
	[Il2CppEagerStaticClassConstruction]
	public struct Vector2Int : IEquatable<Vector2Int>, IFormattable
	{
		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x0600137C RID: 4988 RVA: 0x0001EFB8 File Offset: 0x0001D1B8
		// (set) Token: 0x0600137D RID: 4989 RVA: 0x0001EFD0 File Offset: 0x0001D1D0
		public int x
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_X;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.m_X = value;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x0600137E RID: 4990 RVA: 0x0001EFDC File Offset: 0x0001D1DC
		// (set) Token: 0x0600137F RID: 4991 RVA: 0x0001EFF4 File Offset: 0x0001D1F4
		public int y
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_Y;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.m_Y = value;
			}
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x0001EFFE File Offset: 0x0001D1FE
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Vector2Int(int x, int y)
		{
			this.m_X = x;
			this.m_Y = y;
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x0001EFFE File Offset: 0x0001D1FE
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Set(int x, int y)
		{
			this.m_X = x;
			this.m_Y = y;
		}

		// Token: 0x170003F0 RID: 1008
		public int this[int index]
		{
			get
			{
				int num;
				if (index != 0)
				{
					if (index != 1)
					{
						throw new IndexOutOfRangeException(string.Format("Invalid Vector2Int index addressed: {0}!", index));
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
				if (index != 0)
				{
					if (index != 1)
					{
						throw new IndexOutOfRangeException(string.Format("Invalid Vector2Int index addressed: {0}!", index));
					}
					this.y = value;
				}
				else
				{
					this.x = value;
				}
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06001384 RID: 4996 RVA: 0x0001F0A0 File Offset: 0x0001D2A0
		public float magnitude
		{
			get
			{
				return Mathf.Sqrt((float)(this.x * this.x + this.y * this.y));
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06001385 RID: 4997 RVA: 0x0001F0D4 File Offset: 0x0001D2D4
		public int sqrMagnitude
		{
			get
			{
				return this.x * this.x + this.y * this.y;
			}
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x0001F104 File Offset: 0x0001D304
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Distance(Vector2Int a, Vector2Int b)
		{
			float num = (float)(a.x - b.x);
			float num2 = (float)(a.y - b.y);
			return (float)Math.Sqrt((double)(num * num + num2 * num2));
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x0001F148 File Offset: 0x0001D348
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2Int Min(Vector2Int lhs, Vector2Int rhs)
		{
			return new Vector2Int(Mathf.Min(lhs.x, rhs.x), Mathf.Min(lhs.y, rhs.y));
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x0001F188 File Offset: 0x0001D388
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2Int Max(Vector2Int lhs, Vector2Int rhs)
		{
			return new Vector2Int(Mathf.Max(lhs.x, rhs.x), Mathf.Max(lhs.y, rhs.y));
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x0001F1C8 File Offset: 0x0001D3C8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2Int Scale(Vector2Int a, Vector2Int b)
		{
			return new Vector2Int(a.x * b.x, a.y * b.y);
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x0001F1FD File Offset: 0x0001D3FD
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Scale(Vector2Int scale)
		{
			this.x *= scale.x;
			this.y *= scale.y;
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x0001F22C File Offset: 0x0001D42C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Clamp(Vector2Int min, Vector2Int max)
		{
			this.x = Math.Max(min.x, this.x);
			this.x = Math.Min(max.x, this.x);
			this.y = Math.Max(min.y, this.y);
			this.y = Math.Min(max.y, this.y);
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x0001F2A0 File Offset: 0x0001D4A0
		public static implicit operator Vector2(Vector2Int v)
		{
			return new Vector2((float)v.x, (float)v.y);
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x0001F2C8 File Offset: 0x0001D4C8
		public static explicit operator Vector3Int(Vector2Int v)
		{
			return new Vector3Int(v.x, v.y, 0);
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x0001F2F0 File Offset: 0x0001D4F0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2Int FloorToInt(Vector2 v)
		{
			return new Vector2Int(Mathf.FloorToInt(v.x), Mathf.FloorToInt(v.y));
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x0001F320 File Offset: 0x0001D520
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2Int CeilToInt(Vector2 v)
		{
			return new Vector2Int(Mathf.CeilToInt(v.x), Mathf.CeilToInt(v.y));
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x0001F350 File Offset: 0x0001D550
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2Int RoundToInt(Vector2 v)
		{
			return new Vector2Int(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y));
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x0001F380 File Offset: 0x0001D580
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2Int operator -(Vector2Int v)
		{
			return new Vector2Int(-v.x, -v.y);
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x0001F3A8 File Offset: 0x0001D5A8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2Int operator +(Vector2Int a, Vector2Int b)
		{
			return new Vector2Int(a.x + b.x, a.y + b.y);
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x0001F3E0 File Offset: 0x0001D5E0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2Int operator -(Vector2Int a, Vector2Int b)
		{
			return new Vector2Int(a.x - b.x, a.y - b.y);
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x0001F418 File Offset: 0x0001D618
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2Int operator *(Vector2Int a, Vector2Int b)
		{
			return new Vector2Int(a.x * b.x, a.y * b.y);
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x0001F450 File Offset: 0x0001D650
		public static Vector2Int operator *(int a, Vector2Int b)
		{
			return new Vector2Int(a * b.x, a * b.y);
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x0001F47C File Offset: 0x0001D67C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2Int operator *(Vector2Int a, int b)
		{
			return new Vector2Int(a.x * b, a.y * b);
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x0001F4A8 File Offset: 0x0001D6A8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2Int operator /(Vector2Int a, int b)
		{
			return new Vector2Int(a.x / b, a.y / b);
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x0001F4D4 File Offset: 0x0001D6D4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator ==(Vector2Int lhs, Vector2Int rhs)
		{
			return lhs.x == rhs.x && lhs.y == rhs.y;
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x0001F50C File Offset: 0x0001D70C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator !=(Vector2Int lhs, Vector2Int rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x0001F528 File Offset: 0x0001D728
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override bool Equals(object other)
		{
			bool flag = !(other is Vector2Int);
			return !flag && this.Equals((Vector2Int)other);
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x0001F55C File Offset: 0x0001D75C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(Vector2Int other)
		{
			return this.x == other.x && this.y == other.y;
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x0001F590 File Offset: 0x0001D790
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ (this.y.GetHashCode() << 2);
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x0001F5C4 File Offset: 0x0001D7C4
		public override string ToString()
		{
			return this.ToString(null, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x0001F5E8 File Offset: 0x0001D7E8
		public string ToString(string format)
		{
			return this.ToString(format, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x0001F60C File Offset: 0x0001D80C
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return UnityString.Format("({0}, {1})", new object[]
			{
				this.x.ToString(format, formatProvider),
				this.y.ToString(format, formatProvider)
			});
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x060013A0 RID: 5024 RVA: 0x0001F654 File Offset: 0x0001D854
		public static Vector2Int zero
		{
			get
			{
				return Vector2Int.s_Zero;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x060013A1 RID: 5025 RVA: 0x0001F66C File Offset: 0x0001D86C
		public static Vector2Int one
		{
			get
			{
				return Vector2Int.s_One;
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x060013A2 RID: 5026 RVA: 0x0001F684 File Offset: 0x0001D884
		public static Vector2Int up
		{
			get
			{
				return Vector2Int.s_Up;
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x060013A3 RID: 5027 RVA: 0x0001F69C File Offset: 0x0001D89C
		public static Vector2Int down
		{
			get
			{
				return Vector2Int.s_Down;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x060013A4 RID: 5028 RVA: 0x0001F6B4 File Offset: 0x0001D8B4
		public static Vector2Int left
		{
			get
			{
				return Vector2Int.s_Left;
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x060013A5 RID: 5029 RVA: 0x0001F6CC File Offset: 0x0001D8CC
		public static Vector2Int right
		{
			get
			{
				return Vector2Int.s_Right;
			}
		}

		// Token: 0x040006FF RID: 1791
		private int m_X;

		// Token: 0x04000700 RID: 1792
		private int m_Y;

		// Token: 0x04000701 RID: 1793
		private static readonly Vector2Int s_Zero = new Vector2Int(0, 0);

		// Token: 0x04000702 RID: 1794
		private static readonly Vector2Int s_One = new Vector2Int(1, 1);

		// Token: 0x04000703 RID: 1795
		private static readonly Vector2Int s_Up = new Vector2Int(0, 1);

		// Token: 0x04000704 RID: 1796
		private static readonly Vector2Int s_Down = new Vector2Int(0, -1);

		// Token: 0x04000705 RID: 1797
		private static readonly Vector2Int s_Left = new Vector2Int(-1, 0);

		// Token: 0x04000706 RID: 1798
		private static readonly Vector2Int s_Right = new Vector2Int(1, 0);
	}
}
