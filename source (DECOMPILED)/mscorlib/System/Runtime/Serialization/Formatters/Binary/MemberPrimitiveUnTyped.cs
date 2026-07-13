using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000716 RID: 1814
	internal sealed class MemberPrimitiveUnTyped : IStreamable
	{
		// Token: 0x06004BBA RID: 19386 RVA: 0x00002111 File Offset: 0x00000311
		internal MemberPrimitiveUnTyped()
		{
		}

		// Token: 0x06004BBB RID: 19387 RVA: 0x0010E933 File Offset: 0x0010CB33
		internal void Set(InternalPrimitiveTypeE typeInformation, object value)
		{
			this.typeInformation = typeInformation;
			this.value = value;
		}

		// Token: 0x06004BBC RID: 19388 RVA: 0x0010E943 File Offset: 0x0010CB43
		internal void Set(InternalPrimitiveTypeE typeInformation)
		{
			this.typeInformation = typeInformation;
		}

		// Token: 0x06004BBD RID: 19389 RVA: 0x0010E94C File Offset: 0x0010CB4C
		public void Write(__BinaryWriter sout)
		{
			sout.WriteValue(this.typeInformation, this.value);
		}

		// Token: 0x06004BBE RID: 19390 RVA: 0x0010E960 File Offset: 0x0010CB60
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.value = input.ReadValue(this.typeInformation);
		}

		// Token: 0x06004BBF RID: 19391 RVA: 0x00002194 File Offset: 0x00000394
		public void Dump()
		{
		}

		// Token: 0x06004BC0 RID: 19392 RVA: 0x0010E974 File Offset: 0x0010CB74
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			if (BCLDebug.CheckEnabled("BINARY"))
			{
				Converter.ToComType(this.typeInformation);
			}
		}

		// Token: 0x04002798 RID: 10136
		internal InternalPrimitiveTypeE typeInformation;

		// Token: 0x04002799 RID: 10137
		internal object value;
	}
}
