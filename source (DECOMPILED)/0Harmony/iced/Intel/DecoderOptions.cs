using System;

namespace Iced.Intel
{
	// Token: 0x0200060D RID: 1549
	[Flags]
	internal enum DecoderOptions : uint
	{
		// Token: 0x04002972 RID: 10610
		None = 0U,
		// Token: 0x04002973 RID: 10611
		NoInvalidCheck = 1U,
		// Token: 0x04002974 RID: 10612
		AMD = 2U,
		// Token: 0x04002975 RID: 10613
		ForceReservedNop = 4U,
		// Token: 0x04002976 RID: 10614
		Umov = 8U,
		// Token: 0x04002977 RID: 10615
		Xbts = 16U,
		// Token: 0x04002978 RID: 10616
		Cmpxchg486A = 32U,
		// Token: 0x04002979 RID: 10617
		OldFpu = 64U,
		// Token: 0x0400297A RID: 10618
		Pcommit = 128U,
		// Token: 0x0400297B RID: 10619
		Loadall286 = 256U,
		// Token: 0x0400297C RID: 10620
		Loadall386 = 512U,
		// Token: 0x0400297D RID: 10621
		Cl1invmb = 1024U,
		// Token: 0x0400297E RID: 10622
		MovTr = 2048U,
		// Token: 0x0400297F RID: 10623
		Jmpe = 4096U,
		// Token: 0x04002980 RID: 10624
		NoPause = 8192U,
		// Token: 0x04002981 RID: 10625
		NoWbnoinvd = 16384U,
		// Token: 0x04002982 RID: 10626
		Udbg = 32768U,
		// Token: 0x04002983 RID: 10627
		NoMPFX_0FBC = 65536U,
		// Token: 0x04002984 RID: 10628
		NoMPFX_0FBD = 131072U,
		// Token: 0x04002985 RID: 10629
		NoLahfSahf64 = 262144U,
		// Token: 0x04002986 RID: 10630
		MPX = 524288U,
		// Token: 0x04002987 RID: 10631
		Cyrix = 1048576U,
		// Token: 0x04002988 RID: 10632
		Cyrix_SMINT_0F7E = 2097152U,
		// Token: 0x04002989 RID: 10633
		Cyrix_DMI = 4194304U,
		// Token: 0x0400298A RID: 10634
		ALTINST = 8388608U,
		// Token: 0x0400298B RID: 10635
		KNC = 16777216U
	}
}
