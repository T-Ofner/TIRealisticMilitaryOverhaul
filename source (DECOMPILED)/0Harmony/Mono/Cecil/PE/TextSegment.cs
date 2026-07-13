using System;

namespace Mono.Cecil.PE
{
	// Token: 0x020002A9 RID: 681
	internal enum TextSegment
	{
		// Token: 0x0400064D RID: 1613
		ImportAddressTable,
		// Token: 0x0400064E RID: 1614
		CLIHeader,
		// Token: 0x0400064F RID: 1615
		Code,
		// Token: 0x04000650 RID: 1616
		Resources,
		// Token: 0x04000651 RID: 1617
		Data,
		// Token: 0x04000652 RID: 1618
		StrongNameSignature,
		// Token: 0x04000653 RID: 1619
		MetadataHeader,
		// Token: 0x04000654 RID: 1620
		TableHeap,
		// Token: 0x04000655 RID: 1621
		StringHeap,
		// Token: 0x04000656 RID: 1622
		UserStringHeap,
		// Token: 0x04000657 RID: 1623
		GuidHeap,
		// Token: 0x04000658 RID: 1624
		BlobHeap,
		// Token: 0x04000659 RID: 1625
		PdbHeap,
		// Token: 0x0400065A RID: 1626
		DebugDirectory,
		// Token: 0x0400065B RID: 1627
		ImportDirectory,
		// Token: 0x0400065C RID: 1628
		ImportHintNameTable,
		// Token: 0x0400065D RID: 1629
		StartupStub
	}
}
