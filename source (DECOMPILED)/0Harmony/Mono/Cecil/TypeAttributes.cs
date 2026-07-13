using System;

namespace Mono.Cecil
{
	// Token: 0x02000282 RID: 642
	[Flags]
	internal enum TypeAttributes : uint
	{
		// Token: 0x04000525 RID: 1317
		VisibilityMask = 7U,
		// Token: 0x04000526 RID: 1318
		NotPublic = 0U,
		// Token: 0x04000527 RID: 1319
		Public = 1U,
		// Token: 0x04000528 RID: 1320
		NestedPublic = 2U,
		// Token: 0x04000529 RID: 1321
		NestedPrivate = 3U,
		// Token: 0x0400052A RID: 1322
		NestedFamily = 4U,
		// Token: 0x0400052B RID: 1323
		NestedAssembly = 5U,
		// Token: 0x0400052C RID: 1324
		NestedFamANDAssem = 6U,
		// Token: 0x0400052D RID: 1325
		NestedFamORAssem = 7U,
		// Token: 0x0400052E RID: 1326
		LayoutMask = 24U,
		// Token: 0x0400052F RID: 1327
		AutoLayout = 0U,
		// Token: 0x04000530 RID: 1328
		SequentialLayout = 8U,
		// Token: 0x04000531 RID: 1329
		ExplicitLayout = 16U,
		// Token: 0x04000532 RID: 1330
		ClassSemanticMask = 32U,
		// Token: 0x04000533 RID: 1331
		Class = 0U,
		// Token: 0x04000534 RID: 1332
		Interface = 32U,
		// Token: 0x04000535 RID: 1333
		Abstract = 128U,
		// Token: 0x04000536 RID: 1334
		Sealed = 256U,
		// Token: 0x04000537 RID: 1335
		SpecialName = 1024U,
		// Token: 0x04000538 RID: 1336
		Import = 4096U,
		// Token: 0x04000539 RID: 1337
		Serializable = 8192U,
		// Token: 0x0400053A RID: 1338
		WindowsRuntime = 16384U,
		// Token: 0x0400053B RID: 1339
		StringFormatMask = 196608U,
		// Token: 0x0400053C RID: 1340
		AnsiClass = 0U,
		// Token: 0x0400053D RID: 1341
		UnicodeClass = 65536U,
		// Token: 0x0400053E RID: 1342
		AutoClass = 131072U,
		// Token: 0x0400053F RID: 1343
		BeforeFieldInit = 1048576U,
		// Token: 0x04000540 RID: 1344
		RTSpecialName = 2048U,
		// Token: 0x04000541 RID: 1345
		HasSecurity = 262144U,
		// Token: 0x04000542 RID: 1346
		Forwarder = 2097152U
	}
}
