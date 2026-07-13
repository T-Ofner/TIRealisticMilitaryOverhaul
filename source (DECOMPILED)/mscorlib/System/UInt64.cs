using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;

namespace System
{
	// Token: 0x020001E5 RID: 485
	[ComVisible(true)]
	[CLSCompliant(false)]
	[Serializable]
	public struct UInt64 : IComparable, IFormattable, IConvertible, IComparable<ulong>, IEquatable<ulong>
	{
		// Token: 0x0600164E RID: 5710 RVA: 0x0005912C File Offset: 0x0005732C
		public int CompareTo(object value)
		{
			if (value == null)
			{
				return 1;
			}
			if (!(value is ulong))
			{
				throw new ArgumentException(Environment.GetResourceString("Object must be of type UInt64."));
			}
			ulong num = (ulong)value;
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

		// Token: 0x0600164F RID: 5711 RVA: 0x0005916C File Offset: 0x0005736C
		public int CompareTo(ulong value)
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

		// Token: 0x06001650 RID: 5712 RVA: 0x0005917D File Offset: 0x0005737D
		public override bool Equals(object obj)
		{
			return obj is ulong && this == (ulong)obj;
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x0004793B File Offset: 0x00045B3B
		public bool Equals(ulong obj)
		{
			return this == obj;
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00059193 File Offset: 0x00057393
		public override int GetHashCode()
		{
			return (int)this ^ (int)(this >> 32);
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x0005919F File Offset: 0x0005739F
		[SecuritySafeCritical]
		public override string ToString()
		{
			return Number.FormatUInt64(this, null, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x000591AE File Offset: 0x000573AE
		[SecuritySafeCritical]
		public string ToString(IFormatProvider provider)
		{
			return Number.FormatUInt64(this, null, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x000591BE File Offset: 0x000573BE
		[SecuritySafeCritical]
		public string ToString(string format)
		{
			return Number.FormatUInt64(this, format, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x000591CD File Offset: 0x000573CD
		[SecuritySafeCritical]
		public string ToString(string format, IFormatProvider provider)
		{
			return Number.FormatUInt64(this, format, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x000591DD File Offset: 0x000573DD
		[CLSCompliant(false)]
		public static ulong Parse(string s)
		{
			return Number.ParseUInt64(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x000591EB File Offset: 0x000573EB
		[CLSCompliant(false)]
		public static ulong Parse(string s, NumberStyles style)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return Number.ParseUInt64(s, style, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x000591FF File Offset: 0x000573FF
		[CLSCompliant(false)]
		public static ulong Parse(string s, IFormatProvider provider)
		{
			return Number.ParseUInt64(s, NumberStyles.Integer, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x0005920E File Offset: 0x0005740E
		[CLSCompliant(false)]
		public static ulong Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return Number.ParseUInt64(s, style, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x00059223 File Offset: 0x00057423
		[CLSCompliant(false)]
		public static bool TryParse(string s, out ulong result)
		{
			return Number.TryParseUInt64(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo, out result);
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x00059232 File Offset: 0x00057432
		[CLSCompliant(false)]
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out ulong result)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return Number.TryParseUInt64(s, style, NumberFormatInfo.GetInstance(provider), out result);
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x00059248 File Offset: 0x00057448
		public TypeCode GetTypeCode()
		{
			return TypeCode.UInt64;
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x0005924C File Offset: 0x0005744C
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return Convert.ToBoolean(this);
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x00059255 File Offset: 0x00057455
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return Convert.ToChar(this);
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x0005925E File Offset: 0x0005745E
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return Convert.ToSByte(this);
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x00059267 File Offset: 0x00057467
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return Convert.ToByte(this);
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x00059270 File Offset: 0x00057470
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return Convert.ToInt16(this);
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x00059279 File Offset: 0x00057479
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return Convert.ToUInt16(this);
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x00059282 File Offset: 0x00057482
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return Convert.ToInt32(this);
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x0005928B File Offset: 0x0005748B
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return Convert.ToUInt32(this);
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x00059294 File Offset: 0x00057494
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return Convert.ToInt64(this);
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x00047A43 File Offset: 0x00045C43
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return this;
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x0005929D File Offset: 0x0005749D
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return Convert.ToSingle(this);
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x000592A6 File Offset: 0x000574A6
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return Convert.ToDouble(this);
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x000592AF File Offset: 0x000574AF
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return Convert.ToDecimal(this);
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x000592B8 File Offset: 0x000574B8
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "UInt64", "DateTime" }));
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x000592DF File Offset: 0x000574DF
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return Convert.DefaultToType(this, type, provider);
		}

		// Token: 0x04000BC0 RID: 3008
		private ulong m_value;

		// Token: 0x04000BC1 RID: 3009
		public const ulong MaxValue = 18446744073709551615UL;

		// Token: 0x04000BC2 RID: 3010
		public const ulong MinValue = 0UL;
	}
}
