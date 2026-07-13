using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200092C RID: 2348
	[Obsolete]
	[Guid("b196b286-bab4-101a-b69c-00aa00341d07")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface UCOMIConnectionPoint
	{
		// Token: 0x06005703 RID: 22275
		void GetConnectionInterface(out Guid pIID);

		// Token: 0x06005704 RID: 22276
		void GetConnectionPointContainer(out UCOMIConnectionPointContainer ppCPC);

		// Token: 0x06005705 RID: 22277
		void Advise([MarshalAs(UnmanagedType.Interface)] object pUnkSink, out int pdwCookie);

		// Token: 0x06005706 RID: 22278
		void Unadvise(int dwCookie);

		// Token: 0x06005707 RID: 22279
		void EnumConnections(out UCOMIEnumConnections ppEnum);
	}
}
