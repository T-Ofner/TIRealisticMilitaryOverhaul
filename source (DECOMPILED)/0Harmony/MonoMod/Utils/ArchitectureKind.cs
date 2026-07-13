using System;

namespace MonoMod.Utils
{
	// Token: 0x0200084A RID: 2122
	internal enum ArchitectureKind
	{
		// Token: 0x0400397F RID: 14719
		Unknown,
		// Token: 0x04003980 RID: 14720
		Bits64,
		// Token: 0x04003981 RID: 14721
		x86,
		// Token: 0x04003982 RID: 14722
		x86_64,
		// Token: 0x04003983 RID: 14723
		AMD64 = 3,
		// Token: 0x04003984 RID: 14724
		Arm,
		// Token: 0x04003985 RID: 14725
		Arm64
	}
}
