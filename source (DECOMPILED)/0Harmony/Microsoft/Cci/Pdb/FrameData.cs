using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000406 RID: 1030
	internal struct FrameData
	{
		// Token: 0x04000F14 RID: 3860
		internal uint ulRvaStart;

		// Token: 0x04000F15 RID: 3861
		internal uint cbBlock;

		// Token: 0x04000F16 RID: 3862
		internal uint cbLocals;

		// Token: 0x04000F17 RID: 3863
		internal uint cbParams;

		// Token: 0x04000F18 RID: 3864
		internal uint cbStkMax;

		// Token: 0x04000F19 RID: 3865
		internal uint frameFunc;

		// Token: 0x04000F1A RID: 3866
		internal ushort cbProlog;

		// Token: 0x04000F1B RID: 3867
		internal ushort cbSavedRegs;

		// Token: 0x04000F1C RID: 3868
		internal uint flags;
	}
}
