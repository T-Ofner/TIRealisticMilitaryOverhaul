using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MonoMod;

namespace System
{
	// Token: 0x02000454 RID: 1108
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerTypeProxy(typeof(SpanDebugView<>))]
	[DebuggerDisplay("{ToString(),raw}")]
	internal readonly ref struct ReadOnlySpan<[Nullable(2)] T>
	{
		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x060017E3 RID: 6115 RVA: 0x0004D3CE File Offset: 0x0004B5CE
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x0004D3D6 File Offset: 0x0004B5D6
		public bool IsEmpty
		{
			get
			{
				return this._length == 0;
			}
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x0004D3E1 File Offset: 0x0004B5E1
		public static bool operator !=([Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> left, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> right)
		{
			return !(left == right);
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x0004D3ED File Offset: 0x0004B5ED
		[NullableContext(2)]
		[Obsolete("Equals() on ReadOnlySpan will always throw an exception. Use == instead.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			throw new NotSupportedException("Cannot call Equals on Span");
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x0004D3F9 File Offset: 0x0004B5F9
		[Obsolete("GetHashCode() on ReadOnlySpan will always throw an exception.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			throw new NotSupportedException("Cannot call GetHashCodee on Span");
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x0004D405 File Offset: 0x0004B605
		[return: Nullable(new byte[] { 0, 1 })]
		public static implicit operator global::System.ReadOnlySpan<T>([Nullable(new byte[] { 2, 1 })] T[] array)
		{
			return new global::System.ReadOnlySpan<T>(array);
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x0004D40D File Offset: 0x0004B60D
		[return: Nullable(new byte[] { 0, 1 })]
		public static implicit operator global::System.ReadOnlySpan<T>([Nullable(new byte[] { 0, 1 })] ArraySegment<T> segment)
		{
			T[] array = segment.Array;
			if (array == null)
			{
				throw new ArgumentNullException("segment");
			}
			return new global::System.ReadOnlySpan<T>(array, segment.Offset, segment.Count);
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x060017EA RID: 6122 RVA: 0x0004D438 File Offset: 0x0004B638
		[Nullable(new byte[] { 0, 1 })]
		public static global::System.ReadOnlySpan<T> Empty
		{
			[return: Nullable(new byte[] { 0, 1 })]
			get
			{
				return default(global::System.ReadOnlySpan<T>);
			}
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x0004D44E File Offset: 0x0004B64E
		[NullableContext(0)]
		public global::System.ReadOnlySpan<T>.Enumerator GetEnumerator()
		{
			return new global::System.ReadOnlySpan<T>.Enumerator(this);
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x0004D45B File Offset: 0x0004B65B
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ReadOnlySpan([Nullable(new byte[] { 2, 1 })] T[] array)
		{
			if (array == null)
			{
				this = default(global::System.ReadOnlySpan<T>);
				return;
			}
			this._length = array.Length;
			this._pinnable = array;
			this._byteOffset = SpanHelpers.PerTypeValues<T>.ArrayAdjustment;
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x0004D484 File Offset: 0x0004B684
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ReadOnlySpan([Nullable(new byte[] { 2, 1 })] T[] array, int start, int length)
		{
			if (array == null)
			{
				if (start != 0 || length != 0)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
				}
				this = default(global::System.ReadOnlySpan<T>);
				return;
			}
			if (start > array.Length || length > array.Length - start)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			this._length = length;
			this._pinnable = array;
			this._byteOffset = SpanHelpers.PerTypeValues<T>.ArrayAdjustment.Add<T>(start);
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x0004D4DB File Offset: 0x0004B6DB
		[NullableContext(0)]
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe ReadOnlySpan(void* pointer, int length)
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

		// Token: 0x060017EF RID: 6127 RVA: 0x0004D517 File Offset: 0x0004B717
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ReadOnlySpan(object pinnable, IntPtr byteOffset, int length)
		{
			this._length = length;
			this._pinnable = pinnable;
			this._byteOffset = byteOffset;
		}

		// Token: 0x17000586 RID: 1414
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

		// Token: 0x060017F1 RID: 6129 RVA: 0x0004D54A File Offset: 0x0004B74A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public readonly ref T GetPinnableReference()
		{
			if (this._length != 0)
			{
				return this.DangerousGetPinnableReference();
			}
			return Unsafe.AsRef<T>(null);
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x0004D562 File Offset: 0x0004B762
		public void CopyTo([Nullable(new byte[] { 0, 1 })] global::System.Span<T> destination)
		{
			if (!this.TryCopyTo(destination))
			{
				ThrowHelper.ThrowArgumentException_DestinationTooShort();
			}
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x0004D574 File Offset: 0x0004B774
		public bool TryCopyTo([Nullable(new byte[] { 0, 1 })] global::System.Span<T> destination)
		{
			int length = this._length;
			int length2 = destination.Length;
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

		// Token: 0x060017F4 RID: 6132 RVA: 0x0004D5B2 File Offset: 0x0004B7B2
		public static bool operator ==([Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> left, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> right)
		{
			return left._length == right._length && Unsafe.AreSame<T>(left.DangerousGetPinnableReference(), right.DangerousGetPinnableReference());
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x0004D5D8 File Offset: 0x0004B7D8
		public unsafe override string ToString()
		{
			if (typeof(T) == typeof(char))
			{
				if (this._byteOffset == (IntPtr)RuntimeHelpers.OffsetToStringData)
				{
					string text = Unsafe.As<object>(this._pinnable) as string;
					if (text != null && this._length == text.Length)
					{
						return text;
					}
				}
				fixed (char* ptr = Unsafe.As<T, char>(this.DangerousGetPinnableReference()))
				{
					return new string(ptr, 0, this._length);
				}
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
			defaultInterpolatedStringHandler.AppendLiteral("System.ReadOnlySpan<");
			defaultInterpolatedStringHandler.AppendFormatted(typeof(T).Name);
			defaultInterpolatedStringHandler.AppendLiteral(">[");
			defaultInterpolatedStringHandler.AppendFormatted<int>(this._length);
			defaultInterpolatedStringHandler.AppendLiteral("]");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x0004D6AC File Offset: 0x0004B8AC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		public global::System.ReadOnlySpan<T> Slice(int start)
		{
			if (start > this._length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			IntPtr intPtr = this._byteOffset.Add<T>(start);
			int num = this._length - start;
			return new global::System.ReadOnlySpan<T>(this._pinnable, intPtr, num);
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x0004D6EC File Offset: 0x0004B8EC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		public global::System.ReadOnlySpan<T> Slice(int start, int length)
		{
			if (start > this._length || length > this._length - start)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			IntPtr intPtr = this._byteOffset.Add<T>(start);
			return new global::System.ReadOnlySpan<T>(this._pinnable, intPtr, length);
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x0004D730 File Offset: 0x0004B930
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

		// Token: 0x060017F9 RID: 6137 RVA: 0x0004D764 File Offset: 0x0004B964
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ref T DangerousGetPinnableReference()
		{
			return Unsafe.AddByteOffset<T>(ILHelpers.ObjectAsRef<T>(this._pinnable), this._byteOffset);
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x060017FA RID: 6138 RVA: 0x0004D77C File Offset: 0x0004B97C
		[Nullable(2)]
		internal object Pinnable
		{
			[NullableContext(2)]
			get
			{
				return this._pinnable;
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x060017FB RID: 6139 RVA: 0x0004D784 File Offset: 0x0004B984
		internal IntPtr ByteOffset
		{
			get
			{
				return this._byteOffset;
			}
		}

		// Token: 0x04001008 RID: 4104
		[Nullable(2)]
		private readonly object _pinnable;

		// Token: 0x04001009 RID: 4105
		private readonly IntPtr _byteOffset;

		// Token: 0x0400100A RID: 4106
		private readonly int _length;

		// Token: 0x02000455 RID: 1109
		[Nullable(0)]
		public ref struct Enumerator
		{
			// Token: 0x060017FC RID: 6140 RVA: 0x0004D78C File Offset: 0x0004B98C
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal Enumerator([Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> span)
			{
				this._span = span;
				this._index = -1;
			}

			// Token: 0x060017FD RID: 6141 RVA: 0x0004D79C File Offset: 0x0004B99C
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

			// Token: 0x17000589 RID: 1417
			// (get) Token: 0x060017FE RID: 6142 RVA: 0x0004D7CA File Offset: 0x0004B9CA
			public readonly ref T Current
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return this._span[this._index];
				}
			}

			// Token: 0x0400100B RID: 4107
			[Nullable(new byte[] { 0, 1 })]
			private readonly global::System.ReadOnlySpan<T> _span;

			// Token: 0x0400100C RID: 4108
			private int _index;
		}
	}
}
