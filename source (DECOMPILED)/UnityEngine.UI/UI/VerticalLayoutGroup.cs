using System;

namespace UnityEngine.UI
{
	// Token: 0x02000028 RID: 40
	[AddComponentMenu("Layout/Vertical Layout Group", 151)]
	public class VerticalLayoutGroup : HorizontalOrVerticalLayoutGroup
	{
		// Token: 0x060002CF RID: 719 RVA: 0x0000F118 File Offset: 0x0000D318
		protected VerticalLayoutGroup()
		{
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000F120 File Offset: 0x0000D320
		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();
			base.CalcAlongAxis(0, true);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000F130 File Offset: 0x0000D330
		public override void CalculateLayoutInputVertical()
		{
			base.CalcAlongAxis(1, true);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000F13A File Offset: 0x0000D33A
		public override void SetLayoutHorizontal()
		{
			base.SetChildrenAlongAxis(0, true);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000F144 File Offset: 0x0000D344
		public override void SetLayoutVertical()
		{
			base.SetChildrenAlongAxis(1, true);
		}
	}
}
