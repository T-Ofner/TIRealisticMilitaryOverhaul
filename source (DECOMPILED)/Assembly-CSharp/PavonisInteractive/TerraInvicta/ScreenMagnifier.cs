using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008F3 RID: 2291
	[ExecuteInEditMode]
	public class ScreenMagnifier : MonoBehaviour
	{
		// Token: 0x06005790 RID: 22416 RVA: 0x0028149C File Offset: 0x0027F69C
		private void OnValidate()
		{
			this.material.SetColor("_BorderColor", this.borderColor);
			this.material.SetFloat("_BorderThicknessPixels", this.borderThicknessPixels);
			this.material.SetFloat("_Zoom", this.zoom);
		}

		// Token: 0x06005791 RID: 22417 RVA: 0x002814EB File Offset: 0x0027F6EB
		private void OnEnable()
		{
		}

		// Token: 0x06005792 RID: 22418 RVA: 0x002814ED File Offset: 0x0027F6ED
		private void OnDisable()
		{
		}

		// Token: 0x06005793 RID: 22419 RVA: 0x002814F0 File Offset: 0x0027F6F0
		private void StartMagnify()
		{
			if (this.material == null)
			{
				return;
			}
			this.material.SetColor("_BorderColor", this.borderColor);
			this.material.SetFloat("_BorderThicknessPixels", this.borderThicknessPixels);
			this.cam = base.GetComponent<Camera>();
			this.capturedRT = Shader.PropertyToID("_CapturedFinalImage");
			this.cbCapture = new CommandBuffer();
			this.cbCapture.name = "Capture Final Post-Processed Image";
			this.cbCapture.GetTemporaryRT(this.capturedRT, -1, -1, 0, FilterMode.Bilinear);
			this.cbCapture.Blit(BuiltinRenderTextureType.CameraTarget, this.capturedRT);
			this.cam.AddCommandBuffer(CameraEvent.AfterImageEffects, this.cbCapture);
			this.cbFinal = new CommandBuffer();
			this.cbFinal.name = "Final Screen Magnifier";
			this.cbFinal.Blit(this.capturedRT, BuiltinRenderTextureType.CameraTarget, this.material);
			this.cam.AddCommandBuffer(CameraEvent.AfterEverything, this.cbFinal);
			this.magnifying = true;
		}

		// Token: 0x06005794 RID: 22420 RVA: 0x0028160C File Offset: 0x0027F80C
		private void StopMagnify()
		{
			this.magnifying = false;
			if (this.cam != null)
			{
				if (this.cbCapture != null)
				{
					this.cam.RemoveCommandBuffer(CameraEvent.AfterImageEffects, this.cbCapture);
				}
				if (this.cbFinal != null)
				{
					this.cam.RemoveCommandBuffer(CameraEvent.AfterEverything, this.cbFinal);
				}
			}
		}

		// Token: 0x06005795 RID: 22421 RVA: 0x00281664 File Offset: 0x0027F864
		private void Update()
		{
			if (this.material == null)
			{
				return;
			}
			Vector3 mousePosition = Input.mousePosition;
			float num = mousePosition.x / (float)Screen.width;
			float num2 = mousePosition.y / (float)Screen.height;
			Vector2 vector = new Vector2(num, num2);
			Vector2 vector2 = this.boxSizeUV * 0.5f;
			float num3 = Mathf.Clamp01(vector.x - vector2.x);
			float num4 = Mathf.Clamp01(vector.y - vector2.y);
			float num5 = Mathf.Clamp01(vector.x + vector2.x);
			float num6 = Mathf.Clamp01(vector.y + vector2.y);
			this.material.SetVector("_Bounds", new Vector4(num3, num4, num5, num6));
			this.zoom = Mathf.Clamp(this.zoom + Input.GetAxis("Mouse ScrollWheel"), this.zoomBounds.x, this.zoomBounds.y);
			this.material.SetFloat("_Zoom", this.zoom);
			if (TIInputManager.IsControlKeyDown)
			{
				if (!this.magnifying)
				{
					this.StartMagnify();
					return;
				}
			}
			else if (this.magnifying)
			{
				this.StopMagnify();
			}
		}

		// Token: 0x04003EFA RID: 16122
		public Material material;

		// Token: 0x04003EFB RID: 16123
		[Header("Magnifier Box")]
		public Vector2 boxSizeUV = new Vector2(0.2f, 0.2f);

		// Token: 0x04003EFC RID: 16124
		public float zoom = 2f;

		// Token: 0x04003EFD RID: 16125
		public Vector2 zoomBounds = new Vector2(1.25f, 5f);

		// Token: 0x04003EFE RID: 16126
		public Color borderColor = Color.white;

		// Token: 0x04003EFF RID: 16127
		public float borderThicknessPixels = 3f;

		// Token: 0x04003F00 RID: 16128
		private Camera cam;

		// Token: 0x04003F01 RID: 16129
		private CommandBuffer cbCapture;

		// Token: 0x04003F02 RID: 16130
		private CommandBuffer cbFinal;

		// Token: 0x04003F03 RID: 16131
		private int capturedRT;

		// Token: 0x04003F04 RID: 16132
		private bool magnifying;
	}
}
