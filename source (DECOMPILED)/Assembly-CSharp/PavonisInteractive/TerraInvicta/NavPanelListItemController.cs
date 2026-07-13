using System;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008A5 RID: 2213
	public class NavPanelListItemController : MonoBehaviour
	{
		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x060053BC RID: 21436 RVA: 0x0025D448 File Offset: 0x0025B648
		public TargetSelectionTool locationSelector
		{
			get
			{
				return base.GetComponentInParent<TargetSelectionTool>();
			}
		}

		// Token: 0x060053BD RID: 21437 RVA: 0x0025D450 File Offset: 0x0025B650
		public void SetListItem(TINaturalSpaceObjectState naturalSpaceObjectState)
		{
			this.naturalSpaceObject = naturalSpaceObjectState;
			this.buttonImage.sprite = this.naturalSpaceObject.icon;
		}

		// Token: 0x060053BE RID: 21438 RVA: 0x0025D46F File Offset: 0x0025B66F
		public void OnClicked()
		{
			SpaceObjectSelection.BlockSelectionFrame();
			this.locationSelector.OnNavigatorListButtonClicked(this.naturalSpaceObject);
		}

		// Token: 0x040039F5 RID: 14837
		public Image buttonImage;

		// Token: 0x040039F6 RID: 14838
		public TINaturalSpaceObjectState naturalSpaceObject;
	}
}
