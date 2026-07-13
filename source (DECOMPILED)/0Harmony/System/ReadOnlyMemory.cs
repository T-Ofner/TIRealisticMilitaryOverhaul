using System;
using System.Buffers;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x02000453 RID: 1107
	[NullableContext(2)]
	[Nullable(0)]
	[DebuggerTypeProxy(typeof(MemoryDebugView<>))]
	[DebuggerDisplay("{ToString(),raw}")]
	internal readonly struct ReadOnlyMemory<T>
	{
		// Token: 0x060017CF RID: 6095 RVA: 0x0004CED0 File Offset: 0x0004B0D0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ReadOnlyMemory([Nullable(new byte[] { 2, 1 })] T[] array)
		{
			if (array == null)
			{
				this = default(global::System.ReadOnlyMemory<T>);
				return;
			}
			this._object = array;
			this._index = 0;
			this._length = array.Length;
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x0004CEF4 File Offset: 0x0004B0F4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ReadOnlyMemory([Nullable(new byte[] { 2, 1 })] T[] array, int start, int length)
		{
			if (array == null)
			{
				if (start != 0 || length != 0)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException();
				}
				this = default(global::System.ReadOnlyMemory<T>);
				return;
			}
			if (start > array.Length || length > array.Length - start)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException();
			}
			this._object = array;
			this._index = start;
			this._length = length;
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x0004CF34 File Offset: 0x0004B134
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ReadOnlyMemory(object obj, int start, int length)
		{
			this._object = obj;
			this._index = start;
			this._length = length;
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x0004CF4B File Offset: 0x0004B14B
		[return: Nullable(new byte[] { 0, 1 })]
		public static implicit operator global::System.ReadOnlyMemory<T>([Nullable(new byte[] { 2, 1 })] T[] array)
		{
			return new global::System.ReadOnlyMemory<T>(array);
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x0004CF53 File Offset: 0x0004B153
		[return: Nullable(new byte[] { 0, 1 })]
		public static implicit operator global::System.ReadOnlyMemory<T>([Nullable(new byte[] { 0, 1 })] ArraySegment<T> segment)
		{
			return new global::System.ReadOnlyMemory<T>(segment.Array, segment.Offset, segment.Count);
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x060017D4 RID: 6100 RVA: 0x0004CF70 File Offset: 0x0004B170
		[Nullable(new byte[] { 0, 1 })]
		public static global::System.ReadOnlyMemory<T> Empty
		{
			[return: Nullable(new byte[] { 0, 1 })]
			get
			{
				return default(global::System.ReadOnlyMemory<T>);
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x060017D5 RID: 6101 RVA: 0x0004CF86 File Offset: 0x0004B186
		public int Length
		{
			get
			{
				return this._length & int.MaxValue;
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x060017D6 RID: 6102 RVA: 0x0004CF94 File Offset: 0x0004B194
		public bool IsEmpty
		{
			get
			{
				return (this._length & int.MaxValue) == 0;
			}
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x0004CFA8 File Offset: 0x0004B1A8
		[NullableContext(1)]
		public override string ToString()
		{
			if (!(typeof(T) == typeof(char)))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
				defaultInterpolatedStringHandler.AppendLiteral("System.ReadOnlyMemory<");
				defaultInterpolatedStringHandler.AppendFormatted(typeof(T).Name);
				defaultInterpolatedStringHandler.AppendLiteral(">[");
				defaultInterpolatedStringHandler.AppendFormatted<int>(this._length & int.MaxValue);
				defaultInterpolatedStringHandler.AppendLiteral("]");
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string text = this._object as string;
			if (text == null)
			{
				return this.Span.ToString();
			}
			return text.Substring(this._index, this._length & int.MaxValue);
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x0004D06C File Offset: 0x0004B26C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		public global::System.ReadOnlyMemory<T> Slice(int start)
		{
			int length = this._length;
			int num = length & int.MaxValue;
			if (start > num)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			return new global::System.ReadOnlyMemory<T>(this._object, this._index + start, length - start);
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x0004D0A8 File Offset: 0x0004B2A8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		public global::System.ReadOnlyMemory<T> Slice(int start, int length)
		{
			int length2 = this._length;
			int num = this._length & int.MaxValue;
			if (start > num || length > num - start)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			return new global::System.ReadOnlyMemory<T>(this._object, this._index + start, length | (length2 & int.MinValue));
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x060017DA RID: 6106 RVA: 0x0004D0F8 File Offset: 0x0004B2F8
		[Nullable(new byte[] { 0, 1 })]
		public global::System.ReadOnlySpan<T> Span
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[return: Nullable(new byte[] { 0, 1 })]
			get
			{
				if (this._index < 0)
				{
					return ((MemoryManager<T>)this._object).GetSpan().Slice(this._index & int.MaxValue, this._length);
				}
				if (typeof(T) == typeof(char))
				{
					string text = this._object as string;
					if (text != null)
					{
						return new global::System.ReadOnlySpan<T>(text, (IntPtr)RuntimeHelpers.OffsetToStringData, text.Length).Slice(this._index, this._length);
					}
				}
				if (this._object != null)
				{
					return new global::System.ReadOnlySpan<T>((T[])this._object, this._index, this._length & int.MaxValue);
				}
				return default(global::System.ReadOnlySpan<T>);
			}
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x0004D1C4 File Offset: 0x0004B3C4
		public void CopyTo([Nullable(new byte[] { 0, 1 })] global::System.Memory<T> destination)
		{
			this.Span.CopyTo(destination.Span);
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x0004D1E8 File Offset: 0x0004B3E8
		public bool TryCopyTo([Nullable(new byte[] { 0, 1 })] global::System.Memory<T> destination)
		{
			return this.Span.TryCopyTo(destination.Span);
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x0004D20C File Offset: 0x0004B40C
		public unsafe global::System.Buffers.MemoryHandle Pin()
		{
			if (this._index < 0)
			{
				return ((MemoryManager<T>)this._object).Pin(this._index & int.MaxValue);
			}
			if (typeof(T) == typeof(char))
			{
				string text = this._object as string;
				if (text != null)
				{
					GCHandle gchandle = GCHandle.Alloc(text, GCHandleType.Pinned);
					return new global::System.Buffers.MemoryHandle(Unsafe.Add<T>((void*)gchandle.AddrOfPinnedObject(), this._index), gchandle, null);
				}
			}
			T[] array = this._object as T[];
			if (array == null)
			{
				return default(global::System.Buffers.MemoryHandle);
			}
			if (this._length < 0)
			{
				return new global::System.Buffers.MemoryHandle(Unsafe.Add<T>(Unsafe.AsPointer<T>(MemoryMarshal.GetReference<T>(array)), this._index), default(GCHandle), null);
			}
			GCHandle gchandle2 = GCHandle.Alloc(array, GCHandleType.Pinned);
			return new global::System.Buffers.MemoryHandle(Unsafe.Add<T>((void*)gchandle2.AddrOfPinnedObject(), this._index), gchandle2, null);
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x0004D308 File Offset: 0x0004B508
		[NullableContext(1)]
		public T[] ToArray()
		{
			return this.Span.ToArray();
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x0004D324 File Offset: 0x0004B524
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			if (obj is global::System.ReadOnlyMemory<T>)
			{
				global::System.ReadOnlyMemory<T> readOnlyMemory = (global::System.ReadOnlyMemory<T>)obj;
				return this.Equals(readOnlyMemory);
			}
			if (obj is global::System.Memory<T>)
			{
				global::System.Memory<T> memory = (global::System.Memory<T>)obj;
				return this.Equals(memory);
			}
			return false;
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x0004D365 File Offset: 0x0004B565
		public bool Equals([Nullable(new byte[] { 0, 1 })] global::System.ReadOnlyMemory<T> other)
		{
			return this._object == other._object && this._index == other._index && this._length == other._length;
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x0004D393 File Offset: 0x0004B593
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			if (this._object == null)
			{
				return 0;
			}
			return HashCode.Combine<object, int, int>(this._object, this._index, this._length);
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x0004D3B6 File Offset: 0x0004B5B6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal object GetObjectStartLength(out int start, out int length)
		{
			start = this._index;
			length = this._length;
			return this._object;
		}

		// Token: 0x04001004 RID: 4100
		private readonly object _object;

		// Token: 0x04001005 RID: 4101
		private readonly int _index;

		// Token: 0x04001006 RID: 4102
		private readonly int _length;

		// Token: 0x04001007 RID: 4103
		internal const int RemoveFlagsBitMask = 2147483647;
	}
}
