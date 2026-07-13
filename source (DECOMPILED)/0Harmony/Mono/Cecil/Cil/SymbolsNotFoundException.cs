using System;
using System.IO;
using System.Runtime.Serialization;

namespace Mono.Cecil.Cil
{
	// Token: 0x02000303 RID: 771
	[Serializable]
	internal sealed class SymbolsNotFoundException : FileNotFoundException
	{
		// Token: 0x060013A6 RID: 5030 RVA: 0x0003E660 File Offset: 0x0003C860
		public SymbolsNotFoundException(string message)
			: base(message)
		{
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x00026902 File Offset: 0x00024B02
		private SymbolsNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
