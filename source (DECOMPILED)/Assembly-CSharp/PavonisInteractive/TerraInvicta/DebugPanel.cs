using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200086A RID: 2154
	public class DebugPanel : MonoBehaviour
	{
		// Token: 0x06005089 RID: 20617 RVA: 0x002326C1 File Offset: 0x002308C1
		private void Start()
		{
			this.DebugTab.gameObject.SetActive(false);
			base.gameObject.SetActive(false);
		}

		// Token: 0x0600508A RID: 20618 RVA: 0x002326E0 File Offset: 0x002308E0
		private void Update()
		{
			this.Content.SetActive(this.TabbedPaneController.IsSelected);
		}

		// Token: 0x04003446 RID: 13382
		public TabbedPaneController TabbedPaneController;

		// Token: 0x04003447 RID: 13383
		public GameObject DebugTab;

		// Token: 0x04003448 RID: 13384
		public GameObject Content;
	}
}
