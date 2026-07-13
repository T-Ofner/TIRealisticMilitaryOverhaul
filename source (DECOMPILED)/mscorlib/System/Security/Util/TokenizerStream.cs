using System;

namespace System.Security.Util
{
	// Token: 0x0200061D RID: 1565
	internal sealed class TokenizerStream
	{
		// Token: 0x06004423 RID: 17443 RVA: 0x000EFCC2 File Offset: 0x000EDEC2
		internal TokenizerStream()
		{
			this.m_countTokens = 0;
			this.m_headTokens = new TokenizerShortBlock();
			this.m_headStrings = new TokenizerStringBlock();
			this.Reset();
		}

		// Token: 0x06004424 RID: 17444 RVA: 0x000EFCF0 File Offset: 0x000EDEF0
		internal void AddToken(short token)
		{
			if (this.m_currentTokens.m_block.Length <= this.m_indexTokens)
			{
				this.m_currentTokens.m_next = new TokenizerShortBlock();
				this.m_currentTokens = this.m_currentTokens.m_next;
				this.m_indexTokens = 0;
			}
			this.m_countTokens++;
			short[] block = this.m_currentTokens.m_block;
			int indexTokens = this.m_indexTokens;
			this.m_indexTokens = indexTokens + 1;
			block[indexTokens] = token;
		}

		// Token: 0x06004425 RID: 17445 RVA: 0x000EFD68 File Offset: 0x000EDF68
		internal void AddString(string str)
		{
			if (this.m_currentStrings.m_block.Length <= this.m_indexStrings)
			{
				this.m_currentStrings.m_next = new TokenizerStringBlock();
				this.m_currentStrings = this.m_currentStrings.m_next;
				this.m_indexStrings = 0;
			}
			string[] block = this.m_currentStrings.m_block;
			int indexStrings = this.m_indexStrings;
			this.m_indexStrings = indexStrings + 1;
			block[indexStrings] = str;
		}

		// Token: 0x06004426 RID: 17446 RVA: 0x000EFDD0 File Offset: 0x000EDFD0
		internal void Reset()
		{
			this.m_lastTokens = null;
			this.m_currentTokens = this.m_headTokens;
			this.m_currentStrings = this.m_headStrings;
			this.m_indexTokens = 0;
			this.m_indexStrings = 0;
		}

		// Token: 0x06004427 RID: 17447 RVA: 0x000EFE00 File Offset: 0x000EE000
		internal short GetNextFullToken()
		{
			if (this.m_currentTokens.m_block.Length <= this.m_indexTokens)
			{
				this.m_lastTokens = this.m_currentTokens;
				this.m_currentTokens = this.m_currentTokens.m_next;
				this.m_indexTokens = 0;
			}
			short[] block = this.m_currentTokens.m_block;
			int indexTokens = this.m_indexTokens;
			this.m_indexTokens = indexTokens + 1;
			return block[indexTokens];
		}

		// Token: 0x06004428 RID: 17448 RVA: 0x000EFE63 File Offset: 0x000EE063
		internal short GetNextToken()
		{
			return this.GetNextFullToken() & 255;
		}

		// Token: 0x06004429 RID: 17449 RVA: 0x000EFE74 File Offset: 0x000EE074
		internal string GetNextString()
		{
			if (this.m_currentStrings.m_block.Length <= this.m_indexStrings)
			{
				this.m_currentStrings = this.m_currentStrings.m_next;
				this.m_indexStrings = 0;
			}
			string[] block = this.m_currentStrings.m_block;
			int indexStrings = this.m_indexStrings;
			this.m_indexStrings = indexStrings + 1;
			return block[indexStrings];
		}

		// Token: 0x0600442A RID: 17450 RVA: 0x000EFECB File Offset: 0x000EE0CB
		internal void ThrowAwayNextString()
		{
			this.GetNextString();
		}

		// Token: 0x0600442B RID: 17451 RVA: 0x000EFED4 File Offset: 0x000EE0D4
		internal void TagLastToken(short tag)
		{
			if (this.m_indexTokens == 0)
			{
				this.m_lastTokens.m_block[this.m_lastTokens.m_block.Length - 1] = (short)((ushort)this.m_lastTokens.m_block[this.m_lastTokens.m_block.Length - 1] | (ushort)tag);
				return;
			}
			this.m_currentTokens.m_block[this.m_indexTokens - 1] = (short)((ushort)this.m_currentTokens.m_block[this.m_indexTokens - 1] | (ushort)tag);
		}

		// Token: 0x0600442C RID: 17452 RVA: 0x000EFF52 File Offset: 0x000EE152
		internal int GetTokenCount()
		{
			return this.m_countTokens;
		}

		// Token: 0x0600442D RID: 17453 RVA: 0x000EFF5C File Offset: 0x000EE15C
		internal void GoToPosition(int position)
		{
			this.Reset();
			for (int i = 0; i < position; i++)
			{
				if (this.GetNextToken() == 3)
				{
					this.ThrowAwayNextString();
				}
			}
		}

		// Token: 0x04002260 RID: 8800
		private int m_countTokens;

		// Token: 0x04002261 RID: 8801
		private TokenizerShortBlock m_headTokens;

		// Token: 0x04002262 RID: 8802
		private TokenizerShortBlock m_lastTokens;

		// Token: 0x04002263 RID: 8803
		private TokenizerShortBlock m_currentTokens;

		// Token: 0x04002264 RID: 8804
		private int m_indexTokens;

		// Token: 0x04002265 RID: 8805
		private TokenizerStringBlock m_headStrings;

		// Token: 0x04002266 RID: 8806
		private TokenizerStringBlock m_currentStrings;

		// Token: 0x04002267 RID: 8807
		private int m_indexStrings;
	}
}
