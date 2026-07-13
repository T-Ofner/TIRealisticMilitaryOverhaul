using System;

namespace Iced.Intel
{
	// Token: 0x02000606 RID: 1542
	[Flags]
	internal enum StateFlags : uint
	{
		// Token: 0x04002921 RID: 10529
		IpRel64 = 1U,
		// Token: 0x04002922 RID: 10530
		IpRel32 = 2U,
		// Token: 0x04002923 RID: 10531
		HasRex = 8U,
		// Token: 0x04002924 RID: 10532
		b = 16U,
		// Token: 0x04002925 RID: 10533
		z = 32U,
		// Token: 0x04002926 RID: 10534
		IsInvalid = 64U,
		// Token: 0x04002927 RID: 10535
		W = 128U,
		// Token: 0x04002928 RID: 10536
		NoImm = 256U,
		// Token: 0x04002929 RID: 10537
		Addr64 = 512U,
		// Token: 0x0400292A RID: 10538
		BranchImm8 = 1024U,
		// Token: 0x0400292B RID: 10539
		Xbegin = 2048U,
		// Token: 0x0400292C RID: 10540
		Lock = 4096U,
		// Token: 0x0400292D RID: 10541
		AllowLock = 8192U,
		// Token: 0x0400292E RID: 10542
		NoMoreBytes = 16384U,
		// Token: 0x0400292F RID: 10543
		Has66 = 32768U,
		// Token: 0x04002930 RID: 10544
		MvexSssMask = 7U,
		// Token: 0x04002931 RID: 10545
		MvexSssShift = 16U,
		// Token: 0x04002932 RID: 10546
		MvexEH = 524288U,
		// Token: 0x04002933 RID: 10547
		EncodingMask = 7U,
		// Token: 0x04002934 RID: 10548
		EncodingShift = 29U
	}
}
