using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;

namespace System
{
	// Token: 0x020001E3 RID: 483
	[ComVisible(true)]
	[CLSCompliant(false)]
	[Serializable]
	public struct UInt16 : IComparable, IFormattable, IConvertible, IComparable<ushort>, IEquatable<ushort>
	{
		// Token: 0x0600160E RID: 5646 RVA: 0x00058D4F File Offset: 0x00056F4F
		public int CompareTo(object value)
		{
			if (value == null)
			{
				return 1;
			}
			if (value is ushort)
			{
				return (int)(this - (ushort)value);
			}
			throw new ArgumentException(Environment.GetResourceString("Object must be of type UInt16."));
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x00034D37 File Offset: 0x00032F37
		public int CompareTo(ushort value)
		{
			return (int)(this - value);
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x00058D77 File Offset: 0x00056F77
		public override bool Equals(object obj)
		{
			return obj is ushort && this == (ushort)obj;
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x00034D08 File Offset: 0x00032F08
		public bool Equals(ushort obj)
		{
			return this == obj;
		}

		// Token: 0x06001612 RID: 5650 RVA: 0x00034F9D File Offset: 0x0003319D
		public override int GetHashCode()
		{
			return (int)this;
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x00058D8D File Offset: 0x00056F8D
		[SecuritySafeCritical]
		public override string ToString()
		{
			return Number.FormatUInt32((uint)this, null, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x00058D9C File Offset: 0x00056F9C
		[SecuritySafeCritical]
		public string ToString(IFormatProvider provider)
		{
			return Number.FormatUInt32((uint)this, null, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x00058DAC File Offset: 0x00056FAC
		[SecuritySafeCritical]
		public string ToString(string format)
		{
			return Number.FormatUInt32((uint)this, format, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x00058DBB File Offset: 0x00056FBB
		[SecuritySafeCritical]
		public string ToString(string format, IFormatProvider provider)
		{
			return Number.FormatUInt32((uint)this, format, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x00058DCB File Offset: 0x00056FCB
		[CLSCompliant(false)]
		public static ushort Parse(string s)
		{
			return ushort.Parse(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x00058DD9 File Offset: 0x00056FD9
		[CLSCompliant(false)]
		public static ushort Parse(string s, NumberStyles style)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return ushort.Parse(s, style, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x00058DED File Offset: 0x00056FED
		[CLSCompliant(false)]
		public static ushort Parse(string s, IFormatProvider provider)
		{
			return ushort.Parse(s, NumberStyles.Integer, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x00058DFC File Offset: 0x00056FFC
		[CLSCompliant(false)]
		public static ushort Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return ushort.Parse(s, style, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x00058E14 File Offset: 0x00057014
		private static ushort Parse(string s, NumberStyles style, NumberFormatInfo info)
		{
			uint num = 0U;
			try
			{
				num = Number.ParseUInt32(s, style, info);
			}
			catch (OverflowException ex)
			{
				throw new OverflowException(Environment.GetResourceString("Value was either too large or too small for a UInt16."), ex);
			}
			if (num > 65535U)
			{
				throw new OverflowException(Environment.GetResourceString("Value was either too large or too small for a UInt16."));
			}
			return (ushort)num;
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x00058E6C File Offset: 0x0005706C
		[CLSCompliant(false)]
		public static bool TryParse(string s, out ushort result)
		{
			return ushort.TryParse(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo, out result);
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x00058E7B File Offset: 0x0005707B
		[CLSCompliant(false)]
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out ushort result)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return ushort.TryParse(s, style, NumberFormatInfo.GetInstance(provider), out result);
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x00058E94 File Offset: 0x00057094
		private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out ushort result)
		{
			result = 0;
			uint num;
			if (!Number.TryParseUInt32(s, style, info, out num))
			{
				return false;
			}
			if (num > 65535U)
			{
				return false;
			}
			result = (ushort)num;
			return true;
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x00058EC1 File Offset: 0x000570C1
		public TypeCode GetTypeCode()
		{
			return TypeCode.UInt16;
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x00058EC4 File Offset: 0x000570C4
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return Convert.ToBoolean(this);
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x00058ECD File Offset: 0x000570CD
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return Convert.ToChar(this);
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x00058ED6 File Offset: 0x000570D6
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return Convert.ToSByte(this);
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x00058EDF File Offset: 0x000570DF
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return Convert.ToByte(this);
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x00058EE8 File Offset: 0x000570E8
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return Convert.ToInt16(this);
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x00034F9D File Offset: 0x0003319D
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return this;
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x00058EF1 File Offset: 0x000570F1
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return Convert.ToInt32(this);
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x00058EFA File Offset: 0x000570FA
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return Convert.ToUInt32(this);
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x00058F03 File Offset: 0x00057103
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return Convert.ToInt64(this);
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x00058F0C File Offset: 0x0005710C
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return Convert.ToUInt64(this);
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x00058F15 File Offset: 0x00057115
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return Convert.ToSingle(this);
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x00058F1E File Offset: 0x0005711E
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return Convert.ToDouble(this);
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x00058F27 File Offset: 0x00057127
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return Convert.ToDecimal(this);
		}

		// Token: 0x0600162D RID: 5677 RVA: 0x00058F30 File Offset: 0x00057130
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "UInt16", "DateTime" }));
		}

		// Token: 0x0600162E RID: 5678 RVA: 0x00058F57 File Offset: 0x00057157
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return Convert.DefaultToType(this, type, provider);
		}

		// Token: 0x04000BBA RID: 3002
		private ushort m_value;

		// Token: 0x04000BBB RID: 3003
		public const ushort MaxValue = 65535;

		// Token: 0x04000BBC RID: 3004
		public const ushort MinValue = 0;
	}
}
