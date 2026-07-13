using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000976 RID: 2422
	[Guid("B196B285-BAB4-101A-B69C-00AA00341D07")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IEnumConnectionPoints
	{
		// Token: 0x060059B5 RID: 22965
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] IConnectionPoint[] rgelt, IntPtr pceltFetched);

		// Token: 0x060059B6 RID: 22966
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x060059B7 RID: 22967
		void Reset();

		// Token: 0x060059B8 RID: 22968
		void Clone(out IEnumConnectionPoints ppenum);
	}
}
