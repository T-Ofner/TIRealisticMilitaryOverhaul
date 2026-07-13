using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000427 RID: 1063
	internal sealed class PdbIteratorScope : ILocalScope
	{
		// Token: 0x0600169A RID: 5786 RVA: 0x00047B4B File Offset: 0x00045D4B
		internal PdbIteratorScope(uint offset, uint length)
		{
			this.offset = offset;
			this.length = length;
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x0600169B RID: 5787 RVA: 0x00047B61 File Offset: 0x00045D61
		public uint Offset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x0600169C RID: 5788 RVA: 0x00047B69 File Offset: 0x00045D69
		public uint Length
		{
			get
			{
				return this.length;
			}
		}

		// Token: 0x04000FB8 RID: 4024
		private uint offset;

		// Token: 0x04000FB9 RID: 4025
		private uint length;
	}
}
