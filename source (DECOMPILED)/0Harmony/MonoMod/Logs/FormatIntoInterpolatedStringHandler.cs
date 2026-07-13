using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Logs
{
	// Token: 0x020007F8 RID: 2040
	[NullableContext(2)]
	[Nullable(0)]
	[InterpolatedStringHandler]
	internal ref struct FormatIntoInterpolatedStringHandler
	{
		// Token: 0x060026B3 RID: 9907 RVA: 0x000867E3 File Offset: 0x000849E3
		[NullableContext(0)]
		public FormatIntoInterpolatedStringHandler(int literalLen, int numHoles, global::System.Span<char> into, out bool enabled)
		{
			this._chars = into;
			this.pos = 0;
			if (into.Length < literalLen)
			{
				this.incomplete = true;
				enabled = false;
				return;
			}
			this.incomplete = false;
			enabled = true;
		}

		// Token: 0x060026B4 RID: 9908 RVA: 0x00086814 File Offset: 0x00084A14
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe bool AppendLiteral(string value)
		{
			if (value.Length == 1)
			{
				global::System.Span<char> chars = this._chars;
				int num = this.pos;
				if (num < chars.Length)
				{
					*chars[num] = value[0];
					this.pos = num + 1;
					return true;
				}
				this.incomplete = true;
				return false;
			}
			else
			{
				if (value.Length != 2)
				{
					return this.AppendStringDirect(value);
				}
				global::System.Span<char> chars2 = this._chars;
				int num2 = this.pos;
				if ((ulong)num2 < (ulong)((long)(chars2.Length - 1)))
				{
					value.AsSpan().CopyTo(chars2.Slice(num2));
					this.pos = num2 + 2;
					return true;
				}
				this.incomplete = true;
				return false;
			}
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x000868C0 File Offset: 0x00084AC0
		[NullableContext(1)]
		private bool AppendStringDirect(string value)
		{
			if (value.AsSpan().TryCopyTo(this._chars.Slice(this.pos)))
			{
				this.pos += value.Length;
				return true;
			}
			this.incomplete = true;
			return false;
		}

		// Token: 0x060026B6 RID: 9910 RVA: 0x0008690C File Offset: 0x00084B0C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool AppendFormatted(string value)
		{
			if (value == null)
			{
				return true;
			}
			if (value.AsSpan().TryCopyTo(this._chars.Slice(this.pos)))
			{
				this.pos += value.Length;
				return true;
			}
			this.incomplete = true;
			return false;
		}

		// Token: 0x060026B7 RID: 9911 RVA: 0x0008695C File Offset: 0x00084B5C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool AppendFormatted(string value, int alignment = 0, string format = null)
		{
			return this.AppendFormatted<string>(value, alignment, format);
		}

		// Token: 0x060026B8 RID: 9912 RVA: 0x00086967 File Offset: 0x00084B67
		[NullableContext(0)]
		public bool AppendFormatted(global::System.ReadOnlySpan<char> value)
		{
			if (value.TryCopyTo(this._chars.Slice(this.pos)))
			{
				this.pos += value.Length;
				return true;
			}
			this.incomplete = true;
			return false;
		}

		// Token: 0x060026B9 RID: 9913 RVA: 0x000869A4 File Offset: 0x00084BA4
		[NullableContext(0)]
		public bool AppendFormatted(global::System.ReadOnlySpan<char> value, int alignment = 0, [Nullable(2)] string format = null)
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
				return this.AppendFormatted(value);
			}
			if (this._chars.Slice(this.pos).Length < value.Length + num)
			{
				this.incomplete = true;
				return false;
			}
			if (flag)
			{
				value.CopyTo(this._chars.Slice(this.pos));
				this.pos += value.Length;
				this._chars.Slice(this.pos, num).Fill(' ');
				this.pos += num;
			}
			else
			{
				this._chars.Slice(this.pos, num).Fill(' ');
				this.pos += num;
				value.CopyTo(this._chars.Slice(this.pos));
				this.pos += value.Length;
			}
			return true;
		}

		// Token: 0x060026BA RID: 9914 RVA: 0x00086AB4 File Offset: 0x00084CB4
		[NullableContext(1)]
		public unsafe bool AppendFormatted<[Nullable(2)] T>(T value)
		{
			if (typeof(T) == typeof(IntPtr))
			{
				return this.AppendFormatted(*Unsafe.As<T, IntPtr>(ref value));
			}
			if (typeof(T) == typeof(UIntPtr))
			{
				return this.AppendFormatted(*Unsafe.As<T, UIntPtr>(ref value));
			}
			object obj;
			if (!DebugFormatter.CanDebugFormat<T>(in value, out obj))
			{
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
							goto IL_00E8;
						}
					}
					text2 = ptr.ToString();
					IL_00E8:
					text = text2;
				}
				return text == null || this.AppendStringDirect(text);
			}
			int num;
			if (!DebugFormatter.TryFormatInto<T>(in value, obj, this._chars.Slice(this.pos), out num))
			{
				this.incomplete = true;
				return false;
			}
			this.pos += num;
			return true;
		}

		// Token: 0x060026BB RID: 9915 RVA: 0x00086BB6 File Offset: 0x00084DB6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool AppendFormatted(IntPtr value)
		{
			if (IntPtr.Size == 4)
			{
				return this.AppendFormatted<int>((int)value);
			}
			return this.AppendFormatted<long>((long)value);
		}

		// Token: 0x060026BC RID: 9916 RVA: 0x00086BD9 File Offset: 0x00084DD9
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool AppendFormatted(IntPtr value, string format)
		{
			if (IntPtr.Size == 4)
			{
				return this.AppendFormatted<int>((int)value, format);
			}
			return this.AppendFormatted<long>((long)value, format);
		}

		// Token: 0x060026BD RID: 9917 RVA: 0x00086BFE File Offset: 0x00084DFE
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool AppendFormatted(UIntPtr value)
		{
			if (UIntPtr.Size == 4)
			{
				return this.AppendFormatted<uint>((uint)value);
			}
			return this.AppendFormatted<ulong>((ulong)value);
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x00086C21 File Offset: 0x00084E21
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool AppendFormatted(UIntPtr value, string format)
		{
			if (UIntPtr.Size == 4)
			{
				return this.AppendFormatted<uint>((uint)value, format);
			}
			return this.AppendFormatted<ulong>((ulong)value, format);
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x00086C48 File Offset: 0x00084E48
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool AppendFormatted<[Nullable(2)] T>(T value, int alignment)
		{
			int num = this.pos;
			return this.AppendFormatted<T>(value) && (alignment == 0 || this.AppendOrInsertAlignmentIfNeeded(num, alignment));
		}

		// Token: 0x060026C0 RID: 9920 RVA: 0x00086C74 File Offset: 0x00084E74
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe bool AppendFormatted<T>([Nullable(1)] T value, string format)
		{
			if (typeof(T) == typeof(IntPtr))
			{
				return this.AppendFormatted(*Unsafe.As<T, IntPtr>(ref value), format);
			}
			if (typeof(T) == typeof(UIntPtr))
			{
				return this.AppendFormatted(*Unsafe.As<T, UIntPtr>(ref value), format);
			}
			object obj;
			if (!DebugFormatter.CanDebugFormat<T>(in value, out obj))
			{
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
							goto IL_00EA;
						}
					}
					text2 = ptr.ToString();
					IL_00EA:
					text = text2;
				}
				return text == null || this.AppendStringDirect(text);
			}
			int num;
			if (!DebugFormatter.TryFormatInto<T>(in value, obj, this._chars.Slice(this.pos), out num))
			{
				this.incomplete = true;
				return false;
			}
			this.pos += num;
			return true;
		}

		// Token: 0x060026C1 RID: 9921 RVA: 0x00086D78 File Offset: 0x00084F78
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
		{
			int num = this.pos;
			return this.AppendFormatted<T>(value, format) && (alignment == 0 || this.AppendOrInsertAlignmentIfNeeded(num, alignment));
		}

		// Token: 0x060026C2 RID: 9922 RVA: 0x00086DA8 File Offset: 0x00084FA8
		private bool AppendOrInsertAlignmentIfNeeded(int startingPos, int alignment)
		{
			int num = this.pos - startingPos;
			bool flag = false;
			if (alignment < 0)
			{
				flag = true;
				alignment = -alignment;
			}
			int num2 = alignment - num;
			if (num2 > 0)
			{
				if (this._chars.Slice(this.pos).Length < num2)
				{
					this.incomplete = true;
					return false;
				}
				if (flag)
				{
					this._chars.Slice(this.pos, num2).Fill(' ');
				}
				else
				{
					this._chars.Slice(startingPos, num).CopyTo(this._chars.Slice(startingPos + num2));
					this._chars.Slice(startingPos, num2).Fill(' ');
				}
				this.pos += num2;
			}
			return true;
		}

		// Token: 0x04003948 RID: 14664
		[Nullable(0)]
		private readonly global::System.Span<char> _chars;

		// Token: 0x04003949 RID: 14665
		internal int pos;

		// Token: 0x0400394A RID: 14666
		internal bool incomplete;
	}
}
