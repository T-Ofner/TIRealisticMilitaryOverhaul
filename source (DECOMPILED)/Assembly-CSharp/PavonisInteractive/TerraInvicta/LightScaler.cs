using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005A8 RID: 1448
	[Obsolete]
	public class LightScaler : MonoBehaviour
	{
		// Token: 0x0600274B RID: 10059 RVA: 0x000D7300 File Offset: 0x000D5500
		private void Awake()
		{
			this.lights = new List<LightScaler.LightScale>();
			this.originalScale = base.transform.lossyScale.magnitude;
			foreach (Light light in base.GetComponentsInChildren<Light>())
			{
				this.lights.Add(new LightScaler.LightScale
				{
					light = light,
					originalRange = light.range
				});
			}
		}

		// Token: 0x0600274C RID: 10060 RVA: 0x000D7374 File Offset: 0x000D5574
		private void Update()
		{
			float magnitude = base.transform.lossyScale.magnitude;
			if (magnitude != this.lastScale)
			{
				float num = magnitude / this.originalScale;
				foreach (LightScaler.LightScale lightScale in this.lights)
				{
					float num2 = lightScale.originalRange * num;
					lightScale.light.range = num2;
					lightScale.light.enabled = num2 > 0.01f;
				}
				this.lastScale = magnitude;
			}
		}

		// Token: 0x04001CF0 RID: 7408
		private List<LightScaler.LightScale> lights;

		// Token: 0x04001CF1 RID: 7409
		private float originalScale;

		// Token: 0x04001CF2 RID: 7410
		private float lastScale;

		// Token: 0x02000CFA RID: 3322
		private struct LightScale
		{
			// Token: 0x04004F9D RID: 20381
			public Light light;

			// Token: 0x04004F9E RID: 20382
			public float originalRange;
		}
	}
}
