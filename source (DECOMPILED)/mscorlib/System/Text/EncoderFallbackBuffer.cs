using System;
using System.Security;

namespace System.Text
{
	// Token: 0x02000278 RID: 632
	public abstract class EncoderFallbackBuffer
	{
		// Token: 0x06001CD3 RID: 7379
		public abstract bool Fallback(char charUnknown, int index);

		// Token: 0x06001CD4 RID: 7380
		public abstract bool Fallback(char charUnknownHigh, char charUnknownLow, int index);

		// Token: 0x06001CD5 RID: 7381
		public abstract char GetNextChar();

		// Token: 0x06001CD6 RID: 7382
		public abstract bool MovePrevious();

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06001CD7 RID: 7383
		public abstract int Remaining { get; }

		// Token: 0x06001CD8 RID: 7384 RVA: 0x0006C758 File Offset: 0x0006A958
		public virtual void Reset()
		{
			while (this.GetNextChar() != '\0')
			{
			}
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x0006C762 File Offset: 0x0006A962
		[SecurityCritical]
		internal void InternalReset()
		{
			this.charStart = null;
			this.bFallingBack = false;
			this.iRecursionCount = 0;
			this.Reset();
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x0006C780 File Offset: 0x0006A980
		[SecurityCritical]
		internal unsafe void InternalInitialize(char* charStart, char* charEnd, EncoderNLS encoder, bool setEncoder)
		{
			this.charStart = charStart;
			this.charEnd = charEnd;
			this.encoder = encoder;
			this.setEncoder = setEncoder;
			this.bUsedEncoder = false;
			this.bFallingBack = false;
			this.iRecursionCount = 0;
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x0006C7B4 File Offset: 0x0006A9B4
		internal char InternalGetNextChar()
		{
			char nextChar = this.GetNextChar();
			this.bFallingBack = nextChar > '\0';
			if (nextChar == '\0')
			{
				this.iRecursionCount = 0;
			}
			return nextChar;
		}

		// Token: 0x06001CDC RID: 7388 RVA: 0x0006C7E0 File Offset: 0x0006A9E0
		[SecurityCritical]
		internal unsafe virtual bool InternalFallback(char ch, ref char* chars)
		{
			int num = (chars - this.charStart) / 2 - 1;
			if (char.IsHighSurrogate(ch))
			{
				if (chars >= this.charEnd)
				{
					if (this.encoder != null && !this.encoder.MustFlush)
					{
						if (this.setEncoder)
						{
							this.bUsedEncoder = true;
							this.encoder.charLeftOver = ch;
						}
						this.bFallingBack = false;
						return false;
					}
				}
				else
				{
					char c = (char)(*chars);
					if (char.IsLowSurrogate(c))
					{
						if (this.bFallingBack)
						{
							int num2 = this.iRecursionCount;
							this.iRecursionCount = num2 + 1;
							if (num2 > 250)
							{
								this.ThrowLastCharRecursive(char.ConvertToUtf32(ch, c));
							}
						}
						chars += 2;
						this.bFallingBack = this.Fallback(ch, c, num);
						return this.bFallingBack;
					}
				}
			}
			if (this.bFallingBack)
			{
				int num2 = this.iRecursionCount;
				this.iRecursionCount = num2 + 1;
				if (num2 > 250)
				{
					this.ThrowLastCharRecursive((int)ch);
				}
			}
			this.bFallingBack = this.Fallback(ch, num);
			return this.bFallingBack;
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x0006C8DE File Offset: 0x0006AADE
		internal void ThrowLastCharRecursive(int charRecursive)
		{
			throw new ArgumentException(Environment.GetResourceString("Recursive fallback not allowed for character \\\\u{0:X4}.", new object[] { charRecursive }), "chars");
		}

		// Token: 0x04000FEB RID: 4075
		[SecurityCritical]
		internal unsafe char* charStart;

		// Token: 0x04000FEC RID: 4076
		[SecurityCritical]
		internal unsafe char* charEnd;

		// Token: 0x04000FED RID: 4077
		internal EncoderNLS encoder;

		// Token: 0x04000FEE RID: 4078
		internal bool setEncoder;

		// Token: 0x04000FEF RID: 4079
		internal bool bUsedEncoder;

		// Token: 0x04000FF0 RID: 4080
		internal bool bFallingBack;

		// Token: 0x04000FF1 RID: 4081
		internal int iRecursionCount;

		// Token: 0x04000FF2 RID: 4082
		private const int iMaxRecursion = 250;
	}
}
