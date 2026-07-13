using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005A7 RID: 1447
	public class SpaceCombatCameraBlend : MonoBehaviour
	{
		// Token: 0x06002745 RID: 10053 RVA: 0x000D7208 File Offset: 0x000D5408
		private void OnPreRender()
		{
			if (this._renderTexture == null && !this.isDestroyed)
			{
				this._renderTexture = RenderTexture.GetTemporary(Screen.width, Screen.height, 1, RenderTextureFormat.ARGB32);
				if (this._additiveCamera != null)
				{
					this._additiveCamera.targetTexture = this._renderTexture;
				}
			}
		}

		// Token: 0x06002746 RID: 10054 RVA: 0x000D7261 File Offset: 0x000D5461
		private void OnRenderImage(RenderTexture src, RenderTexture dest)
		{
			if (this._material != null)
			{
				this._material.SetTexture("_SecondTex", this._renderTexture);
				Graphics.Blit(src, dest, this._material);
			}
		}

		// Token: 0x06002747 RID: 10055 RVA: 0x000D7294 File Offset: 0x000D5494
		public void SetUp(Material mat, Camera cam)
		{
			this._material = mat;
			this._additiveCamera = cam;
			this.isDestroyed = false;
		}

		// Token: 0x06002748 RID: 10056 RVA: 0x000D72AB File Offset: 0x000D54AB
		public void CleanUp()
		{
			this.isDestroyed = true;
			if (this._additiveCamera != null)
			{
				this._additiveCamera.targetTexture = null;
			}
			RenderTexture.ReleaseTemporary(this._renderTexture);
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x000D72D9 File Offset: 0x000D54D9
		private void OnDestroy()
		{
			if (!this.isDestroyed)
			{
				this.CleanUp();
				Log.Warn("SpaceCombatCameraBlend: Camera Blend effect was not cleaned up properly. Temporary memory has been released.", Array.Empty<object>());
			}
		}

		// Token: 0x04001CEC RID: 7404
		public Material _material;

		// Token: 0x04001CED RID: 7405
		public Camera _additiveCamera;

		// Token: 0x04001CEE RID: 7406
		private bool isDestroyed;

		// Token: 0x04001CEF RID: 7407
		private RenderTexture _renderTexture;
	}
}
