using System;
using System.Runtime.CompilerServices;

namespace System.Buffers
{
	// Token: 0x0200047E RID: 1150
	internal abstract class ReadOnlySequenceSegment<[Nullable(2)] T>
	{
		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x0600193E RID: 6462 RVA: 0x0005318C File Offset: 0x0005138C
		// (set) Token: 0x0600193F RID: 6463 RVA: 0x00053194 File Offset: 0x00051394
		[Nullable(new byte[] { 0, 1 })]
		public global::System.ReadOnlyMemory<T> Memory
		{
			[return: Nullable(new byte[] { 0, 1 })]
			get;
			[param: Nullable(new byte[] { 0, 1 })]
			protected set;
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001940 RID: 6464 RVA: 0x0005319D File Offset: 0x0005139D
		// (set) Token: 0x06001941 RID: 6465 RVA: 0x000531A5 File Offset: 0x000513A5
		[Nullable(new byte[] { 2, 1 })]
		public ReadOnlySequenceSegment<T> Next
		{
			[return: Nullable(new byte[] { 2, 1 })]
			get;
			[param: Nullable(new byte[] { 2, 1 })]
			protected set;
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06001942 RID: 6466 RVA: 0x000531AE File Offset: 0x000513AE
		// (set) Token: 0x06001943 RID: 6467 RVA: 0x000531B6 File Offset: 0x000513B6
		public long RunningIndex { get; protected set; }
	}
}
