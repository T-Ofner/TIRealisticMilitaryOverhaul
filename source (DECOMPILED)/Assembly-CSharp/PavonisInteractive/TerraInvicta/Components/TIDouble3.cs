using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Components
{
	// Token: 0x020009C8 RID: 2504
	[Obsolete("Use Vector3d instead")]
	[Serializable]
	public struct TIDouble3 : IEquatable<TIDouble3>
	{
		// Token: 0x06005DC6 RID: 24006 RVA: 0x002C1A12 File Offset: 0x002BFC12
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public TIDouble3(double x, double y, double z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		// Token: 0x17001011 RID: 4113
		public double this[int index]
		{
			get
			{
				switch (index)
				{
				case 0:
					return this.x;
				case 1:
					return this.y;
				case 2:
					return this.z;
				default:
					throw new ArgumentOutOfRangeException("index", index, "Range 0..2");
				}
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
					throw new ArgumentOutOfRangeException("index", index, "Range 0..2");
				}
			}
		}

		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x06005DC9 RID: 24009 RVA: 0x002C1ABA File Offset: 0x002BFCBA
		public TIDouble3 xzy
		{
			get
			{
				return new TIDouble3(this.x, this.z, this.y);
			}
		}

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x06005DCA RID: 24010 RVA: 0x002C1AD4 File Offset: 0x002BFCD4
		public double Magnitude
		{
			get
			{
				Vector3d vector3d = this;
				return Vector3d.Magnitude(in vector3d);
			}
		}

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x06005DCB RID: 24011 RVA: 0x002C1AF4 File Offset: 0x002BFCF4
		public TIDouble3 Direction
		{
			get
			{
				return Vector3d.Normalize(this);
			}
		}

		// Token: 0x06005DCC RID: 24012 RVA: 0x002C1B0B File Offset: 0x002BFD0B
		public override int GetHashCode()
		{
			return (((this.x.GetHashCode() * 397) ^ this.y.GetHashCode()) * 397) ^ this.z.GetHashCode();
		}

		// Token: 0x06005DCD RID: 24013 RVA: 0x002C1B3C File Offset: 0x002BFD3C
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.Equals((TIDouble3)obj)));
		}

		// Token: 0x06005DCE RID: 24014 RVA: 0x002C1B8C File Offset: 0x002BFD8C
		public override string ToString()
		{
			return string.Format("double3({0:#,#0.###}, {1:#,#0.###}, {2:#,#0.###}) mag: {3:#,#0.###}", new object[] { this.x, this.y, this.z, this.Magnitude });
		}

		// Token: 0x06005DCF RID: 24015 RVA: 0x002C1BE4 File Offset: 0x002BFDE4
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return string.Concat(new string[]
			{
				"double3(",
				this.x.ToString(format, formatProvider),
				"f, ",
				this.y.ToString(format, formatProvider),
				"f, ",
				this.z.ToString(format, formatProvider),
				"f)"
			});
		}

		// Token: 0x06005DD0 RID: 24016 RVA: 0x002C1C4C File Offset: 0x002BFE4C
		public bool Equals(TIDouble3 other)
		{
			return this.x == other.x && this.y == other.y && this.z == other.z;
		}

		// Token: 0x06005DD1 RID: 24017 RVA: 0x002C1C7A File Offset: 0x002BFE7A
		public static bool operator ==(TIDouble3 left, TIDouble3 right)
		{
			return left.Equals(right);
		}

		// Token: 0x06005DD2 RID: 24018 RVA: 0x002C1C84 File Offset: 0x002BFE84
		public static bool operator !=(TIDouble3 left, TIDouble3 right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06005DD3 RID: 24019 RVA: 0x002C1C91 File Offset: 0x002BFE91
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static TIDouble3 operator *(TIDouble3 lhs, TIDouble3 rhs)
		{
			return new TIDouble3(lhs.x * rhs.x, lhs.y * rhs.y, lhs.z * rhs.z);
		}

		// Token: 0x06005DD4 RID: 24020 RVA: 0x002C1CBF File Offset: 0x002BFEBF
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static TIDouble3 operator *(TIDouble3 lhs, double rhs)
		{
			return new TIDouble3(lhs.x * rhs, lhs.y * rhs, lhs.z * rhs);
		}

		// Token: 0x06005DD5 RID: 24021 RVA: 0x002C1CDE File Offset: 0x002BFEDE
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static TIDouble3 operator +(TIDouble3 lhs, TIDouble3 rhs)
		{
			return new TIDouble3(lhs.x + rhs.x, lhs.y + rhs.y, lhs.z + rhs.z);
		}

		// Token: 0x06005DD6 RID: 24022 RVA: 0x002C1D0C File Offset: 0x002BFF0C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static TIDouble3 operator +(TIDouble3 lhs, double rhs)
		{
			return new TIDouble3(lhs.x + rhs, lhs.y + rhs, lhs.z + rhs);
		}

		// Token: 0x06005DD7 RID: 24023 RVA: 0x002C1D2B File Offset: 0x002BFF2B
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static TIDouble3 operator -(TIDouble3 lhs, TIDouble3 rhs)
		{
			return new TIDouble3(lhs.x - rhs.x, lhs.y - rhs.y, lhs.z - rhs.z);
		}

		// Token: 0x06005DD8 RID: 24024 RVA: 0x002C1D59 File Offset: 0x002BFF59
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static TIDouble3 operator -(TIDouble3 lhs, double rhs)
		{
			return new TIDouble3(lhs.x - rhs, lhs.y - rhs, lhs.z - rhs);
		}

		// Token: 0x06005DD9 RID: 24025 RVA: 0x002C1D78 File Offset: 0x002BFF78
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static TIDouble3 operator /(TIDouble3 lhs, TIDouble3 rhs)
		{
			return new TIDouble3(lhs.x / rhs.x, lhs.y / rhs.y, lhs.z / rhs.z);
		}

		// Token: 0x06005DDA RID: 24026 RVA: 0x002C1DA6 File Offset: 0x002BFFA6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static TIDouble3 operator /(TIDouble3 lhs, double rhs)
		{
			return new TIDouble3(lhs.x / rhs, lhs.y / rhs, lhs.z / rhs);
		}

		// Token: 0x06005DDB RID: 24027 RVA: 0x002C1DC5 File Offset: 0x002BFFC5
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static TIDouble3 operator -(TIDouble3 val)
		{
			return new TIDouble3(-val.x, -val.y, -val.z);
		}

		// Token: 0x06005DDC RID: 24028 RVA: 0x002C1DE1 File Offset: 0x002BFFE1
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static TIDouble3 operator +(TIDouble3 val)
		{
			return new TIDouble3(val.x, val.y, val.z);
		}

		// Token: 0x06005DDD RID: 24029 RVA: 0x002C1DFA File Offset: 0x002BFFFA
		public static implicit operator Vector3d(TIDouble3 d)
		{
			return new Vector3d(d.x, d.y, d.z);
		}

		// Token: 0x06005DDE RID: 24030 RVA: 0x002C1E13 File Offset: 0x002C0013
		public static implicit operator TIDouble3(Vector3d d)
		{
			return new TIDouble3(d.x, d.y, d.z);
		}

		// Token: 0x06005DDF RID: 24031 RVA: 0x002C1E2C File Offset: 0x002C002C
		public static implicit operator TIDouble3(Vector3 d)
		{
			return new TIDouble3((double)d.x, (double)d.y, (double)d.z);
		}

		// Token: 0x06005DE0 RID: 24032 RVA: 0x002C1E48 File Offset: 0x002C0048
		public static implicit operator TIDouble3(float3 d)
		{
			return new TIDouble3((double)d.x, (double)d.y, (double)d.z);
		}

		// Token: 0x06005DE1 RID: 24033 RVA: 0x002C1E64 File Offset: 0x002C0064
		public static explicit operator Vector3(TIDouble3 d)
		{
			return new Vector3((float)d.x, (float)d.y, (float)d.z);
		}

		// Token: 0x06005DE2 RID: 24034 RVA: 0x002C1E80 File Offset: 0x002C0080
		public static explicit operator float3(TIDouble3 d)
		{
			return new Vector3((float)d.x, (float)d.y, (float)d.z);
		}

		// Token: 0x040042D8 RID: 17112
		public double x;

		// Token: 0x040042D9 RID: 17113
		public double y;

		// Token: 0x040042DA RID: 17114
		public double z;
	}
}
