using System;
using System.Reflection.Emit;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200093A RID: 2362
	[TypeLibImportClass(typeof(AssemblyBuilder))]
	[ComVisible(true)]
	[CLSCompliant(false)]
	[Guid("BEBB2505-8B54-3443-AEAD-142A16DD9CC7")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface _AssemblyBuilder
	{
		// Token: 0x06005782 RID: 22402
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x06005783 RID: 22403
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x06005784 RID: 22404
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x06005785 RID: 22405
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
