using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000451 RID: 1105
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class MemoryDebugView<[Nullable(2)] T>
	{
		// Token: 0x0600177A RID: 6010 RVA: 0x0004B4E8 File Offset: 0x000496E8
		public MemoryDebugView([Nullable(new byte[] { 0, 1 })] global::System.Memory<T> memory)
		{
			this._memory = memory;
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x0004B4FC File Offset: 0x000496FC
		public MemoryDebugView([Nullable(new byte[] { 0, 1 })] global::System.ReadOnlyMemory<T> memory)
		{
			this._memory = memory;
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x0600177C RID: 6012 RVA: 0x0004B50B File Offset: 0x0004970B
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				return this._memory.ToArray();
			}
		}

		// Token: 0x04001003 RID: 4099
		[Nullable(new byte[] { 0, 1 })]
		private readonly global::System.ReadOnlyMemory<T> _memory;
	}
}
