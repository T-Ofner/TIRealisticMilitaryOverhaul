using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x02000A72 RID: 2674
	[ComVisible(true)]
	public interface ISymbolDocumentWriter
	{
		// Token: 0x060061D1 RID: 25041
		void SetCheckSum(Guid algorithmId, byte[] checkSum);

		// Token: 0x060061D2 RID: 25042
		void SetSource(byte[] source);
	}
}
