using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MonoMod;

namespace System
{
	// Token: 0x02000456 RID: 1110
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerTypeProxy(typeof(SpanDebugView<>))]
	[DebuggerDisplay("{ToString(),raw}")]
	internal readonly ref struct Span<[Nullable(2)] T>
	{
		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x060017FF RID: 6143 RVA: 0x0004D7DD File Offset: 0x0004B9DD
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06001800 RID: 6144 RVA: 0x0004D7E5 File Offset: 0x0004B9E5
		public bool IsEmpty
		{
			get
			{
				return this._length == 0;
			}
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x0004D7F0 File Offset: 0x0004B9F0
		public static bool operator !=([Nullable(new byte[] { 0, 1 })] global::System.Span<T> left, [Nullable(new byte[] { 0, 1 })] global::System.Span<T> right)
		{
			return !(left == right);
		}

		// Token: 0x06001802 RID: 6146 RVA: 0x0004D3ED File Offset: 0x0004B5ED
		[NullableContext(2)]
		[Obsolete("Equals() on Span will always throw an exception. Use == instead.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			throw new NotSupportedException("Cannot call Equals on Span");
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x0004D7FC File Offset: 0x0004B9FC
		[Obsolete("GetHashCode() on Span will always throw an exception.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			throw new NotSupportedException("Cannot call GetHashCode on Span");
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x0004D808 File Offset: 0x0004BA08
		[return: Nullable(new byte[] { 0, 1 })]
		public static implicit operator global::System.Span<T>([Nullable(new byte[] { 2, 1 })] T[] array)
		{
			return new global::System.Span<T>(array);
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x0004D810 File Offset: 0x0004BA10
		[return: Nullable(new byte[] { 0, 1 })]
		public static implicit operator global::System.Span<T>([Nullable(new byte[] { 0, 1 })] ArraySegment<T> segment)
		{
			return new global::System.Span<T>(segment.Array, segment.Offset, segment.Count);
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x0004D82C File Offset: 0x0004BA2C
		[Nullable(new byte[] { 0, 1 })]
		public static global::System.Span<T> Empty
		{
			[return: Nullable(new byte[] { 0, 1 })]
			get
			{
				return default(global::System.Span<T>);
			}
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x0004D842 File Offset: 0x0004BA42
		[NullableContext(0)]
		public global::System.Span<T>.Enumerator GetEnumerator()
		{
			return new global::System.Span<T>.Enumerator(this);
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x0004D850 File Offset: 0x0004BA50
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Span([Nullable(new byte[] { 2, 1 })] T[] array)
		{
			if (array == null)
			{
				this = default(global::System.Span<T>);
				return;
			}
			if (default(T) == null && array.GetType() != typeof(T[]))
			{
				ThrowHelper.ThrowArrayTypeMismatchException();
			}
			this._length = array.Length;
			this._pinnable = array;
			this._byteOffset = SpanHelpers.PerTypeValues<T>.ArrayAdjustment;
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x0004D8B0 File Offset: 0x0004BAB0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		internal static global::System.Span<T> Create([Nullable(new byte[] { 2, 1 })] T[] array, int start)
		{
			if (array == null)
			{
				if (start != 0)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
				}
				return default(global::System.Span<T>);
			}
			if (default(T) == null && array.GetType() != typeof(T[]))
			{
				ThrowHelper.ThrowArrayTypeMismatchException();
			}
			if (start > array.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			IntPtr intPtr = SpanHelpers.PerTypeValues<T>.ArrayAdjustment.Add<T>(start);
			int num = array.Length - start;
			return new global::System.Span<T>(array, intPtr, num);
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x0004D928 File Offset: 0x0004BB28
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Span([Nullable(new byte[] { 2, 1 })] T[] array, int start, int length)
		{
			if (array == null)
			{
				if (start != 0 || length != 0)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
				}
				this = default(global::System.Span<T>);
				return;
			}
			if (default(T) == null && array.GetType() != typeof(T[]))
			{
				ThrowHelper.ThrowArrayTypeMismatchException();
			}
			if (start > array.Length || length > array.Length - start)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			this._length = length;
			this._pinnable = array;
			this._byteOffset = SpanHelpers.PerTypeValues<T>.ArrayAdjustment.Add<T>(start);
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x0004D9AB File Offset: 0x0004BBAB
		[NullableContext(0)]
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe Span(void* pointer, int length)
		{
			if (SpanHelpers.IsReferenceOrContainsReferences<T>())
			{
				ThrowHelper.ThrowArgumentException_InvalidTypeWithPointersNotSupported(typeof(T));
			}
			if (length < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			this._length = length;
			this._pinnable = null;
			this._byteOffset = new IntPtr(pointer);
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x0004D9E7 File Offset: 0x0004BBE7
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal Span(object pinnable, IntPtr byteOffset, int length)
		{
			this._length = length;
			this._pinnable = pinnable;
			this._byteOffset = byteOffset;
		}

		// Token: 0x1700058D RID: 1421
		public ref T this[int index]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				if (index >= this._length)
				{
					ThrowHelper.ThrowIndexOutOfRangeException();
				}
				return Unsafe.Add<T>(this.DangerousGetPinnableReference(), index);
			}
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x0004DA1A File Offset: 0x0004BC1A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ref T GetPinnableReference()
		{
			if (this._length != 0)
			{
				return this.DangerousGetPinnableReference();
			}
			return Unsafe.NullRef<T>();
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x0004DA30 File Offset: 0x0004BC30
		public unsafe void Clear()
		{
			int length = this._length;
			if (length == 0)
			{
				return;
			}
			UIntPtr uintPtr = (UIntPtr)((ulong)length * (ulong)((long)Unsafe.SizeOf<T>()));
			if ((Unsafe.SizeOf<T>() & (sizeof(IntPtr) - 1)) != 0)
			{
				if (this._pinnable == null)
				{
					byte* ptr = (byte*)this._byteOffset.ToPointer();
					SpanHelpers.ClearLessThanPointerSized(ptr, uintPtr);
					return;
				}
				SpanHelpers.ClearLessThanPointerSized(Unsafe.As<T, byte>(this.DangerousGetPinnableReference()), uintPtr);
				return;
			}
			else
			{
				if (SpanHelpers.IsReferenceOrContainsReferences<T>())
				{
					UIntPtr uintPtr2 = (UIntPtr)((ulong)((long)(length * Unsafe.SizeOf<T>() / sizeof(IntPtr))));
					SpanHelpers.ClearPointerSizedWithReferences(Unsafe.As<T, IntPtr>(this.DangerousGetPinnableReference()), uintPtr2);
					return;
				}
				SpanHelpers.ClearPointerSizedWithoutReferences(Unsafe.As<T, byte>(this.DangerousGetPinnableReference()), uintPtr);
				return;
			}
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x0004DADC File Offset: 0x0004BCDC
		public unsafe void Fill(T value)
		{
			int length = this._length;
			if (length == 0)
			{
				return;
			}
			if (Unsafe.SizeOf<T>() == 1)
			{
				byte b = *Unsafe.As<T, byte>(ref value);
				Unsafe.InitBlockUnaligned(Unsafe.As<T, byte>(this.DangerousGetPinnableReference()), b, (uint)length);
				return;
			}
			ref T ptr = ref this.DangerousGetPinnableReference();
			int i;
			for (i = 0; i < (length & -8); i += 8)
			{
				*Unsafe.Add<T>(ref ptr, i) = value;
				*Unsafe.Add<T>(ref ptr, i + 1) = value;
				*Unsafe.Add<T>(ref ptr, i + 2) = value;
				*Unsafe.Add<T>(ref ptr, i + 3) = value;
				*Unsafe.Add<T>(ref ptr, i + 4) = value;
				*Unsafe.Add<T>(ref ptr, i + 5) = value;
				*Unsafe.Add<T>(ref ptr, i + 6) = value;
				*Unsafe.Add<T>(ref ptr, i + 7) = value;
			}
			if (i < (length & -4))
			{
				*Unsafe.Add<T>(ref ptr, i) = value;
				*Unsafe.Add<T>(ref ptr, i + 1) = value;
				*Unsafe.Add<T>(ref ptr, i + 2) = value;
				*Unsafe.Add<T>(ref ptr, i + 3) = value;
				i += 4;
			}
			while (i < length)
			{
				*Unsafe.Add<T>(ref ptr, i) = value;
				i++;
			}
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x0004DC03 File Offset: 0x0004BE03
		public void CopyTo([Nullable(new byte[] { 0, 1 })] global::System.Span<T> destination)
		{
			if (!this.TryCopyTo(destination))
			{
				ThrowHelper.ThrowArgumentException_DestinationTooShort();
			}
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x0004DC14 File Offset: 0x0004BE14
		public bool TryCopyTo([Nullable(new byte[] { 0, 1 })] global::System.Span<T> destination)
		{
			int length = this._length;
			int length2 = destination._length;
			if (length == 0)
			{
				return true;
			}
			if (length > length2)
			{
				return false;
			}
			ref T ptr = ref this.DangerousGetPinnableReference();
			SpanHelpers.CopyTo<T>(destination.DangerousGetPinnableReference(), length2, ref ptr, length);
			return true;
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x0004DC51 File Offset: 0x0004BE51
		public static bool operator ==([Nullable(new byte[] { 0, 1 })] global::System.Span<T> left, [Nullable(new byte[] { 0, 1 })] global::System.Span<T> right)
		{
			return left._length == right._length && Unsafe.AreSame<T>(left.DangerousGetPinnableReference(), right.DangerousGetPinnableReference());
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x0004DC76 File Offset: 0x0004BE76
		[return: Nullable(new byte[] { 0, 1 })]
		public static implicit operator global::System.ReadOnlySpan<T>([Nullable(new byte[] { 0, 1 })] global::System.Span<T> span)
		{
			return new global::System.ReadOnlySpan<T>(span._pinnable, span._byteOffset, span._length);
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x0004DC90 File Offset: 0x0004BE90
		public unsafe override string ToString()
		{
			if (typeof(T) == typeof(char))
			{
				fixed (char* ptr = Unsafe.As<T, char>(this.DangerousGetPinnableReference()))
				{
					return new string(ptr, 0, this._length);
				}
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
			defaultInterpolatedStringHandler.AppendLiteral("System.Span<");
			defaultInterpolatedStringHandler.AppendFormatted(typeof(T).Name);
			defaultInterpolatedStringHandler.AppendLiteral(">[");
			defaultInterpolatedStringHandler.AppendFormatted<int>(this._length);
			defaultInterpolatedStringHandler.AppendLiteral("]");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x0004DD2C File Offset: 0x0004BF2C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		public global::System.Span<T> Slice(int start)
		{
			if (start > this._length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			IntPtr intPtr = this._byteOffset.Add<T>(start);
			int num = this._length - start;
			return new global::System.Span<T>(this._pinnable, intPtr, num);
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x0004DD6C File Offset: 0x0004BF6C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		public global::System.Span<T> Slice(int start, int length)
		{
			if (start > this._length || length > this._length - start)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			IntPtr intPtr = this._byteOffset.Add<T>(start);
			return new global::System.Span<T>(this._pinnable, intPtr, length);
		}

		// Token: 0x06001818 RID: 6168 RVA: 0x0004DDB0 File Offset: 0x0004BFB0
		public T[] ToArray()
		{
			if (this._length == 0)
			{
				return SpanHelpers.PerTypeValues<T>.EmptyArray;
			}
			T[] array = new T[this._length];
			this.CopyTo(array);
			return array;
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x0004DDE4 File Offset: 0x0004BFE4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ref T DangerousGetPinnableReference()
		{
			return Unsafe.AddByteOffset<T>(ILHelpers.ObjectAsRef<T>(this._pinnable), this._byteOffset);
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x0600181A RID: 6170 RVA: 0x0004DDFC File Offset: 0x0004BFFC
		[Nullable(2)]
		internal object Pinnable
		{
			[NullableContext(2)]
			get
			{
				return this._pinnable;
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x0600181B RID: 6171 RVA: 0x0004DE04 File Offset: 0x0004C004
		internal IntPtr ByteOffset
		{
			get
			{
				return this._byteOffset;
			}
		}

		// Token: 0x0400100D RID: 4109
		[Nullable(2)]
		private readonly object _pinnable;

		// Token: 0x0400100E RID: 4110
		private readonly IntPtr _byteOffset;

		// Token: 0x0400100F RID: 4111
		private readonly int _length;

		// Token: 0x02000457 RID: 1111
		[Nullable(0)]
		public ref struct Enumerator
		{
			// Token: 0x0600181C RID: 6172 RVA: 0x0004DE0C File Offset: 0x0004C00C
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal Enumerator([Nullable(new byte[] { 0, 1 })] global::System.Span<T> span)
			{
				this._span = span;
				this._index = -1;
			}

			// Token: 0x0600181D RID: 6173 RVA: 0x0004DE1C File Offset: 0x0004C01C
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool MoveNext()
			{
				int num = this._index + 1;
				if (num < this._span.Length)
				{
					this._index = num;
					return true;
				}
				return false;
			}

			// Token: 0x17000590 RID: 1424
			// (get) Token: 0x0600181E RID: 6174 RVA: 0x0004DE4A File Offset: 0x0004C04A
			public ref T Current
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return this._span[this._index];
				}
			}

			// Token: 0x04001010 RID: 4112
			[Nullable(new byte[] { 0, 1 })]
			private readonly global::System.Span<T> _span;

			// Token: 0x04001011 RID: 4113
			private int _index;
		}
	}
}
