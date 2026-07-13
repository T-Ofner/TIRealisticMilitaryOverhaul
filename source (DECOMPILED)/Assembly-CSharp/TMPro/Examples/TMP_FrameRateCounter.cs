using System;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x020004FF RID: 1279
	public class TMP_FrameRateCounter : MonoBehaviour
	{
		// Token: 0x06001F98 RID: 8088 RVA: 0x000A41EC File Offset: 0x000A23EC
		private void Awake()
		{
			if (!base.enabled)
			{
				return;
			}
			this.m_camera = Camera.main;
			GameObject gameObject = new GameObject("Frame Counter");
			this.m_TextMeshPro = gameObject.AddComponent<TextMeshPro>();
			this.m_TextMeshPro.font = Resources.Load<TMP_FontAsset>("Arcon-Regular SDF");
			this.m_TextMeshPro.fontSharedMaterial = Resources.Load<Material>("Arcon-Regular SDF Material");
			MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
			Material material = global::UnityEngine.Object.Instantiate<Material>(component.material);
			component.material = material;
			component.material.shader = Shader.Find("TextMeshPro/Distance Field Overlay");
			this.m_frameCounter_transform = gameObject.transform;
			this.m_frameCounter_transform.SetParent(this.m_camera.transform);
			this.m_frameCounter_transform.localRotation = Quaternion.identity;
			this.m_TextMeshPro.textWrappingMode = TextWrappingModes.NoWrap;
			this.m_TextMeshPro.fontSize = 16f;
			this.m_TextMeshPro.isOverlay = true;
			this.m_TextMeshPro.sortingOrder = 100;
			this.Set_FrameCounter_Position(this.AnchorPosition);
			this.last_AnchorPosition = this.AnchorPosition;
			if (!TIPlayerProfileManager.showFPS || base.gameObject.GetComponent<SpaceCombatCanvasController>() != null)
			{
				base.enabled = false;
			}
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x000A431B File Offset: 0x000A251B
		private void Start()
		{
			this.m_LastInterval = Time.realtimeSinceStartup;
			this.m_Frames = 0;
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x000A4330 File Offset: 0x000A2530
		private void Update()
		{
			this.last_AnchorPosition = this.AnchorPosition;
			this.m_Frames++;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (realtimeSinceStartup > this.m_LastInterval + this.UpdateInterval)
			{
				float num = (float)this.m_Frames / (realtimeSinceStartup - this.m_LastInterval);
				float num2 = 1000f / Mathf.Max(num, 1E-05f);
				if (num < 30f)
				{
					this.htmlColorTag = "<color=yellow>";
				}
				else if (num < 10f)
				{
					this.htmlColorTag = "<color=red>";
				}
				else
				{
					this.htmlColorTag = "<color=green>";
				}
				this.m_TextMeshPro.SetText(this.htmlColorTag + "{0:2}</color> <#8080ff>FPS \n<#FF8000>{1:2} <#8080ff>MS", num, num2);
				this.m_Frames = 0;
				this.m_LastInterval = realtimeSinceStartup;
			}
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x000A43F3 File Offset: 0x000A25F3
		public void Clear()
		{
			this.m_TextMeshPro.text = "";
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x000A4408 File Offset: 0x000A2608
		private void Set_FrameCounter_Position(TMP_FrameRateCounter.FpsCounterAnchorPositions anchor_position)
		{
			this.m_TextMeshPro.margin = new Vector4(1f, 1f, 1f, 1f);
			switch (anchor_position)
			{
			case TMP_FrameRateCounter.FpsCounterAnchorPositions.TopLeft:
				this.m_TextMeshPro.alignment = TextAlignmentOptions.TopLeft;
				this.m_TextMeshPro.rectTransform.pivot = new Vector2(0f, 1f);
				this.m_frameCounter_transform.position = this.m_camera.ViewportToWorldPoint(new Vector3(0f, 1f, 100f));
				return;
			case TMP_FrameRateCounter.FpsCounterAnchorPositions.BottomLeft:
				this.m_TextMeshPro.alignment = TextAlignmentOptions.BottomLeft;
				this.m_TextMeshPro.rectTransform.pivot = new Vector2(0f, 0f);
				this.m_frameCounter_transform.position = this.m_camera.ViewportToWorldPoint(new Vector3(0.015f, 0f, 100f));
				return;
			case TMP_FrameRateCounter.FpsCounterAnchorPositions.TopRight:
				this.m_TextMeshPro.alignment = TextAlignmentOptions.TopRight;
				this.m_TextMeshPro.rectTransform.pivot = new Vector2(1f, 1f);
				this.m_frameCounter_transform.position = this.m_camera.ViewportToWorldPoint(new Vector3(1f, 1f, 100f));
				return;
			case TMP_FrameRateCounter.FpsCounterAnchorPositions.BottomRight:
				this.m_TextMeshPro.alignment = TextAlignmentOptions.BottomRight;
				this.m_TextMeshPro.rectTransform.pivot = new Vector2(1f, 0f);
				this.m_frameCounter_transform.position = this.m_camera.ViewportToWorldPoint(new Vector3(1f, 0f, 100f));
				return;
			default:
				return;
			}
		}

		// Token: 0x0400180D RID: 6157
		public float UpdateInterval = 5f;

		// Token: 0x0400180E RID: 6158
		private float m_LastInterval;

		// Token: 0x0400180F RID: 6159
		private int m_Frames;

		// Token: 0x04001810 RID: 6160
		public TMP_FrameRateCounter.FpsCounterAnchorPositions AnchorPosition = TMP_FrameRateCounter.FpsCounterAnchorPositions.TopRight;

		// Token: 0x04001811 RID: 6161
		private string htmlColorTag;

		// Token: 0x04001812 RID: 6162
		private const string fpsLabel = "{0:2}</color> <#8080ff>FPS \n<#FF8000>{1:2} <#8080ff>MS";

		// Token: 0x04001813 RID: 6163
		private TextMeshPro m_TextMeshPro;

		// Token: 0x04001814 RID: 6164
		private Transform m_frameCounter_transform;

		// Token: 0x04001815 RID: 6165
		private Camera m_camera;

		// Token: 0x04001816 RID: 6166
		private TMP_FrameRateCounter.FpsCounterAnchorPositions last_AnchorPosition;

		// Token: 0x02000C6E RID: 3182
		public enum FpsCounterAnchorPositions
		{
			// Token: 0x04004DE2 RID: 19938
			TopLeft,
			// Token: 0x04004DE3 RID: 19939
			BottomLeft,
			// Token: 0x04004DE4 RID: 19940
			TopRight,
			// Token: 0x04004DE5 RID: 19941
			BottomRight
		}
	}
}
