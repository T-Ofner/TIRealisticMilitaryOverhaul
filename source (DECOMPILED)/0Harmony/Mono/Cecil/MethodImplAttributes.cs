using System;

namespace Mono.Cecil
{
	// Token: 0x02000250 RID: 592
	[Flags]
	internal enum MethodImplAttributes : ushort
	{
		// Token: 0x040003DD RID: 989
		CodeTypeMask = 3,
		// Token: 0x040003DE RID: 990
		IL = 0,
		// Token: 0x040003DF RID: 991
		Native = 1,
		// Token: 0x040003E0 RID: 992
		OPTIL = 2,
		// Token: 0x040003E1 RID: 993
		Runtime = 3,
		// Token: 0x040003E2 RID: 994
		ManagedMask = 4,
		// Token: 0x040003E3 RID: 995
		Unmanaged = 4,
		// Token: 0x040003E4 RID: 996
		Managed = 0,
		// Token: 0x040003E5 RID: 997
		ForwardRef = 16,
		// Token: 0x040003E6 RID: 998
		PreserveSig = 128,
		// Token: 0x040003E7 RID: 999
		InternalCall = 4096,
		// Token: 0x040003E8 RID: 1000
		Synchronized = 32,
		// Token: 0x040003E9 RID: 1001
		NoOptimization = 64,
		// Token: 0x040003EA RID: 1002
		NoInlining = 8,
		// Token: 0x040003EB RID: 1003
		AggressiveInlining = 256,
		// Token: 0x040003EC RID: 1004
		AggressiveOptimization = 512
	}
}
