using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x0200014B RID: 331
	[ComVisible(true)]
	[Serializable]
	public sealed class DBNull : ISerializable, IConvertible
	{
		// Token: 0x06000DC2 RID: 3522 RVA: 0x00002111 File Offset: 0x00000311
		private DBNull()
		{
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0003A4F2 File Offset: 0x000386F2
		private DBNull(SerializationInfo info, StreamingContext context)
		{
			throw new NotSupportedException(Environment.GetResourceString("Only one DBNull instance may exist, and calls to DBNull deserialization methods are not allowed."));
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0003A509 File Offset: 0x00038709
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			UnitySerializationHolder.GetUnitySerializationInfo(info, 2, null, null);
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0003A514 File Offset: 0x00038714
		public override string ToString()
		{
			return string.Empty;
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x0003A514 File Offset: 0x00038714
		public string ToString(IFormatProvider provider)
		{
			return string.Empty;
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x0001EFC9 File Offset: 0x0001D1C9
		public TypeCode GetTypeCode()
		{
			return TypeCode.DBNull;
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0003A51B File Offset: 0x0003871B
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Object cannot be cast from DBNull to other types."));
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x0003A51B File Offset: 0x0003871B
		char IConvertible.ToChar(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Object cannot be cast from DBNull to other types."));
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x0003A51B File Offset: 0x0003871B
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Object cannot be cast from DBNull to other types."));
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x0003A51B File Offset: 0x0003871B
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Object cannot be cast from DBNull to other types."));
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x0003A51B File Offset: 0x0003871B
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Object cannot be cast from DBNull to other types."));
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0003A51B File Offset: 0x0003871B
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Object cannot be cast from DBNull to other types."));
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0003A51B File Offset: 0x0003871B
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Object cannot be cast from DBNull to other types."));
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0003A51B File Offset: 0x0003871B
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Object cannot be cast from DBNull to other types."));
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0003A51B File Offset: 0x0003871B
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Object cannot be cast from DBNull to other types."));
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x0003A51B File Offset: 0x0003871B
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Object cannot be cast from DBNull to other types."));
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0003A51B File Offset: 0x0003871B
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Object cannot be cast from DBNull to other types."));
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x0003A51B File Offset: 0x0003871B
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Object cannot be cast from DBNull to other types."));
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x0003A51B File Offset: 0x0003871B
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Object cannot be cast from DBNull to other types."));
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x0003A51B File Offset: 0x0003871B
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Object cannot be cast from DBNull to other types."));
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0003A52C File Offset: 0x0003872C
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return Convert.DefaultToType(this, type, provider);
		}

		// Token: 0x040008CD RID: 2253
		public static readonly DBNull Value = new DBNull();
	}
}
