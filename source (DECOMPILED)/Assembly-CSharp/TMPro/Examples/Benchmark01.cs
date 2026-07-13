using System;
using System.Collections;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x020004F4 RID: 1268
	public class Benchmark01 : MonoBehaviour
	{
		// Token: 0x06001F76 RID: 8054 RVA: 0x000A3032 File Offset: 0x000A1232
		private IEnumerator Start()
		{
			if (this.BenchmarkType == 0)
			{
				this.m_textMeshPro = base.gameObject.AddComponent<TextMeshPro>();
				this.m_textMeshPro.autoSizeTextContainer = true;
				if (this.TMProFont != null)
				{
					this.m_textMeshPro.font = this.TMProFont;
				}
				this.m_textMeshPro.fontSize = 48f;
				this.m_textMeshPro.alignment = TextAlignmentOptions.Center;
				this.m_textMeshPro.extraPadding = true;
				this.m_textMeshPro.enableWordWrapping = false;
				this.m_material01 = this.m_textMeshPro.font.material;
				this.m_material02 = Resources.Load<Material>("Fonts & Materials/LiberationSans SDF - Drop Shadow");
			}
			else if (this.BenchmarkType == 1)
			{
				this.m_textMesh = base.gameObject.AddComponent<TextMesh>();
				if (this.TextMeshFont != null)
				{
					this.m_textMesh.font = this.TextMeshFont;
					this.m_textMesh.GetComponent<Renderer>().sharedMaterial = this.m_textMesh.font.material;
				}
				else
				{
					this.m_textMesh.font = Resources.Load("Fonts/ARIAL", typeof(Font)) as Font;
					this.m_textMesh.GetComponent<Renderer>().sharedMaterial = this.m_textMesh.font.material;
				}
				this.m_textMesh.fontSize = 48;
				this.m_textMesh.anchor = TextAnchor.MiddleCenter;
			}
			int num;
			for (int i = 0; i <= 1000000; i = num + 1)
			{
				if (this.BenchmarkType == 0)
				{
					this.m_textMeshPro.SetText("The <#0050FF>count is: </color>{0}", (float)(i % 1000));
					if (i % 1000 == 999)
					{
						this.m_textMeshPro.fontSharedMaterial = ((this.m_textMeshPro.fontSharedMaterial == this.m_material01) ? (this.m_textMeshPro.fontSharedMaterial = this.m_material02) : (this.m_textMeshPro.fontSharedMaterial = this.m_material01));
					}
				}
				else if (this.BenchmarkType == 1)
				{
					this.m_textMesh.text = "The <color=#0050FF>count is: </color>" + (i % 1000).ToString();
				}
				yield return null;
				num = i;
			}
			yield return null;
			yield break;
		}

		// Token: 0x040017BA RID: 6074
		public int BenchmarkType;

		// Token: 0x040017BB RID: 6075
		public TMP_FontAsset TMProFont;

		// Token: 0x040017BC RID: 6076
		public Font TextMeshFont;

		// Token: 0x040017BD RID: 6077
		private TextMeshPro m_textMeshPro;

		// Token: 0x040017BE RID: 6078
		private TextContainer m_textContainer;

		// Token: 0x040017BF RID: 6079
		private TextMesh m_textMesh;

		// Token: 0x040017C0 RID: 6080
		private const string label01 = "The <#0050FF>count is: </color>{0}";

		// Token: 0x040017C1 RID: 6081
		private const string label02 = "The <color=#0050FF>count is: </color>";

		// Token: 0x040017C2 RID: 6082
		private Material m_material01;

		// Token: 0x040017C3 RID: 6083
		private Material m_material02;
	}
}
