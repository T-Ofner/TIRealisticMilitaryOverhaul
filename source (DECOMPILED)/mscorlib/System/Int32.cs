using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;

namespace System
{
	// Token: 0x02000190 RID: 400
	[ComVisible(true)]
	[Serializable]
	public struct Int32 : IComparable, IFormattable, IConvertible, IComparable<int>, IEquatable<int>
	{
		// Token: 0x060010D6 RID: 4310 RVA: 0x00047710 File Offset: 0x00045910
		public int CompareTo(object value)
		{
			if (value == null)
			{
				return 1;
			}
			if (!(value is int))
			{
				throw new ArgumentException(Environment.GetResourceString("Object must be of type Int32."));
			}
			int num = (int)value;
			if (this < num)
			{
				return -1;
			}
			if (this > num)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x00047750 File Offset: 0x00045950
		public int CompareTo(int value)
		{
			if (this < value)
			{
				return -1;
			}
			if (this > value)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x00047761 File Offset: 0x00045961
		public override bool Equals(object obj)
		{
			return obj is int && this == (int)obj;
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x00047777 File Offset: 0x00045977
		public bool Equals(int obj)
		{
			return this == obj;
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x0004777E File Offset: 0x0004597E
		public override int GetHashCode()
		{
			return this;
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x00047782 File Offset: 0x00045982
		[SecuritySafeCritical]
		public override string ToString()
		{
			return Number.FormatInt32(this, null, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x00047791 File Offset: 0x00045991
		[SecuritySafeCritical]
		public string ToString(string format)
		{
			return Number.FormatInt32(this, format, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x000477A0 File Offset: 0x000459A0
		[SecuritySafeCritical]
		public string ToString(IFormatProvider provider)
		{
			return Number.FormatInt32(this, null, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x000477B0 File Offset: 0x000459B0
		[SecuritySafeCritical]
		public string ToString(string format, IFormatProvider provider)
		{
			return Number.FormatInt32(this, format, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x000477C0 File Offset: 0x000459C0
		public static int Parse(string s)
		{
			return Number.ParseInt32(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x000477CE File Offset: 0x000459CE
		public static int Parse(string s, NumberStyles style)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return Number.ParseInt32(s, style, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x000477E2 File Offset: 0x000459E2
		public static int Parse(string s, IFormatProvider provider)
		{
			return Number.ParseInt32(s, NumberStyles.Integer, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x000477F1 File Offset: 0x000459F1
		public static int Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return Number.ParseInt32(s, style, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x00047806 File Offset: 0x00045A06
		public static bool TryParse(string s, out int result)
		{
			return Number.TryParseInt32(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo, out result);
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x00047815 File Offset: 0x00045A15
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out int result)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return Number.TryParseInt32(s, style, NumberFormatInfo.GetInstance(provider), out result);
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0004782B File Offset: 0x00045A2B
		public TypeCode GetTypeCode()
		{
			return TypeCode.Int32;
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0004782F File Offset: 0x00045A2F
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return Convert.ToBoolean(this);
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x00047838 File Offset: 0x00045A38
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return Convert.ToChar(this);
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x00047841 File Offset: 0x00045A41
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return Convert.ToSByte(this);
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x0004784A File Offset: 0x00045A4A
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return Convert.ToByte(this);
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x00047853 File Offset: 0x00045A53
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return Convert.ToInt16(this);
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x0004785C File Offset: 0x00045A5C
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return Convert.ToUInt16(this);
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x0004777E File Offset: 0x0004597E
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return this;
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x00047865 File Offset: 0x00045A65
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return Convert.ToUInt32(this);
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x0004786E File Offset: 0x00045A6E
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return Convert.ToInt64(this);
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x00047877 File Offset: 0x00045A77
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return Convert.ToUInt64(this);
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x00047880 File Offset: 0x00045A80
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return Convert.ToSingle(this);
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x00047889 File Offset: 0x00045A89
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return Convert.ToDouble(this);
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x00047892 File Offset: 0x00045A92
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return Convert.ToDecimal(this);
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x0004789B File Offset: 0x00045A9B
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "Int32", "DateTime" }));
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x000478C2 File Offset: 0x00045AC2
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return Convert.DefaultToType(this, type, provider);
		}

		// Token: 0x04000A2B RID: 2603
		internal int m_value;

		// Token: 0x04000A2C RID: 2604
		public const int MaxValue = 2147483647;

		// Token: 0x04000A2D RID: 2605
		public const int MinValue = -2147483648;
	}
}
