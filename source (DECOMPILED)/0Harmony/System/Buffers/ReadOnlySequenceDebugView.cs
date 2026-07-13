using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Buffers
{
	// Token: 0x0200047C RID: 1148
	internal sealed class ReadOnlySequenceDebugView<[Nullable(2)] T>
	{
		// Token: 0x06001939 RID: 6457 RVA: 0x000530E0 File Offset: 0x000512E0
		public ReadOnlySequenceDebugView([Nullable(new byte[] { 0, 1 })] ReadOnlySequence<T> sequence)
		{
			this._array = (in sequence).ToArray<T>();
			int num = 0;
			foreach (global::System.ReadOnlyMemory<T> readOnlyMemory in sequence)
			{
				num++;
			}
			global::System.ReadOnlyMemory<T>[] array = new global::System.ReadOnlyMemory<T>[num];
			int num2 = 0;
			foreach (global::System.ReadOnlyMemory<T> readOnlyMemory2 in sequence)
			{
				array[num2] = readOnlyMemory2;
				num2++;
			}
			this._segments = new ReadOnlySequenceDebugView<T>.ReadOnlySequenceDebugViewSegments
			{
				Segments = array
			};
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x0600193A RID: 6458 RVA: 0x0005316B File Offset: 0x0005136B
		public ReadOnlySequenceDebugView<T>.ReadOnlySequenceDebugViewSegments BufferSegments
		{
			get
			{
				return this._segments;
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x0600193B RID: 6459 RVA: 0x00053173 File Offset: 0x00051373
		[Nullable(1)]
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			[NullableContext(1)]
			get
			{
				return this._array;
			}
		}

		// Token: 0x0400105D RID: 4189
		[Nullable(1)]
		private readonly T[] _array;

		// Token: 0x0400105E RID: 4190
		private readonly ReadOnlySequenceDebugView<T>.ReadOnlySequenceDebugViewSegments _segments;

		// Token: 0x0200047D RID: 1149
		[DebuggerDisplay("Count: {Segments.Length}", Name = "Segments")]
		public struct ReadOnlySequenceDebugViewSegments
		{
			// Token: 0x170005A3 RID: 1443
			// (get) Token: 0x0600193C RID: 6460 RVA: 0x0005317B File Offset: 0x0005137B
			// (set) Token: 0x0600193D RID: 6461 RVA: 0x00053183 File Offset: 0x00051383
			[Nullable(new byte[] { 1, 0, 1 })]
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public global::System.ReadOnlyMemory<T>[] Segments
			{
				[return: Nullable(new byte[] { 1, 0, 1 })]
				readonly get;
				[param: Nullable(new byte[] { 1, 0, 1 })]
				set;
			}
		}
	}
}
