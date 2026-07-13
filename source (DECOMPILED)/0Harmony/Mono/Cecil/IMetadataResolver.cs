using System;

namespace Mono.Cecil
{
	// Token: 0x02000247 RID: 583
	internal interface IMetadataResolver
	{
		// Token: 0x06000CD0 RID: 3280
		TypeDefinition Resolve(TypeReference type);

		// Token: 0x06000CD1 RID: 3281
		FieldDefinition Resolve(FieldReference field);

		// Token: 0x06000CD2 RID: 3282
		MethodDefinition Resolve(MethodReference method);
	}
}
