using System;
using ModelShark;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008F4 RID: 2292
	public class UIMagnifier : MonoBehaviour
	{
		// Token: 0x06005797 RID: 22423 RVA: 0x002817EE File Offset: 0x0027F9EE
		private void Awake()
		{
			this.lensRect = base.GetComponent<RectTransform>();
			this.magnifierCanvas = base.GetComponentInParent<Canvas>();
			if (this.magnifierCanvas == null)
			{
				Debug.LogError("UIMagnifier: No parent Canvas found. Magnifier must be inside a Canvas.");
			}
		}

		// Token: 0x06005798 RID: 22424 RVA: 0x00281820 File Offset: 0x0027FA20
		private void OnEnable()
		{
			this.EnsureRenderTexture();
			this.AssignTexture();
			this.targetZoom = this.zoom;
			this.isHotkeyHeld = false;
			this.magnifierCanvas.enabled = false;
		}

		// Token: 0x06005799 RID: 22425 RVA: 0x0028184D File Offset: 0x0027FA4D
		private void OnDisable()
		{
			if (this.screenRT != null)
			{
				this.screenRT.Release();
				this.screenRT = null;
			}
		}

		// Token: 0x0600579A RID: 22426 RVA: 0x00281870 File Offset: 0x0027FA70
		private void Update()
		{
			if (SceneManager.GetActiveScene().name != "StartScreenScene" && !GameControl.loadcycle100)
			{
				return;
			}
			if (!TIPlayerProfileManager.enableAccessibilityMagnifier)
			{
				return;
			}
			if (this.magnifierCanvas == null)
			{
				return;
			}
			bool flag = TIInputManager.IsHotkeyTriggered(TIInputManager.AccessibilityMagnifier, TIInputManager.KeyPressMode.Continous);
			this.EnsureRenderTexture();
			this.AssignTexture();
			if (!this.isHotkeyHeld && flag)
			{
				this.isHotkeyHeld = true;
				this.hasCapturedThisHold = false;
				UIMagnifier.IsMagnifierActive = true;
				TooltipManager.Instance.HideAll();
				TooltipManager.Instance.tooltipsEnabled = false;
			}
			else if (this.isHotkeyHeld && !flag)
			{
				this.isHotkeyHeld = false;
				this.magnifierCanvas.enabled = false;
				UIMagnifier.IsMagnifierActive = false;
				TooltipManager.Instance.tooltipsEnabled = true;
			}
			if (this.isHotkeyHeld && !this.hasCapturedThisHold)
			{
				this.CaptureScreen();
				this.hasCapturedThisHold = true;
				Vector2 vector = new Vector2(this.magnifiedImage.rectTransform.sizeDelta.y * TIUtilities.GetScreenRatio(), this.magnifiedImage.rectTransform.sizeDelta.y);
				this.magnifiedImage.rectTransform.sizeDelta = vector;
				this.lensRect.sizeDelta = vector;
				this.blockerRect.sizeDelta = vector;
				this.magnifierCanvas.enabled = true;
			}
			if (this.isHotkeyHeld)
			{
				if (TIInputManager.IsMouseHoveringApplication)
				{
					float num = Input.mouseScrollDelta.y;
					if (Input.GetKey(TIInputManager.cameraZoomIn))
					{
						num += this.zoomStep;
					}
					if (Input.GetKey(TIInputManager.cameraZoomOut))
					{
						num -= this.zoomStep;
					}
					if (num != 0f)
					{
						this.targetZoom += num * this.zoomStep;
						this.targetZoom = Mathf.Clamp(this.targetZoom, this.minZoom, this.maxZoom);
					}
				}
				this.zoom = Mathf.SmoothDamp(this.zoom, this.targetZoom, ref this.zoomVelocity, this.zoomSmoothTime);
				this.UpdateLensAndImage();
			}
		}

		// Token: 0x0600579B RID: 22427 RVA: 0x00281A6C File Offset: 0x0027FC6C
		private void EnsureRenderTexture()
		{
			int width = Screen.width;
			int height = Screen.height;
			if (this.screenRT != null && (this.screenRT.width != width || this.screenRT.height != height))
			{
				this.screenRT.Release();
				this.screenRT = null;
			}
			if (this.screenRT == null)
			{
				this.screenRT = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
				this.screenRT.name = "TI_UI_Magnifier_RT";
				this.screenRT.useMipMap = false;
				this.screenRT.autoGenerateMips = false;
			}
		}

		// Token: 0x0600579C RID: 22428 RVA: 0x00281B06 File Offset: 0x0027FD06
		private void AssignTexture()
		{
			if (this.magnifiedImage != null && this.magnifiedImage.texture != this.screenRT)
			{
				this.magnifiedImage.texture = this.screenRT;
			}
		}

		// Token: 0x0600579D RID: 22429 RVA: 0x00281B3F File Offset: 0x0027FD3F
		private void CaptureScreen()
		{
			if (this.screenRT == null)
			{
				return;
			}
			ScreenCapture.CaptureScreenshotIntoRenderTexture(this.screenRT);
		}

		// Token: 0x0600579E RID: 22430 RVA: 0x00281B5C File Offset: 0x0027FD5C
		private void UpdateLensAndImage()
		{
			Vector2 vector;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(this.magnifierCanvas.transform as RectTransform, Input.mousePosition, null, out vector);
			RectTransform rectTransform = this.lensRect.root as RectTransform;
			Vector2 vector2 = this.lensRect.rect.size * 0.5f;
			Vector2 vector3 = rectTransform.rect.size * 0.5f;
			float num = Mathf.Clamp(vector.x, -vector3.x + vector2.x, vector3.x - vector2.x);
			float num2 = Mathf.Clamp(vector.y, -vector3.y + vector2.y, vector3.y - vector2.y);
			this.lensRect.anchoredPosition = new Vector2(num, num2);
			this.magnifiedImage.rectTransform.localScale = new Vector3(1f, -1f, 1f);
			this.uvX = Input.mousePosition.x / (float)Screen.width;
			this.uvY = 1f - Input.mousePosition.y / (float)Screen.height;
			this.baseUVSize = this.lensRect.rect.width / (float)Screen.width;
			this.uvSize = this.baseUVSize / (this.zoom * (1080f / (float)Screen.height));
			this.uvHalf = this.uvSize * 0.5f;
			this.uvX = Mathf.Clamp(this.uvX, this.uvHalf, 1f - this.uvHalf);
			this.uvY = Mathf.Clamp(this.uvY, this.uvHalf, 1f - this.uvHalf);
			this.magnifiedImage.uvRect = new Rect(this.uvX - this.uvHalf, this.uvY - this.uvHalf, this.uvSize, this.uvSize);
		}

		// Token: 0x04003F05 RID: 16133
		[Header("Magnifier Objects")]
		public RawImage magnifiedImage;

		// Token: 0x04003F06 RID: 16134
		private Canvas magnifierCanvas;

		// Token: 0x04003F07 RID: 16135
		public RectTransform blockerRect;

		// Token: 0x04003F08 RID: 16136
		private RectTransform lensRect;

		// Token: 0x04003F09 RID: 16137
		private RenderTexture screenRT;

		// Token: 0x04003F0A RID: 16138
		[Header("Zoom")]
		[Tooltip("Current zoom level. 1 = show area under lens.")]
		[Min(1f)]
		public float zoom = 1.5f;

		// Token: 0x04003F0B RID: 16139
		public float minZoom = 1f;

		// Token: 0x04003F0C RID: 16140
		public float maxZoom = 5f;

		// Token: 0x04003F0D RID: 16141
		public float zoomStep = 0.15f;

		// Token: 0x04003F0E RID: 16142
		[Header("Smooth Zooming")]
		public float zoomSmoothTime = 0.025f;

		// Token: 0x04003F0F RID: 16143
		private float targetZoom;

		// Token: 0x04003F10 RID: 16144
		private float zoomVelocity;

		// Token: 0x04003F11 RID: 16145
		private bool isHotkeyHeld;

		// Token: 0x04003F12 RID: 16146
		private bool hasCapturedThisHold;

		// Token: 0x04003F13 RID: 16147
		public static bool IsMagnifierActive;

		// Token: 0x04003F14 RID: 16148
		private float uvX;

		// Token: 0x04003F15 RID: 16149
		private float uvY;

		// Token: 0x04003F16 RID: 16150
		private float baseUVSize;

		// Token: 0x04003F17 RID: 16151
		private float uvSize;

		// Token: 0x04003F18 RID: 16152
		private float uvHalf;
	}
}
