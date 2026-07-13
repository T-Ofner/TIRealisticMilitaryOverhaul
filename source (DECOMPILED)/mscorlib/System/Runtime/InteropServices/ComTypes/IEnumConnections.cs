using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000978 RID: 2424
	[Guid("B196B287-BAB4-101A-B69C-00AA00341D07")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IEnumConnections
	{
		// Token: 0x060059B9 RID: 22969
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] CONNECTDATA[] rgelt, IntPtr pceltFetched);

		// Token: 0x060059BA RID: 22970
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x060059BB RID: 22971
		void Reset();

		// Token: 0x060059BC RID: 22972
		void Clone(out IEnumConnections ppenum);
	}
}
