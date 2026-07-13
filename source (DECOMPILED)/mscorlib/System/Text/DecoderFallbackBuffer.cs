using System;
using System.Globalization;
using System.Security;

namespace System.Text
{
	// Token: 0x0200026D RID: 621
	public abstract class DecoderFallbackBuffer
	{
		// Token: 0x06001C73 RID: 7283
		public abstract bool Fallback(byte[] bytesUnknown, int index);

		// Token: 0x06001C74 RID: 7284
		public abstract char GetNextChar();

		// Token: 0x06001C75 RID: 7285
		public abstract bool MovePrevious();

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06001C76 RID: 7286
		public abstract int Remaining { get; }

		// Token: 0x06001C77 RID: 7287 RVA: 0x0006B410 File Offset: 0x00069610
		public virtual void Reset()
		{
			while (this.GetNextChar() != '\0')
			{
			}
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x0006B41A File Offset: 0x0006961A
		[SecurityCritical]
		internal void InternalReset()
		{
			this.byteStart = null;
			this.Reset();
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x0006B42A File Offset: 0x0006962A
		[SecurityCritical]
		internal unsafe void InternalInitialize(byte* byteStart, char* charEnd)
		{
			this.byteStart = byteStart;
			this.charEnd = charEnd;
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x0006B43C File Offset: 0x0006963C
		[SecurityCritical]
		internal unsafe virtual bool InternalFallback(byte[] bytes, byte* pBytes, ref char* chars)
		{
			if (this.Fallback(bytes, (int)((long)(pBytes - this.byteStart) - (long)bytes.Length)))
			{
				char* ptr = chars;
				bool flag = false;
				char nextChar;
				while ((nextChar = this.GetNextChar()) != '\0')
				{
					if (char.IsSurrogate(nextChar))
					{
						if (char.IsHighSurrogate(nextChar))
						{
							if (flag)
							{
								throw new ArgumentException(Environment.GetResourceString("String contains invalid Unicode code points."));
							}
							flag = true;
						}
						else
						{
							if (!flag)
							{
								throw new ArgumentException(Environment.GetResourceString("String contains invalid Unicode code points."));
							}
							flag = false;
						}
					}
					if (ptr >= this.charEnd)
					{
						return false;
					}
					*(ptr++) = nextChar;
				}
				if (flag)
				{
					throw new ArgumentException(Environment.GetResourceString("String contains invalid Unicode code points."));
				}
				chars = ptr;
			}
			return true;
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x0006B4DC File Offset: 0x000696DC
		[SecurityCritical]
		internal unsafe virtual int InternalFallback(byte[] bytes, byte* pBytes)
		{
			if (!this.Fallback(bytes, (int)((long)(pBytes - this.byteStart) - (long)bytes.Length)))
			{
				return 0;
			}
			int num = 0;
			bool flag = false;
			char nextChar;
			while ((nextChar = this.GetNextChar()) != '\0')
			{
				if (char.IsSurrogate(nextChar))
				{
					if (char.IsHighSurrogate(nextChar))
					{
						if (flag)
						{
							throw new ArgumentException(Environment.GetResourceString("String contains invalid Unicode code points."));
						}
						flag = true;
					}
					else
					{
						if (!flag)
						{
							throw new ArgumentException(Environment.GetResourceString("String contains invalid Unicode code points."));
						}
						flag = false;
					}
				}
				num++;
			}
			if (flag)
			{
				throw new ArgumentException(Environment.GetResourceString("String contains invalid Unicode code points."));
			}
			return num;
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x0006B56C File Offset: 0x0006976C
		internal void ThrowLastBytesRecursive(byte[] bytesUnknown)
		{
			StringBuilder stringBuilder = new StringBuilder(bytesUnknown.Length * 3);
			int num = 0;
			while (num < bytesUnknown.Length && num < 20)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" ");
				}
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\\x{0:X2}", bytesUnknown[num]));
				num++;
			}
			if (num == 20)
			{
				stringBuilder.Append(" ...");
			}
			throw new ArgumentException(Environment.GetResourceString("Recursive fallback not allowed for bytes {0}.", new object[] { stringBuilder.ToString() }), "bytesUnknown");
		}

		// Token: 0x04000FD0 RID: 4048
		[SecurityCritical]
		internal unsafe byte* byteStart;

		// Token: 0x04000FD1 RID: 4049
		[SecurityCritical]
		internal unsafe char* charEnd;
	}
}
