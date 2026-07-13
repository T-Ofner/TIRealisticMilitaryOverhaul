using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.IO
{
	// Token: 0x020003A3 RID: 931
	internal sealed class PinnedBufferMemoryStream : UnmanagedMemoryStream
	{
		// Token: 0x06002B40 RID: 11072 RVA: 0x0009A94F File Offset: 0x00098B4F
		[SecurityCritical]
		private PinnedBufferMemoryStream()
		{
		}

		// Token: 0x06002B41 RID: 11073 RVA: 0x0009A958 File Offset: 0x00098B58
		[SecurityCritical]
		internal unsafe PinnedBufferMemoryStream(byte[] array)
		{
			int num = array.Length;
			if (num == 0)
			{
				array = new byte[1];
				num = 0;
			}
			this._array = array;
			this._pinningHandle = new GCHandle(array, GCHandleType.Pinned);
			byte[] array2;
			byte* ptr;
			if ((array2 = this._array) == null || array2.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array2[0];
			}
			base.Initialize(ptr, (long)num, (long)num, FileAccess.Read, true);
			array2 = null;
		}

		// Token: 0x06002B42 RID: 11074 RVA: 0x0009A9BC File Offset: 0x00098BBC
		~PinnedBufferMemoryStream()
		{
			this.Dispose(false);
		}

		// Token: 0x06002B43 RID: 11075 RVA: 0x0009A9EC File Offset: 0x00098BEC
		[SecuritySafeCritical]
		protected override void Dispose(bool disposing)
		{
			if (this._isOpen)
			{
				this._pinningHandle.Free();
				this._isOpen = false;
			}
			base.Dispose(disposing);
		}

		// Token: 0x040016B4 RID: 5812
		private byte[] _array;

		// Token: 0x040016B5 RID: 5813
		private GCHandle _pinningHandle;
	}
}
