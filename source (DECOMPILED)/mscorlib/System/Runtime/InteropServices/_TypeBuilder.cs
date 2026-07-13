using System;
using System.Reflection.Emit;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000956 RID: 2390
	[ComVisible(true)]
	[CLSCompliant(false)]
	[Guid("7E5678EE-48B3-3F83-B076-C58543498A58")]
	[TypeLibImportClass(typeof(TypeBuilder))]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface _TypeBuilder
	{
		// Token: 0x06005926 RID: 22822
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x06005927 RID: 22823
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x06005928 RID: 22824
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x06005929 RID: 22825
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
