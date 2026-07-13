using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200070B RID: 1803
	internal sealed class BinaryCrossAppDomainAssembly : IStreamable
	{
		// Token: 0x06004B79 RID: 19321 RVA: 0x00002111 File Offset: 0x00000311
		internal BinaryCrossAppDomainAssembly()
		{
		}

		// Token: 0x06004B7A RID: 19322 RVA: 0x0010D452 File Offset: 0x0010B652
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(20);
			sout.WriteInt32(this.assemId);
			sout.WriteInt32(this.assemblyIndex);
		}

		// Token: 0x06004B7B RID: 19323 RVA: 0x0010D474 File Offset: 0x0010B674
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.assemId = input.ReadInt32();
			this.assemblyIndex = input.ReadInt32();
		}

		// Token: 0x06004B7C RID: 19324 RVA: 0x00002194 File Offset: 0x00000394
		public void Dump()
		{
		}

		// Token: 0x06004B7D RID: 19325 RVA: 0x0010D23D File Offset: 0x0010B43D
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x0400275C RID: 10076
		internal int assemId;

		// Token: 0x0400275D RID: 10077
		internal int assemblyIndex;
	}
}
