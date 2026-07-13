using System;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004D6 RID: 1238
	[Flags]
	internal enum ArchitectureFeature
	{
		// Token: 0x04001116 RID: 4374
		None = 0,
		// Token: 0x04001117 RID: 4375
		FixedInstructionSize = 1,
		// Token: 0x04001118 RID: 4376
		Immediate64 = 2,
		// Token: 0x04001119 RID: 4377
		CreateAltEntryPoint = 4
	}
}
