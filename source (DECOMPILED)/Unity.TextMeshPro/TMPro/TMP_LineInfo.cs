using System;

namespace TMPro
{
	// Token: 0x02000038 RID: 56
	public struct TMP_LineInfo
	{
		// Token: 0x040001A7 RID: 423
		internal int controlCharacterCount;

		// Token: 0x040001A8 RID: 424
		public int characterCount;

		// Token: 0x040001A9 RID: 425
		public int visibleCharacterCount;

		// Token: 0x040001AA RID: 426
		public int spaceCount;

		// Token: 0x040001AB RID: 427
		public int visibleSpaceCount;

		// Token: 0x040001AC RID: 428
		public int wordCount;

		// Token: 0x040001AD RID: 429
		public int firstCharacterIndex;

		// Token: 0x040001AE RID: 430
		public int firstVisibleCharacterIndex;

		// Token: 0x040001AF RID: 431
		public int lastCharacterIndex;

		// Token: 0x040001B0 RID: 432
		public int lastVisibleCharacterIndex;

		// Token: 0x040001B1 RID: 433
		public float length;

		// Token: 0x040001B2 RID: 434
		public float lineHeight;

		// Token: 0x040001B3 RID: 435
		public float ascender;

		// Token: 0x040001B4 RID: 436
		public float baseline;

		// Token: 0x040001B5 RID: 437
		public float descender;

		// Token: 0x040001B6 RID: 438
		public float maxAdvance;

		// Token: 0x040001B7 RID: 439
		public float width;

		// Token: 0x040001B8 RID: 440
		public float marginLeft;

		// Token: 0x040001B9 RID: 441
		public float marginRight;

		// Token: 0x040001BA RID: 442
		public HorizontalAlignmentOptions alignment;

		// Token: 0x040001BB RID: 443
		public Extents lineExtents;
	}
}
