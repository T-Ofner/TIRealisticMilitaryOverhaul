using System;
using UnityEngine;
using UnityEngine.UI;

namespace ModelShark
{
	// Token: 0x020004A7 RID: 1191
	public class TooltipStyle : MonoBehaviour
	{
		// Token: 0x06001AB5 RID: 6837 RVA: 0x00090840 File Offset: 0x0008EA40
		private void OnDestroy()
		{
		}

		// Token: 0x04001673 RID: 5747
		public Sprite topLeftCorner;

		// Token: 0x04001674 RID: 5748
		public Sprite topRightCorner;

		// Token: 0x04001675 RID: 5749
		public Sprite bottomLeftCorner;

		// Token: 0x04001676 RID: 5750
		public Sprite bottomRightCorner;

		// Token: 0x04001677 RID: 5751
		public Sprite topMiddle;

		// Token: 0x04001678 RID: 5752
		public Sprite bottomMiddle;

		// Token: 0x04001679 RID: 5753
		public Sprite leftMiddle;

		// Token: 0x0400167A RID: 5754
		public Sprite rightMiddle;

		// Token: 0x0400167B RID: 5755
		public int tipOffset;

		// Token: 0x0400167C RID: 5756
		public LayoutElement mainTextContainer;
	}
}
