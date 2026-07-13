using System;
using UnityEngine;

// Token: 0x02000032 RID: 50
public class ProjectileImpactController : MonoBehaviour
{
	// Token: 0x060001EC RID: 492 RVA: 0x0000FACF File Offset: 0x0000DCCF
	private void OnEnable()
	{
		if (!this._poolFlag)
		{
			this._poolFlag = true;
			return;
		}
		base.Invoke("Disable", this.life);
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0000FAF2 File Offset: 0x0000DCF2
	private void Disable()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x04000200 RID: 512
	public float life = 0.5f;

	// Token: 0x04000201 RID: 513
	private bool _poolFlag;
}
