using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200070C RID: 1804
	internal sealed class BinaryObject : IStreamable
	{
		// Token: 0x06004B7E RID: 19326 RVA: 0x00002111 File Offset: 0x00000311
		internal BinaryObject()
		{
		}

		// Token: 0x06004B7F RID: 19327 RVA: 0x0010D48E File Offset: 0x0010B68E
		internal void Set(int objectId, int mapId)
		{
			this.objectId = objectId;
			this.mapId = mapId;
		}

		// Token: 0x06004B80 RID: 19328 RVA: 0x0010D49E File Offset: 0x0010B69E
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(1);
			sout.WriteInt32(this.objectId);
			sout.WriteInt32(this.mapId);
		}

		// Token: 0x06004B81 RID: 19329 RVA: 0x0010D4BF File Offset: 0x0010B6BF
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.objectId = input.ReadInt32();
			this.mapId = input.ReadInt32();
		}

		// Token: 0x06004B82 RID: 19330 RVA: 0x00002194 File Offset: 0x00000394
		public void Dump()
		{
		}

		// Token: 0x06004B83 RID: 19331 RVA: 0x0010D23D File Offset: 0x0010B43D
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x0400275E RID: 10078
		internal int objectId;

		// Token: 0x0400275F RID: 10079
		internal int mapId;
	}
}
