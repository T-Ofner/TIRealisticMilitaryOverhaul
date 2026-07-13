using System;
using System.Runtime.CompilerServices;
using Mono.Cecil;

namespace MonoMod.Utils
{
	// Token: 0x0200088E RID: 2190
	// (Invoke) Token: 0x06002CE9 RID: 11497
	internal delegate IMetadataTokenProvider Relinker(IMetadataTokenProvider mtp, [Nullable(2)] IGenericParameterProvider context);
}
