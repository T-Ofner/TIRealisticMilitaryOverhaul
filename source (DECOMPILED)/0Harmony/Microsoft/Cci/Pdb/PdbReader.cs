using System;
using System.IO;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000422 RID: 1058
	internal class PdbReader
	{
		// Token: 0x0600168F RID: 5775 RVA: 0x00047737 File Offset: 0x00045937
		internal PdbReader(Stream reader, int pageSize)
		{
			this.pageSize = pageSize;
			this.reader = reader;
		}

		// Token: 0x06001690 RID: 5776 RVA: 0x0004774D File Offset: 0x0004594D
		internal void Seek(int page, int offset)
		{
			this.reader.Seek((long)(page * this.pageSize + offset), SeekOrigin.Begin);
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x00047767 File Offset: 0x00045967
		internal void Read(byte[] bytes, int offset, int count)
		{
			this.reader.Read(bytes, offset, count);
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x00047778 File Offset: 0x00045978
		internal int PagesFromSize(int size)
		{
			return (size + this.pageSize - 1) / this.pageSize;
		}

		// Token: 0x04000F9D RID: 3997
		internal readonly int pageSize;

		// Token: 0x04000F9E RID: 3998
		internal readonly Stream reader;
	}
}
