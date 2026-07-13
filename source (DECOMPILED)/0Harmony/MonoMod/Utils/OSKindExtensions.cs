using System;

namespace MonoMod.Utils
{
	// Token: 0x020008AB RID: 2219
	internal static class OSKindExtensions
	{
		// Token: 0x06002D8C RID: 11660 RVA: 0x0009DA56 File Offset: 0x0009BC56
		public static bool Is(this OSKind operatingSystem, OSKind test)
		{
			return operatingSystem.Has(test);
		}

		// Token: 0x06002D8D RID: 11661 RVA: 0x0009DA5F File Offset: 0x0009BC5F
		public static OSKind GetKernel(this OSKind operatingSystem)
		{
			return operatingSystem & (OSKind)31;
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x0009DA65 File Offset: 0x0009BC65
		public static int GetSubtypeId(this OSKind operatingSystem)
		{
			return (int)(operatingSystem >> 5);
		}
	}
}
