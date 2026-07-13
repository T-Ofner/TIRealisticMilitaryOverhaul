using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x0200040C RID: 1036
	internal class DbiModuleInfo
	{
		// Token: 0x0600164D RID: 5709 RVA: 0x00045374 File Offset: 0x00043574
		internal DbiModuleInfo(BitAccess bits, bool readStrings)
		{
			bits.ReadInt32(out this.opened);
			new DbiSecCon(bits);
			bits.ReadUInt16(out this.flags);
			bits.ReadInt16(out this.stream);
			bits.ReadInt32(out this.cbSyms);
			bits.ReadInt32(out this.cbOldLines);
			bits.ReadInt32(out this.cbLines);
			bits.ReadInt16(out this.files);
			bits.ReadInt16(out this.pad1);
			bits.ReadUInt32(out this.offsets);
			bits.ReadInt32(out this.niSource);
			bits.ReadInt32(out this.niCompiler);
			if (readStrings)
			{
				bits.ReadCString(out this.moduleName);
				bits.ReadCString(out this.objectName);
			}
			else
			{
				bits.SkipCString(out this.moduleName);
				bits.SkipCString(out this.objectName);
			}
			bits.Align(4);
		}

		// Token: 0x04000F48 RID: 3912
		internal int opened;

		// Token: 0x04000F49 RID: 3913
		internal ushort flags;

		// Token: 0x04000F4A RID: 3914
		internal short stream;

		// Token: 0x04000F4B RID: 3915
		internal int cbSyms;

		// Token: 0x04000F4C RID: 3916
		internal int cbOldLines;

		// Token: 0x04000F4D RID: 3917
		internal int cbLines;

		// Token: 0x04000F4E RID: 3918
		internal short files;

		// Token: 0x04000F4F RID: 3919
		internal short pad1;

		// Token: 0x04000F50 RID: 3920
		internal uint offsets;

		// Token: 0x04000F51 RID: 3921
		internal int niSource;

		// Token: 0x04000F52 RID: 3922
		internal int niCompiler;

		// Token: 0x04000F53 RID: 3923
		internal string moduleName;

		// Token: 0x04000F54 RID: 3924
		internal string objectName;
	}
}
