using System;
using System.Runtime.Serialization;

namespace Mono.Cecil.Cil
{
	// Token: 0x02000304 RID: 772
	[Serializable]
	internal sealed class SymbolsNotMatchingException : InvalidOperationException
	{
		// Token: 0x060013A8 RID: 5032 RVA: 0x0003E669 File Offset: 0x0003C869
		public SymbolsNotMatchingException(string message)
			: base(message)
		{
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x0003E672 File Offset: 0x0003C872
		private SymbolsNotMatchingException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
