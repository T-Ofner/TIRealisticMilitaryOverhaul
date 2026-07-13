using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002B7 RID: 695
	internal enum ElementType : byte
	{
		// Token: 0x0400067D RID: 1661
		None,
		// Token: 0x0400067E RID: 1662
		Void,
		// Token: 0x0400067F RID: 1663
		Boolean,
		// Token: 0x04000680 RID: 1664
		Char,
		// Token: 0x04000681 RID: 1665
		I1,
		// Token: 0x04000682 RID: 1666
		U1,
		// Token: 0x04000683 RID: 1667
		I2,
		// Token: 0x04000684 RID: 1668
		U2,
		// Token: 0x04000685 RID: 1669
		I4,
		// Token: 0x04000686 RID: 1670
		U4,
		// Token: 0x04000687 RID: 1671
		I8,
		// Token: 0x04000688 RID: 1672
		U8,
		// Token: 0x04000689 RID: 1673
		R4,
		// Token: 0x0400068A RID: 1674
		R8,
		// Token: 0x0400068B RID: 1675
		String,
		// Token: 0x0400068C RID: 1676
		Ptr,
		// Token: 0x0400068D RID: 1677
		ByRef,
		// Token: 0x0400068E RID: 1678
		ValueType,
		// Token: 0x0400068F RID: 1679
		Class,
		// Token: 0x04000690 RID: 1680
		Var,
		// Token: 0x04000691 RID: 1681
		Array,
		// Token: 0x04000692 RID: 1682
		GenericInst,
		// Token: 0x04000693 RID: 1683
		TypedByRef,
		// Token: 0x04000694 RID: 1684
		I = 24,
		// Token: 0x04000695 RID: 1685
		U,
		// Token: 0x04000696 RID: 1686
		FnPtr = 27,
		// Token: 0x04000697 RID: 1687
		Object,
		// Token: 0x04000698 RID: 1688
		SzArray,
		// Token: 0x04000699 RID: 1689
		MVar,
		// Token: 0x0400069A RID: 1690
		CModReqD,
		// Token: 0x0400069B RID: 1691
		CModOpt,
		// Token: 0x0400069C RID: 1692
		Internal,
		// Token: 0x0400069D RID: 1693
		Modifier = 64,
		// Token: 0x0400069E RID: 1694
		Sentinel,
		// Token: 0x0400069F RID: 1695
		Pinned = 69,
		// Token: 0x040006A0 RID: 1696
		Type = 80,
		// Token: 0x040006A1 RID: 1697
		Boxed,
		// Token: 0x040006A2 RID: 1698
		Enum = 85
	}
}
