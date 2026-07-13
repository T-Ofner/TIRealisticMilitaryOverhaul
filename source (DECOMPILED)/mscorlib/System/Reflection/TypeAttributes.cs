using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000303 RID: 771
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum TypeAttributes
	{
		// Token: 0x040012B2 RID: 4786
		VisibilityMask = 7,
		// Token: 0x040012B3 RID: 4787
		NotPublic = 0,
		// Token: 0x040012B4 RID: 4788
		Public = 1,
		// Token: 0x040012B5 RID: 4789
		NestedPublic = 2,
		// Token: 0x040012B6 RID: 4790
		NestedPrivate = 3,
		// Token: 0x040012B7 RID: 4791
		NestedFamily = 4,
		// Token: 0x040012B8 RID: 4792
		NestedAssembly = 5,
		// Token: 0x040012B9 RID: 4793
		NestedFamANDAssem = 6,
		// Token: 0x040012BA RID: 4794
		NestedFamORAssem = 7,
		// Token: 0x040012BB RID: 4795
		LayoutMask = 24,
		// Token: 0x040012BC RID: 4796
		AutoLayout = 0,
		// Token: 0x040012BD RID: 4797
		SequentialLayout = 8,
		// Token: 0x040012BE RID: 4798
		ExplicitLayout = 16,
		// Token: 0x040012BF RID: 4799
		ClassSemanticsMask = 32,
		// Token: 0x040012C0 RID: 4800
		Class = 0,
		// Token: 0x040012C1 RID: 4801
		Interface = 32,
		// Token: 0x040012C2 RID: 4802
		Abstract = 128,
		// Token: 0x040012C3 RID: 4803
		Sealed = 256,
		// Token: 0x040012C4 RID: 4804
		SpecialName = 1024,
		// Token: 0x040012C5 RID: 4805
		Import = 4096,
		// Token: 0x040012C6 RID: 4806
		Serializable = 8192,
		// Token: 0x040012C7 RID: 4807
		[ComVisible(false)]
		WindowsRuntime = 16384,
		// Token: 0x040012C8 RID: 4808
		StringFormatMask = 196608,
		// Token: 0x040012C9 RID: 4809
		AnsiClass = 0,
		// Token: 0x040012CA RID: 4810
		UnicodeClass = 65536,
		// Token: 0x040012CB RID: 4811
		AutoClass = 131072,
		// Token: 0x040012CC RID: 4812
		CustomFormatClass = 196608,
		// Token: 0x040012CD RID: 4813
		CustomFormatMask = 12582912,
		// Token: 0x040012CE RID: 4814
		BeforeFieldInit = 1048576,
		// Token: 0x040012CF RID: 4815
		ReservedMask = 264192,
		// Token: 0x040012D0 RID: 4816
		RTSpecialName = 2048,
		// Token: 0x040012D1 RID: 4817
		HasSecurity = 262144
	}
}
