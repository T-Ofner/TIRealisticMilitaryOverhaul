using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x0200040D RID: 1037
	internal struct DbiSecCon
	{
		// Token: 0x0600164E RID: 5710 RVA: 0x00045450 File Offset: 0x00043650
		internal DbiSecCon(BitAccess bits)
		{
			bits.ReadInt16(out this.section);
			bits.ReadInt16(out this.pad1);
			bits.ReadInt32(out this.offset);
			bits.ReadInt32(out this.size);
			bits.ReadUInt32(out this.flags);
			bits.ReadInt16(out this.module);
			bits.ReadInt16(out this.pad2);
			bits.ReadUInt32(out this.dataCrc);
			bits.ReadUInt32(out this.relocCrc);
		}

		// Token: 0x04000F55 RID: 3925
		internal short section;

		// Token: 0x04000F56 RID: 3926
		internal short pad1;

		// Token: 0x04000F57 RID: 3927
		internal int offset;

		// Token: 0x04000F58 RID: 3928
		internal int size;

		// Token: 0x04000F59 RID: 3929
		internal uint flags;

		// Token: 0x04000F5A RID: 3930
		internal short module;

		// Token: 0x04000F5B RID: 3931
		internal short pad2;

		// Token: 0x04000F5C RID: 3932
		internal uint dataCrc;

		// Token: 0x04000F5D RID: 3933
		internal uint relocCrc;
	}
}
