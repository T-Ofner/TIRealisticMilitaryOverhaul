using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002E6 RID: 742
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum ResourceLocation
	{
		// Token: 0x040011CF RID: 4559
		Embedded = 1,
		// Token: 0x040011D0 RID: 4560
		ContainedInAnotherAssembly = 2,
		// Token: 0x040011D1 RID: 4561
		ContainedInManifestFile = 4
	}
}
