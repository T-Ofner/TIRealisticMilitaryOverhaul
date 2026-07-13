using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000712 RID: 1810
	internal sealed class MemberPrimitiveTyped : IStreamable
	{
		// Token: 0x06004BA3 RID: 19363 RVA: 0x00002111 File Offset: 0x00000311
		internal MemberPrimitiveTyped()
		{
		}

		// Token: 0x06004BA4 RID: 19364 RVA: 0x0010E115 File Offset: 0x0010C315
		internal void Set(InternalPrimitiveTypeE primitiveTypeEnum, object value)
		{
			this.primitiveTypeEnum = primitiveTypeEnum;
			this.value = value;
		}

		// Token: 0x06004BA5 RID: 19365 RVA: 0x0010E125 File Offset: 0x0010C325
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(8);
			sout.WriteByte((byte)this.primitiveTypeEnum);
			sout.WriteValue(this.primitiveTypeEnum, this.value);
		}

		// Token: 0x06004BA6 RID: 19366 RVA: 0x0010E14D File Offset: 0x0010C34D
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.primitiveTypeEnum = (InternalPrimitiveTypeE)input.ReadByte();
			this.value = input.ReadValue(this.primitiveTypeEnum);
		}

		// Token: 0x06004BA7 RID: 19367 RVA: 0x00002194 File Offset: 0x00000394
		public void Dump()
		{
		}

		// Token: 0x06004BA8 RID: 19368 RVA: 0x0010D23D File Offset: 0x0010B43D
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x0400277E RID: 10110
		internal InternalPrimitiveTypeE primitiveTypeEnum;

		// Token: 0x0400277F RID: 10111
		internal object value;
	}
}
