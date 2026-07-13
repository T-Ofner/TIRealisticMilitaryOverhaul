using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008B3 RID: 2227
	[ComVisible(true)]
	[Obsolete("The IDispatchImplAttribute is deprecated.", false)]
	[Serializable]
	public enum IDispatchImplType
	{
		// Token: 0x04002C0B RID: 11275
		SystemDefinedImpl,
		// Token: 0x04002C0C RID: 11276
		InternalImpl,
		// Token: 0x04002C0D RID: 11277
		CompatibleImpl
	}
}
