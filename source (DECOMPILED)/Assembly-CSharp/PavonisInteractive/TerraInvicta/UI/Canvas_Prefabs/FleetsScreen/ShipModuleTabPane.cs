using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.UI.Canvas_Prefabs.FleetsScreen
{
	// Token: 0x02000921 RID: 2337
	[RequireComponent(typeof(TabbedPaneController))]
	public class ShipModuleTabPane : MonoBehaviour
	{
		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06005924 RID: 22820 RVA: 0x0028D338 File Offset: 0x0028B538
		public TabbedPaneController tabPane
		{
			get
			{
				return base.GetComponent<TabbedPaneController>();
			}
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06005925 RID: 22821 RVA: 0x0028D340 File Offset: 0x0028B540
		public FleetsScreenController fleetsScreenController
		{
			get
			{
				return base.GetComponentInParent<FleetsScreenController>();
			}
		}

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06005926 RID: 22822 RVA: 0x0028D348 File Offset: 0x0028B548
		public bool tabActive
		{
			get
			{
				return this.tabObject.activeSelf;
			}
		}

		// Token: 0x06005927 RID: 22823 RVA: 0x0028D355 File Offset: 0x0028B555
		public void ShowIcons()
		{
			this.icons.canvas.enabled = true;
			this.table.canvas.enabled = false;
		}

		// Token: 0x06005928 RID: 22824 RVA: 0x0028D379 File Offset: 0x0028B579
		public void ShowTable()
		{
			this.icons.canvas.enabled = false;
			this.table.canvas.enabled = true;
			this.ForceUpdateColumnWidths();
		}

		// Token: 0x06005929 RID: 22825 RVA: 0x0028D3A3 File Offset: 0x0028B5A3
		public void OnTabLeftClick()
		{
			this.tabPane.paneManager.Toggle(this.tabPane);
			if (this.fleetsScreenController.showShipPartsAsIcons)
			{
				this.ShowIcons();
			}
			else
			{
				this.ShowTable();
			}
			this.fleetsScreenController.UpdateWeaponTabAllSubtabInteractive();
		}

		// Token: 0x0600592A RID: 22826 RVA: 0x0028D3E1 File Offset: 0x0028B5E1
		public void OnTabRightClick()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
			this.fleetsScreenController.showShipPartsAsIcons = !this.fleetsScreenController.showShipPartsAsIcons;
			this.OnTabLeftClick();
		}

		// Token: 0x0600592B RID: 22827 RVA: 0x0028D40E File Offset: 0x0028B60E
		public void ForceUpdateColumnWidths()
		{
			this.table.ForceUpdateRefreshColumnWidths();
		}

		// Token: 0x04004029 RID: 16425
		public ShipModuleIcons icons;

		// Token: 0x0400402A RID: 16426
		public ShipModuleTable table;

		// Token: 0x0400402B RID: 16427
		public TMP_Text tabText;

		// Token: 0x0400402C RID: 16428
		public GameObject tabObject;
	}
}
