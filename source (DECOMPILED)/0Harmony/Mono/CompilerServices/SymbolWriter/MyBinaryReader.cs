using System;
using System.IO;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x02000313 RID: 787
	internal class MyBinaryReader : BinaryReader
	{
		// Token: 0x060013CB RID: 5067 RVA: 0x0003446A File Offset: 0x0003266A
		public MyBinaryReader(Stream stream)
			: base(stream)
		{
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x0003EB64 File Offset: 0x0003CD64
		public int ReadLeb128()
		{
			return base.Read7BitEncodedInt();
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x0003EB6C File Offset: 0x0003CD6C
		public string ReadString(int offset)
		{
			long position = this.BaseStream.Position;
			this.BaseStream.Position = (long)offset;
			string text = this.ReadString();
			this.BaseStream.Position = position;
			return text;
		}
	}
}
