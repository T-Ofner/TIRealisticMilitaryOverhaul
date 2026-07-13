using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x02000308 RID: 776
	internal interface ISymbolWriter : IDisposable
	{
		// Token: 0x060013B3 RID: 5043
		ISymbolReaderProvider GetReaderProvider();

		// Token: 0x060013B4 RID: 5044
		ImageDebugHeader GetDebugHeader();

		// Token: 0x060013B5 RID: 5045
		void Write(MethodDebugInformation info);

		// Token: 0x060013B6 RID: 5046
		void Write();
	}
}
