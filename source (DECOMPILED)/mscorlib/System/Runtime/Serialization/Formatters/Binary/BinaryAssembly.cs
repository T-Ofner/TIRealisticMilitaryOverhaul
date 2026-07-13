using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200070A RID: 1802
	internal sealed class BinaryAssembly : IStreamable
	{
		// Token: 0x06004B73 RID: 19315 RVA: 0x00002111 File Offset: 0x00000311
		internal BinaryAssembly()
		{
		}

		// Token: 0x06004B74 RID: 19316 RVA: 0x0010D406 File Offset: 0x0010B606
		internal void Set(int assemId, string assemblyString)
		{
			this.assemId = assemId;
			this.assemblyString = assemblyString;
		}

		// Token: 0x06004B75 RID: 19317 RVA: 0x0010D416 File Offset: 0x0010B616
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(12);
			sout.WriteInt32(this.assemId);
			sout.WriteString(this.assemblyString);
		}

		// Token: 0x06004B76 RID: 19318 RVA: 0x0010D438 File Offset: 0x0010B638
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.assemId = input.ReadInt32();
			this.assemblyString = input.ReadString();
		}

		// Token: 0x06004B77 RID: 19319 RVA: 0x00002194 File Offset: 0x00000394
		public void Dump()
		{
		}

		// Token: 0x06004B78 RID: 19320 RVA: 0x0010D23D File Offset: 0x0010B43D
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x0400275A RID: 10074
		internal int assemId;

		// Token: 0x0400275B RID: 10075
		internal string assemblyString;
	}
}
