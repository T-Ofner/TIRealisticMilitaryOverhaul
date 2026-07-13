using System;
using Unity.Collections;

namespace UnityEngine.Profiling.Experimental
{
	// Token: 0x02000257 RID: 599
	public struct DebugScreenCapture
	{
		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060019F1 RID: 6641 RVA: 0x000297D5 File Offset: 0x000279D5
		// (set) Token: 0x060019F2 RID: 6642 RVA: 0x000297DD File Offset: 0x000279DD
		public NativeArray<byte> rawImageDataReference { readonly get; set; }

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060019F3 RID: 6643 RVA: 0x000297E6 File Offset: 0x000279E6
		// (set) Token: 0x060019F4 RID: 6644 RVA: 0x000297EE File Offset: 0x000279EE
		public TextureFormat imageFormat { readonly get; set; }

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060019F5 RID: 6645 RVA: 0x000297F7 File Offset: 0x000279F7
		// (set) Token: 0x060019F6 RID: 6646 RVA: 0x000297FF File Offset: 0x000279FF
		public int width { readonly get; set; }

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060019F7 RID: 6647 RVA: 0x00029808 File Offset: 0x00027A08
		// (set) Token: 0x060019F8 RID: 6648 RVA: 0x00029810 File Offset: 0x00027A10
		public int height { readonly get; set; }
	}
}
