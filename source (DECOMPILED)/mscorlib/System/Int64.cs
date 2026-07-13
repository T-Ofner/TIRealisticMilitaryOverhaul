using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;

namespace System
{
	// Token: 0x02000191 RID: 401
	[ComVisible(true)]
	[Serializable]
	public struct Int64 : IComparable, IFormattable, IConvertible, IComparable<long>, IEquatable<long>
	{
		// Token: 0x060010F5 RID: 4341 RVA: 0x000478D4 File Offset: 0x00045AD4
		public int CompareTo(object value)
		{
			if (value == null)
			{
				return 1;
			}
			if (!(value is long))
			{
				throw new ArgumentException(Environment.GetResourceString("Object must be of type Int64."));
			}
			long num = (long)value;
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

		// Token: 0x060010F6 RID: 4342 RVA: 0x00047914 File Offset: 0x00045B14
		public int CompareTo(long value)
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

		// Token: 0x060010F7 RID: 4343 RVA: 0x00047925 File Offset: 0x00045B25
		public override bool Equals(object obj)
		{
			return obj is long && this == (long)obj;
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x0004793B File Offset: 0x00045B3B
		public bool Equals(long obj)
		{
			return this == obj;
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x00047942 File Offset: 0x00045B42
		public override int GetHashCode()
		{
			return (int)this ^ (int)(this >> 32);
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x0004794E File Offset: 0x00045B4E
		[SecuritySafeCritical]
		public override string ToString()
		{
			return Number.FormatInt64(this, null, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x0004795D File Offset: 0x00045B5D
		[SecuritySafeCritical]
		public string ToString(IFormatProvider provider)
		{
			return Number.FormatInt64(this, null, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x0004796D File Offset: 0x00045B6D
		[SecuritySafeCritical]
		public string ToString(string format)
		{
			return Number.FormatInt64(this, format, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x0004797C File Offset: 0x00045B7C
		[SecuritySafeCritical]
		public string ToString(string format, IFormatProvider provider)
		{
			return Number.FormatInt64(this, format, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x0004798C File Offset: 0x00045B8C
		public static long Parse(string s)
		{
			return Number.ParseInt64(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x0004799A File Offset: 0x00045B9A
		public static long Parse(string s, NumberStyles style)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return Number.ParseInt64(s, style, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x000479AE File Offset: 0x00045BAE
		public static long Parse(string s, IFormatProvider provider)
		{
			return Number.ParseInt64(s, NumberStyles.Integer, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x000479BD File Offset: 0x00045BBD
		public static long Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return Number.ParseInt64(s, style, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x000479D2 File Offset: 0x00045BD2
		public static bool TryParse(string s, out long result)
		{
			return Number.TryParseInt64(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo, out result);
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x000479E1 File Offset: 0x00045BE1
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out long result)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return Number.TryParseInt64(s, style, NumberFormatInfo.GetInstance(provider), out result);
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x000479F7 File Offset: 0x00045BF7
		public TypeCode GetTypeCode()
		{
			return TypeCode.Int64;
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x000479FB File Offset: 0x00045BFB
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return Convert.ToBoolean(this);
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x00047A04 File Offset: 0x00045C04
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return Convert.ToChar(this);
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x00047A0D File Offset: 0x00045C0D
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return Convert.ToSByte(this);
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x00047A16 File Offset: 0x00045C16
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return Convert.ToByte(this);
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x00047A1F File Offset: 0x00045C1F
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return Convert.ToInt16(this);
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x00047A28 File Offset: 0x00045C28
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return Convert.ToUInt16(this);
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x00047A31 File Offset: 0x00045C31
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return Convert.ToInt32(this);
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x00047A3A File Offset: 0x00045C3A
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return Convert.ToUInt32(this);
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x00047A43 File Offset: 0x00045C43
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return this;
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x00047A47 File Offset: 0x00045C47
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return Convert.ToUInt64(this);
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x00047A50 File Offset: 0x00045C50
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return Convert.ToSingle(this);
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x00047A59 File Offset: 0x00045C59
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return Convert.ToDouble(this);
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x00047A62 File Offset: 0x00045C62
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return Convert.ToDecimal(this);
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x00047A6B File Offset: 0x00045C6B
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "Int64", "DateTime" }));
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x00047A92 File Offset: 0x00045C92
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return Convert.DefaultToType(this, type, provider);
		}

		// Token: 0x04000A2E RID: 2606
		internal long m_value;

		// Token: 0x04000A2F RID: 2607
		public const long MaxValue = 9223372036854775807L;

		// Token: 0x04000A30 RID: 2608
		public const long MinValue = -9223372036854775808L;
	}
}
