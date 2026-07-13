using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000974 RID: 2420
	[Guid("B196B286-BAB4-101A-B69C-00AA00341D07")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IConnectionPoint
	{
		// Token: 0x060059AE RID: 22958
		void GetConnectionInterface(out Guid pIID);

		// Token: 0x060059AF RID: 22959
		void GetConnectionPointContainer(out IConnectionPointContainer ppCPC);

		// Token: 0x060059B0 RID: 22960
		void Advise([MarshalAs(UnmanagedType.Interface)] object pUnkSink, out int pdwCookie);

		// Token: 0x060059B1 RID: 22961
		void Unadvise(int dwCookie);

		// Token: 0x060059B2 RID: 22962
		void EnumConnections(out IEnumConnections ppEnum);
	}
}
