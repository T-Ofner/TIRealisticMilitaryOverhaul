using System;

namespace Mono.Cecil
{
	// Token: 0x02000264 RID: 612
	[Flags]
	internal enum ModuleCharacteristics
	{
		// Token: 0x04000473 RID: 1139
		HighEntropyVA = 32,
		// Token: 0x04000474 RID: 1140
		DynamicBase = 64,
		// Token: 0x04000475 RID: 1141
		NoSEH = 1024,
		// Token: 0x04000476 RID: 1142
		NXCompat = 256,
		// Token: 0x04000477 RID: 1143
		AppContainer = 4096,
		// Token: 0x04000478 RID: 1144
		TerminalServerAware = 32768
	}
}
