using System;
using UnityEngine.Bindings;

namespace UnityEngine.Rendering
{
	// Token: 0x02000373 RID: 883
	[NativeHeader("Runtime/GfxDevice/GfxDeviceTypes.h")]
	public enum BlendOp
	{
		// Token: 0x040009B7 RID: 2487
		Add,
		// Token: 0x040009B8 RID: 2488
		Subtract,
		// Token: 0x040009B9 RID: 2489
		ReverseSubtract,
		// Token: 0x040009BA RID: 2490
		Min,
		// Token: 0x040009BB RID: 2491
		Max,
		// Token: 0x040009BC RID: 2492
		LogicalClear,
		// Token: 0x040009BD RID: 2493
		LogicalSet,
		// Token: 0x040009BE RID: 2494
		LogicalCopy,
		// Token: 0x040009BF RID: 2495
		LogicalCopyInverted,
		// Token: 0x040009C0 RID: 2496
		LogicalNoop,
		// Token: 0x040009C1 RID: 2497
		LogicalInvert,
		// Token: 0x040009C2 RID: 2498
		LogicalAnd,
		// Token: 0x040009C3 RID: 2499
		LogicalNand,
		// Token: 0x040009C4 RID: 2500
		LogicalOr,
		// Token: 0x040009C5 RID: 2501
		LogicalNor,
		// Token: 0x040009C6 RID: 2502
		LogicalXor,
		// Token: 0x040009C7 RID: 2503
		LogicalEquivalence,
		// Token: 0x040009C8 RID: 2504
		LogicalAndReverse,
		// Token: 0x040009C9 RID: 2505
		LogicalAndInverted,
		// Token: 0x040009CA RID: 2506
		LogicalOrReverse,
		// Token: 0x040009CB RID: 2507
		LogicalOrInverted,
		// Token: 0x040009CC RID: 2508
		Multiply,
		// Token: 0x040009CD RID: 2509
		Screen,
		// Token: 0x040009CE RID: 2510
		Overlay,
		// Token: 0x040009CF RID: 2511
		Darken,
		// Token: 0x040009D0 RID: 2512
		Lighten,
		// Token: 0x040009D1 RID: 2513
		ColorDodge,
		// Token: 0x040009D2 RID: 2514
		ColorBurn,
		// Token: 0x040009D3 RID: 2515
		HardLight,
		// Token: 0x040009D4 RID: 2516
		SoftLight,
		// Token: 0x040009D5 RID: 2517
		Difference,
		// Token: 0x040009D6 RID: 2518
		Exclusion,
		// Token: 0x040009D7 RID: 2519
		HSLHue,
		// Token: 0x040009D8 RID: 2520
		HSLSaturation,
		// Token: 0x040009D9 RID: 2521
		HSLColor,
		// Token: 0x040009DA RID: 2522
		HSLLuminosity
	}
}
