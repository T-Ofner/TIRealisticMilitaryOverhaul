using System;
using System.Buffers;
using System.Globalization;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000498 RID: 1176
	[NullableContext(2)]
	[Nullable(0)]
	[InterpolatedStringHandler]
	internal ref struct DefaultInterpolatedStringHandler
	{
		// Token: 0x060019E4 RID: 6628 RVA: 0x000548B4 File Offset: 0x00052AB4
		public DefaultInterpolatedStringHandler(int literalLength, int formattedCount)
		{
			this._provider = null;
			this._chars = (this._arrayToReturnToPool = ArrayPool<char>.Shared.Rent(DefaultInterpolatedStringHandler.GetDefaultLength(literalLength, formattedCount)));
			this._pos = 0;
			this._hasCustomFormatter = false;
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x000548FC File Offset: 0x00052AFC
		public DefaultInterpolatedStringHandler(int literalLength, int formattedCount, IFormatProvider provider)
		{
			this._provider = provider;
			this._chars = (this._arrayToReturnToPool = ArrayPool<char>.Shared.Rent(DefaultInterpolatedStringHandler.GetDefaultLength(literalLength, formattedCount)));
			this._pos = 0;
			this._hasCustomFormatter = provider != null && DefaultInterpolatedStringHandler.HasCustomFormatter(provider);
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x0005494E File Offset: 0x00052B4E
		[NullableContext(0)]
		public DefaultInterpolatedStringHandler(int literalLength, int formattedCount, [Nullable(2)] IFormatProvider provider, global::System.Span<char> initialBuffer)
		{
			this._provider = provider;
			this._chars = initialBuffer;
			this._arrayToReturnToPool = null;
			this._pos = 0;
			this._hasCustomFormatter = provider != null && DefaultInterpolatedStringHandler.HasCustomFormatter(provider);
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x0005497F File Offset: 0x00052B7F
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static int GetDefaultLength(int literalLength, int formattedCount)
		{
			return Math.Max(256, literalLength + formattedCount * 11);
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x00054994 File Offset: 0x00052B94
		[NullableContext(1)]
		public override string ToString()
		{
			return this.Text.ToString();
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x000549B8 File Offset: 0x00052BB8
		[NullableContext(1)]
		public string ToStringAndClear()
		{
			string text = this.Text.ToString();
			this.Clear();
			return text;
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x000549E0 File Offset: 0x00052BE0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void Clear()
		{
			char[] arrayToReturnToPool = this._arrayToReturnToPool;
			this = default(DefaultInterpolatedStringHandler);
			if (arrayToReturnToPool != null)
			{
				ArrayPool<char>.Shared.Return(arrayToReturnToPool, false);
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x060019EB RID: 6635 RVA: 0x00054A0A File Offset: 0x00052C0A
		[Nullable(0)]
		internal global::System.ReadOnlySpan<char> Text
		{
			[NullableContext(0)]
			get
			{
				return this._chars.Slice(0, this._pos);
			}
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x00054A24 File Offset: 0x00052C24
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe void AppendLiteral(string value)
		{
			if (value.Length == 1)
			{
				global::System.Span<char> chars = this._chars;
				int pos = this._pos;
				if (pos < chars.Length)
				{
					*chars[pos] = value[0];
					this._pos = pos + 1;
					return;
				}
				this.GrowThenCopyString(value);
				return;
			}
			else
			{
				if (value.Length != 2)
				{
					this.AppendStringDirect(value);
					return;
				}
				global::System.Span<char> chars2 = this._chars;
				int pos2 = this._pos;
				if ((ulong)pos2 < (ulong)((long)(chars2.Length - 1)))
				{
					value.AsSpan().CopyTo(chars2.Slice(pos2));
					this._pos = pos2 + 2;
					return;
				}
				this.GrowThenCopyString(value);
				return;
			}
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x00054ACC File Offset: 0x00052CCC
		[NullableContext(1)]
		private void AppendStringDirect(string value)
		{
			if (value.AsSpan().TryCopyTo(this._chars.Slice(this._pos)))
			{
				this._pos += value.Length;
				return;
			}
			this.GrowThenCopyString(value);
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x00054B18 File Offset: 0x00052D18
		[NullableContext(1)]
		public unsafe void AppendFormatted<[Nullable(2)] T>(T value)
		{
			if (this._hasCustomFormatter)
			{
				this.AppendCustomFormatter<T>(value, null);
				return;
			}
			if (typeof(T) == typeof(IntPtr))
			{
				this.AppendFormatted(*Unsafe.As<T, IntPtr>(ref value));
				return;
			}
			if (typeof(T) == typeof(UIntPtr))
			{
				this.AppendFormatted(*Unsafe.As<T, UIntPtr>(ref value));
				return;
			}
			string text;
			if (value is IFormattable)
			{
				text = ((IFormattable)((object)value)).ToString(null, this._provider);
			}
			else
			{
				ref T ptr = ref value;
				T t = default(T);
				string text2;
				if (t == null)
				{
					t = value;
					ptr = ref t;
					if (t == null)
					{
						text2 = null;
						goto IL_00BD;
					}
				}
				text2 = ptr.ToString();
				IL_00BD:
				text = text2;
			}
			if (text != null)
			{
				this.AppendStringDirect(text);
			}
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x00054BF0 File Offset: 0x00052DF0
		public unsafe void AppendFormatted<T>([Nullable(1)] T value, string format)
		{
			if (this._hasCustomFormatter)
			{
				this.AppendCustomFormatter<T>(value, format);
				return;
			}
			if (typeof(T) == typeof(IntPtr))
			{
				this.AppendFormatted(*Unsafe.As<T, IntPtr>(ref value), format);
				return;
			}
			if (typeof(T) == typeof(UIntPtr))
			{
				this.AppendFormatted(*Unsafe.As<T, UIntPtr>(ref value), format);
				return;
			}
			string text;
			if (value is IFormattable)
			{
				text = ((IFormattable)((object)value)).ToString(format, this._provider);
			}
			else
			{
				ref T ptr = ref value;
				T t = default(T);
				string text2;
				if (t == null)
				{
					t = value;
					ptr = ref t;
					if (t == null)
					{
						text2 = null;
						goto IL_00BF;
					}
				}
				text2 = ptr.ToString();
				IL_00BF:
				text = text2;
			}
			if (text != null)
			{
				this.AppendStringDirect(text);
			}
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x00054CC8 File Offset: 0x00052EC8
		[NullableContext(1)]
		public void AppendFormatted<[Nullable(2)] T>(T value, int alignment)
		{
			int pos = this._pos;
			this.AppendFormatted<T>(value);
			if (alignment != 0)
			{
				this.AppendOrInsertAlignmentIfNeeded(pos, alignment);
			}
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x00054CF0 File Offset: 0x00052EF0
		public void AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
		{
			int pos = this._pos;
			this.AppendFormatted<T>(value, format);
			if (alignment != 0)
			{
				this.AppendOrInsertAlignmentIfNeeded(pos, alignment);
			}
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x00054D17 File Offset: 0x00052F17
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void AppendFormatted(IntPtr value)
		{
			if (IntPtr.Size == 4)
			{
				this.AppendFormatted<int>((int)value);
				return;
			}
			this.AppendFormatted<long>((long)value);
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x00054D3A File Offset: 0x00052F3A
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void AppendFormatted(IntPtr value, string format)
		{
			if (IntPtr.Size == 4)
			{
				this.AppendFormatted<int>((int)value, format);
				return;
			}
			this.AppendFormatted<long>((long)value, format);
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x00054D5F File Offset: 0x00052F5F
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void AppendFormatted(UIntPtr value)
		{
			if (UIntPtr.Size == 4)
			{
				this.AppendFormatted<uint>((uint)value);
				return;
			}
			this.AppendFormatted<ulong>((ulong)value);
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x00054D82 File Offset: 0x00052F82
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void AppendFormatted(UIntPtr value, string format)
		{
			if (UIntPtr.Size == 4)
			{
				this.AppendFormatted<uint>((uint)value, format);
				return;
			}
			this.AppendFormatted<ulong>((ulong)value, format);
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x00054DA7 File Offset: 0x00052FA7
		[NullableContext(0)]
		public void AppendFormatted(global::System.ReadOnlySpan<char> value)
		{
			if (value.TryCopyTo(this._chars.Slice(this._pos)))
			{
				this._pos += value.Length;
				return;
			}
			this.GrowThenCopySpan(value);
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x00054DE0 File Offset: 0x00052FE0
		[NullableContext(0)]
		public void AppendFormatted(global::System.ReadOnlySpan<char> value, int alignment = 0, [Nullable(2)] string format = null)
		{
			bool flag = false;
			if (alignment < 0)
			{
				flag = true;
				alignment = -alignment;
			}
			int num = alignment - value.Length;
			if (num <= 0)
			{
				this.AppendFormatted(value);
				return;
			}
			this.EnsureCapacityForAdditionalChars(value.Length + num);
			if (flag)
			{
				value.CopyTo(this._chars.Slice(this._pos));
				this._pos += value.Length;
				this._chars.Slice(this._pos, num).Fill(' ');
				this._pos += num;
				return;
			}
			this._chars.Slice(this._pos, num).Fill(' ');
			this._pos += num;
			value.CopyTo(this._chars.Slice(this._pos));
			this._pos += value.Length;
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x00054ED0 File Offset: 0x000530D0
		public void AppendFormatted(string value)
		{
			if (!this._hasCustomFormatter && value != null && value.AsSpan().TryCopyTo(this._chars.Slice(this._pos)))
			{
				this._pos += value.Length;
				return;
			}
			this.AppendFormattedSlow(value);
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x00054F24 File Offset: 0x00053124
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void AppendFormattedSlow(string value)
		{
			if (this._hasCustomFormatter)
			{
				this.AppendCustomFormatter<string>(value, null);
				return;
			}
			if (value != null)
			{
				this.EnsureCapacityForAdditionalChars(value.Length);
				value.AsSpan().CopyTo(this._chars.Slice(this._pos));
				this._pos += value.Length;
			}
		}

		// Token: 0x060019FA RID: 6650 RVA: 0x00054F83 File Offset: 0x00053183
		public void AppendFormatted(string value, int alignment = 0, string format = null)
		{
			this.AppendFormatted<string>(value, alignment, format);
		}

		// Token: 0x060019FB RID: 6651 RVA: 0x00054F8E File Offset: 0x0005318E
		public void AppendFormatted(object value, int alignment = 0, string format = null)
		{
			this.AppendFormatted<object>(value, alignment, format);
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x00054F99 File Offset: 0x00053199
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool HasCustomFormatter(IFormatProvider provider)
		{
			return provider.GetType() != typeof(CultureInfo) && provider.GetFormat(typeof(ICustomFormatter)) != null;
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x00054FC8 File Offset: 0x000531C8
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void AppendCustomFormatter<T>([Nullable(1)] T value, string format)
		{
			ICustomFormatter customFormatter = (ICustomFormatter)this._provider.GetFormat(typeof(ICustomFormatter));
			if (customFormatter != null)
			{
				string text = customFormatter.Format(format, value, this._provider);
				if (text != null)
				{
					this.AppendStringDirect(text);
				}
			}
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x00055014 File Offset: 0x00053214
		private void AppendOrInsertAlignmentIfNeeded(int startingPos, int alignment)
		{
			int num = this._pos - startingPos;
			bool flag = false;
			if (alignment < 0)
			{
				flag = true;
				alignment = -alignment;
			}
			int num2 = alignment - num;
			if (num2 > 0)
			{
				this.EnsureCapacityForAdditionalChars(num2);
				if (flag)
				{
					this._chars.Slice(this._pos, num2).Fill(' ');
				}
				else
				{
					this._chars.Slice(startingPos, num).CopyTo(this._chars.Slice(startingPos + num2));
					this._chars.Slice(startingPos, num2).Fill(' ');
				}
				this._pos += num2;
			}
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x000550AE File Offset: 0x000532AE
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void EnsureCapacityForAdditionalChars(int additionalChars)
		{
			if (this._chars.Length - this._pos < additionalChars)
			{
				this.Grow(additionalChars);
			}
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x000550CC File Offset: 0x000532CC
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void GrowThenCopyString(string value)
		{
			this.Grow(value.Length);
			value.AsSpan().CopyTo(this._chars.Slice(this._pos));
			this._pos += value.Length;
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x00055117 File Offset: 0x00053317
		[NullableContext(0)]
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void GrowThenCopySpan(global::System.ReadOnlySpan<char> value)
		{
			this.Grow(value.Length);
			value.CopyTo(this._chars.Slice(this._pos));
			this._pos += value.Length;
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x00055152 File Offset: 0x00053352
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void Grow(int additionalChars)
		{
			this.GrowCore((uint)(this._pos + additionalChars));
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x00055162 File Offset: 0x00053362
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void Grow()
		{
			this.GrowCore((uint)(this._chars.Length + 1));
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x00055178 File Offset: 0x00053378
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void GrowCore(uint requiredMinCapacity)
		{
			int num = (int)MathEx.Clamp(Math.Max(requiredMinCapacity, Math.Min((uint)(this._chars.Length * 2), uint.MaxValue)), 256U, 2147483647U);
			char[] array = ArrayPool<char>.Shared.Rent(num);
			this._chars.Slice(0, this._pos).CopyTo(array);
			char[] arrayToReturnToPool = this._arrayToReturnToPool;
			this._chars = (this._arrayToReturnToPool = array);
			if (arrayToReturnToPool != null)
			{
				ArrayPool<char>.Shared.Return(arrayToReturnToPool, false);
			}
		}

		// Token: 0x04001093 RID: 4243
		private const int GuessedLengthPerHole = 11;

		// Token: 0x04001094 RID: 4244
		private const int MinimumArrayPoolLength = 256;

		// Token: 0x04001095 RID: 4245
		private readonly IFormatProvider _provider;

		// Token: 0x04001096 RID: 4246
		private char[] _arrayToReturnToPool;

		// Token: 0x04001097 RID: 4247
		[Nullable(0)]
		private global::System.Span<char> _chars;

		// Token: 0x04001098 RID: 4248
		private int _pos;

		// Token: 0x04001099 RID: 4249
		private readonly bool _hasCustomFormatter;
	}
}
