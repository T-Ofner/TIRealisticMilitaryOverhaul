using System;

namespace System.Text
{
	// Token: 0x02000275 RID: 629
	public sealed class EncoderExceptionFallbackBuffer : EncoderFallbackBuffer
	{
		// Token: 0x06001CBD RID: 7357 RVA: 0x0006C49E File Offset: 0x0006A69E
		public override bool Fallback(char charUnknown, int index)
		{
			throw new EncoderFallbackException(Environment.GetResourceString("Unable to translate Unicode character \\\\u{0:X4} at index {1} to specified code page.", new object[]
			{
				(int)charUnknown,
				index
			}), charUnknown, index);
		}

		// Token: 0x06001CBE RID: 7358 RVA: 0x0006C4CC File Offset: 0x0006A6CC
		public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index)
		{
			if (!char.IsHighSurrogate(charUnknownHigh))
			{
				throw new ArgumentOutOfRangeException("charUnknownHigh", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[] { 55296, 56319 }));
			}
			if (!char.IsLowSurrogate(charUnknownLow))
			{
				throw new ArgumentOutOfRangeException("charUnknownLow", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[] { 56320, 57343 }));
			}
			int num = char.ConvertToUtf32(charUnknownHigh, charUnknownLow);
			throw new EncoderFallbackException(Environment.GetResourceString("Unable to translate Unicode character \\\\u{0:X4} at index {1} to specified code page.", new object[] { num, index }), charUnknownHigh, charUnknownLow, index);
		}

		// Token: 0x06001CBF RID: 7359 RVA: 0x00015ED5 File Offset: 0x000140D5
		public override char GetNextChar()
		{
			return '\0';
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x00015ED5 File Offset: 0x000140D5
		public override bool MovePrevious()
		{
			return false;
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06001CC1 RID: 7361 RVA: 0x00015ED5 File Offset: 0x000140D5
		public override int Remaining
		{
			get
			{
				return 0;
			}
		}
	}
}
