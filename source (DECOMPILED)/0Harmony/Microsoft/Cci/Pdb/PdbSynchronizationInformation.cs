using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x0200041D RID: 1053
	internal class PdbSynchronizationInformation
	{
		// Token: 0x06001687 RID: 5767 RVA: 0x00047658 File Offset: 0x00045858
		internal PdbSynchronizationInformation(BitAccess bits)
		{
			bits.ReadUInt32(out this.kickoffMethodToken);
			bits.ReadUInt32(out this.generatedCatchHandlerIlOffset);
			uint num;
			bits.ReadUInt32(out num);
			this.synchronizationPoints = new PdbSynchronizationPoint[num];
			for (uint num2 = 0U; num2 < num; num2 += 1U)
			{
				this.synchronizationPoints[(int)num2] = new PdbSynchronizationPoint(bits);
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06001688 RID: 5768 RVA: 0x000476B1 File Offset: 0x000458B1
		public uint GeneratedCatchHandlerOffset
		{
			get
			{
				return this.generatedCatchHandlerIlOffset;
			}
		}

		// Token: 0x04000F8A RID: 3978
		internal uint kickoffMethodToken;

		// Token: 0x04000F8B RID: 3979
		internal uint generatedCatchHandlerIlOffset;

		// Token: 0x04000F8C RID: 3980
		internal PdbSynchronizationPoint[] synchronizationPoints;
	}
}
