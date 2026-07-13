using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008ED RID: 2285
	public class UIPixelPerfectScrollViewOptimizer : MonoBehaviour
	{
		// Token: 0x0600577A RID: 22394 RVA: 0x00280A4C File Offset: 0x0027EC4C
		public void UpdatePixelPerfect()
		{
			foreach (Transform transform in this.scrollContent.Children())
			{
				Canvas component = transform.GetComponent<Canvas>();
				RectTransform component2 = transform.GetComponent<RectTransform>();
				if (component != null && component2 != null)
				{
					component.pixelPerfect = this.scrollContent.localPosition.y < component2.sizeDelta.y + Mathf.Abs(component2.localPosition.y) && this.scrollContent.localPosition.y + base.GetComponent<RectTransform>().rect.height > -component2.sizeDelta.y + Mathf.Abs(component2.localPosition.y);
				}
			}
		}

		// Token: 0x04003EE5 RID: 16101
		public RectTransform scrollContent;
	}
}
