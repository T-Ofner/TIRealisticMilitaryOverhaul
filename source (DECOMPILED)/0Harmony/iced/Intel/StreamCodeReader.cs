using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x02000633 RID: 1587
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class StreamCodeReader : CodeReader
	{
		// Token: 0x06002219 RID: 8729 RVA: 0x0006E710 File Offset: 0x0006C910
		public StreamCodeReader(Stream stream)
		{
			this.Stream = stream;
		}

		// Token: 0x0600221A RID: 8730 RVA: 0x0006E71F File Offset: 0x0006C91F
		public override int ReadByte()
		{
			return this.Stream.ReadByte();
		}

		// Token: 0x04003361 RID: 13153
		public readonly Stream Stream;
	}
}
