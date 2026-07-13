using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;

namespace System
{
	// Token: 0x02000135 RID: 309
	[ComVisible(true)]
	[Serializable]
	public struct Byte : IComparable, IFormattable, IConvertible, IComparable<byte>, IEquatable<byte>
	{
		// Token: 0x06000B16 RID: 2838 RVA: 0x00034A60 File Offset: 0x00032C60
		public int CompareTo(object value)
		{
			if (value == null)
			{
				return 1;
			}
			if (!(value is byte))
			{
				throw new ArgumentException(Environment.GetResourceString("Object must be of type Byte."));
			}
			return (int)(this - (byte)value);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00034A88 File Offset: 0x00032C88
		public int CompareTo(byte value)
		{
			return (int)(this - value);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x00034A8E File Offset: 0x00032C8E
		public override bool Equals(object obj)
		{
			return obj is byte && this == (byte)obj;
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0003430D File Offset: 0x0003250D
		public bool Equals(byte obj)
		{
			return this == obj;
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0003446B File Offset: 0x0003266B
		public override int GetHashCode()
		{
			return (int)this;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00034AA4 File Offset: 0x00032CA4
		public static byte Parse(string s)
		{
			return byte.Parse(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00034AB2 File Offset: 0x00032CB2
		public static byte Parse(string s, NumberStyles style)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return byte.Parse(s, style, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x00034AC6 File Offset: 0x00032CC6
		public static byte Parse(string s, IFormatProvider provider)
		{
			return byte.Parse(s, NumberStyles.Integer, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x00034AD5 File Offset: 0x00032CD5
		public static byte Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return byte.Parse(s, style, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x00034AEC File Offset: 0x00032CEC
		private static byte Parse(string s, NumberStyles style, NumberFormatInfo info)
		{
			int num = 0;
			try
			{
				num = Number.ParseInt32(s, style, info);
			}
			catch (OverflowException ex)
			{
				throw new OverflowException(Environment.GetResourceString("Value was either too large or too small for an unsigned byte."), ex);
			}
			if (num < 0 || num > 255)
			{
				throw new OverflowException(Environment.GetResourceString("Value was either too large or too small for an unsigned byte."));
			}
			return (byte)num;
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x00034B48 File Offset: 0x00032D48
		public static bool TryParse(string s, out byte result)
		{
			return byte.TryParse(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo, out result);
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x00034B57 File Offset: 0x00032D57
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out byte result)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return byte.TryParse(s, style, NumberFormatInfo.GetInstance(provider), out result);
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x00034B70 File Offset: 0x00032D70
		private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out byte result)
		{
			result = 0;
			int num;
			if (!Number.TryParseInt32(s, style, info, out num))
			{
				return false;
			}
			if (num < 0 || num > 255)
			{
				return false;
			}
			result = (byte)num;
			return true;
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x00034BA1 File Offset: 0x00032DA1
		[SecuritySafeCritical]
		public override string ToString()
		{
			return Number.FormatInt32((int)this, null, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00034BB0 File Offset: 0x00032DB0
		[SecuritySafeCritical]
		public string ToString(string format)
		{
			return Number.FormatInt32((int)this, format, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00034BBF File Offset: 0x00032DBF
		[SecuritySafeCritical]
		public string ToString(IFormatProvider provider)
		{
			return Number.FormatInt32((int)this, null, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00034BCF File Offset: 0x00032DCF
		[SecuritySafeCritical]
		public string ToString(string format, IFormatProvider provider)
		{
			return Number.FormatInt32((int)this, format, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x00029D4E File Offset: 0x00027F4E
		public TypeCode GetTypeCode()
		{
			return TypeCode.Byte;
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x00034BDF File Offset: 0x00032DDF
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return Convert.ToBoolean(this);
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x00034BE8 File Offset: 0x00032DE8
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return Convert.ToChar(this);
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x00034BF1 File Offset: 0x00032DF1
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return Convert.ToSByte(this);
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0003446B File Offset: 0x0003266B
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return this;
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00034BFA File Offset: 0x00032DFA
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return Convert.ToInt16(this);
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x00034C03 File Offset: 0x00032E03
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return Convert.ToUInt16(this);
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x00034C0C File Offset: 0x00032E0C
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return Convert.ToInt32(this);
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x00034C15 File Offset: 0x00032E15
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return Convert.ToUInt32(this);
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x00034C1E File Offset: 0x00032E1E
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return Convert.ToInt64(this);
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x00034C27 File Offset: 0x00032E27
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return Convert.ToUInt64(this);
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x00034C30 File Offset: 0x00032E30
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return Convert.ToSingle(this);
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x00034C39 File Offset: 0x00032E39
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return Convert.ToDouble(this);
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x00034C42 File Offset: 0x00032E42
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return Convert.ToDecimal(this);
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x00034C4B File Offset: 0x00032E4B
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "Byte", "DateTime" }));
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x00034C72 File Offset: 0x00032E72
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return Convert.DefaultToType(this, type, provider);
		}

		// Token: 0x040007C5 RID: 1989
		private byte m_value;

		// Token: 0x040007C6 RID: 1990
		public const byte MaxValue = 255;

		// Token: 0x040007C7 RID: 1991
		public const byte MinValue = 0;
	}
}
