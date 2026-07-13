using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002C3 RID: 707
	internal enum Table : byte
	{
		// Token: 0x040006C8 RID: 1736
		Module,
		// Token: 0x040006C9 RID: 1737
		TypeRef,
		// Token: 0x040006CA RID: 1738
		TypeDef,
		// Token: 0x040006CB RID: 1739
		FieldPtr,
		// Token: 0x040006CC RID: 1740
		Field,
		// Token: 0x040006CD RID: 1741
		MethodPtr,
		// Token: 0x040006CE RID: 1742
		Method,
		// Token: 0x040006CF RID: 1743
		ParamPtr,
		// Token: 0x040006D0 RID: 1744
		Param,
		// Token: 0x040006D1 RID: 1745
		InterfaceImpl,
		// Token: 0x040006D2 RID: 1746
		MemberRef,
		// Token: 0x040006D3 RID: 1747
		Constant,
		// Token: 0x040006D4 RID: 1748
		CustomAttribute,
		// Token: 0x040006D5 RID: 1749
		FieldMarshal,
		// Token: 0x040006D6 RID: 1750
		DeclSecurity,
		// Token: 0x040006D7 RID: 1751
		ClassLayout,
		// Token: 0x040006D8 RID: 1752
		FieldLayout,
		// Token: 0x040006D9 RID: 1753
		StandAloneSig,
		// Token: 0x040006DA RID: 1754
		EventMap,
		// Token: 0x040006DB RID: 1755
		EventPtr,
		// Token: 0x040006DC RID: 1756
		Event,
		// Token: 0x040006DD RID: 1757
		PropertyMap,
		// Token: 0x040006DE RID: 1758
		PropertyPtr,
		// Token: 0x040006DF RID: 1759
		Property,
		// Token: 0x040006E0 RID: 1760
		MethodSemantics,
		// Token: 0x040006E1 RID: 1761
		MethodImpl,
		// Token: 0x040006E2 RID: 1762
		ModuleRef,
		// Token: 0x040006E3 RID: 1763
		TypeSpec,
		// Token: 0x040006E4 RID: 1764
		ImplMap,
		// Token: 0x040006E5 RID: 1765
		FieldRVA,
		// Token: 0x040006E6 RID: 1766
		EncLog,
		// Token: 0x040006E7 RID: 1767
		EncMap,
		// Token: 0x040006E8 RID: 1768
		Assembly,
		// Token: 0x040006E9 RID: 1769
		AssemblyProcessor,
		// Token: 0x040006EA RID: 1770
		AssemblyOS,
		// Token: 0x040006EB RID: 1771
		AssemblyRef,
		// Token: 0x040006EC RID: 1772
		AssemblyRefProcessor,
		// Token: 0x040006ED RID: 1773
		AssemblyRefOS,
		// Token: 0x040006EE RID: 1774
		File,
		// Token: 0x040006EF RID: 1775
		ExportedType,
		// Token: 0x040006F0 RID: 1776
		ManifestResource,
		// Token: 0x040006F1 RID: 1777
		NestedClass,
		// Token: 0x040006F2 RID: 1778
		GenericParam,
		// Token: 0x040006F3 RID: 1779
		MethodSpec,
		// Token: 0x040006F4 RID: 1780
		GenericParamConstraint,
		// Token: 0x040006F5 RID: 1781
		Document = 48,
		// Token: 0x040006F6 RID: 1782
		MethodDebugInformation,
		// Token: 0x040006F7 RID: 1783
		LocalScope,
		// Token: 0x040006F8 RID: 1784
		LocalVariable,
		// Token: 0x040006F9 RID: 1785
		LocalConstant,
		// Token: 0x040006FA RID: 1786
		ImportScope,
		// Token: 0x040006FB RID: 1787
		StateMachineMethod,
		// Token: 0x040006FC RID: 1788
		CustomDebugInformation
	}
}
