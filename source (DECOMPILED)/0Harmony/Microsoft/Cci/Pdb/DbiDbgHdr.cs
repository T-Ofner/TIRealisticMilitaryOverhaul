using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x0200040A RID: 1034
	internal struct DbiDbgHdr
	{
		// Token: 0x0600164B RID: 5707 RVA: 0x000451E0 File Offset: 0x000433E0
		internal DbiDbgHdr(BitAccess bits)
		{
			bits.ReadUInt16(out this.snFPO);
			bits.ReadUInt16(out this.snException);
			bits.ReadUInt16(out this.snFixup);
			bits.ReadUInt16(out this.snOmapToSrc);
			bits.ReadUInt16(out this.snOmapFromSrc);
			bits.ReadUInt16(out this.snSectionHdr);
			bits.ReadUInt16(out this.snTokenRidMap);
			bits.ReadUInt16(out this.snXdata);
			bits.ReadUInt16(out this.snPdata);
			bits.ReadUInt16(out this.snNewFPO);
			bits.ReadUInt16(out this.snSectionHdrOrig);
		}

		// Token: 0x04000F29 RID: 3881
		internal ushort snFPO;

		// Token: 0x04000F2A RID: 3882
		internal ushort snException;

		// Token: 0x04000F2B RID: 3883
		internal ushort snFixup;

		// Token: 0x04000F2C RID: 3884
		internal ushort snOmapToSrc;

		// Token: 0x04000F2D RID: 3885
		internal ushort snOmapFromSrc;

		// Token: 0x04000F2E RID: 3886
		internal ushort snSectionHdr;

		// Token: 0x04000F2F RID: 3887
		internal ushort snTokenRidMap;

		// Token: 0x04000F30 RID: 3888
		internal ushort snXdata;

		// Token: 0x04000F31 RID: 3889
		internal ushort snPdata;

		// Token: 0x04000F32 RID: 3890
		internal ushort snNewFPO;

		// Token: 0x04000F33 RID: 3891
		internal ushort snSectionHdrOrig;
	}
}
