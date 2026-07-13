using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x020006D2 RID: 1746
	[ComVisible(true)]
	[CLSCompliant(false)]
	public interface IFormatterConverter
	{
		// Token: 0x060049F7 RID: 18935
		object Convert(object value, Type type);

		// Token: 0x060049F8 RID: 18936
		object Convert(object value, TypeCode typeCode);

		// Token: 0x060049F9 RID: 18937
		bool ToBoolean(object value);

		// Token: 0x060049FA RID: 18938
		char ToChar(object value);

		// Token: 0x060049FB RID: 18939
		sbyte ToSByte(object value);

		// Token: 0x060049FC RID: 18940
		byte ToByte(object value);

		// Token: 0x060049FD RID: 18941
		short ToInt16(object value);

		// Token: 0x060049FE RID: 18942
		ushort ToUInt16(object value);

		// Token: 0x060049FF RID: 18943
		int ToInt32(object value);

		// Token: 0x06004A00 RID: 18944
		uint ToUInt32(object value);

		// Token: 0x06004A01 RID: 18945
		long ToInt64(object value);

		// Token: 0x06004A02 RID: 18946
		ulong ToUInt64(object value);

		// Token: 0x06004A03 RID: 18947
		float ToSingle(object value);

		// Token: 0x06004A04 RID: 18948
		double ToDouble(object value);

		// Token: 0x06004A05 RID: 18949
		decimal ToDecimal(object value);

		// Token: 0x06004A06 RID: 18950
		DateTime ToDateTime(object value);

		// Token: 0x06004A07 RID: 18951
		string ToString(object value);
	}
}
