using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200085C RID: 2140
	public class finderHighlightToggle : MonoBehaviour
	{
		// Token: 0x06004F34 RID: 20276 RVA: 0x0022251D File Offset: 0x0022071D
		private void Update()
		{
			if (this.highlightTimer > 0f)
			{
				this.highlightTimer -= Time.deltaTime;
				if (this.highlightTimer <= 0f)
				{
					base.GetComponent<FinderListItemController>().ForceHighlight(false);
				}
			}
		}

		// Token: 0x0400328E RID: 12942
		public float highlightTimer;
	}
}
