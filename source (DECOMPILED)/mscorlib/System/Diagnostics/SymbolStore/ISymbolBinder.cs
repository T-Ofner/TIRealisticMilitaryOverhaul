using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x02000A6F RID: 2671
	[ComVisible(true)]
	public interface ISymbolBinder
	{
		// Token: 0x060061C5 RID: 25029
		[Obsolete("This interface is not 64-bit clean.  Use ISymbolBinder1 instead")]
		ISymbolReader GetReader(int importer, string filename, string searchPath);
	}
}
