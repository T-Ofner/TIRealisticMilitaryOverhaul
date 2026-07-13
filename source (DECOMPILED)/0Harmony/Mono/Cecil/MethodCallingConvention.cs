using System;

namespace Mono.Cecil
{
	// Token: 0x0200024D RID: 589
	internal enum MethodCallingConvention : byte
	{
		// Token: 0x040003C2 RID: 962
		Default,
		// Token: 0x040003C3 RID: 963
		C,
		// Token: 0x040003C4 RID: 964
		StdCall,
		// Token: 0x040003C5 RID: 965
		ThisCall,
		// Token: 0x040003C6 RID: 966
		FastCall,
		// Token: 0x040003C7 RID: 967
		VarArg,
		// Token: 0x040003C8 RID: 968
		Unmanaged = 9,
		// Token: 0x040003C9 RID: 969
		Generic = 16
	}
}
