using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003ED RID: 1005
	internal struct FrameProcSym
	{
		// Token: 0x04000EA7 RID: 3751
		internal uint cbFrame;

		// Token: 0x04000EA8 RID: 3752
		internal uint cbPad;

		// Token: 0x04000EA9 RID: 3753
		internal uint offPad;

		// Token: 0x04000EAA RID: 3754
		internal uint cbSaveRegs;

		// Token: 0x04000EAB RID: 3755
		internal uint offExHdlr;

		// Token: 0x04000EAC RID: 3756
		internal ushort secExHdlr;

		// Token: 0x04000EAD RID: 3757
		internal uint flags;
	}
}
