using System;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004F4 RID: 1268
	[Flags]
	internal enum RuntimeFeature
	{
		// Token: 0x04001158 RID: 4440
		None = 0,
		// Token: 0x04001159 RID: 4441
		PreciseGC = 1,
		// Token: 0x0400115A RID: 4442
		CompileMethodHook = 2,
		// Token: 0x0400115B RID: 4443
		ILDetour = 4,
		// Token: 0x0400115C RID: 4444
		GenericSharing = 8,
		// Token: 0x0400115D RID: 4445
		ListGenericInstantiations = 64,
		// Token: 0x0400115E RID: 4446
		DisableInlining = 16,
		// Token: 0x0400115F RID: 4447
		Uninlining = 32,
		// Token: 0x04001160 RID: 4448
		RequiresMethodPinning = 128,
		// Token: 0x04001161 RID: 4449
		RequiresMethodIdentification = 256,
		// Token: 0x04001162 RID: 4450
		RequiresBodyThunkWalking = 512,
		// Token: 0x04001163 RID: 4451
		HasKnownABI = 1024,
		// Token: 0x04001164 RID: 4452
		RequiresCustomMethodCompile = 2048
	}
}
