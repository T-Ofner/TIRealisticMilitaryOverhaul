using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace MonoMod.Logs
{
	// Token: 0x020007F7 RID: 2039
	[InterpolatedStringHandler]
	internal ref struct DebugLogInterpolatedStringHandler
	{
		// Token: 0x06002691 RID: 9873 RVA: 0x00085C9C File Offset: 0x00083E9C
		public DebugLogInterpolatedStringHandler(int literalLength, int formattedCount, bool enabled, bool recordHoles, out bool isEnabled)
		{
			this._pos = (this.holeBegin = (this.holePos = 0));
			isEnabled = enabled;
			this.enabled = enabled;
			if (!enabled)
			{
				this._chars = (this._arrayToReturnToPool = null);
				this.holes = default(global::System.Memory<MessageHole>);
				return;
			}
			this._chars = (this._arrayToReturnToPool = ArrayPool<char>.Shared.Rent(DebugLogInterpolatedStringHandler.GetDefaultLength(literalLength, formattedCount)));
			if (recordHoles)
			{
				this.holes = new MessageHole[formattedCount];
				return;
			}
			this.holes = default(global::System.Memory<MessageHole>);
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x00085D3C File Offset: 0x00083F3C
		public DebugLogInterpolatedStringHandler(int literalLength, int formattedCount, out bool isEnabled)
		{
			DebugLog instance = DebugLog.Instance;
			this._pos = (this.holeBegin = (this.holePos = 0));
			if (!instance.ShouldLog)
			{
				this.enabled = (isEnabled = false);
				this._chars = (this._arrayToReturnToPool = null);
				this.holes = default(global::System.Memory<MessageHole>);
				return;
			}
			this.enabled = (isEnabled = true);
			this._chars = (this._arrayToReturnToPool = ArrayPool<char>.Shared.Rent(DebugLogInterpolatedStringHandler.GetDefaultLength(literalLength, formattedCount)));
			if (instance.RecordHoles)
			{
				this.holes = new MessageHole[formattedCount];
				return;
			}
			this.holes = default(global::System.Memory<MessageHole>);
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x00085DF8 File Offset: 0x00083FF8
		public DebugLogInterpolatedStringHandler(int literalLength, int formattedCount, LogLevel level, out bool isEnabled)
		{
			DebugLog instance = DebugLog.Instance;
			this._pos = (this.holeBegin = (this.holePos = 0));
			if (!instance.ShouldLogLevel(level))
			{
				this.enabled = (isEnabled = false);
				this._chars = (this._arrayToReturnToPool = null);
				this.holes = default(global::System.Memory<MessageHole>);
				return;
			}
			this.enabled = (isEnabled = true);
			this._chars = (this._arrayToReturnToPool = ArrayPool<char>.Shared.Rent(DebugLogInterpolatedStringHandler.GetDefaultLength(literalLength, formattedCount)));
			if (instance.ShouldLevelRecordHoles(level))
			{
				this.holes = new MessageHole[formattedCount];
				return;
			}
			this.holes = default(global::System.Memory<MessageHole>);
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x0005497F File Offset: 0x00052B7F
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static int GetDefaultLength(int literalLength, int formattedCount)
		{
			return Math.Max(256, literalLength + formattedCount * 11);
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06002695 RID: 9877 RVA: 0x00085EB5 File Offset: 0x000840B5
		internal global::System.ReadOnlySpan<char> Text
		{
			get
			{
				return this._chars.Slice(0, this._pos);
			}
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x00085ED0 File Offset: 0x000840D0
		[NullableContext(1)]
		public override string ToString()
		{
			return this.Text.ToString();
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x00085EF4 File Offset: 0x000840F4
		[NullableContext(1)]
		public string ToStringAndClear()
		{
			string text = this.Text.ToString();
			this.Clear();
			return text;
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x00085F1B File Offset: 0x0008411B
		[return: Nullable(1)]
		internal string ToStringAndClear(out global::System.ReadOnlyMemory<MessageHole> holes)
		{
			holes = this.holes;
			return this.ToStringAndClear();
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x00085F34 File Offset: 0x00084134
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void Clear()
		{
			char[] arrayToReturnToPool = this._arrayToReturnToPool;
			this = default(DebugLogInterpolatedStringHandler);
			if (arrayToReturnToPool != null)
			{
				ArrayPool<char>.Shared.Return(arrayToReturnToPool, false);
			}
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x00085F60 File Offset: 0x00084160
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

		// Token: 0x0600269B RID: 9883 RVA: 0x00086008 File Offset: 0x00084208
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

		// Token: 0x0600269C RID: 9884 RVA: 0x00086051 File Offset: 0x00084251
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void BeginHole()
		{
			this.holeBegin = this._pos;
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x0008605F File Offset: 0x0008425F
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void EndHole(object obj, bool reprd)
		{
			this.EndHole<object>(in obj, reprd);
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x0008606C File Offset: 0x0008426C
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.NoInlining)]
		private unsafe void EndHole<[Nullable(2)] T>(in T obj, bool reprd)
		{
			if (!this.holes.IsEmpty)
			{
				global::System.Span<MessageHole> span = this.holes.Span;
				int num = this.holePos;
				this.holePos = num + 1;
				*span[num] = (reprd ? new MessageHole(this.holeBegin, this._pos, obj) : new MessageHole(this.holeBegin, this._pos));
			}
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x000860E4 File Offset: 0x000842E4
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(string value)
		{
			this.BeginHole();
			if (value != null && value.AsSpan().TryCopyTo(this._chars.Slice(this._pos)))
			{
				this._pos += value.Length;
			}
			else
			{
				this.AppendFormattedSlow(value);
			}
			this.EndHole<string>(in value, true);
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x00086140 File Offset: 0x00084340
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void AppendFormattedSlow(string value)
		{
			if (value != null)
			{
				this.EnsureCapacityForAdditionalChars(value.Length);
				value.AsSpan().CopyTo(this._chars.Slice(this._pos));
				this._pos += value.Length;
			}
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x0008618E File Offset: 0x0008438E
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(string value, int alignment = 0, string format = null)
		{
			this.AppendFormatted<string>(value, alignment, format);
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x0008619C File Offset: 0x0008439C
		public void AppendFormatted(global::System.ReadOnlySpan<char> value)
		{
			this.BeginHole();
			if (value.TryCopyTo(this._chars.Slice(this._pos)))
			{
				this._pos += value.Length;
			}
			else
			{
				this.GrowThenCopySpan(value);
			}
			this.EndHole(null, false);
		}

		// Token: 0x060026A3 RID: 9891 RVA: 0x000861F0 File Offset: 0x000843F0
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
			this.BeginHole();
			this.EnsureCapacityForAdditionalChars(value.Length + num);
			if (flag)
			{
				value.CopyTo(this._chars.Slice(this._pos));
				this._pos += value.Length;
				this._chars.Slice(this._pos, num).Fill(' ');
				this._pos += num;
			}
			else
			{
				this._chars.Slice(this._pos, num).Fill(' ');
				this._pos += num;
				value.CopyTo(this._chars.Slice(this._pos));
				this._pos += value.Length;
			}
			this.EndHole(null, false);
		}

		// Token: 0x060026A4 RID: 9892 RVA: 0x000862F0 File Offset: 0x000844F0
		[NullableContext(1)]
		public unsafe void AppendFormatted<[Nullable(2)] T>(T value)
		{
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
			this.BeginHole();
			object obj;
			if (DebugFormatter.CanDebugFormat<T>(in value, out obj))
			{
				int num;
				while (!DebugFormatter.TryFormatInto<T>(in value, obj, this._chars.Slice(this._pos), out num))
				{
					this.Grow();
				}
				this._pos += num;
				return;
			}
			string text;
			if (value is IFormattable)
			{
				text = ((IFormattable)((object)value)).ToString(null, null);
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
						goto IL_00EC;
					}
				}
				text2 = ptr.ToString();
				IL_00EC:
				text = text2;
			}
			if (text != null)
			{
				this.AppendStringDirect(text);
			}
			this.EndHole<T>(in value, true);
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x000863FD File Offset: 0x000845FD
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

		// Token: 0x060026A6 RID: 9894 RVA: 0x00086420 File Offset: 0x00084620
		[NullableContext(2)]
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

		// Token: 0x060026A7 RID: 9895 RVA: 0x00086445 File Offset: 0x00084645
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

		// Token: 0x060026A8 RID: 9896 RVA: 0x00086468 File Offset: 0x00084668
		[NullableContext(2)]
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

		// Token: 0x060026A9 RID: 9897 RVA: 0x00086490 File Offset: 0x00084690
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted<[Nullable(2)] T>(T value, int alignment)
		{
			int pos = this._pos;
			this.AppendFormatted<T>(value);
			if (alignment != 0)
			{
				this.AppendOrInsertAlignmentIfNeeded(pos, alignment);
			}
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x000864B8 File Offset: 0x000846B8
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe void AppendFormatted<T>([Nullable(1)] T value, string format)
		{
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
			this.BeginHole();
			object obj;
			if (DebugFormatter.CanDebugFormat<T>(in value, out obj))
			{
				int num;
				while (!DebugFormatter.TryFormatInto<T>(in value, obj, this._chars.Slice(this._pos), out num))
				{
					this.Grow();
				}
				this._pos += num;
				return;
			}
			string text;
			if (value is IFormattable)
			{
				text = ((IFormattable)((object)value)).ToString(format, null);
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
						goto IL_00EE;
					}
				}
				text2 = ptr.ToString();
				IL_00EE:
				text = text2;
			}
			if (text != null)
			{
				this.AppendStringDirect(text);
			}
			this.EndHole<T>(in value, true);
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x000865C8 File Offset: 0x000847C8
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
		{
			int pos = this._pos;
			this.AppendFormatted<T>(value, format);
			if (alignment != 0)
			{
				this.AppendOrInsertAlignmentIfNeeded(pos, alignment);
			}
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x000865F0 File Offset: 0x000847F0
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

		// Token: 0x060026AD RID: 9901 RVA: 0x0008668A File Offset: 0x0008488A
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void EnsureCapacityForAdditionalChars(int additionalChars)
		{
			if (this._chars.Length - this._pos < additionalChars)
			{
				this.Grow(additionalChars);
			}
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x000866A8 File Offset: 0x000848A8
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void GrowThenCopyString(string value)
		{
			this.Grow(value.Length);
			value.AsSpan().CopyTo(this._chars.Slice(this._pos));
			this._pos += value.Length;
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x000866F3 File Offset: 0x000848F3
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void GrowThenCopySpan(global::System.ReadOnlySpan<char> value)
		{
			this.Grow(value.Length);
			value.CopyTo(this._chars.Slice(this._pos));
			this._pos += value.Length;
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x0008672E File Offset: 0x0008492E
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void Grow(int additionalChars)
		{
			this.GrowCore((uint)(this._pos + additionalChars));
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x0008673E File Offset: 0x0008493E
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void Grow()
		{
			this.GrowCore((uint)(this._chars.Length + 1));
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x00086754 File Offset: 0x00084954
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

		// Token: 0x0400393F RID: 14655
		private const int GuessedLengthPerHole = 11;

		// Token: 0x04003940 RID: 14656
		private const int MinimumArrayPoolLength = 256;

		// Token: 0x04003941 RID: 14657
		[Nullable(2)]
		private char[] _arrayToReturnToPool;

		// Token: 0x04003942 RID: 14658
		private global::System.Span<char> _chars;

		// Token: 0x04003943 RID: 14659
		private int _pos;

		// Token: 0x04003944 RID: 14660
		private int holeBegin;

		// Token: 0x04003945 RID: 14661
		private int holePos;

		// Token: 0x04003946 RID: 14662
		private global::System.Memory<MessageHole> holes;

		// Token: 0x04003947 RID: 14663
		internal readonly bool enabled;
	}
}
