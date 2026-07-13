using System;
using System.Runtime.InteropServices;

namespace System.IO
{
	// Token: 0x020003DB RID: 987
	internal class HGlobalUnmanagedMemoryStream : UnmanagedMemoryStream
	{
		// Token: 0x06002E77 RID: 11895 RVA: 0x000A61D3 File Offset: 0x000A43D3
		public unsafe HGlobalUnmanagedMemoryStream(byte* pointer, long length, IntPtr ptr)
			: base(pointer, length, length, FileAccess.ReadWrite)
		{
			this.ptr = ptr;
		}

		// Token: 0x06002E78 RID: 11896 RVA: 0x000A61E6 File Offset: 0x000A43E6
		protected override void Dispose(bool disposing)
		{
			if (this._isOpen)
			{
				Marshal.FreeHGlobal(this.ptr);
			}
			base.Dispose(disposing);
		}

		// Token: 0x04001815 RID: 6165
		private IntPtr ptr;
	}
}
