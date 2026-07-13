using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;

namespace System
{
	// Token: 0x020001BD RID: 445
	[CLSCompliant(false)]
	[ComVisible(true)]
	[Serializable]
	public struct SByte : IComparable, IFormattable, IConvertible, IComparable<sbyte>, IEquatable<sbyte>
	{
		// Token: 0x060012D9 RID: 4825 RVA: 0x0004D45B File Offset: 0x0004B65B
		public int CompareTo(object obj)
		{
			if (obj == null)
			{
				return 1;
			}
			if (!(obj is sbyte))
			{
				throw new ArgumentException(Environment.GetResourceString("Object must be of type SByte."));
			}
			return (int)(this - (sbyte)obj);
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x0004D483 File Offset: 0x0004B683
		public int CompareTo(sbyte value)
		{
			return (int)(this - value);
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x0004D489 File Offset: 0x0004B689
		public override bool Equals(object obj)
		{
			return obj is sbyte && this == (sbyte)obj;
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x0004D49F File Offset: 0x0004B69F
		public bool Equals(sbyte obj)
		{
			return this == obj;
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x0004D4A6 File Offset: 0x0004B6A6
		public override int GetHashCode()
		{
			return (int)this ^ ((int)this << 8);
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x0004D4AF File Offset: 0x0004B6AF
		[SecuritySafeCritical]
		public override string ToString()
		{
			return Number.FormatInt32((int)this, null, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x0004D4BE File Offset: 0x0004B6BE
		[SecuritySafeCritical]
		public string ToString(IFormatProvider provider)
		{
			return Number.FormatInt32((int)this, null, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x0004D4CE File Offset: 0x0004B6CE
		public string ToString(string format)
		{
			return this.ToString(format, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x0004D4DC File Offset: 0x0004B6DC
		public string ToString(string format, IFormatProvider provider)
		{
			return this.ToString(format, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x0004D4EC File Offset: 0x0004B6EC
		[SecuritySafeCritical]
		private string ToString(string format, NumberFormatInfo info)
		{
			if (this < 0 && format != null && format.Length > 0 && (format[0] == 'X' || format[0] == 'x'))
			{
				return Number.FormatUInt32((uint)this & 255U, format, info);
			}
			return Number.FormatInt32((int)this, format, info);
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x0004D539 File Offset: 0x0004B739
		[CLSCompliant(false)]
		public static sbyte Parse(string s)
		{
			return sbyte.Parse(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x0004D547 File Offset: 0x0004B747
		[CLSCompliant(false)]
		public static sbyte Parse(string s, NumberStyles style)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return sbyte.Parse(s, style, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x0004D55B File Offset: 0x0004B75B
		[CLSCompliant(false)]
		public static sbyte Parse(string s, IFormatProvider provider)
		{
			return sbyte.Parse(s, NumberStyles.Integer, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x0004D56A File Offset: 0x0004B76A
		[CLSCompliant(false)]
		public static sbyte Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return sbyte.Parse(s, style, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x0004D580 File Offset: 0x0004B780
		private static sbyte Parse(string s, NumberStyles style, NumberFormatInfo info)
		{
			int num = 0;
			try
			{
				num = Number.ParseInt32(s, style, info);
			}
			catch (OverflowException ex)
			{
				throw new OverflowException(Environment.GetResourceString("Value was either too large or too small for a signed byte."), ex);
			}
			if ((style & NumberStyles.AllowHexSpecifier) != NumberStyles.None)
			{
				if (num < 0 || num > 255)
				{
					throw new OverflowException(Environment.GetResourceString("Value was either too large or too small for a signed byte."));
				}
				return (sbyte)num;
			}
			else
			{
				if (num < -128 || num > 127)
				{
					throw new OverflowException(Environment.GetResourceString("Value was either too large or too small for a signed byte."));
				}
				return (sbyte)num;
			}
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0004D600 File Offset: 0x0004B800
		[CLSCompliant(false)]
		public static bool TryParse(string s, out sbyte result)
		{
			return sbyte.TryParse(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo, out result);
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x0004D60F File Offset: 0x0004B80F
		[CLSCompliant(false)]
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out sbyte result)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return sbyte.TryParse(s, style, NumberFormatInfo.GetInstance(provider), out result);
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x0004D628 File Offset: 0x0004B828
		private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out sbyte result)
		{
			result = 0;
			int num;
			if (!Number.TryParseInt32(s, style, info, out num))
			{
				return false;
			}
			if ((style & NumberStyles.AllowHexSpecifier) != NumberStyles.None)
			{
				if (num < 0 || num > 255)
				{
					return false;
				}
				result = (sbyte)num;
				return true;
			}
			else
			{
				if (num < -128 || num > 127)
				{
					return false;
				}
				result = (sbyte)num;
				return true;
			}
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x000293E5 File Offset: 0x000275E5
		public TypeCode GetTypeCode()
		{
			return TypeCode.SByte;
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x0004D674 File Offset: 0x0004B874
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return Convert.ToBoolean(this);
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0004D67D File Offset: 0x0004B87D
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return Convert.ToChar(this);
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x0004D686 File Offset: 0x0004B886
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return this;
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0004D68A File Offset: 0x0004B88A
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return Convert.ToByte(this);
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x0004D693 File Offset: 0x0004B893
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return Convert.ToInt16(this);
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0004D69C File Offset: 0x0004B89C
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return Convert.ToUInt16(this);
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x0004D686 File Offset: 0x0004B886
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return (int)this;
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x0004D6A5 File Offset: 0x0004B8A5
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return Convert.ToUInt32(this);
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x0004D6AE File Offset: 0x0004B8AE
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return Convert.ToInt64(this);
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0004D6B7 File Offset: 0x0004B8B7
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return Convert.ToUInt64(this);
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x0004D6C0 File Offset: 0x0004B8C0
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return Convert.ToSingle(this);
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x0004D6C9 File Offset: 0x0004B8C9
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return Convert.ToDouble(this);
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x0004D6D2 File Offset: 0x0004B8D2
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return Convert.ToDecimal(this);
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x0004D6DB File Offset: 0x0004B8DB
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "SByte", "DateTime" }));
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x0004D702 File Offset: 0x0004B902
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return Convert.DefaultToType(this, type, provider);
		}

		// Token: 0x04000ACC RID: 2764
		private sbyte m_value;

		// Token: 0x04000ACD RID: 2765
		public const sbyte MaxValue = 127;

		// Token: 0x04000ACE RID: 2766
		public const sbyte MinValue = -128;
	}
}
