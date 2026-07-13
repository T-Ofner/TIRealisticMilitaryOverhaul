using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;

namespace System
{
	// Token: 0x0200018F RID: 399
	[ComVisible(true)]
	[Serializable]
	public struct Int16 : IComparable, IFormattable, IConvertible, IComparable<short>, IEquatable<short>
	{
		// Token: 0x060010B4 RID: 4276 RVA: 0x0004743B File Offset: 0x0004563B
		public int CompareTo(object value)
		{
			if (value == null)
			{
				return 1;
			}
			if (value is short)
			{
				return (int)(this - (short)value);
			}
			throw new ArgumentException(Environment.GetResourceString("Object must be of type Int16."));
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x00047463 File Offset: 0x00045663
		public int CompareTo(short value)
		{
			return (int)(this - value);
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x00047469 File Offset: 0x00045669
		public override bool Equals(object obj)
		{
			return obj is short && this == (short)obj;
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x0004747F File Offset: 0x0004567F
		public bool Equals(short obj)
		{
			return this == obj;
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x00047486 File Offset: 0x00045686
		public override int GetHashCode()
		{
			return (int)((ushort)this) | ((int)this << 16);
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x00047491 File Offset: 0x00045691
		[SecuritySafeCritical]
		public override string ToString()
		{
			return Number.FormatInt32((int)this, null, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x000474A0 File Offset: 0x000456A0
		[SecuritySafeCritical]
		public string ToString(IFormatProvider provider)
		{
			return Number.FormatInt32((int)this, null, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x000474B0 File Offset: 0x000456B0
		public string ToString(string format)
		{
			return this.ToString(format, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x000474BE File Offset: 0x000456BE
		public string ToString(string format, IFormatProvider provider)
		{
			return this.ToString(format, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x000474D0 File Offset: 0x000456D0
		[SecuritySafeCritical]
		private string ToString(string format, NumberFormatInfo info)
		{
			if (this < 0 && format != null && format.Length > 0 && (format[0] == 'X' || format[0] == 'x'))
			{
				return Number.FormatUInt32((uint)this & 65535U, format, info);
			}
			return Number.FormatInt32((int)this, format, info);
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x0004751D File Offset: 0x0004571D
		public static short Parse(string s)
		{
			return short.Parse(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0004752B File Offset: 0x0004572B
		public static short Parse(string s, NumberStyles style)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return short.Parse(s, style, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x0004753F File Offset: 0x0004573F
		public static short Parse(string s, IFormatProvider provider)
		{
			return short.Parse(s, NumberStyles.Integer, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x0004754E File Offset: 0x0004574E
		public static short Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return short.Parse(s, style, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x00047564 File Offset: 0x00045764
		private static short Parse(string s, NumberStyles style, NumberFormatInfo info)
		{
			int num = 0;
			try
			{
				num = Number.ParseInt32(s, style, info);
			}
			catch (OverflowException ex)
			{
				throw new OverflowException(Environment.GetResourceString("Value was either too large or too small for an Int16."), ex);
			}
			if ((style & NumberStyles.AllowHexSpecifier) != NumberStyles.None)
			{
				if (num < 0 || num > 65535)
				{
					throw new OverflowException(Environment.GetResourceString("Value was either too large or too small for an Int16."));
				}
				return (short)num;
			}
			else
			{
				if (num < -32768 || num > 32767)
				{
					throw new OverflowException(Environment.GetResourceString("Value was either too large or too small for an Int16."));
				}
				return (short)num;
			}
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x000475EC File Offset: 0x000457EC
		public static bool TryParse(string s, out short result)
		{
			return short.TryParse(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo, out result);
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x000475FB File Offset: 0x000457FB
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out short result)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return short.TryParse(s, style, NumberFormatInfo.GetInstance(provider), out result);
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x00047614 File Offset: 0x00045814
		private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out short result)
		{
			result = 0;
			int num;
			if (!Number.TryParseInt32(s, style, info, out num))
			{
				return false;
			}
			if ((style & NumberStyles.AllowHexSpecifier) != NumberStyles.None)
			{
				if (num < 0 || num > 65535)
				{
					return false;
				}
				result = (short)num;
				return true;
			}
			else
			{
				if (num < -32768 || num > 32767)
				{
					return false;
				}
				result = (short)num;
				return true;
			}
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x0002A81F File Offset: 0x00028A1F
		public TypeCode GetTypeCode()
		{
			return TypeCode.Int16;
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x00047666 File Offset: 0x00045866
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return Convert.ToBoolean(this);
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x0004766F File Offset: 0x0004586F
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return Convert.ToChar(this);
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x00047678 File Offset: 0x00045878
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return Convert.ToSByte(this);
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x00047681 File Offset: 0x00045881
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return Convert.ToByte(this);
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x0004768A File Offset: 0x0004588A
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return this;
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x0004768E File Offset: 0x0004588E
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return Convert.ToUInt16(this);
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x00047697 File Offset: 0x00045897
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return Convert.ToInt32(this);
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x000476A0 File Offset: 0x000458A0
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return Convert.ToUInt32(this);
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x000476A9 File Offset: 0x000458A9
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return Convert.ToInt64(this);
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x000476B2 File Offset: 0x000458B2
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return Convert.ToUInt64(this);
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x000476BB File Offset: 0x000458BB
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return Convert.ToSingle(this);
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x000476C4 File Offset: 0x000458C4
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return Convert.ToDouble(this);
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x000476CD File Offset: 0x000458CD
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return Convert.ToDecimal(this);
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x000476D6 File Offset: 0x000458D6
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "Int16", "DateTime" }));
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x000476FD File Offset: 0x000458FD
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return Convert.DefaultToType(this, type, provider);
		}

		// Token: 0x04000A28 RID: 2600
		internal short m_value;

		// Token: 0x04000A29 RID: 2601
		public const short MaxValue = 32767;

		// Token: 0x04000A2A RID: 2602
		public const short MinValue = -32768;
	}
}
