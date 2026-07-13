using System;
using System.Collections.Generic;
using UnityEngine;

namespace TMPro.SpriteAssetUtilities
{
	// Token: 0x02000084 RID: 132
	public class TexturePacker_JsonArray
	{
		// Token: 0x020000BC RID: 188
		[Serializable]
		public struct SpriteFrame
		{
			// Token: 0x0600070A RID: 1802 RVA: 0x0003C6EC File Offset: 0x0003A8EC
			public override string ToString()
			{
				return string.Concat(new string[]
				{
					"x: ",
					this.x.ToString("f2"),
					" y: ",
					this.y.ToString("f2"),
					" h: ",
					this.h.ToString("f2"),
					" w: ",
					this.w.ToString("f2")
				});
			}

			// Token: 0x04000694 RID: 1684
			public float x;

			// Token: 0x04000695 RID: 1685
			public float y;

			// Token: 0x04000696 RID: 1686
			public float w;

			// Token: 0x04000697 RID: 1687
			public float h;
		}

		// Token: 0x020000BD RID: 189
		[Serializable]
		public struct SpriteSize
		{
			// Token: 0x0600070B RID: 1803 RVA: 0x0003C770 File Offset: 0x0003A970
			public override string ToString()
			{
				return "w: " + this.w.ToString("f2") + " h: " + this.h.ToString("f2");
			}

			// Token: 0x04000698 RID: 1688
			public float w;

			// Token: 0x04000699 RID: 1689
			public float h;
		}

		// Token: 0x020000BE RID: 190
		[Serializable]
		public struct Frame
		{
			// Token: 0x0400069A RID: 1690
			public string filename;

			// Token: 0x0400069B RID: 1691
			public TexturePacker_JsonArray.SpriteFrame frame;

			// Token: 0x0400069C RID: 1692
			public bool rotated;

			// Token: 0x0400069D RID: 1693
			public bool trimmed;

			// Token: 0x0400069E RID: 1694
			public TexturePacker_JsonArray.SpriteFrame spriteSourceSize;

			// Token: 0x0400069F RID: 1695
			public TexturePacker_JsonArray.SpriteSize sourceSize;

			// Token: 0x040006A0 RID: 1696
			public Vector2 pivot;
		}

		// Token: 0x020000BF RID: 191
		[Serializable]
		public struct Meta
		{
			// Token: 0x040006A1 RID: 1697
			public string app;

			// Token: 0x040006A2 RID: 1698
			public string version;

			// Token: 0x040006A3 RID: 1699
			public string image;

			// Token: 0x040006A4 RID: 1700
			public string format;

			// Token: 0x040006A5 RID: 1701
			public TexturePacker_JsonArray.SpriteSize size;

			// Token: 0x040006A6 RID: 1702
			public float scale;

			// Token: 0x040006A7 RID: 1703
			public string smartupdate;
		}

		// Token: 0x020000C0 RID: 192
		[Serializable]
		public class SpriteDataObject
		{
			// Token: 0x040006A8 RID: 1704
			public List<TexturePacker_JsonArray.Frame> frames;

			// Token: 0x040006A9 RID: 1705
			public TexturePacker_JsonArray.Meta meta;
		}
	}
}
