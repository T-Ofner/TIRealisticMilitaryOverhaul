using System;
using UnityEngine;

// Token: 0x02000033 RID: 51
public class ShipWeaponMuzzleFlashController : MonoBehaviour
{
	// Token: 0x060001EF RID: 495 RVA: 0x0000FB13 File Offset: 0x0000DD13
	public void Flash()
	{
		if (this._particleSystem == null)
		{
			this._particleSystem = base.gameObject.GetComponent<ParticleSystem>();
		}
		this._particleSystem.Emit(1);
	}

	// Token: 0x04000202 RID: 514
	private ParticleSystem _particleSystem;
}
