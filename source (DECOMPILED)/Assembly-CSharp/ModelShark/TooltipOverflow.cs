using System;

namespace ModelShark
{
	// Token: 0x020004B8 RID: 1208
	public class TooltipOverflow
	{
		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06001B36 RID: 6966 RVA: 0x00092E46 File Offset: 0x00091046
		public bool IsAny
		{
			get
			{
				return this.BottomLeftCorner || this.TopLeftCorner || this.TopRightCorner || this.BottomRightCorner;
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06001B37 RID: 6967 RVA: 0x00092E68 File Offset: 0x00091068
		public bool TopEdge
		{
			get
			{
				return this.TopLeftCorner && this.TopRightCorner;
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06001B38 RID: 6968 RVA: 0x00092E7A File Offset: 0x0009107A
		public bool RightEdge
		{
			get
			{
				return this.TopRightCorner && this.BottomRightCorner;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06001B39 RID: 6969 RVA: 0x00092E8C File Offset: 0x0009108C
		public bool LeftEdge
		{
			get
			{
				return this.TopLeftCorner && this.BottomLeftCorner;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06001B3A RID: 6970 RVA: 0x00092E9E File Offset: 0x0009109E
		public bool BottomEdge
		{
			get
			{
				return this.BottomLeftCorner && this.BottomRightCorner;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06001B3B RID: 6971 RVA: 0x00092EB0 File Offset: 0x000910B0
		// (set) Token: 0x06001B3C RID: 6972 RVA: 0x00092EB8 File Offset: 0x000910B8
		public bool TopRightCorner { get; set; }

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06001B3D RID: 6973 RVA: 0x00092EC1 File Offset: 0x000910C1
		// (set) Token: 0x06001B3E RID: 6974 RVA: 0x00092EC9 File Offset: 0x000910C9
		public bool TopLeftCorner { get; set; }

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06001B3F RID: 6975 RVA: 0x00092ED2 File Offset: 0x000910D2
		// (set) Token: 0x06001B40 RID: 6976 RVA: 0x00092EDA File Offset: 0x000910DA
		public bool BottomRightCorner { get; set; }

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06001B41 RID: 6977 RVA: 0x00092EE3 File Offset: 0x000910E3
		// (set) Token: 0x06001B42 RID: 6978 RVA: 0x00092EEB File Offset: 0x000910EB
		public bool BottomLeftCorner { get; set; }

		// Token: 0x06001B43 RID: 6979 RVA: 0x00092EF4 File Offset: 0x000910F4
		public TipPosition SuggestNewPosition(TipPosition fromPosition)
		{
			bool flag = fromPosition == TipPosition.MouseBottomLeftCorner || fromPosition == TipPosition.MouseTopLeftCorner || fromPosition == TipPosition.MouseBottomRightCorner || fromPosition == TipPosition.MouseTopRightCorner || fromPosition == TipPosition.MouseTopMiddle || fromPosition == TipPosition.MouseLeftMiddle || fromPosition == TipPosition.MouseRightMiddle || fromPosition == TipPosition.MouseBottomMiddle;
			switch (fromPosition)
			{
			case TipPosition.TopRightCorner:
			case TipPosition.MouseTopRightCorner:
				if (this.TopEdge && this.RightEdge)
				{
					if (!flag)
					{
						return TipPosition.BottomLeftCorner;
					}
					return TipPosition.MouseBottomLeftCorner;
				}
				else if (this.TopEdge)
				{
					if (!flag)
					{
						return TipPosition.BottomRightCorner;
					}
					return TipPosition.MouseBottomRightCorner;
				}
				else if (this.RightEdge)
				{
					if (!flag)
					{
						return TipPosition.TopLeftCorner;
					}
					return TipPosition.MouseTopLeftCorner;
				}
				break;
			case TipPosition.BottomRightCorner:
			case TipPosition.MouseBottomRightCorner:
				if (this.BottomEdge && this.RightEdge)
				{
					if (!flag)
					{
						return TipPosition.TopLeftCorner;
					}
					return TipPosition.MouseTopLeftCorner;
				}
				else if (this.BottomEdge)
				{
					if (!flag)
					{
						return TipPosition.TopRightCorner;
					}
					return TipPosition.MouseTopRightCorner;
				}
				else if (this.RightEdge)
				{
					if (!flag)
					{
						return TipPosition.BottomLeftCorner;
					}
					return TipPosition.MouseBottomLeftCorner;
				}
				break;
			case TipPosition.TopLeftCorner:
			case TipPosition.MouseTopLeftCorner:
				if (this.TopEdge && this.LeftEdge)
				{
					if (!flag)
					{
						return TipPosition.BottomRightCorner;
					}
					return TipPosition.MouseBottomRightCorner;
				}
				else if (this.TopEdge)
				{
					if (!flag)
					{
						return TipPosition.BottomLeftCorner;
					}
					return TipPosition.MouseBottomLeftCorner;
				}
				else if (this.LeftEdge)
				{
					if (!flag)
					{
						return TipPosition.TopRightCorner;
					}
					return TipPosition.MouseTopRightCorner;
				}
				break;
			case TipPosition.BottomLeftCorner:
			case TipPosition.MouseBottomLeftCorner:
				if (this.BottomEdge && this.LeftEdge)
				{
					if (!flag)
					{
						return TipPosition.TopRightCorner;
					}
					return TipPosition.MouseTopRightCorner;
				}
				else if (this.BottomEdge)
				{
					if (!flag)
					{
						return TipPosition.TopLeftCorner;
					}
					return TipPosition.MouseTopLeftCorner;
				}
				else if (this.LeftEdge)
				{
					if (!flag)
					{
						return TipPosition.BottomRightCorner;
					}
					return TipPosition.MouseBottomRightCorner;
				}
				break;
			case TipPosition.TopMiddle:
			case TipPosition.MouseTopMiddle:
				if (this.TopEdge && this.RightEdge)
				{
					if (!flag)
					{
						return TipPosition.BottomLeftCorner;
					}
					return TipPosition.MouseBottomLeftCorner;
				}
				else if (this.TopEdge && this.LeftEdge)
				{
					if (!flag)
					{
						return TipPosition.BottomRightCorner;
					}
					return TipPosition.MouseBottomRightCorner;
				}
				else if (this.TopEdge)
				{
					if (!flag)
					{
						return TipPosition.BottomMiddle;
					}
					return TipPosition.MouseBottomMiddle;
				}
				else if (this.RightEdge)
				{
					if (!flag)
					{
						return TipPosition.LeftMiddle;
					}
					return TipPosition.MouseLeftMiddle;
				}
				else if (this.LeftEdge)
				{
					if (!flag)
					{
						return TipPosition.RightMiddle;
					}
					return TipPosition.MouseRightMiddle;
				}
				break;
			case TipPosition.BottomMiddle:
			case TipPosition.MouseBottomMiddle:
				if (this.BottomEdge && this.RightEdge)
				{
					if (!flag)
					{
						return TipPosition.TopLeftCorner;
					}
					return TipPosition.MouseTopLeftCorner;
				}
				else if (this.BottomEdge && this.LeftEdge)
				{
					if (!flag)
					{
						return TipPosition.TopRightCorner;
					}
					return TipPosition.MouseTopRightCorner;
				}
				else if (this.BottomEdge)
				{
					if (!flag)
					{
						return TipPosition.TopMiddle;
					}
					return TipPosition.MouseTopMiddle;
				}
				else if (this.RightEdge)
				{
					if (!flag)
					{
						return TipPosition.LeftMiddle;
					}
					return TipPosition.MouseLeftMiddle;
				}
				else if (this.LeftEdge)
				{
					if (!flag)
					{
						return TipPosition.RightMiddle;
					}
					return TipPosition.MouseRightMiddle;
				}
				break;
			case TipPosition.RightMiddle:
				if (this.RightEdge)
				{
					if (!flag)
					{
						return TipPosition.LeftMiddle;
					}
					return TipPosition.MouseLeftMiddle;
				}
				break;
			case TipPosition.LeftMiddle:
				if (this.LeftEdge)
				{
					if (!flag)
					{
						return TipPosition.RightMiddle;
					}
					return TipPosition.MouseRightMiddle;
				}
				break;
			case TipPosition.MouseRightMiddle:
				if (this.TopEdge && this.RightEdge)
				{
					if (!flag)
					{
						return TipPosition.BottomLeftCorner;
					}
					return TipPosition.MouseBottomLeftCorner;
				}
				else if (this.BottomEdge && this.RightEdge)
				{
					if (!flag)
					{
						return TipPosition.TopLeftCorner;
					}
					return TipPosition.MouseTopLeftCorner;
				}
				else if (this.TopEdge)
				{
					if (!flag)
					{
						return TipPosition.BottomMiddle;
					}
					return TipPosition.MouseBottomMiddle;
				}
				else if (this.BottomEdge)
				{
					if (!flag)
					{
						return TipPosition.TopMiddle;
					}
					return TipPosition.MouseTopMiddle;
				}
				else if (this.RightEdge)
				{
					if (!flag)
					{
						return TipPosition.LeftMiddle;
					}
					return TipPosition.MouseLeftMiddle;
				}
				break;
			case TipPosition.MouseLeftMiddle:
				if (this.TopEdge && this.LeftEdge)
				{
					if (!flag)
					{
						return TipPosition.BottomRightCorner;
					}
					return TipPosition.MouseBottomRightCorner;
				}
				else if (this.BottomEdge && this.LeftEdge)
				{
					if (!flag)
					{
						return TipPosition.TopRightCorner;
					}
					return TipPosition.MouseTopRightCorner;
				}
				else if (this.TopEdge)
				{
					if (!flag)
					{
						return TipPosition.BottomMiddle;
					}
					return TipPosition.MouseBottomMiddle;
				}
				else if (this.BottomEdge)
				{
					if (!flag)
					{
						return TipPosition.TopMiddle;
					}
					return TipPosition.MouseTopMiddle;
				}
				else if (this.LeftEdge)
				{
					if (!flag)
					{
						return TipPosition.RightMiddle;
					}
					return TipPosition.MouseRightMiddle;
				}
				break;
			}
			return fromPosition;
		}
	}
}
