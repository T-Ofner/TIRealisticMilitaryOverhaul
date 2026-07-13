using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009F6 RID: 2550
	public class FleetFormationPositionMarkerController : MonoBehaviour
	{
		// Token: 0x060061DD RID: 25053 RVA: 0x002D6628 File Offset: 0x002D4828
		public void Initialize(TISpaceFleetState fleetState)
		{
			this.renderer.sprite = fleetState.icon;
		}

		// Token: 0x060061DE RID: 25054 RVA: 0x002D663C File Offset: 0x002D483C
		private void Update()
		{
			if (this.mainCamT == null)
			{
				this.mainCamT = GameControl.spaceCombat.mainCameraTransform;
			}
			base.transform.LookAt(this.mainCamT.position);
			this.minSizeDisSqr = this.minSizeDistance * this.minSizeDistance;
			this.maxSizeDisSqr = this.maxSizeDistance * this.maxSizeDistance;
			float num = ((this.mainCamT.position - base.transform.position).sqrMagnitude - this.minSizeDisSqr) / (this.maxSizeDisSqr - this.minSizeDisSqr);
			float num2 = Mathf.Lerp(this.minDisplaySize, this.maxDisplaySize, num);
			base.transform.localScale = new Vector3(num2, num2, 1f);
		}

		// Token: 0x04004480 RID: 17536
		public SpriteRenderer renderer;

		// Token: 0x04004481 RID: 17537
		public float minSizeDistance = 5f;

		// Token: 0x04004482 RID: 17538
		public float maxSizeDistance = 100f;

		// Token: 0x04004483 RID: 17539
		public float minDisplaySize = 1f;

		// Token: 0x04004484 RID: 17540
		public float maxDisplaySize = 3f;

		// Token: 0x04004485 RID: 17541
		private Transform mainCamT;

		// Token: 0x04004486 RID: 17542
		private float minSizeDisSqr;

		// Token: 0x04004487 RID: 17543
		private float maxSizeDisSqr;
	}
}
