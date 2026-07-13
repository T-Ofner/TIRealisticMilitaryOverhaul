using System;

namespace Mono.Cecil
{
	// Token: 0x0200026C RID: 620
	[Flags]
	internal enum PInvokeAttributes : ushort
	{
		// Token: 0x040004B6 RID: 1206
		NoMangle = 1,
		// Token: 0x040004B7 RID: 1207
		CharSetMask = 6,
		// Token: 0x040004B8 RID: 1208
		CharSetNotSpec = 0,
		// Token: 0x040004B9 RID: 1209
		CharSetAnsi = 2,
		// Token: 0x040004BA RID: 1210
		CharSetUnicode = 4,
		// Token: 0x040004BB RID: 1211
		CharSetAuto = 6,
		// Token: 0x040004BC RID: 1212
		SupportsLastError = 64,
		// Token: 0x040004BD RID: 1213
		CallConvMask = 1792,
		// Token: 0x040004BE RID: 1214
		CallConvWinapi = 256,
		// Token: 0x040004BF RID: 1215
		CallConvCdecl = 512,
		// Token: 0x040004C0 RID: 1216
		CallConvStdCall = 768,
		// Token: 0x040004C1 RID: 1217
		CallConvThiscall = 1024,
		// Token: 0x040004C2 RID: 1218
		CallConvFastcall = 1280,
		// Token: 0x040004C3 RID: 1219
		BestFitMask = 48,
		// Token: 0x040004C4 RID: 1220
		BestFitEnabled = 16,
		// Token: 0x040004C5 RID: 1221
		BestFitDisabled = 32,
		// Token: 0x040004C6 RID: 1222
		ThrowOnUnmappableCharMask = 12288,
		// Token: 0x040004C7 RID: 1223
		ThrowOnUnmappableCharEnabled = 4096,
		// Token: 0x040004C8 RID: 1224
		ThrowOnUnmappableCharDisabled = 8192
	}
}
