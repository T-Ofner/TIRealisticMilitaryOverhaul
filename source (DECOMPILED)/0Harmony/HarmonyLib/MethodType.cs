using System;

namespace HarmonyLib
{
	// Token: 0x02000045 RID: 69
	public enum MethodType
	{
		// Token: 0x040000EC RID: 236
		Normal,
		// Token: 0x040000ED RID: 237
		Getter,
		// Token: 0x040000EE RID: 238
		Setter,
		// Token: 0x040000EF RID: 239
		Constructor,
		// Token: 0x040000F0 RID: 240
		StaticConstructor,
		// Token: 0x040000F1 RID: 241
		Enumerator,
		// Token: 0x040000F2 RID: 242
		Async
	}
}
