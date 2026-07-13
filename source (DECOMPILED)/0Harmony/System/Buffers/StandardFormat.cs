using System;
using System.Runtime.CompilerServices;

namespace System.Buffers
{
	// Token: 0x0200047F RID: 1151
	internal readonly struct StandardFormat : IEquatable<StandardFormat>
	{
		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06001945 RID: 6469 RVA: 0x000531BF File Offset: 0x000513BF
		public char Symbol
		{
			get
			{
				return (char)this._format;
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06001946 RID: 6470 RVA: 0x000531C7 File Offset: 0x000513C7
		public byte Precision
		{
			get
			{
				return this._precision;
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06001947 RID: 6471 RVA: 0x000531CF File Offset: 0x000513CF
		public bool HasPrecision
		{
			get
			{
				return this._precision != byte.MaxValue;
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06001948 RID: 6472 RVA: 0x000531E1 File Offset: 0x000513E1
		public bool IsDefault
		{
			get
			{
				return this._format == 0 && this._precision == 0;
			}
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x000531F6 File Offset: 0x000513F6
		public StandardFormat(char symbol, byte precision = 255)
		{
			if (precision != 255 && precision > 99)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_PrecisionTooLarge();
			}
			if (symbol != (char)((byte)symbol))
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_SymbolDoesNotFit();
			}
			this._format = (byte)symbol;
			this._precision = precision;
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x00053223 File Offset: 0x00051423
		public static implicit operator StandardFormat(char symbol)
		{
			return new StandardFormat(symbol, byte.MaxValue);
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x00053230 File Offset: 0x00051430
		public unsafe static StandardFormat Parse(global::System.ReadOnlySpan<char> format)
		{
			if (format.Length == 0)
			{
				return default(StandardFormat);
			}
			char c = (char)(*format[0]);
			byte b;
			if (format.Length == 1)
			{
				b = byte.MaxValue;
			}
			else
			{
				uint num = 0U;
				for (int i = 1; i < format.Length; i++)
				{
					uint num2 = (uint)(*format[i] - 48);
					if (num2 > 9U)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
						defaultInterpolatedStringHandler.AppendLiteral("Cannot parse precision (max is ");
						defaultInterpolatedStringHandler.AppendFormatted<byte>(99);
						defaultInterpolatedStringHandler.AppendLiteral(")");
						throw new FormatException(defaultInterpolatedStringHandler.ToStringAndClear());
					}
					num = num * 10U + num2;
					if (num > 99U)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 1);
						defaultInterpolatedStringHandler.AppendLiteral("Precision is larger than the maximum ");
						defaultInterpolatedStringHandler.AppendFormatted<byte>(99);
						throw new FormatException(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
				b = (byte)num;
			}
			return new StandardFormat(c, b);
		}

		// Token: 0x0600194C RID: 6476 RVA: 0x00053320 File Offset: 0x00051520
		[NullableContext(2)]
		public static StandardFormat Parse(string format)
		{
			if (format != null)
			{
				return StandardFormat.Parse(format.AsSpan());
			}
			return default(StandardFormat);
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x00053348 File Offset: 0x00051548
		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			if (obj is StandardFormat)
			{
				StandardFormat standardFormat = (StandardFormat)obj;
				return this.Equals(standardFormat);
			}
			return false;
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x00053370 File Offset: 0x00051570
		public override int GetHashCode()
		{
			return this._format.GetHashCode() ^ this._precision.GetHashCode();
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x0005339A File Offset: 0x0005159A
		public bool Equals(StandardFormat other)
		{
			return this._format == other._format && this._precision == other._precision;
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x000533BC File Offset: 0x000515BC
		[NullableContext(1)]
		public unsafe override string ToString()
		{
			char* ptr = stackalloc char[(UIntPtr)8];
			int num = 0;
			char symbol = this.Symbol;
			if (symbol != '\0')
			{
				ptr[(IntPtr)(num++) * 2] = symbol;
				byte b = this.Precision;
				if (b != 255)
				{
					if (b >= 100)
					{
						ptr[(IntPtr)(num++) * 2] = (char)(48 + b / 100 % 10);
						b %= 100;
					}
					if (b >= 10)
					{
						ptr[(IntPtr)(num++) * 2] = (char)(48 + b / 10 % 10);
						b %= 10;
					}
					ptr[(IntPtr)(num++) * 2] = (char)(48 + b);
				}
			}
			return new string(ptr, 0, num);
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x0005344F File Offset: 0x0005164F
		public static bool operator ==(StandardFormat left, StandardFormat right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x00053459 File Offset: 0x00051659
		public static bool operator !=(StandardFormat left, StandardFormat right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001063 RID: 4195
		public const byte NoPrecision = 255;

		// Token: 0x04001064 RID: 4196
		public const byte MaxPrecision = 99;

		// Token: 0x04001065 RID: 4197
		private readonly byte _format;

		// Token: 0x04001066 RID: 4198
		private readonly byte _precision;
	}
}
