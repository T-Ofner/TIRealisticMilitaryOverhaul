using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x0200040B RID: 1035
	internal struct DbiHeader
	{
		// Token: 0x0600164C RID: 5708 RVA: 0x00045274 File Offset: 0x00043474
		internal DbiHeader(BitAccess bits)
		{
			bits.ReadInt32(out this.sig);
			bits.ReadInt32(out this.ver);
			bits.ReadInt32(out this.age);
			bits.ReadInt16(out this.gssymStream);
			bits.ReadUInt16(out this.vers);
			bits.ReadInt16(out this.pssymStream);
			bits.ReadUInt16(out this.pdbver);
			bits.ReadInt16(out this.symrecStream);
			bits.ReadUInt16(out this.pdbver2);
			bits.ReadInt32(out this.gpmodiSize);
			bits.ReadInt32(out this.secconSize);
			bits.ReadInt32(out this.secmapSize);
			bits.ReadInt32(out this.filinfSize);
			bits.ReadInt32(out this.tsmapSize);
			bits.ReadInt32(out this.mfcIndex);
			bits.ReadInt32(out this.dbghdrSize);
			bits.ReadInt32(out this.ecinfoSize);
			bits.ReadUInt16(out this.flags);
			bits.ReadUInt16(out this.machine);
			bits.ReadInt32(out this.reserved);
		}

		// Token: 0x04000F34 RID: 3892
		internal int sig;

		// Token: 0x04000F35 RID: 3893
		internal int ver;

		// Token: 0x04000F36 RID: 3894
		internal int age;

		// Token: 0x04000F37 RID: 3895
		internal short gssymStream;

		// Token: 0x04000F38 RID: 3896
		internal ushort vers;

		// Token: 0x04000F39 RID: 3897
		internal short pssymStream;

		// Token: 0x04000F3A RID: 3898
		internal ushort pdbver;

		// Token: 0x04000F3B RID: 3899
		internal short symrecStream;

		// Token: 0x04000F3C RID: 3900
		internal ushort pdbver2;

		// Token: 0x04000F3D RID: 3901
		internal int gpmodiSize;

		// Token: 0x04000F3E RID: 3902
		internal int secconSize;

		// Token: 0x04000F3F RID: 3903
		internal int secmapSize;

		// Token: 0x04000F40 RID: 3904
		internal int filinfSize;

		// Token: 0x04000F41 RID: 3905
		internal int tsmapSize;

		// Token: 0x04000F42 RID: 3906
		internal int mfcIndex;

		// Token: 0x04000F43 RID: 3907
		internal int dbghdrSize;

		// Token: 0x04000F44 RID: 3908
		internal int ecinfoSize;

		// Token: 0x04000F45 RID: 3909
		internal ushort flags;

		// Token: 0x04000F46 RID: 3910
		internal ushort machine;

		// Token: 0x04000F47 RID: 3911
		internal int reserved;
	}
}
