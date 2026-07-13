using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200089A RID: 2202
	public class DynamicRenderTexture : MonoBehaviour
	{
		// Token: 0x06005302 RID: 21250 RVA: 0x00251D4C File Offset: 0x0024FF4C
		private void Start()
		{
			if (this.thisCamera == null)
			{
				this.thisCamera = base.GetComponent<Camera>();
			}
			if (this.thisCamera.targetTexture != null)
			{
				this.thisCamera.targetTexture.Release();
			}
			int num = this.originalSizeX;
			int num2 = this.originalSizeY;
			if (Screen.currentResolution.height * Screen.currentResolution.width < 3700000)
			{
				num = this.originalSizeX * 2 / 3;
				num2 = this.originalSizeY * 2 / 3;
			}
			if (Screen.currentResolution.height * Screen.currentResolution.width < 2100000)
			{
				num = this.originalSizeX / 2;
				num2 = this.originalSizeY / 2;
			}
			this.thisCamera.targetTexture = new RenderTexture(num, num2, 24);
		}

		// Token: 0x06005303 RID: 21251 RVA: 0x00251E24 File Offset: 0x00250024
		private void OnDisable()
		{
		}

		// Token: 0x040038BA RID: 14522
		public Camera thisCamera;

		// Token: 0x040038BB RID: 14523
		public int originalSizeX = 1536;

		// Token: 0x040038BC RID: 14524
		public int originalSizeY = 768;
	}
}
