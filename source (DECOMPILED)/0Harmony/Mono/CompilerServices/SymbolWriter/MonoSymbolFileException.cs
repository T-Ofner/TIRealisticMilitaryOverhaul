using System;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x02000311 RID: 785
	internal class MonoSymbolFileException : Exception
	{
		// Token: 0x060013C6 RID: 5062 RVA: 0x0000CA1E File Offset: 0x0000AC1E
		public MonoSymbolFileException()
		{
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x0003EB4C File Offset: 0x0003CD4C
		public MonoSymbolFileException(string message, params object[] args)
			: base(string.Format(message, args))
		{
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x0000CA2F File Offset: 0x0000AC2F
		public MonoSymbolFileException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
