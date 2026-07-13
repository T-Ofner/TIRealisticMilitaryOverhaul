using System;
using System.Reflection.Emit;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000944 RID: 2372
	[Guid("CE1A3BF5-975E-30CC-97C9-1EF70F8F3993")]
	[TypeLibImportClass(typeof(FieldBuilder))]
	[ComVisible(true)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[CLSCompliant(false)]
	public interface _FieldBuilder
	{
		// Token: 0x060057EC RID: 22508
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x060057ED RID: 22509
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x060057EE RID: 22510
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x060057EF RID: 22511
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
