using System;
using System.Security;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008E4 RID: 2276
	[ComVisible(false)]
	public interface ICustomQueryInterface
	{
		// Token: 0x06005579 RID: 21881
		[SecurityCritical]
		CustomQueryInterfaceResult GetInterface([In] ref Guid iid, out IntPtr ppv);
	}
}
