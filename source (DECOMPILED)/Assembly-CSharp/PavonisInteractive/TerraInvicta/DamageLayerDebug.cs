using System;
using PavonisInteractive.TerraInvicta.Ship;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005A3 RID: 1443
	public class DamageLayerDebug : MonoBehaviour
	{
		// Token: 0x0600273E RID: 10046 RVA: 0x000D6E7F File Offset: 0x000D507F
		private void Update()
		{
			if (!this._ship)
			{
				return;
			}
			this._ship.AddDamagePoint(base.transform.position, this.radius, this.damageType);
		}

		// Token: 0x04001CE3 RID: 7395
		[SerializeField]
		private DamageLayer _ship;

		// Token: 0x04001CE4 RID: 7396
		[SerializeField]
		[Range(0f, 50f)]
		private float radius = 1f;

		// Token: 0x04001CE5 RID: 7397
		[SerializeField]
		private DamageType damageType = DamageType.Explosive;
	}
}
