using System;
using System.Reflection.Emit;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200094A RID: 2378
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComVisible(true)]
	[Guid("007D8A14-FDF3-363E-9A0B-FEC0618260A2")]
	[TypeLibImportClass(typeof(MethodBuilder))]
	[CLSCompliant(false)]
	public interface _MethodBuilder
	{
		// Token: 0x0600584D RID: 22605
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x0600584E RID: 22606
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x0600584F RID: 22607
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x06005850 RID: 22608
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
