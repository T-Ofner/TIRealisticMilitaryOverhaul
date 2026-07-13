using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;

namespace System
{
	// Token: 0x02000152 RID: 338
	[ComVisible(true)]
	[Serializable]
	public struct Double : IComparable, IFormattable, IConvertible, IComparable<double>, IEquatable<double>
	{
		// Token: 0x06000E76 RID: 3702 RVA: 0x0003CA76 File Offset: 0x0003AC76
		[SecuritySafeCritical]
		public unsafe static bool IsInfinity(double d)
		{
			return (*(long*)(&d) & long.MaxValue) == 9218868437227405312L;
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x0003CA91 File Offset: 0x0003AC91
		public static bool IsPositiveInfinity(double d)
		{
			return d == double.PositiveInfinity;
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x0003CAA2 File Offset: 0x0003ACA2
		public static bool IsNegativeInfinity(double d)
		{
			return d == double.NegativeInfinity;
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x0003CAB3 File Offset: 0x0003ACB3
		[SecuritySafeCritical]
		internal unsafe static bool IsNegative(double d)
		{
			return (*(long*)(&d) & long.MinValue) == long.MinValue;
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x0003CACE File Offset: 0x0003ACCE
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[SecuritySafeCritical]
		public unsafe static bool IsNaN(double d)
		{
			return (*(long*)(&d) & long.MaxValue) > 9218868437227405312L;
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x0003CAE9 File Offset: 0x0003ACE9
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsFinite(double d)
		{
			return (BitConverter.DoubleToInt64Bits(d) & long.MaxValue) < 9218868437227405312L;
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x0003CB08 File Offset: 0x0003AD08
		public int CompareTo(object value)
		{
			if (value == null)
			{
				return 1;
			}
			if (!(value is double))
			{
				throw new ArgumentException(Environment.GetResourceString("Object must be of type Double."));
			}
			double num = (double)value;
			if (this < num)
			{
				return -1;
			}
			if (this > num)
			{
				return 1;
			}
			if (this == num)
			{
				return 0;
			}
			if (!double.IsNaN(this))
			{
				return 1;
			}
			if (!double.IsNaN(num))
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x0003CB64 File Offset: 0x0003AD64
		public int CompareTo(double value)
		{
			if (this < value)
			{
				return -1;
			}
			if (this > value)
			{
				return 1;
			}
			if (this == value)
			{
				return 0;
			}
			if (!double.IsNaN(this))
			{
				return 1;
			}
			if (!double.IsNaN(value))
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x0003CB94 File Offset: 0x0003AD94
		public override bool Equals(object obj)
		{
			if (!(obj is double))
			{
				return false;
			}
			double num = (double)obj;
			return num == this || (double.IsNaN(num) && double.IsNaN(this));
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x0003CBCA File Offset: 0x0003ADCA
		public static bool operator ==(double left, double right)
		{
			return left == right;
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x0003CBD0 File Offset: 0x0003ADD0
		public static bool operator !=(double left, double right)
		{
			return left != right;
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x0003CBD9 File Offset: 0x0003ADD9
		public static bool operator <(double left, double right)
		{
			return left < right;
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x0003CBDF File Offset: 0x0003ADDF
		public static bool operator >(double left, double right)
		{
			return left > right;
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x0003CBE5 File Offset: 0x0003ADE5
		public static bool operator <=(double left, double right)
		{
			return left <= right;
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x0003CBEE File Offset: 0x0003ADEE
		public static bool operator >=(double left, double right)
		{
			return left >= right;
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x0003CBF7 File Offset: 0x0003ADF7
		public bool Equals(double obj)
		{
			return obj == this || (double.IsNaN(obj) && double.IsNaN(this));
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x0003CC14 File Offset: 0x0003AE14
		[SecuritySafeCritical]
		public unsafe override int GetHashCode()
		{
			double num = this;
			if (num == 0.0)
			{
				return 0;
			}
			long num2 = *(long*)(&num);
			return (int)num2 ^ (int)(num2 >> 32);
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x0003CC3F File Offset: 0x0003AE3F
		[SecuritySafeCritical]
		public override string ToString()
		{
			return Number.FormatDouble(this, null, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x0003CC4E File Offset: 0x0003AE4E
		[SecuritySafeCritical]
		public string ToString(string format)
		{
			return Number.FormatDouble(this, format, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x0003CC5D File Offset: 0x0003AE5D
		[SecuritySafeCritical]
		public string ToString(IFormatProvider provider)
		{
			return Number.FormatDouble(this, null, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x0003CC6D File Offset: 0x0003AE6D
		[SecuritySafeCritical]
		public string ToString(string format, IFormatProvider provider)
		{
			return Number.FormatDouble(this, format, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0003CC7D File Offset: 0x0003AE7D
		public static double Parse(string s)
		{
			return double.Parse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x0003CC8F File Offset: 0x0003AE8F
		public static double Parse(string s, NumberStyles style)
		{
			NumberFormatInfo.ValidateParseStyleFloatingPoint(style);
			return double.Parse(s, style, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x0003CCA3 File Offset: 0x0003AEA3
		public static double Parse(string s, IFormatProvider provider)
		{
			return double.Parse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x0003CCB6 File Offset: 0x0003AEB6
		public static double Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			NumberFormatInfo.ValidateParseStyleFloatingPoint(style);
			return double.Parse(s, style, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x0003CCCB File Offset: 0x0003AECB
		private static double Parse(string s, NumberStyles style, NumberFormatInfo info)
		{
			return Number.ParseDouble(s, style, info);
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x0003CCD5 File Offset: 0x0003AED5
		public static bool TryParse(string s, out double result)
		{
			return double.TryParse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, NumberFormatInfo.CurrentInfo, out result);
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x0003CCE8 File Offset: 0x0003AEE8
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out double result)
		{
			NumberFormatInfo.ValidateParseStyleFloatingPoint(style);
			return double.TryParse(s, style, NumberFormatInfo.GetInstance(provider), out result);
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x0003CD00 File Offset: 0x0003AF00
		private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out double result)
		{
			if (s == null)
			{
				result = 0.0;
				return false;
			}
			if (!Number.TryParseDouble(s, style, info, out result))
			{
				string text = s.Trim();
				if (text.Equals(info.PositiveInfinitySymbol))
				{
					result = double.PositiveInfinity;
				}
				else if (text.Equals(info.NegativeInfinitySymbol))
				{
					result = double.NegativeInfinity;
				}
				else
				{
					if (!text.Equals(info.NaNSymbol))
					{
						return false;
					}
					result = double.NaN;
				}
			}
			return true;
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x0003CD83 File Offset: 0x0003AF83
		public TypeCode GetTypeCode()
		{
			return TypeCode.Double;
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x0003CD87 File Offset: 0x0003AF87
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return Convert.ToBoolean(this);
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x0003CD90 File Offset: 0x0003AF90
		char IConvertible.ToChar(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "Double", "Char" }));
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x0003CDB7 File Offset: 0x0003AFB7
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return Convert.ToSByte(this);
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x0003CDC0 File Offset: 0x0003AFC0
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return Convert.ToByte(this);
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x0003CDC9 File Offset: 0x0003AFC9
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return Convert.ToInt16(this);
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x0003CDD2 File Offset: 0x0003AFD2
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return Convert.ToUInt16(this);
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x0003CDDB File Offset: 0x0003AFDB
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return Convert.ToInt32(this);
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x0003CDE4 File Offset: 0x0003AFE4
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return Convert.ToUInt32(this);
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x0003CDED File Offset: 0x0003AFED
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return Convert.ToInt64(this);
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x0003CDF6 File Offset: 0x0003AFF6
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return Convert.ToUInt64(this);
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x0003CDFF File Offset: 0x0003AFFF
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return Convert.ToSingle(this);
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x0003CE08 File Offset: 0x0003B008
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return this;
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x0003CE0C File Offset: 0x0003B00C
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return Convert.ToDecimal(this);
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x0003CE15 File Offset: 0x0003B015
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "Double", "DateTime" }));
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x0003CE3C File Offset: 0x0003B03C
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return Convert.DefaultToType(this, type, provider);
		}

		// Token: 0x040008E5 RID: 2277
		internal double m_value;

		// Token: 0x040008E6 RID: 2278
		public const double MinValue = -1.7976931348623157E+308;

		// Token: 0x040008E7 RID: 2279
		public const double MaxValue = 1.7976931348623157E+308;

		// Token: 0x040008E8 RID: 2280
		public const double Epsilon = 5E-324;

		// Token: 0x040008E9 RID: 2281
		public const double NegativeInfinity = double.NegativeInfinity;

		// Token: 0x040008EA RID: 2282
		public const double PositiveInfinity = double.PositiveInfinity;

		// Token: 0x040008EB RID: 2283
		public const double NaN = double.NaN;

		// Token: 0x040008EC RID: 2284
		internal static double NegativeZero = BitConverter.Int64BitsToDouble(long.MinValue);
	}
}
