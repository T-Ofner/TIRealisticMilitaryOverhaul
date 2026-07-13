using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002F4 RID: 756
	[ComVisible(true)]
	[Serializable]
	public enum MethodImplAttributes
	{
		// Token: 0x0400127D RID: 4733
		CodeTypeMask = 3,
		// Token: 0x0400127E RID: 4734
		IL = 0,
		// Token: 0x0400127F RID: 4735
		Native,
		// Token: 0x04001280 RID: 4736
		OPTIL,
		// Token: 0x04001281 RID: 4737
		Runtime,
		// Token: 0x04001282 RID: 4738
		ManagedMask,
		// Token: 0x04001283 RID: 4739
		Unmanaged = 4,
		// Token: 0x04001284 RID: 4740
		Managed = 0,
		// Token: 0x04001285 RID: 4741
		ForwardRef = 16,
		// Token: 0x04001286 RID: 4742
		PreserveSig = 128,
		// Token: 0x04001287 RID: 4743
		InternalCall = 4096,
		// Token: 0x04001288 RID: 4744
		Synchronized = 32,
		// Token: 0x04001289 RID: 4745
		NoInlining = 8,
		// Token: 0x0400128A RID: 4746
		[ComVisible(false)]
		AggressiveInlining = 256,
		// Token: 0x0400128B RID: 4747
		NoOptimization = 64,
		// Token: 0x0400128C RID: 4748
		MaxMethodImplVal = 65535
	}
}
