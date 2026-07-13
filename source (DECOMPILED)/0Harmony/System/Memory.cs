using System;
using System.Buffers;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x02000450 RID: 1104
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerTypeProxy(typeof(MemoryDebugView<>))]
	[DebuggerDisplay("{ToString(),raw}")]
	internal readonly struct Memory<[Nullable(2)] T>
	{
		// Token: 0x06001763 RID: 5987 RVA: 0x0004AECC File Offset: 0x000490CC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Memory([Nullable(new byte[] { 2, 1 })] T[] array)
		{
			if (array == null)
			{
				this = default(global::System.Memory<T>);
				return;
			}
			if (default(T) == null && array.GetType() != typeof(T[]))
			{
				ThrowHelper.ThrowArrayTypeMismatchException();
			}
			this._object = array;
			this._index = 0;
			this._length = array.Length;
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x0004AF28 File Offset: 0x00049128
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal Memory([Nullable(new byte[] { 2, 1 })] T[] array, int start)
		{
			if (array == null)
			{
				if (start != 0)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException();
				}
				this = default(global::System.Memory<T>);
				return;
			}
			if (default(T) == null && array.GetType() != typeof(T[]))
			{
				ThrowHelper.ThrowArrayTypeMismatchException();
			}
			if (start > array.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException();
			}
			this._object = array;
			this._index = start;
			this._length = array.Length - start;
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x0004AF98 File Offset: 0x00049198
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Memory([Nullable(new byte[] { 2, 1 })] T[] array, int start, int length)
		{
			if (array == null)
			{
				if (start != 0 || length != 0)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException();
				}
				this = default(global::System.Memory<T>);
				return;
			}
			if (default(T) == null && array.GetType() != typeof(T[]))
			{
				ThrowHelper.ThrowArrayTypeMismatchException();
			}
			if (start > array.Length || length > array.Length - start)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException();
			}
			this._object = array;
			this._index = start;
			this._length = length;
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x0004B00F File Offset: 0x0004920F
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal Memory(MemoryManager<T> manager, int length)
		{
			if (length < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException();
			}
			this._object = manager;
			this._index = int.MinValue;
			this._length = length;
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x0004B033 File Offset: 0x00049233
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal Memory(MemoryManager<T> manager, int start, int length)
		{
			if (length < 0 || start < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException();
			}
			this._object = manager;
			this._index = start | int.MinValue;
			this._length = length;
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x0004B05D File Offset: 0x0004925D
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal Memory(object obj, int start, int length)
		{
			this._object = obj;
			this._index = start;
			this._length = length;
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x0004B074 File Offset: 0x00049274
		[return: Nullable(new byte[] { 0, 1 })]
		public static implicit operator global::System.Memory<T>([Nullable(new byte[] { 2, 1 })] T[] array)
		{
			return new global::System.Memory<T>(array);
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x0004B07C File Offset: 0x0004927C
		[return: Nullable(new byte[] { 0, 1 })]
		public static implicit operator global::System.Memory<T>([Nullable(new byte[] { 0, 1 })] ArraySegment<T> segment)
		{
			return new global::System.Memory<T>(segment.Array, segment.Offset, segment.Count);
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x0004B098 File Offset: 0x00049298
		[return: Nullable(new byte[] { 0, 1 })]
		public unsafe static implicit operator global::System.ReadOnlyMemory<T>([Nullable(new byte[] { 0, 1 })] global::System.Memory<T> memory)
		{
			return *Unsafe.As<global::System.Memory<T>, global::System.ReadOnlyMemory<T>>(ref memory);
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x0600176C RID: 5996 RVA: 0x0004B0A8 File Offset: 0x000492A8
		[Nullable(new byte[] { 0, 1 })]
		public static global::System.Memory<T> Empty
		{
			[return: Nullable(new byte[] { 0, 1 })]
			get
			{
				return default(global::System.Memory<T>);
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x0600176D RID: 5997 RVA: 0x0004B0BE File Offset: 0x000492BE
		public int Length
		{
			get
			{
				return this._length & int.MaxValue;
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x0600176E RID: 5998 RVA: 0x0004B0CC File Offset: 0x000492CC
		public bool IsEmpty
		{
			get
			{
				return (this._length & int.MaxValue) == 0;
			}
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x0004B0E0 File Offset: 0x000492E0
		public override string ToString()
		{
			if (!(typeof(T) == typeof(char)))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
				defaultInterpolatedStringHandler.AppendLiteral("System.Memory<");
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

		// Token: 0x06001770 RID: 6000 RVA: 0x0004B1A4 File Offset: 0x000493A4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		public global::System.Memory<T> Slice(int start)
		{
			int length = this._length;
			int num = length & int.MaxValue;
			if (start > num)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			return new global::System.Memory<T>(this._object, this._index + start, length - start);
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x0004B1E0 File Offset: 0x000493E0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		public global::System.Memory<T> Slice(int start, int length)
		{
			int length2 = this._length;
			int num = length2 & int.MaxValue;
			if (start > num || length > num - start)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException();
			}
			return new global::System.Memory<T>(this._object, this._index + start, length | (length2 & int.MinValue));
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001772 RID: 6002 RVA: 0x0004B228 File Offset: 0x00049428
		[Nullable(new byte[] { 0, 1 })]
		public global::System.Span<T> Span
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
						return new global::System.Span<T>(text, (IntPtr)RuntimeHelpers.OffsetToStringData, text.Length).Slice(this._index, this._length);
					}
				}
				if (this._object != null)
				{
					return new global::System.Span<T>((T[])this._object, this._index, this._length & int.MaxValue);
				}
				return default(global::System.Span<T>);
			}
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x0004B2F0 File Offset: 0x000494F0
		public void CopyTo([Nullable(new byte[] { 0, 1 })] global::System.Memory<T> destination)
		{
			this.Span.CopyTo(destination.Span);
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x0004B314 File Offset: 0x00049514
		public bool TryCopyTo([Nullable(new byte[] { 0, 1 })] global::System.Memory<T> destination)
		{
			return this.Span.TryCopyTo(destination.Span);
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x0004B338 File Offset: 0x00049538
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

		// Token: 0x06001776 RID: 6006 RVA: 0x0004B434 File Offset: 0x00049634
		public T[] ToArray()
		{
			return this.Span.ToArray();
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x0004B450 File Offset: 0x00049650
		[NullableContext(2)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			if (obj is global::System.ReadOnlyMemory<T>)
			{
				return ((global::System.ReadOnlyMemory<T>)obj).Equals(this);
			}
			if (obj is global::System.Memory<T>)
			{
				global::System.Memory<T> memory = (global::System.Memory<T>)obj;
				return this.Equals(memory);
			}
			return false;
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x0004B497 File Offset: 0x00049697
		public bool Equals([Nullable(new byte[] { 0, 1 })] global::System.Memory<T> other)
		{
			return this._object == other._object && this._index == other._index && this._length == other._length;
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x0004B4C5 File Offset: 0x000496C5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			if (this._object == null)
			{
				return 0;
			}
			return HashCode.Combine<object, int, int>(this._object, this._index, this._length);
		}

		// Token: 0x04000FFF RID: 4095
		[Nullable(2)]
		private readonly object _object;

		// Token: 0x04001000 RID: 4096
		private readonly int _index;

		// Token: 0x04001001 RID: 4097
		private readonly int _length;

		// Token: 0x04001002 RID: 4098
		private const int RemoveFlagsBitMask = 2147483647;
	}
}
