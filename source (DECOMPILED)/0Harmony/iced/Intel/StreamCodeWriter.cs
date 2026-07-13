using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x02000634 RID: 1588
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class StreamCodeWriter : CodeWriter
	{
		// Token: 0x0600221B RID: 8731 RVA: 0x0006E72C File Offset: 0x0006C92C
		public StreamCodeWriter(Stream stream)
		{
			this.Stream = stream;
		}

		// Token: 0x0600221C RID: 8732 RVA: 0x0006E73B File Offset: 0x0006C93B
		public override void WriteByte(byte value)
		{
			this.Stream.WriteByte(value);
		}

		// Token: 0x04003362 RID: 13154
		public readonly Stream Stream;
	}
}
