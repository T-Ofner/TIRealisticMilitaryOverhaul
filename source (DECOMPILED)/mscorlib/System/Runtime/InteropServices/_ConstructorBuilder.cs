using System;
using System.Reflection.Emit;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200093D RID: 2365
	[TypeLibImportClass(typeof(ConstructorBuilder))]
	[ComVisible(true)]
	[CLSCompliant(false)]
	[Guid("ED3E4384-D7E2-3FA7-8FFD-8940D330519A")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface _ConstructorBuilder
	{
		// Token: 0x0600578E RID: 22414
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x0600578F RID: 22415
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x06005790 RID: 22416
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x06005791 RID: 22417
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
