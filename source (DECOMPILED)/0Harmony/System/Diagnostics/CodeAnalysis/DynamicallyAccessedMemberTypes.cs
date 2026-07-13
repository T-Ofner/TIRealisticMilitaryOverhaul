using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020004AB RID: 1195
	[Flags]
	internal enum DynamicallyAccessedMemberTypes
	{
		// Token: 0x040010A5 RID: 4261
		None = 0,
		// Token: 0x040010A6 RID: 4262
		PublicParameterlessConstructor = 1,
		// Token: 0x040010A7 RID: 4263
		PublicConstructors = 3,
		// Token: 0x040010A8 RID: 4264
		NonPublicConstructors = 4,
		// Token: 0x040010A9 RID: 4265
		PublicMethods = 8,
		// Token: 0x040010AA RID: 4266
		NonPublicMethods = 16,
		// Token: 0x040010AB RID: 4267
		PublicFields = 32,
		// Token: 0x040010AC RID: 4268
		NonPublicFields = 64,
		// Token: 0x040010AD RID: 4269
		PublicNestedTypes = 128,
		// Token: 0x040010AE RID: 4270
		NonPublicNestedTypes = 256,
		// Token: 0x040010AF RID: 4271
		PublicProperties = 512,
		// Token: 0x040010B0 RID: 4272
		NonPublicProperties = 1024,
		// Token: 0x040010B1 RID: 4273
		PublicEvents = 2048,
		// Token: 0x040010B2 RID: 4274
		NonPublicEvents = 4096,
		// Token: 0x040010B3 RID: 4275
		All = -1
	}
}
