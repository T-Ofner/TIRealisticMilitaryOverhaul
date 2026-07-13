using System;
using UnityEngine.Serialization;

namespace UnityEngine.UI
{
	// Token: 0x02000037 RID: 55
	[Serializable]
	public struct SpriteState : IEquatable<SpriteState>
	{
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x00014686 File Offset: 0x00012886
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x0001468E File Offset: 0x0001288E
		public Sprite highlightedSprite
		{
			get
			{
				return this.m_HighlightedSprite;
			}
			set
			{
				this.m_HighlightedSprite = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00014697 File Offset: 0x00012897
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x0001469F File Offset: 0x0001289F
		public Sprite pressedSprite
		{
			get
			{
				return this.m_PressedSprite;
			}
			set
			{
				this.m_PressedSprite = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x000146A8 File Offset: 0x000128A8
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x000146B0 File Offset: 0x000128B0
		public Sprite selectedSprite
		{
			get
			{
				return this.m_SelectedSprite;
			}
			set
			{
				this.m_SelectedSprite = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x000146B9 File Offset: 0x000128B9
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x000146C1 File Offset: 0x000128C1
		public Sprite disabledSprite
		{
			get
			{
				return this.m_DisabledSprite;
			}
			set
			{
				this.m_DisabledSprite = value;
			}
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x000146CC File Offset: 0x000128CC
		public bool Equals(SpriteState other)
		{
			return this.highlightedSprite == other.highlightedSprite && this.pressedSprite == other.pressedSprite && this.selectedSprite == other.selectedSprite && this.disabledSprite == other.disabledSprite;
		}

		// Token: 0x04000169 RID: 361
		[SerializeField]
		private Sprite m_HighlightedSprite;

		// Token: 0x0400016A RID: 362
		[SerializeField]
		private Sprite m_PressedSprite;

		// Token: 0x0400016B RID: 363
		[FormerlySerializedAs("m_HighlightedSprite")]
		[SerializeField]
		private Sprite m_SelectedSprite;

		// Token: 0x0400016C RID: 364
		[SerializeField]
		private Sprite m_DisabledSprite;
	}
}
