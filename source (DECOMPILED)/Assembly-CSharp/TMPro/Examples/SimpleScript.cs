using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x020004FC RID: 1276
	public class SimpleScript : MonoBehaviour
	{
		// Token: 0x06001F8D RID: 8077 RVA: 0x000A3F60 File Offset: 0x000A2160
		private void Start()
		{
			this.m_textMeshPro = base.gameObject.AddComponent<TextMeshPro>();
			this.m_textMeshPro.autoSizeTextContainer = true;
			this.m_textMeshPro.fontSize = 48f;
			this.m_textMeshPro.alignment = TextAlignmentOptions.Center;
			this.m_textMeshPro.enableWordWrapping = false;
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x000A3FB6 File Offset: 0x000A21B6
		private void Update()
		{
			this.m_textMeshPro.SetText("The <#0050FF>count is: </color>{0:2}", this.m_frame % 1000f);
			this.m_frame += 1f * Time.deltaTime;
		}

		// Token: 0x04001801 RID: 6145
		private TextMeshPro m_textMeshPro;

		// Token: 0x04001802 RID: 6146
		private const string label = "The <#0050FF>count is: </color>{0:2}";

		// Token: 0x04001803 RID: 6147
		private float m_frame;
	}
}
