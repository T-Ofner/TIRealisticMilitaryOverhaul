using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200071D RID: 1821
	[Serializable]
	internal enum BinaryHeaderEnum
	{
		// Token: 0x040027EC RID: 10220
		SerializedStreamHeader,
		// Token: 0x040027ED RID: 10221
		Object,
		// Token: 0x040027EE RID: 10222
		ObjectWithMap,
		// Token: 0x040027EF RID: 10223
		ObjectWithMapAssemId,
		// Token: 0x040027F0 RID: 10224
		ObjectWithMapTyped,
		// Token: 0x040027F1 RID: 10225
		ObjectWithMapTypedAssemId,
		// Token: 0x040027F2 RID: 10226
		ObjectString,
		// Token: 0x040027F3 RID: 10227
		Array,
		// Token: 0x040027F4 RID: 10228
		MemberPrimitiveTyped,
		// Token: 0x040027F5 RID: 10229
		MemberReference,
		// Token: 0x040027F6 RID: 10230
		ObjectNull,
		// Token: 0x040027F7 RID: 10231
		MessageEnd,
		// Token: 0x040027F8 RID: 10232
		Assembly,
		// Token: 0x040027F9 RID: 10233
		ObjectNullMultiple256,
		// Token: 0x040027FA RID: 10234
		ObjectNullMultiple,
		// Token: 0x040027FB RID: 10235
		ArraySinglePrimitive,
		// Token: 0x040027FC RID: 10236
		ArraySingleObject,
		// Token: 0x040027FD RID: 10237
		ArraySingleString,
		// Token: 0x040027FE RID: 10238
		CrossAppDomainMap,
		// Token: 0x040027FF RID: 10239
		CrossAppDomainString,
		// Token: 0x04002800 RID: 10240
		CrossAppDomainAssembly,
		// Token: 0x04002801 RID: 10241
		MethodCall,
		// Token: 0x04002802 RID: 10242
		MethodReturn
	}
}
