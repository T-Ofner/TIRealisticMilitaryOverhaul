using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008A7 RID: 2215
	[ComVisible(true)]
	[Serializable]
	public enum ComInterfaceType
	{
		// Token: 0x04002BFA RID: 11258
		InterfaceIsDual,
		// Token: 0x04002BFB RID: 11259
		InterfaceIsIUnknown,
		// Token: 0x04002BFC RID: 11260
		InterfaceIsIDispatch,
		// Token: 0x04002BFD RID: 11261
		[ComVisible(false)]
		InterfaceIsIInspectable
	}
}
