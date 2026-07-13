using System;
using UnityEngine;
using UnityEngine.Video;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007F4 RID: 2036
	public class CameraCleanup : MonoBehaviour
	{
		// Token: 0x060049C0 RID: 18880 RVA: 0x001EE010 File Offset: 0x001EC210
		private void OnDisable()
		{
			this.CleanupTexture();
		}

		// Token: 0x060049C1 RID: 18881 RVA: 0x001EE018 File Offset: 0x001EC218
		private void OnDestroy()
		{
			this.CleanupTexture();
		}

		// Token: 0x060049C2 RID: 18882 RVA: 0x001EE020 File Offset: 0x001EC220
		private void CleanupTexture()
		{
			Camera component = base.GetComponent<Camera>();
			if (component != null && component.targetTexture != null)
			{
				RenderTexture targetTexture = component.targetTexture;
				component.targetTexture = null;
				targetTexture.Release();
			}
			VideoPlayer component2 = base.GetComponent<VideoPlayer>();
			if (component2 != null && component2.targetTexture != null)
			{
				RenderTexture targetTexture2 = component2.targetTexture;
				component2.targetTexture = null;
				targetTexture2.Release();
			}
		}
	}
}
