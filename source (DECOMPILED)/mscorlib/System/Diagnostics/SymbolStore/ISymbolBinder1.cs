using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x02000A70 RID: 2672
	[ComVisible(true)]
	public interface ISymbolBinder1
	{
		// Token: 0x060061C6 RID: 25030
		ISymbolReader GetReader(IntPtr importer, string filename, string searchPath);
	}
}
