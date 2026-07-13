using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200070F RID: 1807
	internal sealed class BinaryObjectString : IStreamable
	{
		// Token: 0x06004B93 RID: 19347 RVA: 0x00002111 File Offset: 0x00000311
		internal BinaryObjectString()
		{
		}

		// Token: 0x06004B94 RID: 19348 RVA: 0x0010E06A File Offset: 0x0010C26A
		internal void Set(int objectId, string value)
		{
			this.objectId = objectId;
			this.value = value;
		}

		// Token: 0x06004B95 RID: 19349 RVA: 0x0010E07A File Offset: 0x0010C27A
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(6);
			sout.WriteInt32(this.objectId);
			sout.WriteString(this.value);
		}

		// Token: 0x06004B96 RID: 19350 RVA: 0x0010E09B File Offset: 0x0010C29B
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.objectId = input.ReadInt32();
			this.value = input.ReadString();
		}

		// Token: 0x06004B97 RID: 19351 RVA: 0x00002194 File Offset: 0x00000394
		public void Dump()
		{
		}

		// Token: 0x06004B98 RID: 19352 RVA: 0x0010D23D File Offset: 0x0010B43D
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x04002779 RID: 10105
		internal int objectId;

		// Token: 0x0400277A RID: 10106
		internal string value;
	}
}
