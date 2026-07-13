using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000916 RID: 2326
	[ComVisible(true)]
	[Serializable]
	public enum GCHandleType
	{
		// Token: 0x04002DA2 RID: 11682
		Weak,
		// Token: 0x04002DA3 RID: 11683
		WeakTrackResurrection,
		// Token: 0x04002DA4 RID: 11684
		Normal,
		// Token: 0x04002DA5 RID: 11685
		Pinned
	}
}
