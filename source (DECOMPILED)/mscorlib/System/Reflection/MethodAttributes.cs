using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002F0 RID: 752
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum MethodAttributes
	{
		// Token: 0x04001251 RID: 4689
		MemberAccessMask = 7,
		// Token: 0x04001252 RID: 4690
		PrivateScope = 0,
		// Token: 0x04001253 RID: 4691
		Private = 1,
		// Token: 0x04001254 RID: 4692
		FamANDAssem = 2,
		// Token: 0x04001255 RID: 4693
		Assembly = 3,
		// Token: 0x04001256 RID: 4694
		Family = 4,
		// Token: 0x04001257 RID: 4695
		FamORAssem = 5,
		// Token: 0x04001258 RID: 4696
		Public = 6,
		// Token: 0x04001259 RID: 4697
		Static = 16,
		// Token: 0x0400125A RID: 4698
		Final = 32,
		// Token: 0x0400125B RID: 4699
		Virtual = 64,
		// Token: 0x0400125C RID: 4700
		HideBySig = 128,
		// Token: 0x0400125D RID: 4701
		CheckAccessOnOverride = 512,
		// Token: 0x0400125E RID: 4702
		VtableLayoutMask = 256,
		// Token: 0x0400125F RID: 4703
		ReuseSlot = 0,
		// Token: 0x04001260 RID: 4704
		NewSlot = 256,
		// Token: 0x04001261 RID: 4705
		Abstract = 1024,
		// Token: 0x04001262 RID: 4706
		SpecialName = 2048,
		// Token: 0x04001263 RID: 4707
		PinvokeImpl = 8192,
		// Token: 0x04001264 RID: 4708
		UnmanagedExport = 8,
		// Token: 0x04001265 RID: 4709
		RTSpecialName = 4096,
		// Token: 0x04001266 RID: 4710
		ReservedMask = 53248,
		// Token: 0x04001267 RID: 4711
		HasSecurity = 16384,
		// Token: 0x04001268 RID: 4712
		RequireSecObject = 32768
	}
}
