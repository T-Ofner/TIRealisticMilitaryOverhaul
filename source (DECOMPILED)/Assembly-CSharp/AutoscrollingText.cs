using System;
using TMPro;
using UnityEngine;

// Token: 0x0200040F RID: 1039
public class AutoscrollingText : MonoBehaviour
{
	// Token: 0x06001532 RID: 5426 RVA: 0x00068A88 File Offset: 0x00066C88
	private void Update()
	{
		RectTransform rectTransform = base.transform as RectTransform;
		RectTransform rectTransform2 = base.transform.parent as RectTransform;
		if (!this.associatedMenu.IsOpen || base.transform.localPosition.y > rectTransform.rect.height + 1.2f * rectTransform2.rect.height / 2f)
		{
			base.transform.localPosition = new Vector3(0f, -1.2f * rectTransform2.rect.height / 2f);
			return;
		}
		base.transform.localPosition += new Vector3(0f, Time.deltaTime * this.scrollSpeed);
	}

	// Token: 0x04001256 RID: 4694
	public TMP_Text textToScroll;

	// Token: 0x04001257 RID: 4695
	public float scrollSpeed;

	// Token: 0x04001258 RID: 4696
	public Menu associatedMenu;
}
