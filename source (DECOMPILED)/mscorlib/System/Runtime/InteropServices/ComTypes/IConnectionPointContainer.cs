using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000975 RID: 2421
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("B196B284-BAB4-101A-B69C-00AA00341D07")]
	[ComImport]
	public interface IConnectionPointContainer
	{
		// Token: 0x060059B3 RID: 22963
		void EnumConnectionPoints(out IEnumConnectionPoints ppEnum);

		// Token: 0x060059B4 RID: 22964
		void FindConnectionPoint([In] ref Guid riid, out IConnectionPoint ppCP);
	}
}
