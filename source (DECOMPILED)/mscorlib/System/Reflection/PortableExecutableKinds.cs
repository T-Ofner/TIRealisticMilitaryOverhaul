using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x0200033C RID: 828
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum PortableExecutableKinds
	{
		// Token: 0x0400136F RID: 4975
		NotAPortableExecutableImage = 0,
		// Token: 0x04001370 RID: 4976
		ILOnly = 1,
		// Token: 0x04001371 RID: 4977
		Required32Bit = 2,
		// Token: 0x04001372 RID: 4978
		PE32Plus = 4,
		// Token: 0x04001373 RID: 4979
		Unmanaged32Bit = 8,
		// Token: 0x04001374 RID: 4980
		Preferred32Bit = 16
	}
}
