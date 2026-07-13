using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x02000186 RID: 390
	[CLSCompliant(false)]
	[ComVisible(true)]
	public interface IConvertible
	{
		// Token: 0x06001092 RID: 4242
		TypeCode GetTypeCode();

		// Token: 0x06001093 RID: 4243
		bool ToBoolean(IFormatProvider provider);

		// Token: 0x06001094 RID: 4244
		char ToChar(IFormatProvider provider);

		// Token: 0x06001095 RID: 4245
		sbyte ToSByte(IFormatProvider provider);

		// Token: 0x06001096 RID: 4246
		byte ToByte(IFormatProvider provider);

		// Token: 0x06001097 RID: 4247
		short ToInt16(IFormatProvider provider);

		// Token: 0x06001098 RID: 4248
		ushort ToUInt16(IFormatProvider provider);

		// Token: 0x06001099 RID: 4249
		int ToInt32(IFormatProvider provider);

		// Token: 0x0600109A RID: 4250
		uint ToUInt32(IFormatProvider provider);

		// Token: 0x0600109B RID: 4251
		long ToInt64(IFormatProvider provider);

		// Token: 0x0600109C RID: 4252
		ulong ToUInt64(IFormatProvider provider);

		// Token: 0x0600109D RID: 4253
		float ToSingle(IFormatProvider provider);

		// Token: 0x0600109E RID: 4254
		double ToDouble(IFormatProvider provider);

		// Token: 0x0600109F RID: 4255
		decimal ToDecimal(IFormatProvider provider);

		// Token: 0x060010A0 RID: 4256
		DateTime ToDateTime(IFormatProvider provider);

		// Token: 0x060010A1 RID: 4257
		string ToString(IFormatProvider provider);

		// Token: 0x060010A2 RID: 4258
		object ToType(Type conversionType, IFormatProvider provider);
	}
}
