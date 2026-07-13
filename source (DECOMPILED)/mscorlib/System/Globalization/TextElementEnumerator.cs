using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Unity;

namespace System.Globalization
{
	// Token: 0x02000427 RID: 1063
	[ComVisible(true)]
	[Serializable]
	public class TextElementEnumerator : IEnumerator
	{
		// Token: 0x06003304 RID: 13060 RVA: 0x000B6B55 File Offset: 0x000B4D55
		internal TextElementEnumerator(string str, int startIndex, int strLen)
		{
			this.str = str;
			this.startIndex = startIndex;
			this.strLen = strLen;
			this.Reset();
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x000B6B78 File Offset: 0x000B4D78
		[OnDeserializing]
		private void OnDeserializing(StreamingContext ctx)
		{
			this.charLen = -1;
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x000B6B84 File Offset: 0x000B4D84
		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
			this.strLen = this.endIndex + 1;
			this.currTextElementLen = this.nextTextElementLen;
			if (this.charLen == -1)
			{
				this.uc = CharUnicodeInfo.InternalGetUnicodeCategory(this.str, this.index, out this.charLen);
			}
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x000B6BD1 File Offset: 0x000B4DD1
		[OnSerializing]
		private void OnSerializing(StreamingContext ctx)
		{
			this.endIndex = this.strLen - 1;
			this.nextTextElementLen = this.currTextElementLen;
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x000B6BF0 File Offset: 0x000B4DF0
		public bool MoveNext()
		{
			if (this.index >= this.strLen)
			{
				this.index = this.strLen + 1;
				return false;
			}
			this.currTextElementLen = StringInfo.GetCurrentTextElementLen(this.str, this.index, this.strLen, ref this.uc, ref this.charLen);
			this.index += this.currTextElementLen;
			return true;
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06003309 RID: 13065 RVA: 0x000B6C58 File Offset: 0x000B4E58
		public object Current
		{
			get
			{
				return this.GetTextElement();
			}
		}

		// Token: 0x0600330A RID: 13066 RVA: 0x000B6C60 File Offset: 0x000B4E60
		public string GetTextElement()
		{
			if (this.index == this.startIndex)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Enumeration has not started. Call MoveNext."));
			}
			if (this.index > this.strLen)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Enumeration already finished."));
			}
			return this.str.Substring(this.index - this.currTextElementLen, this.currTextElementLen);
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x0600330B RID: 13067 RVA: 0x000B6CC7 File Offset: 0x000B4EC7
		public int ElementIndex
		{
			get
			{
				if (this.index == this.startIndex)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Enumeration has not started. Call MoveNext."));
				}
				return this.index - this.currTextElementLen;
			}
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x000B6CF4 File Offset: 0x000B4EF4
		public void Reset()
		{
			this.index = this.startIndex;
			if (this.index < this.strLen)
			{
				this.uc = CharUnicodeInfo.InternalGetUnicodeCategory(this.str, this.index, out this.charLen);
			}
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal TextElementEnumerator()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001B05 RID: 6917
		private string str;

		// Token: 0x04001B06 RID: 6918
		private int index;

		// Token: 0x04001B07 RID: 6919
		private int startIndex;

		// Token: 0x04001B08 RID: 6920
		[NonSerialized]
		private int strLen;

		// Token: 0x04001B09 RID: 6921
		[NonSerialized]
		private int currTextElementLen;

		// Token: 0x04001B0A RID: 6922
		[OptionalField(VersionAdded = 2)]
		private UnicodeCategory uc;

		// Token: 0x04001B0B RID: 6923
		[OptionalField(VersionAdded = 2)]
		private int charLen;

		// Token: 0x04001B0C RID: 6924
		private int endIndex;

		// Token: 0x04001B0D RID: 6925
		private int nextTextElementLen;
	}
}
