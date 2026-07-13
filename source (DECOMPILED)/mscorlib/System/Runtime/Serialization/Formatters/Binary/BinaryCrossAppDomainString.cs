using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000710 RID: 1808
	internal sealed class BinaryCrossAppDomainString : IStreamable
	{
		// Token: 0x06004B99 RID: 19353 RVA: 0x00002111 File Offset: 0x00000311
		internal BinaryCrossAppDomainString()
		{
		}

		// Token: 0x06004B9A RID: 19354 RVA: 0x0010E0B5 File Offset: 0x0010C2B5
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(19);
			sout.WriteInt32(this.objectId);
			sout.WriteInt32(this.value);
		}

		// Token: 0x06004B9B RID: 19355 RVA: 0x0010E0D7 File Offset: 0x0010C2D7
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.objectId = input.ReadInt32();
			this.value = input.ReadInt32();
		}

		// Token: 0x06004B9C RID: 19356 RVA: 0x00002194 File Offset: 0x00000394
		public void Dump()
		{
		}

		// Token: 0x06004B9D RID: 19357 RVA: 0x0010D23D File Offset: 0x0010B43D
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x0400277B RID: 10107
		internal int objectId;

		// Token: 0x0400277C RID: 10108
		internal int value;
	}
}
