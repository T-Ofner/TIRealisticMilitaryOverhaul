using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200035C RID: 860
	[ComVisible(true)]
	[Serializable]
	public enum FlowControl
	{
		// Token: 0x0400141C RID: 5148
		Branch,
		// Token: 0x0400141D RID: 5149
		Break,
		// Token: 0x0400141E RID: 5150
		Call,
		// Token: 0x0400141F RID: 5151
		Cond_Branch,
		// Token: 0x04001420 RID: 5152
		Meta,
		// Token: 0x04001421 RID: 5153
		Next,
		// Token: 0x04001422 RID: 5154
		[Obsolete("This API has been deprecated.")]
		Phi,
		// Token: 0x04001423 RID: 5155
		Return,
		// Token: 0x04001424 RID: 5156
		Throw
	}
}
