using System;

namespace Mono.Cecil
{
	// Token: 0x02000235 RID: 565
	internal interface IMetadataImporter
	{
		// Token: 0x06000C50 RID: 3152
		AssemblyNameReference ImportReference(AssemblyNameReference reference);

		// Token: 0x06000C51 RID: 3153
		TypeReference ImportReference(TypeReference type, IGenericParameterProvider context);

		// Token: 0x06000C52 RID: 3154
		FieldReference ImportReference(FieldReference field, IGenericParameterProvider context);

		// Token: 0x06000C53 RID: 3155
		MethodReference ImportReference(MethodReference method, IGenericParameterProvider context);
	}
}
