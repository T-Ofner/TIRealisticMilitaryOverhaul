using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200093C RID: 2364
	[ComVisible(true)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[CLSCompliant(false)]
	[Guid("917B14D0-2D9E-38B8-92A9-381ACF52F7C0")]
	[TypeLibImportClass(typeof(Attribute))]
	public interface _Attribute
	{
		// Token: 0x0600578A RID: 22410
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x0600578B RID: 22411
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x0600578C RID: 22412
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x0600578D RID: 22413
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
