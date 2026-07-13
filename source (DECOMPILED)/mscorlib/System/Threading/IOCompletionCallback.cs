using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Threading
{
	// Token: 0x0200048B RID: 1163
	// (Invoke) Token: 0x0600370A RID: 14090
	[CLSCompliant(false)]
	[SecurityCritical]
	[ComVisible(true)]
	public unsafe delegate void IOCompletionCallback(uint errorCode, uint numBytes, NativeOverlapped* pOVERLAP);
}
