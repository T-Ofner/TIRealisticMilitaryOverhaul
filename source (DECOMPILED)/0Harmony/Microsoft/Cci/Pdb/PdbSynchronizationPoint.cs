using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x0200041E RID: 1054
	internal class PdbSynchronizationPoint
	{
		// Token: 0x06001689 RID: 5769 RVA: 0x000476B9 File Offset: 0x000458B9
		internal PdbSynchronizationPoint(BitAccess bits)
		{
			bits.ReadUInt32(out this.synchronizeOffset);
			bits.ReadUInt32(out this.continuationMethodToken);
			bits.ReadUInt32(out this.continuationOffset);
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x0600168A RID: 5770 RVA: 0x000476E5 File Offset: 0x000458E5
		public uint SynchronizeOffset
		{
			get
			{
				return this.synchronizeOffset;
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x0600168B RID: 5771 RVA: 0x000476ED File Offset: 0x000458ED
		public uint ContinuationOffset
		{
			get
			{
				return this.continuationOffset;
			}
		}

		// Token: 0x04000F8D RID: 3981
		internal uint synchronizeOffset;

		// Token: 0x04000F8E RID: 3982
		internal uint continuationMethodToken;

		// Token: 0x04000F8F RID: 3983
		internal uint continuationOffset;
	}
}
