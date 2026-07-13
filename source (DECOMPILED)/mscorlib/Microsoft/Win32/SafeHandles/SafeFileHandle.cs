using System;
using System.IO;
using System.Security;

namespace Microsoft.Win32.SafeHandles
{
	// Token: 0x020000BF RID: 191
	[SecurityCritical]
	public sealed class SafeFileHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x0600063A RID: 1594 RVA: 0x00021E29 File Offset: 0x00020029
		private SafeFileHandle()
			: base(true)
		{
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00021E32 File Offset: 0x00020032
		public SafeFileHandle(IntPtr preexistingHandle, bool ownsHandle)
			: base(ownsHandle)
		{
			base.SetHandle(preexistingHandle);
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00021E44 File Offset: 0x00020044
		[SecurityCritical]
		protected override bool ReleaseHandle()
		{
			MonoIOError monoIOError;
			MonoIO.Close(this.handle, out monoIOError);
			return monoIOError == MonoIOError.ERROR_SUCCESS;
		}
	}
}
