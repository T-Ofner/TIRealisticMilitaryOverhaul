using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x02000301 RID: 769
	internal interface ISymbolReader : IDisposable
	{
		// Token: 0x060013A1 RID: 5025
		ISymbolWriterProvider GetWriterProvider();

		// Token: 0x060013A2 RID: 5026
		bool ProcessDebugHeader(ImageDebugHeader header);

		// Token: 0x060013A3 RID: 5027
		MethodDebugInformation Read(MethodDefinition method);
	}
}
