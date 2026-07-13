using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008E0 RID: 2272
	[ComVisible(true)]
	public interface ICustomAdapter
	{
		// Token: 0x06005572 RID: 21874
		[return: MarshalAs(UnmanagedType.IUnknown)]
		object GetUnderlyingObject();
	}
}
