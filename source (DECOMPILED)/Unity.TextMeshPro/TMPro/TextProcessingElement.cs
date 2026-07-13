using System;
using System.Diagnostics;

namespace TMPro
{
	// Token: 0x02000067 RID: 103
	[DebuggerDisplay("{DebuggerDisplay()}")]
	internal struct TextProcessingElement
	{
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x000235D7 File Offset: 0x000217D7
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x000235DF File Offset: 0x000217DF
		public TextProcessingElementType ElementType
		{
			get
			{
				return this.m_ElementType;
			}
			set
			{
				this.m_ElementType = value;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x000235E8 File Offset: 0x000217E8
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x000235F0 File Offset: 0x000217F0
		public int StartIndex
		{
			get
			{
				return this.m_StartIndex;
			}
			set
			{
				this.m_StartIndex = value;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x000235F9 File Offset: 0x000217F9
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x00023601 File Offset: 0x00021801
		public int Length
		{
			get
			{
				return this.m_Length;
			}
			set
			{
				this.m_Length = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0002360A File Offset: 0x0002180A
		public CharacterElement CharacterElement
		{
			get
			{
				return this.m_CharacterElement;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x00023612 File Offset: 0x00021812
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x0002361A File Offset: 0x0002181A
		public MarkupElement MarkupElement
		{
			get
			{
				return this.m_MarkupElement;
			}
			set
			{
				this.m_MarkupElement = value;
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00023623 File Offset: 0x00021823
		public TextProcessingElement(TextProcessingElementType elementType, int startIndex, int length)
		{
			this.m_ElementType = elementType;
			this.m_StartIndex = startIndex;
			this.m_Length = length;
			this.m_CharacterElement = default(CharacterElement);
			this.m_MarkupElement = default(MarkupElement);
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00023652 File Offset: 0x00021852
		public TextProcessingElement(TMP_TextElement textElement, int startIndex, int length)
		{
			this.m_ElementType = TextProcessingElementType.TextCharacterElement;
			this.m_StartIndex = startIndex;
			this.m_Length = length;
			this.m_CharacterElement = new CharacterElement(textElement);
			this.m_MarkupElement = default(MarkupElement);
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00023681 File Offset: 0x00021881
		public TextProcessingElement(CharacterElement characterElement, int startIndex, int length)
		{
			this.m_ElementType = TextProcessingElementType.TextCharacterElement;
			this.m_StartIndex = startIndex;
			this.m_Length = length;
			this.m_CharacterElement = characterElement;
			this.m_MarkupElement = default(MarkupElement);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x000236AB File Offset: 0x000218AB
		public TextProcessingElement(MarkupElement markupElement)
		{
			this.m_ElementType = TextProcessingElementType.TextMarkupElement;
			this.m_StartIndex = markupElement.ValueStartIndex;
			this.m_Length = markupElement.ValueLength;
			this.m_CharacterElement = default(CharacterElement);
			this.m_MarkupElement = markupElement;
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x000236E4 File Offset: 0x000218E4
		public static TextProcessingElement Undefined
		{
			get
			{
				return new TextProcessingElement
				{
					ElementType = TextProcessingElementType.Undefined
				};
			}
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00023704 File Offset: 0x00021904
		private string DebuggerDisplay()
		{
			if (this.m_ElementType != TextProcessingElementType.TextCharacterElement)
			{
				return string.Format("Markup = {0}", (MarkupTag)this.m_MarkupElement.NameHashCode);
			}
			return string.Format("Unicode ({0})   '{1}' ", this.m_CharacterElement.Unicode, (char)this.m_CharacterElement.Unicode);
		}

		// Token: 0x040004B7 RID: 1207
		private TextProcessingElementType m_ElementType;

		// Token: 0x040004B8 RID: 1208
		private int m_StartIndex;

		// Token: 0x040004B9 RID: 1209
		private int m_Length;

		// Token: 0x040004BA RID: 1210
		private CharacterElement m_CharacterElement;

		// Token: 0x040004BB RID: 1211
		private MarkupElement m_MarkupElement;
	}
}
