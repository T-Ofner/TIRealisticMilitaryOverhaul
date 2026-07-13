using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002E1 RID: 737
	internal sealed class EmbeddedPortablePdbReader : ISymbolReader, IDisposable
	{
		// Token: 0x060012DF RID: 4831 RVA: 0x0003CE1C File Offset: 0x0003B01C
		internal EmbeddedPortablePdbReader(PortablePdbReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException();
			}
			this.reader = reader;
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x0003CE34 File Offset: 0x0003B034
		public ISymbolWriterProvider GetWriterProvider()
		{
			return new EmbeddedPortablePdbWriterProvider();
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x0003CE3B File Offset: 0x0003B03B
		public bool ProcessDebugHeader(ImageDebugHeader header)
		{
			return this.reader.ProcessDebugHeader(header);
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x0003CE49 File Offset: 0x0003B049
		public MethodDebugInformation Read(MethodDefinition method)
		{
			return this.reader.Read(method);
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x0003CE57 File Offset: 0x0003B057
		public void Dispose()
		{
			this.reader.Dispose();
		}

		// Token: 0x0400095A RID: 2394
		private readonly PortablePdbReader reader;
	}
}
