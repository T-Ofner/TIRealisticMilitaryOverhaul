using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.BlockEncoderInternal
{
	// Token: 0x020007AC RID: 1964
	internal sealed class CodeWriterImpl : CodeWriter
	{
		// Token: 0x06002550 RID: 9552 RVA: 0x00081246 File Offset: 0x0007F446
		[NullableContext(1)]
		public CodeWriterImpl(CodeWriter codeWriter)
		{
			if (codeWriter == null)
			{
				ThrowHelper.ThrowArgumentNullException_codeWriter();
			}
			this.codeWriter = codeWriter;
		}

		// Token: 0x06002551 RID: 9553 RVA: 0x0008125D File Offset: 0x0007F45D
		public override void WriteByte(byte value)
		{
			this.BytesWritten += 1U;
			this.codeWriter.WriteByte(value);
		}

		// Token: 0x04003894 RID: 14484
		public uint BytesWritten;

		// Token: 0x04003895 RID: 14485
		private readonly CodeWriter codeWriter;
	}
}
