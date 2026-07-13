using System;

namespace System.Reflection
{
	// Token: 0x020002EB RID: 747
	[Serializable]
	internal enum MetadataTokenType
	{
		// Token: 0x04001226 RID: 4646
		Module,
		// Token: 0x04001227 RID: 4647
		TypeRef = 16777216,
		// Token: 0x04001228 RID: 4648
		TypeDef = 33554432,
		// Token: 0x04001229 RID: 4649
		FieldDef = 67108864,
		// Token: 0x0400122A RID: 4650
		MethodDef = 100663296,
		// Token: 0x0400122B RID: 4651
		ParamDef = 134217728,
		// Token: 0x0400122C RID: 4652
		InterfaceImpl = 150994944,
		// Token: 0x0400122D RID: 4653
		MemberRef = 167772160,
		// Token: 0x0400122E RID: 4654
		CustomAttribute = 201326592,
		// Token: 0x0400122F RID: 4655
		Permission = 234881024,
		// Token: 0x04001230 RID: 4656
		Signature = 285212672,
		// Token: 0x04001231 RID: 4657
		Event = 335544320,
		// Token: 0x04001232 RID: 4658
		Property = 385875968,
		// Token: 0x04001233 RID: 4659
		ModuleRef = 436207616,
		// Token: 0x04001234 RID: 4660
		TypeSpec = 452984832,
		// Token: 0x04001235 RID: 4661
		Assembly = 536870912,
		// Token: 0x04001236 RID: 4662
		AssemblyRef = 587202560,
		// Token: 0x04001237 RID: 4663
		File = 637534208,
		// Token: 0x04001238 RID: 4664
		ExportedType = 654311424,
		// Token: 0x04001239 RID: 4665
		ManifestResource = 671088640,
		// Token: 0x0400123A RID: 4666
		GenericPar = 704643072,
		// Token: 0x0400123B RID: 4667
		MethodSpec = 721420288,
		// Token: 0x0400123C RID: 4668
		String = 1879048192,
		// Token: 0x0400123D RID: 4669
		Name = 1895825408,
		// Token: 0x0400123E RID: 4670
		BaseType = 1912602624,
		// Token: 0x0400123F RID: 4671
		Invalid = 2147483647
	}
}
