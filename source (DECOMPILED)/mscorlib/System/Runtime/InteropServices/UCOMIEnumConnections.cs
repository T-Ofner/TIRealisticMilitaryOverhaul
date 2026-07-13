using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008F3 RID: 2291
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IEnumConnections instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Guid("B196B287-BAB4-101A-B69C-00AA00341D07")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface UCOMIEnumConnections
	{
		// Token: 0x060055B8 RID: 21944
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] CONNECTDATA[] rgelt, out int pceltFetched);

		// Token: 0x060055B9 RID: 21945
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x060055BA RID: 21946
		[PreserveSig]
		void Reset();

		// Token: 0x060055BB RID: 21947
		void Clone(out UCOMIEnumConnections ppenum);
	}
}
