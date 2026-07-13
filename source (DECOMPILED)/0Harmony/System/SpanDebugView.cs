using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000458 RID: 1112
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class SpanDebugView<[Nullable(2)] T>
	{
		// Token: 0x0600181F RID: 6175 RVA: 0x0004DE5D File Offset: 0x0004C05D
		public SpanDebugView([Nullable(new byte[] { 0, 1 })] global::System.Span<T> span)
		{
			this._array = span.ToArray();
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x0004DE72 File Offset: 0x0004C072
		public SpanDebugView([Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> span)
		{
			this._array = span.ToArray();
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06001821 RID: 6177 RVA: 0x0004DE87 File Offset: 0x0004C087
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				return this._array;
			}
		}

		// Token: 0x04001012 RID: 4114
		private readonly T[] _array;
	}
}
