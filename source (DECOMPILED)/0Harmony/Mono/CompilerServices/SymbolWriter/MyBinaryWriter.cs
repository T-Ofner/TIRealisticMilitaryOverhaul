using System;
using System.IO;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x02000312 RID: 786
	internal sealed class MyBinaryWriter : BinaryWriter
	{
		// Token: 0x060013C9 RID: 5065 RVA: 0x000344EF File Offset: 0x000326EF
		public MyBinaryWriter(Stream stream)
			: base(stream)
		{
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x0003EB5B File Offset: 0x0003CD5B
		public void WriteLeb128(int value)
		{
			base.Write7BitEncodedInt(value);
		}
	}
}
