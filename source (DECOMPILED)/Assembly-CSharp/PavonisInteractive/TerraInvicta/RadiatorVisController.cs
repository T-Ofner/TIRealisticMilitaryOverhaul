using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000704 RID: 1796
	public class RadiatorVisController : MonoBehaviour
	{
		// Token: 0x06002AA8 RID: 10920 RVA: 0x000E7351 File Offset: 0x000E5551
		public void OnRadiatorRepaired()
		{
			this.intactRadiatorModel.SetActive(true);
			this.destroyedRadiatorModel.SetActive(false);
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x000E736C File Offset: 0x000E556C
		public void OnRadiatorDestroyed(bool radiatorsRetracted)
		{
			this.intactRadiatorModel.SetActive(false);
			if ((this.showDestroyedRetractedRadiator && radiatorsRetracted) || !radiatorsRetracted)
			{
				this.destroyedRadiatorModel.SetActive(true);
			}
			this.explosionParticles = global::UnityEngine.Object.Instantiate<GameObject>(this.explosionPrefab, this.intactRadiatorModel.transform.position, new Quaternion(0f, 0f, 0f, 1f), base.transform).GetComponent<ParticleSystem>();
			float num = this.explosionScale / this.explosionParticles.transform.parent.transform.localScale.x;
			this.explosionParticles.transform.localScale = new Vector3(num, num, num);
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x000E7422 File Offset: 0x000E5622
		public void OnPlay()
		{
			if (this.explosionParticles != null)
			{
				this.explosionParticles.Play();
			}
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x000E743D File Offset: 0x000E563D
		public void OnPause()
		{
			if (this.explosionParticles != null)
			{
				this.explosionParticles.Pause();
			}
		}

		// Token: 0x0400205A RID: 8282
		public GameObject intactRadiatorModel;

		// Token: 0x0400205B RID: 8283
		public GameObject destroyedRadiatorModel;

		// Token: 0x0400205C RID: 8284
		public GameObject explosionPrefab;

		// Token: 0x0400205D RID: 8285
		public bool showDestroyedRetractedRadiator;

		// Token: 0x0400205E RID: 8286
		private ParticleSystem explosionParticles;

		// Token: 0x0400205F RID: 8287
		private float explosionScale = 2.5f;
	}
}
