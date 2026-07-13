using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x02000A79 RID: 2681
	[ComVisible(true)]
	[Serializable]
	public enum SymAddressKind
	{
		// Token: 0x040030D5 RID: 12501
		ILOffset = 1,
		// Token: 0x040030D6 RID: 12502
		NativeRVA,
		// Token: 0x040030D7 RID: 12503
		NativeRegister,
		// Token: 0x040030D8 RID: 12504
		NativeRegisterRelative,
		// Token: 0x040030D9 RID: 12505
		NativeOffset,
		// Token: 0x040030DA RID: 12506
		NativeRegisterRegister,
		// Token: 0x040030DB RID: 12507
		NativeRegisterStack,
		// Token: 0x040030DC RID: 12508
		NativeStackRegister,
		// Token: 0x040030DD RID: 12509
		BitField,
		// Token: 0x040030DE RID: 12510
		NativeSectionOffset
	}
}
