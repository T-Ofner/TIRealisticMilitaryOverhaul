using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008FB RID: 2299
	public class TutorialPointerAnimator : MonoBehaviour
	{
		// Token: 0x060057DF RID: 22495 RVA: 0x0028359C File Offset: 0x0028179C
		private void Update()
		{
			float num = (Mathf.Sin(Time.time * this.oscillateSpeed) / 2f + 0.5f) * this.oscillateDistance;
			this.rt.offsetMin = new Vector2(-num, -num);
			this.rt.offsetMax = new Vector2(num, num);
		}

		// Token: 0x04003F7A RID: 16250
		public RectTransform rt;

		// Token: 0x04003F7B RID: 16251
		public float oscillateDistance = 4f;

		// Token: 0x04003F7C RID: 16252
		public float oscillateSpeed = 5.5f;
	}
}
