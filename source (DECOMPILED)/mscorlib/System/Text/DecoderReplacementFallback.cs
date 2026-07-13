using System;

namespace System.Text
{
	// Token: 0x0200026F RID: 623
	[Serializable]
	public sealed class DecoderReplacementFallback : DecoderFallback
	{
		// Token: 0x06001C8E RID: 7310 RVA: 0x0006BB3E File Offset: 0x00069D3E
		public DecoderReplacementFallback()
			: this("?")
		{
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x0006BB4C File Offset: 0x00069D4C
		public DecoderReplacementFallback(string replacement)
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

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001C90 RID: 7312 RVA: 0x0006BBCF File Offset: 0x00069DCF
		public string DefaultString
		{
			get
			{
				return this.strDefault;
			}
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x0006BBD7 File Offset: 0x00069DD7
		public override DecoderFallbackBuffer CreateFallbackBuffer()
		{
			return new DecoderReplacementFallbackBuffer(this);
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001C92 RID: 7314 RVA: 0x0006BBDF File Offset: 0x00069DDF
		public override int MaxCharCount
		{
			get
			{
				return this.strDefault.Length;
			}
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x0006BBEC File Offset: 0x00069DEC
		public override bool Equals(object value)
		{
			DecoderReplacementFallback decoderReplacementFallback = value as DecoderReplacementFallback;
			return decoderReplacementFallback != null && this.strDefault == decoderReplacementFallback.strDefault;
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x0006BC16 File Offset: 0x00069E16
		public override int GetHashCode()
		{
			return this.strDefault.GetHashCode();
		}

		// Token: 0x04000FD6 RID: 4054
		private string strDefault;
	}
}
