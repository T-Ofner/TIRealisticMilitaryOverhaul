using System;
using System.Reflection.Emit;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200094F RID: 2383
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[TypeLibImportClass(typeof(ParameterBuilder))]
	[ComVisible(true)]
	[CLSCompliant(false)]
	[Guid("36329EBA-F97A-3565-BC07-0ED5C6EF19FC")]
	public interface _ParameterBuilder
	{
		// Token: 0x06005883 RID: 22659
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x06005884 RID: 22660
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x06005885 RID: 22661
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x06005886 RID: 22662
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
