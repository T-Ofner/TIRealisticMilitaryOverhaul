using System;

namespace System.Text
{
	// Token: 0x0200027A RID: 634
	[Serializable]
	public sealed class EncoderReplacementFallback : EncoderFallback
	{
		// Token: 0x06001CEE RID: 7406 RVA: 0x0006CE55 File Offset: 0x0006B055
		public EncoderReplacementFallback()
			: this("?")
		{
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x0006CE64 File Offset: 0x0006B064
		public EncoderReplacementFallback(string replacement)
		{
			if (replacement == null)
			{
				throw new ArgumentNullException("replacement");
			}
			bool flag = false;
			for (int i = 0; i < replacement.Length; i++)
			{
				if (char.IsSurrogate(replacement, i))
				{
					if (char.IsHighSurrogate(replacement, i))
					{
						if (flag)
						{
							break;
						}
						flag = true;
					}
					else
					{
						if (!flag)
						{
							flag = true;
							break;
						}
						flag = false;
					}
				}
				else if (flag)
				{
					break;
				}
			}
			if (flag)
			{
				throw new ArgumentException(Environment.GetResourceString("String contains invalid Unicode code points.", new object[] { "replacement" }));
			}
			this.strDefault = replacement;
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06001CF0 RID: 7408 RVA: 0x0006CEE7 File Offset: 0x0006B0E7
		public string DefaultString
		{
			get
			{
				return this.strDefault;
			}
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x0006CEEF File Offset: 0x0006B0EF
		public override EncoderFallbackBuffer CreateFallbackBuffer()
		{
			return new EncoderReplacementFallbackBuffer(this);
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06001CF2 RID: 7410 RVA: 0x0006CEF7 File Offset: 0x0006B0F7
		public override int MaxCharCount
		{
			get
			{
				return this.strDefault.Length;
			}
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x0006CF04 File Offset: 0x0006B104
		public override bool Equals(object value)
		{
			EncoderReplacementFallback encoderReplacementFallback = value as EncoderReplacementFallback;
			return encoderReplacementFallback != null && this.strDefault == encoderReplacementFallback.strDefault;
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x0006CF2E File Offset: 0x0006B12E
		public override int GetHashCode()
		{
			return this.strDefault.GetHashCode();
		}

		// Token: 0x04000FF8 RID: 4088
		private string strDefault;
	}
}
