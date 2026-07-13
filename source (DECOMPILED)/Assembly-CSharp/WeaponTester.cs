using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000403 RID: 1027
public class WeaponTester : MonoBehaviour
{
	// Token: 0x0600150C RID: 5388 RVA: 0x0006770F File Offset: 0x0006590F
	private void Start()
	{
	}

	// Token: 0x0600150D RID: 5389 RVA: 0x00067714 File Offset: 0x00065914
	private void Update()
	{
		if (this.testMuzzleFlash)
		{
			this.flashTimer -= Time.deltaTime;
			if (this.flashTimer <= 0f)
			{
				this.flashTimer = this.flashInterval;
				foreach (ShipWeaponMuzzleFlashController shipWeaponMuzzleFlashController in this.muzzleFlashControllers)
				{
					shipWeaponMuzzleFlashController.Flash();
				}
			}
		}
	}

	// Token: 0x0400124A RID: 4682
	[Header("Muzzle Flash Tester")]
	public bool testMuzzleFlash;

	// Token: 0x0400124B RID: 4683
	public float flashInterval = 1f;

	// Token: 0x0400124C RID: 4684
	public List<ShipWeaponMuzzleFlashController> muzzleFlashControllers = new List<ShipWeaponMuzzleFlashController>();

	// Token: 0x0400124D RID: 4685
	private float flashTimer = 1f;
}
