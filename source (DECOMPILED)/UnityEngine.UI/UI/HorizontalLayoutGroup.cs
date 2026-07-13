using System;

namespace UnityEngine.UI
{
	// Token: 0x0200001D RID: 29
	[AddComponentMenu("Layout/Horizontal Layout Group", 150)]
	public class HorizontalLayoutGroup : HorizontalOrVerticalLayoutGroup
	{
		// Token: 0x0600024D RID: 589 RVA: 0x0000DC43 File Offset: 0x0000BE43
		protected HorizontalLayoutGroup()
		{
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000DC4B File Offset: 0x0000BE4B
		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();
			base.CalcAlongAxis(0, false);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000DC5B File Offset: 0x0000BE5B
		public override void CalculateLayoutInputVertical()
		{
			base.CalcAlongAxis(1, false);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000DC65 File Offset: 0x0000BE65
		public override void SetLayoutHorizontal()
		{
			base.SetChildrenAlongAxis(0, false);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000DC6F File Offset: 0x0000BE6F
		public override void SetLayoutVertical()
		{
			base.SetChildrenAlongAxis(1, false);
		}
	}
}
