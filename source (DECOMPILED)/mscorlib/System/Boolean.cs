using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x02000133 RID: 307
	[ComVisible(true)]
	[Serializable]
	public struct Boolean : IComparable, IConvertible, IComparable<bool>, IEquatable<bool>
	{
		// Token: 0x06000AE9 RID: 2793 RVA: 0x000342DD File Offset: 0x000324DD
		public override int GetHashCode()
		{
			if (!this)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x000342E6 File Offset: 0x000324E6
		public override string ToString()
		{
			if (!this)
			{
				return "False";
			}
			return "True";
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x000342E6 File Offset: 0x000324E6
		public string ToString(IFormatProvider provider)
		{
			if (!this)
			{
				return "False";
			}
			return "True";
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x000342F7 File Offset: 0x000324F7
		public override bool Equals(object obj)
		{
			return obj is bool && this == (bool)obj;
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0003430D File Offset: 0x0003250D
		public bool Equals(bool obj)
		{
			return this == obj;
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00034314 File Offset: 0x00032514
		public int CompareTo(object obj)
		{
			if (obj == null)
			{
				return 1;
			}
			if (!(obj is bool))
			{
				throw new ArgumentException(Environment.GetResourceString("Object must be of type Boolean."));
			}
			if (this == (bool)obj)
			{
				return 0;
			}
			if (!this)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00034346 File Offset: 0x00032546
		public int CompareTo(bool value)
		{
			if (this == value)
			{
				return 0;
			}
			if (!this)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x00034358 File Offset: 0x00032558
		public static bool Parse(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			bool flag = false;
			if (!bool.TryParse(value, out flag))
			{
				throw new FormatException(Environment.GetResourceString("String was not recognized as a valid Boolean."));
			}
			return flag;
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x00034390 File Offset: 0x00032590
		public static bool TryParse(string value, out bool result)
		{
			result = false;
			if (value == null)
			{
				return false;
			}
			if ("True".Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				result = true;
				return true;
			}
			if ("False".Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				result = false;
				return true;
			}
			value = bool.TrimWhiteSpaceAndNull(value);
			if ("True".Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				result = true;
				return true;
			}
			if ("False".Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				result = false;
				return true;
			}
			return false;
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x000343FC File Offset: 0x000325FC
		private static string TrimWhiteSpaceAndNull(string value)
		{
			int i = 0;
			int num = value.Length - 1;
			char c = '\0';
			while (i < value.Length)
			{
				if (!char.IsWhiteSpace(value[i]) && value[i] != c)
				{
					IL_0052:
					while (num >= i && (char.IsWhiteSpace(value[num]) || value[num] == c))
					{
						num--;
					}
					return value.Substring(i, num - i + 1);
				}
				i++;
			}
			goto IL_0052;
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00028538 File Offset: 0x00026738
		public TypeCode GetTypeCode()
		{
			return TypeCode.Boolean;
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x0003446B File Offset: 0x0003266B
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return this;
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x0003446F File Offset: 0x0003266F
		char IConvertible.ToChar(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "Boolean", "Char" }));
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00034496 File Offset: 0x00032696
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return Convert.ToSByte(this);
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0003449F File Offset: 0x0003269F
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return Convert.ToByte(this);
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x000344A8 File Offset: 0x000326A8
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return Convert.ToInt16(this);
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x000344B1 File Offset: 0x000326B1
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return Convert.ToUInt16(this);
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x000344BA File Offset: 0x000326BA
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return Convert.ToInt32(this);
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x000344C3 File Offset: 0x000326C3
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return Convert.ToUInt32(this);
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x000344CC File Offset: 0x000326CC
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return Convert.ToInt64(this);
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x000344D5 File Offset: 0x000326D5
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return Convert.ToUInt64(this);
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x000344DE File Offset: 0x000326DE
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return Convert.ToSingle(this);
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x000344E7 File Offset: 0x000326E7
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return Convert.ToDouble(this);
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x000344F0 File Offset: 0x000326F0
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return Convert.ToDecimal(this);
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x000344F9 File Offset: 0x000326F9
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "Boolean", "DateTime" }));
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00034520 File Offset: 0x00032720
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return Convert.DefaultToType(this, type, provider);
		}

		// Token: 0x040007BE RID: 1982
		private bool m_value;

		// Token: 0x040007BF RID: 1983
		internal const int True = 1;

		// Token: 0x040007C0 RID: 1984
		internal const int False = 0;

		// Token: 0x040007C1 RID: 1985
		internal const string TrueLiteral = "True";

		// Token: 0x040007C2 RID: 1986
		internal const string FalseLiteral = "False";

		// Token: 0x040007C3 RID: 1987
		public static readonly string TrueString = "True";

		// Token: 0x040007C4 RID: 1988
		public static readonly string FalseString = "False";
	}
}
