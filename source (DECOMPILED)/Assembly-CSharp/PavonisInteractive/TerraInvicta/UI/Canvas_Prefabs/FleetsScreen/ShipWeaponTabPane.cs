using System;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.UI.Canvas_Prefabs.FleetsScreen
{
	// Token: 0x02000923 RID: 2339
	[RequireComponent(typeof(TabbedPaneController))]
	public class ShipWeaponTabPane : MonoBehaviour
	{
		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06005933 RID: 22835 RVA: 0x0028D5CB File Offset: 0x0028B7CB
		public TabbedPaneController tabPane
		{
			get
			{
				return base.GetComponent<TabbedPaneController>();
			}
		}

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06005934 RID: 22836 RVA: 0x0028D5D3 File Offset: 0x0028B7D3
		public FleetsScreenController fleetsScreenController
		{
			get
			{
				return base.GetComponentInParent<FleetsScreenController>();
			}
		}

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06005935 RID: 22837 RVA: 0x0028D5DB File Offset: 0x0028B7DB
		public bool tabActive
		{
			get
			{
				return this.tabObject.activeSelf;
			}
		}

		// Token: 0x06005936 RID: 22838 RVA: 0x0028D5E8 File Offset: 0x0028B7E8
		public void ShowIcons()
		{
			if (this.fleetsScreenController.noseModulesTabPane.IsSelected)
			{
				this.noseIcons.canvas.enabled = true;
				this.hullIcons.canvas.enabled = false;
			}
			else
			{
				this.hullIcons.canvas.enabled = true;
				this.noseIcons.canvas.enabled = false;
			}
			this.noseTable.canvas.enabled = false;
			this.hullTable.canvas.enabled = false;
		}

		// Token: 0x06005937 RID: 22839 RVA: 0x0028D670 File Offset: 0x0028B870
		public void ShowTable()
		{
			if (this.fleetsScreenController.noseModulesTabPane.IsSelected)
			{
				this.noseTable.canvas.enabled = true;
				this.hullTable.canvas.enabled = false;
			}
			else
			{
				this.hullTable.canvas.enabled = true;
				this.noseTable.canvas.enabled = false;
			}
			this.noseIcons.canvas.enabled = false;
			this.hullIcons.canvas.enabled = false;
			this.ForceUpdateColumnWidths();
		}

		// Token: 0x06005938 RID: 22840 RVA: 0x0028D6FD File Offset: 0x0028B8FD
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

		// Token: 0x06005939 RID: 22841 RVA: 0x0028D73B File Offset: 0x0028B93B
		public void OnTabRightClick()
		{
			this.fleetsScreenController.showShipPartsAsIcons = !this.fleetsScreenController.showShipPartsAsIcons;
			this.OnTabLeftClick();
		}

		// Token: 0x0600593A RID: 22842 RVA: 0x0028D75C File Offset: 0x0028B95C
		public void ForceUpdateColumnWidths()
		{
			this.noseTable.ForceUpdateRefreshColumnWidths();
			this.hullTable.ForceUpdateRefreshColumnWidths();
		}

		// Token: 0x04004031 RID: 16433
		public ShipModuleIcons noseIcons;

		// Token: 0x04004032 RID: 16434
		public ShipModuleIcons hullIcons;

		// Token: 0x04004033 RID: 16435
		public ShipModuleTable noseTable;

		// Token: 0x04004034 RID: 16436
		public ShipModuleTable hullTable;

		// Token: 0x04004035 RID: 16437
		public TMP_Text tabText;

		// Token: 0x04004036 RID: 16438
		public GameObject tabObject;
	}
}
