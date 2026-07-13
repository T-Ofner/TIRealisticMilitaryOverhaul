using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000405 RID: 1029
	[Flags]
	internal enum FRAMEDATA_FLAGS : uint
	{
		// Token: 0x04000F11 RID: 3857
		fHasSEH = 1U,
		// Token: 0x04000F12 RID: 3858
		fHasEH = 2U,
		// Token: 0x04000F13 RID: 3859
		fIsFunctionStart = 4U
	}
}
