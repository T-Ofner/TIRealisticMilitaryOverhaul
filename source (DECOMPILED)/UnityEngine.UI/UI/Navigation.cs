using System;

namespace UnityEngine.UI
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public struct Navigation : IEquatable<Navigation>
	{
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000302 RID: 770 RVA: 0x0000FF83 File Offset: 0x0000E183
		// (set) Token: 0x06000303 RID: 771 RVA: 0x0000FF8B File Offset: 0x0000E18B
		public Navigation.Mode mode
		{
			get
			{
				return this.m_Mode;
			}
			set
			{
				this.m_Mode = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000304 RID: 772 RVA: 0x0000FF94 File Offset: 0x0000E194
		// (set) Token: 0x06000305 RID: 773 RVA: 0x0000FF9C File Offset: 0x0000E19C
		public bool wrapAround
		{
			get
			{
				return this.m_WrapAround;
			}
			set
			{
				this.m_WrapAround = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0000FFA5 File Offset: 0x0000E1A5
		// (set) Token: 0x06000307 RID: 775 RVA: 0x0000FFAD File Offset: 0x0000E1AD
		public Selectable selectOnUp
		{
			get
			{
				return this.m_SelectOnUp;
			}
			set
			{
				this.m_SelectOnUp = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000FFB6 File Offset: 0x0000E1B6
		// (set) Token: 0x06000309 RID: 777 RVA: 0x0000FFBE File Offset: 0x0000E1BE
		public Selectable selectOnDown
		{
			get
			{
				return this.m_SelectOnDown;
			}
			set
			{
				this.m_SelectOnDown = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0000FFC7 File Offset: 0x0000E1C7
		// (set) Token: 0x0600030B RID: 779 RVA: 0x0000FFCF File Offset: 0x0000E1CF
		public Selectable selectOnLeft
		{
			get
			{
				return this.m_SelectOnLeft;
			}
			set
			{
				this.m_SelectOnLeft = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600030C RID: 780 RVA: 0x0000FFD8 File Offset: 0x0000E1D8
		// (set) Token: 0x0600030D RID: 781 RVA: 0x0000FFE0 File Offset: 0x0000E1E0
		public Selectable selectOnRight
		{
			get
			{
				return this.m_SelectOnRight;
			}
			set
			{
				this.m_SelectOnRight = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0000FFEC File Offset: 0x0000E1EC
		public static Navigation defaultNavigation
		{
			get
			{
				return new Navigation
				{
					m_Mode = Navigation.Mode.Automatic,
					m_WrapAround = false
				};
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00010014 File Offset: 0x0000E214
		public bool Equals(Navigation other)
		{
			return this.mode == other.mode && this.selectOnUp == other.selectOnUp && this.selectOnDown == other.selectOnDown && this.selectOnLeft == other.selectOnLeft && this.selectOnRight == other.selectOnRight;
		}

		// Token: 0x04000104 RID: 260
		[SerializeField]
		private Navigation.Mode m_Mode;

		// Token: 0x04000105 RID: 261
		[Tooltip("Enables navigation to wrap around from last to first or first to last element. Does not work for automatic grid navigation")]
		[SerializeField]
		private bool m_WrapAround;

		// Token: 0x04000106 RID: 262
		[SerializeField]
		private Selectable m_SelectOnUp;

		// Token: 0x04000107 RID: 263
		[SerializeField]
		private Selectable m_SelectOnDown;

		// Token: 0x04000108 RID: 264
		[SerializeField]
		private Selectable m_SelectOnLeft;

		// Token: 0x04000109 RID: 265
		[SerializeField]
		private Selectable m_SelectOnRight;

		// Token: 0x0200009E RID: 158
		[Flags]
		public enum Mode
		{
			// Token: 0x040002CE RID: 718
			None = 0,
			// Token: 0x040002CF RID: 719
			Horizontal = 1,
			// Token: 0x040002D0 RID: 720
			Vertical = 2,
			// Token: 0x040002D1 RID: 721
			Automatic = 3,
			// Token: 0x040002D2 RID: 722
			Explicit = 4
		}
	}
}
