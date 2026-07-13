using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;

namespace System
{
	// Token: 0x020001C0 RID: 448
	[ComVisible(true)]
	[Serializable]
	public struct Single : IComparable, IFormattable, IConvertible, IComparable<float>, IEquatable<float>
	{
		// Token: 0x06001306 RID: 4870 RVA: 0x0004D8C8 File Offset: 0x0004BAC8
		[SecuritySafeCritical]
		public unsafe static bool IsInfinity(float f)
		{
			return (*(int*)(&f) & int.MaxValue) == 2139095040;
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x0004D8DB File Offset: 0x0004BADB
		[SecuritySafeCritical]
		public unsafe static bool IsPositiveInfinity(float f)
		{
			return *(int*)(&f) == 2139095040;
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x0004D8E8 File Offset: 0x0004BAE8
		[SecuritySafeCritical]
		public unsafe static bool IsNegativeInfinity(float f)
		{
			return *(int*)(&f) == -8388608;
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x0004D8F5 File Offset: 0x0004BAF5
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[SecuritySafeCritical]
		public unsafe static bool IsNaN(float f)
		{
			return (*(int*)(&f) & int.MaxValue) > 2139095040;
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x0004D908 File Offset: 0x0004BB08
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static bool IsFinite(float f)
		{
			return (*(int*)(&f) & int.MaxValue) < 2139095040;
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x0004D91C File Offset: 0x0004BB1C
		public int CompareTo(object value)
		{
			if (value == null)
			{
				return 1;
			}
			if (!(value is float))
			{
				throw new ArgumentException(Environment.GetResourceString("Object must be of type Single."));
			}
			float num = (float)value;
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
			if (!float.IsNaN(this))
			{
				return 1;
			}
			if (!float.IsNaN(num))
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x0004D978 File Offset: 0x0004BB78
		public int CompareTo(float value)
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
			if (!float.IsNaN(this))
			{
				return 1;
			}
			if (!float.IsNaN(value))
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x0003CBCA File Offset: 0x0003ADCA
		public static bool operator ==(float left, float right)
		{
			return left == right;
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x0003CBD0 File Offset: 0x0003ADD0
		public static bool operator !=(float left, float right)
		{
			return left != right;
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x0003CBD9 File Offset: 0x0003ADD9
		public static bool operator <(float left, float right)
		{
			return left < right;
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x0003CBDF File Offset: 0x0003ADDF
		public static bool operator >(float left, float right)
		{
			return left > right;
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x0003CBE5 File Offset: 0x0003ADE5
		public static bool operator <=(float left, float right)
		{
			return left <= right;
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x0003CBEE File Offset: 0x0003ADEE
		public static bool operator >=(float left, float right)
		{
			return left >= right;
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x0004D9A8 File Offset: 0x0004BBA8
		public override bool Equals(object obj)
		{
			if (!(obj is float))
			{
				return false;
			}
			float num = (float)obj;
			return num == this || (float.IsNaN(num) && float.IsNaN(this));
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x0004D9DE File Offset: 0x0004BBDE
		public bool Equals(float obj)
		{
			return obj == this || (float.IsNaN(obj) && float.IsNaN(this));
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x0004D9F8 File Offset: 0x0004BBF8
		[SecuritySafeCritical]
		public unsafe override int GetHashCode()
		{
			float num = this;
			if (num == 0f)
			{
				return 0;
			}
			return *(int*)(&num);
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x0004DA16 File Offset: 0x0004BC16
		[SecuritySafeCritical]
		public override string ToString()
		{
			return Number.FormatSingle(this, null, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x0004DA25 File Offset: 0x0004BC25
		[SecuritySafeCritical]
		public string ToString(IFormatProvider provider)
		{
			return Number.FormatSingle(this, null, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x0004DA35 File Offset: 0x0004BC35
		[SecuritySafeCritical]
		public string ToString(string format)
		{
			return Number.FormatSingle(this, format, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x0004DA44 File Offset: 0x0004BC44
		[SecuritySafeCritical]
		public string ToString(string format, IFormatProvider provider)
		{
			return Number.FormatSingle(this, format, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x0004DA54 File Offset: 0x0004BC54
		public static float Parse(string s)
		{
			return float.Parse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x0004DA66 File Offset: 0x0004BC66
		public static float Parse(string s, NumberStyles style)
		{
			NumberFormatInfo.ValidateParseStyleFloatingPoint(style);
			return float.Parse(s, style, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x0004DA7A File Offset: 0x0004BC7A
		public static float Parse(string s, IFormatProvider provider)
		{
			return float.Parse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x0004DA8D File Offset: 0x0004BC8D
		public static float Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			NumberFormatInfo.ValidateParseStyleFloatingPoint(style);
			return float.Parse(s, style, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x0004DAA2 File Offset: 0x0004BCA2
		private static float Parse(string s, NumberStyles style, NumberFormatInfo info)
		{
			return Number.ParseSingle(s, style, info);
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x0004DAAC File Offset: 0x0004BCAC
		public static bool TryParse(string s, out float result)
		{
			return float.TryParse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, NumberFormatInfo.CurrentInfo, out result);
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x0004DABF File Offset: 0x0004BCBF
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out float result)
		{
			NumberFormatInfo.ValidateParseStyleFloatingPoint(style);
			return float.TryParse(s, style, NumberFormatInfo.GetInstance(provider), out result);
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x0004DAD8 File Offset: 0x0004BCD8
		private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out float result)
		{
			if (s == null)
			{
				result = 0f;
				return false;
			}
			if (!Number.TryParseSingle(s, style, info, out result))
			{
				string text = s.Trim();
				if (text.Equals(info.PositiveInfinitySymbol))
				{
					result = float.PositiveInfinity;
				}
				else if (text.Equals(info.NegativeInfinitySymbol))
				{
					result = float.NegativeInfinity;
				}
				else
				{
					if (!text.Equals(info.NaNSymbol))
					{
						return false;
					}
					result = float.NaN;
				}
			}
			return true;
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x0004DB4B File Offset: 0x0004BD4B
		public TypeCode GetTypeCode()
		{
			return TypeCode.Single;
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x0004DB4F File Offset: 0x0004BD4F
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return Convert.ToBoolean(this);
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x0004DB58 File Offset: 0x0004BD58
		char IConvertible.ToChar(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "Single", "Char" }));
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x0004DB7F File Offset: 0x0004BD7F
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return Convert.ToSByte(this);
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x0004DB88 File Offset: 0x0004BD88
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return Convert.ToByte(this);
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x0004DB91 File Offset: 0x0004BD91
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return Convert.ToInt16(this);
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x0004DB9A File Offset: 0x0004BD9A
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return Convert.ToUInt16(this);
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x0004DBA3 File Offset: 0x0004BDA3
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return Convert.ToInt32(this);
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x0004DBAC File Offset: 0x0004BDAC
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return Convert.ToUInt32(this);
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x0004DBB5 File Offset: 0x0004BDB5
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return Convert.ToInt64(this);
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x0004DBBE File Offset: 0x0004BDBE
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return Convert.ToUInt64(this);
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x0004DBC7 File Offset: 0x0004BDC7
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return this;
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x0004DBCB File Offset: 0x0004BDCB
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return Convert.ToDouble(this);
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x0004DBD4 File Offset: 0x0004BDD4
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return Convert.ToDecimal(this);
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x0004DBDD File Offset: 0x0004BDDD
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "Single", "DateTime" }));
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x0004DC04 File Offset: 0x0004BE04
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return Convert.DefaultToType(this, type, provider);
		}

		// Token: 0x04000AD4 RID: 2772
		internal float m_value;

		// Token: 0x04000AD5 RID: 2773
		public const float MinValue = -3.4028235E+38f;

		// Token: 0x04000AD6 RID: 2774
		public const float Epsilon = 1E-45f;

		// Token: 0x04000AD7 RID: 2775
		public const float MaxValue = 3.4028235E+38f;

		// Token: 0x04000AD8 RID: 2776
		public const float PositiveInfinity = float.PositiveInfinity;

		// Token: 0x04000AD9 RID: 2777
		public const float NegativeInfinity = float.NegativeInfinity;

		// Token: 0x04000ADA RID: 2778
		public const float NaN = float.NaN;
	}
}
