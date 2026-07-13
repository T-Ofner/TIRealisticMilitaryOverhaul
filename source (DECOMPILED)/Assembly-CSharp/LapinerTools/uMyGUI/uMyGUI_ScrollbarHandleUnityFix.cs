using System;
using UnityEngine;

namespace LapinerTools.uMyGUI
{
	// Token: 0x02000524 RID: 1316
	public class uMyGUI_ScrollbarHandleUnityFix : MonoBehaviour
	{
		// Token: 0x060020B4 RID: 8372 RVA: 0x000A95B4 File Offset: 0x000A77B4
		public void Awake()
		{
			RectTransform component = base.GetComponent<RectTransform>();
			component.localPosition = Vector3.zero;
			component.anchoredPosition3D = Vector3.zero;
			component.anchorMin = this.m_anchorMin;
			component.anchorMax = this.m_anchorMax;
			component.pivot = this.m_pivot;
			component.offsetMin = this.m_offsetMin;
			component.offsetMax = this.m_offsetMax;
		}

		// Token: 0x040018F1 RID: 6385
		[SerializeField]
		private Vector2 m_anchorMin = new Vector2(0.8f, 0f);

		// Token: 0x040018F2 RID: 6386
		[SerializeField]
		private Vector2 m_anchorMax = new Vector2(1f, 1f);

		// Token: 0x040018F3 RID: 6387
		[SerializeField]
		private Vector2 m_pivot = new Vector2(0.5f, 0.5f);

		// Token: 0x040018F4 RID: 6388
		[SerializeField]
		private Vector2 m_offsetMin = new Vector2(-10f, -10f);

		// Token: 0x040018F5 RID: 6389
		[SerializeField]
		private Vector2 m_offsetMax = new Vector2(10f, 10f);
	}
}
