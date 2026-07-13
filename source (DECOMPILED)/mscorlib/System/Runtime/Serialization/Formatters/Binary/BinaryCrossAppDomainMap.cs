using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000711 RID: 1809
	internal sealed class BinaryCrossAppDomainMap : IStreamable
	{
		// Token: 0x06004B9E RID: 19358 RVA: 0x00002111 File Offset: 0x00000311
		internal BinaryCrossAppDomainMap()
		{
		}

		// Token: 0x06004B9F RID: 19359 RVA: 0x0010E0F1 File Offset: 0x0010C2F1
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(18);
			sout.WriteInt32(this.crossAppDomainArrayIndex);
		}

		// Token: 0x06004BA0 RID: 19360 RVA: 0x0010E107 File Offset: 0x0010C307
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.crossAppDomainArrayIndex = input.ReadInt32();
		}

		// Token: 0x06004BA1 RID: 19361 RVA: 0x00002194 File Offset: 0x00000394
		public void Dump()
		{
		}

		// Token: 0x06004BA2 RID: 19362 RVA: 0x0010D23D File Offset: 0x0010B43D
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x0400277D RID: 10109
		internal int crossAppDomainArrayIndex;
	}
}
