using System;

namespace Mono.Cecil
{
	// Token: 0x0200024C RID: 588
	[Flags]
	internal enum MethodAttributes : ushort
	{
		// Token: 0x040003AA RID: 938
		MemberAccessMask = 7,
		// Token: 0x040003AB RID: 939
		CompilerControlled = 0,
		// Token: 0x040003AC RID: 940
		Private = 1,
		// Token: 0x040003AD RID: 941
		FamANDAssem = 2,
		// Token: 0x040003AE RID: 942
		Assembly = 3,
		// Token: 0x040003AF RID: 943
		Family = 4,
		// Token: 0x040003B0 RID: 944
		FamORAssem = 5,
		// Token: 0x040003B1 RID: 945
		Public = 6,
		// Token: 0x040003B2 RID: 946
		Static = 16,
		// Token: 0x040003B3 RID: 947
		Final = 32,
		// Token: 0x040003B4 RID: 948
		Virtual = 64,
		// Token: 0x040003B5 RID: 949
		HideBySig = 128,
		// Token: 0x040003B6 RID: 950
		VtableLayoutMask = 256,
		// Token: 0x040003B7 RID: 951
		ReuseSlot = 0,
		// Token: 0x040003B8 RID: 952
		NewSlot = 256,
		// Token: 0x040003B9 RID: 953
		CheckAccessOnOverride = 512,
		// Token: 0x040003BA RID: 954
		Abstract = 1024,
		// Token: 0x040003BB RID: 955
		SpecialName = 2048,
		// Token: 0x040003BC RID: 956
		PInvokeImpl = 8192,
		// Token: 0x040003BD RID: 957
		UnmanagedExport = 8,
		// Token: 0x040003BE RID: 958
		RTSpecialName = 4096,
		// Token: 0x040003BF RID: 959
		HasSecurity = 16384,
		// Token: 0x040003C0 RID: 960
		RequireSecObject = 32768
	}
}
