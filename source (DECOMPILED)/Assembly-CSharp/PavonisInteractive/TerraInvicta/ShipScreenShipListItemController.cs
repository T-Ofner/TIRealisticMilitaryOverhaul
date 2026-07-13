using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000851 RID: 2129
	public class ShipScreenShipListItemController : MonoBehaviour
	{
		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06004DF0 RID: 19952 RVA: 0x002175C4 File Offset: 0x002157C4
		// (set) Token: 0x06004DF1 RID: 19953 RVA: 0x002175CC File Offset: 0x002157CC
		public TISpaceShipState ship { get; private set; }

		// Token: 0x06004DF2 RID: 19954 RVA: 0x002175D8 File Offset: 0x002157D8
		public void SetListItem(TISpaceShipState ship, FleetsScreenController controller)
		{
			if (!TIGameState.Valid(ship) || !TIGameState.Valid(ship.fleet))
			{
				return;
			}
			this.ship = ship;
			this.controller = controller;
			if (this.defaultButtonSprite == null)
			{
				this.defaultButtonSprite = this.button.image.sprite;
			}
			this.shipName.SetText(ship.NameWithDamageIcons());
			this.className.SetText(ship.template.fullClassName);
			this.fleetName.SetText(ship.fleet.GetDisplayName(GameControl.control.activePlayer));
			TIGameState tigameState;
			Sprite parentBodyIconResource = SpaceObjectDetailController.GetParentBodyIconResource(ship.fleet, out tigameState);
			if (parentBodyIconResource != null)
			{
				this.locationImage.sprite = parentBodyIconResource;
				this.locationImage.enabled = true;
			}
			else
			{
				this.locationImage.enabled = false;
			}
			this.factionImage.sprite = ship.faction.factionIcon64;
		}

		// Token: 0x06004DF3 RID: 19955 RVA: 0x002176C8 File Offset: 0x002158C8
		public void UpdateNames(TISpaceShipState ship, FleetsScreenController controller)
		{
			this.ship = ship;
			this.controller = controller;
			this.shipName.SetText(ship.displayName);
			this.fleetName.SetText(ship.fleet.GetDisplayName(GameControl.control.activePlayer));
			controller.fleetListDirty = true;
		}

		// Token: 0x06004DF4 RID: 19956 RVA: 0x0021771B File Offset: 0x0021591B
		public void OnShipScreenListItemClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			this.controller.UpdateIndividualDataScreen(this.ship);
		}

		// Token: 0x06004DF5 RID: 19957 RVA: 0x0021773C File Offset: 0x0021593C
		public void OnNewShipSelected(TISpaceShipState selectedShip)
		{
			this.button.image.sprite = ((selectedShip == this.ship) ? this.button.spriteState.pressedSprite : this.defaultButtonSprite);
		}

		// Token: 0x04003174 RID: 12660
		public TMP_Text shipName;

		// Token: 0x04003175 RID: 12661
		public TMP_Text className;

		// Token: 0x04003176 RID: 12662
		public TMP_Text fleetName;

		// Token: 0x04003177 RID: 12663
		public Image locationImage;

		// Token: 0x04003178 RID: 12664
		public Image factionImage;

		// Token: 0x04003179 RID: 12665
		private FleetsScreenController controller;

		// Token: 0x0400317A RID: 12666
		public Button button;

		// Token: 0x0400317B RID: 12667
		private Sprite defaultButtonSprite;
	}
}
