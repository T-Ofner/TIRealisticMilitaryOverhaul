using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;

namespace System
{
	// Token: 0x020001E4 RID: 484
	[CLSCompliant(false)]
	[ComVisible(true)]
	[Serializable]
	public struct UInt32 : IComparable, IFormattable, IConvertible, IComparable<uint>, IEquatable<uint>
	{
		// Token: 0x0600162F RID: 5679 RVA: 0x00058F68 File Offset: 0x00057168
		public int CompareTo(object value)
		{
			if (value == null)
			{
				return 1;
			}
			if (!(value is uint))
			{
				throw new ArgumentException(Environment.GetResourceString("Object must be of type UInt32."));
			}
			uint num = (uint)value;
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

		// Token: 0x06001630 RID: 5680 RVA: 0x00058FA8 File Offset: 0x000571A8
		public int CompareTo(uint value)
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

		// Token: 0x06001631 RID: 5681 RVA: 0x00058FB9 File Offset: 0x000571B9
		public override bool Equals(object obj)
		{
			return obj is uint && this == (uint)obj;
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x00058FCF File Offset: 0x000571CF
		public bool Equals(uint obj)
		{
			return this == obj;
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x00058FD6 File Offset: 0x000571D6
		public override int GetHashCode()
		{
			return (int)this;
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x00058FDA File Offset: 0x000571DA
		[SecuritySafeCritical]
		public override string ToString()
		{
			return Number.FormatUInt32(this, null, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06001635 RID: 5685 RVA: 0x00058FE9 File Offset: 0x000571E9
		[SecuritySafeCritical]
		public string ToString(IFormatProvider provider)
		{
			return Number.FormatUInt32(this, null, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06001636 RID: 5686 RVA: 0x00058FF9 File Offset: 0x000571F9
		[SecuritySafeCritical]
		public string ToString(string format)
		{
			return Number.FormatUInt32(this, format, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x00059008 File Offset: 0x00057208
		[SecuritySafeCritical]
		public string ToString(string format, IFormatProvider provider)
		{
			return Number.FormatUInt32(this, format, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06001638 RID: 5688 RVA: 0x00059018 File Offset: 0x00057218
		[CLSCompliant(false)]
		public static uint Parse(string s)
		{
			return Number.ParseUInt32(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x00059026 File Offset: 0x00057226
		[CLSCompliant(false)]
		public static uint Parse(string s, NumberStyles style)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return Number.ParseUInt32(s, style, NumberFormatInfo.CurrentInfo);
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x0005903A File Offset: 0x0005723A
		[CLSCompliant(false)]
		public static uint Parse(string s, IFormatProvider provider)
		{
			return Number.ParseUInt32(s, NumberStyles.Integer, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x00059049 File Offset: 0x00057249
		[CLSCompliant(false)]
		public static uint Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return Number.ParseUInt32(s, style, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x0005905E File Offset: 0x0005725E
		[CLSCompliant(false)]
		public static bool TryParse(string s, out uint result)
		{
			return Number.TryParseUInt32(s, NumberStyles.Integer, NumberFormatInfo.CurrentInfo, out result);
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x0005906D File Offset: 0x0005726D
		[CLSCompliant(false)]
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out uint result)
		{
			NumberFormatInfo.ValidateParseStyleInteger(style);
			return Number.TryParseUInt32(s, style, NumberFormatInfo.GetInstance(provider), out result);
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x00059083 File Offset: 0x00057283
		public TypeCode GetTypeCode()
		{
			return TypeCode.UInt32;
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x00059087 File Offset: 0x00057287
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return Convert.ToBoolean(this);
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x00059090 File Offset: 0x00057290
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return Convert.ToChar(this);
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x00059099 File Offset: 0x00057299
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return Convert.ToSByte(this);
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x000590A2 File Offset: 0x000572A2
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return Convert.ToByte(this);
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x000590AB File Offset: 0x000572AB
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return Convert.ToInt16(this);
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x000590B4 File Offset: 0x000572B4
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return Convert.ToUInt16(this);
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x000590BD File Offset: 0x000572BD
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return Convert.ToInt32(this);
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x00058FD6 File Offset: 0x000571D6
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return this;
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x000590C6 File Offset: 0x000572C6
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return Convert.ToInt64(this);
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x000590CF File Offset: 0x000572CF
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return Convert.ToUInt64(this);
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x000590D8 File Offset: 0x000572D8
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return Convert.ToSingle(this);
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x000590E1 File Offset: 0x000572E1
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return Convert.ToDouble(this);
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x000590EA File Offset: 0x000572EA
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return Convert.ToDecimal(this);
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x000590F3 File Offset: 0x000572F3
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "UInt32", "DateTime" }));
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x0005911A File Offset: 0x0005731A
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return Convert.DefaultToType(this, type, provider);
		}

		// Token: 0x04000BBD RID: 3005
		private uint m_value;

		// Token: 0x04000BBE RID: 3006
		public const uint MaxValue = 4294967295U;

		// Token: 0x04000BBF RID: 3007
		public const uint MinValue = 0U;
	}
}
