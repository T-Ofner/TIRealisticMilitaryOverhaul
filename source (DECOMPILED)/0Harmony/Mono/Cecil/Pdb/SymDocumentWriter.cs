using System;

namespace Mono.Cecil.Pdb
{
	// Token: 0x0200034B RID: 843
	internal class SymDocumentWriter
	{
		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x0600160E RID: 5646 RVA: 0x0004469B File Offset: 0x0004289B
		public ISymUnmanagedDocumentWriter Writer
		{
			get
			{
				return this.writer;
			}
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x000446A3 File Offset: 0x000428A3
		public SymDocumentWriter(ISymUnmanagedDocumentWriter writer)
		{
			this.writer = writer;
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x000446B2 File Offset: 0x000428B2
		public void SetSource(byte[] source)
		{
			this.writer.SetSource((uint)source.Length, source);
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x000446C3 File Offset: 0x000428C3
		public void SetCheckSum(Guid hashAlgo, byte[] checkSum)
		{
			this.writer.SetCheckSum(hashAlgo, (uint)checkSum.Length, checkSum);
		}

		// Token: 0x04000AC0 RID: 2752
		private readonly ISymUnmanagedDocumentWriter writer;
	}
}
