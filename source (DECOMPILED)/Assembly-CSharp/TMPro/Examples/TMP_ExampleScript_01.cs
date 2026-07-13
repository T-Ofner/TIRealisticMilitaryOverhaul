using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x020004FE RID: 1278
	public class TMP_ExampleScript_01 : MonoBehaviour
	{
		// Token: 0x06001F95 RID: 8085 RVA: 0x000A40E0 File Offset: 0x000A22E0
		private void Awake()
		{
			if (this.ObjectType == TMP_ExampleScript_01.objectType.TextMeshPro)
			{
				this.m_text = base.GetComponent<TextMeshPro>() ?? base.gameObject.AddComponent<TextMeshPro>();
			}
			else
			{
				this.m_text = base.GetComponent<TextMeshProUGUI>() ?? base.gameObject.AddComponent<TextMeshProUGUI>();
			}
			this.m_text.font = Resources.Load<TMP_FontAsset>("Fonts & Materials/Anton SDF");
			this.m_text.fontSharedMaterial = Resources.Load<Material>("Fonts & Materials/Anton SDF - Drop Shadow");
			this.m_text.fontSize = 120f;
			this.m_text.text = "A <#0080ff>simple</color> line of text.";
			Vector2 preferredValues = this.m_text.GetPreferredValues(float.PositiveInfinity, float.PositiveInfinity);
			this.m_text.rectTransform.sizeDelta = new Vector2(preferredValues.x, preferredValues.y);
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x000A41AE File Offset: 0x000A23AE
		private void Update()
		{
			if (!this.isStatic)
			{
				this.m_text.SetText("The count is <#0080ff>{0}</color>", (float)(this.count % 1000));
				this.count++;
			}
		}

		// Token: 0x04001808 RID: 6152
		public TMP_ExampleScript_01.objectType ObjectType;

		// Token: 0x04001809 RID: 6153
		public bool isStatic;

		// Token: 0x0400180A RID: 6154
		private TMP_Text m_text;

		// Token: 0x0400180B RID: 6155
		private const string k_label = "The count is <#0080ff>{0}</color>";

		// Token: 0x0400180C RID: 6156
		private int count;

		// Token: 0x02000C6D RID: 3181
		public enum objectType
		{
			// Token: 0x04004DDF RID: 19935
			TextMeshPro,
			// Token: 0x04004DE0 RID: 19936
			TextMeshProUGUI
		}
	}
}
