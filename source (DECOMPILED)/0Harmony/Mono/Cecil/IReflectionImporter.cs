using System;
using System.Reflection;

namespace Mono.Cecil
{
	// Token: 0x02000237 RID: 567
	internal interface IReflectionImporter
	{
		// Token: 0x06000C55 RID: 3157
		AssemblyNameReference ImportReference(AssemblyName reference);

		// Token: 0x06000C56 RID: 3158
		TypeReference ImportReference(Type type, IGenericParameterProvider context);

		// Token: 0x06000C57 RID: 3159
		FieldReference ImportReference(FieldInfo field, IGenericParameterProvider context);

		// Token: 0x06000C58 RID: 3160
		MethodReference ImportReference(MethodBase method, IGenericParameterProvider context);
	}
}
