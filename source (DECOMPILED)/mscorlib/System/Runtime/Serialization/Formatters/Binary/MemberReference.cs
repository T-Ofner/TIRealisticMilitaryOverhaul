using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000717 RID: 1815
	internal sealed class MemberReference : IStreamable
	{
		// Token: 0x06004BC1 RID: 19393 RVA: 0x00002111 File Offset: 0x00000311
		internal MemberReference()
		{
		}

		// Token: 0x06004BC2 RID: 19394 RVA: 0x0010E98E File Offset: 0x0010CB8E
		internal void Set(int idRef)
		{
			this.idRef = idRef;
		}

		// Token: 0x06004BC3 RID: 19395 RVA: 0x0010E997 File Offset: 0x0010CB97
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(9);
			sout.WriteInt32(this.idRef);
		}

		// Token: 0x06004BC4 RID: 19396 RVA: 0x0010E9AD File Offset: 0x0010CBAD
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.idRef = input.ReadInt32();
		}

		// Token: 0x06004BC5 RID: 19397 RVA: 0x00002194 File Offset: 0x00000394
		public void Dump()
		{
		}

		// Token: 0x06004BC6 RID: 19398 RVA: 0x0010D23D File Offset: 0x0010B43D
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x0400279A RID: 10138
		internal int idRef;
	}
}
