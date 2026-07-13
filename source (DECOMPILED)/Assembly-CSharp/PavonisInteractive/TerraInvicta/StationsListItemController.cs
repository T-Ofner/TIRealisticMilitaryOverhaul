using System;
using System.Linq;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008D2 RID: 2258
	public class StationsListItemController : MonoBehaviour
	{
		// Token: 0x06005701 RID: 22273 RVA: 0x0027F308 File Offset: 0x0027D508
		public void UpdateListItem(TIHabState hab, TINaturalSpaceObjectState selectedObject, bool victoryAsset, SpaceObjectDetailController controller)
		{
			this.station = hab;
			this.controller = controller;
			string text = hab.displayName;
			if (victoryAsset)
			{
				text = new StringBuilder(text).Append(TIGlobalConfig.globalConfig.victoryItemInlineSpritePath).ToString();
			}
			if (hab.underAssault || hab.dockedFleets.Any<TISpaceFleetState>((TISpaceFleetState x) => !x.faction.permanentAlly(hab.faction)))
			{
				text = new StringBuilder(text).Append(TIGlobalConfig.globalConfig.armyBattleInlineSpritePath).ToString();
			}
			this.habName.SetText(text);
			for (int i = 0; i <= 4; i++)
			{
				if (i < hab.sectors.Count && hab.sectors[i].faction != null)
				{
					this.CPImage[i].sprite = hab.sectors[i].faction.factionIcon64UI;
					this.CPImage[i].gameObject.SetActive(true);
					this.CPImage[i].enabled = true;
				}
				else
				{
					this.CPImage[i].enabled = false;
					this.CPImage[i].gameObject.SetActive(false);
				}
			}
			if (hab.ref_naturalSpaceObject == selectedObject)
			{
				this.orbitAltitude.SetText(hab.altitude.ToString("N0"));
			}
			else
			{
				this.orbitAltitude.SetText(hab.ref_naturalSpaceObject.displayName);
			}
			this.tip.SetDelegate("BodyText", () => hab.BuildShortHabSummary(GameControl.control.activePlayer));
		}

		// Token: 0x06005702 RID: 22274 RVA: 0x0027F4D0 File Offset: 0x0027D6D0
		public void OnStationButtonClicked()
		{
			SoundEffectController.PlaySelectSound(this.station);
			TIUtilities.GotoGameState(this.station, true, true, true, true, false, -1f);
		}

		// Token: 0x06005703 RID: 22275 RVA: 0x0027F4F2 File Offset: 0x0027D6F2
		public void OnStationIconButtonClicked()
		{
			this.controller.HabSelectedFromSiteList(this.station);
		}

		// Token: 0x04003EA8 RID: 16040
		private TIHabState station;

		// Token: 0x04003EA9 RID: 16041
		public TMP_Text habName;

		// Token: 0x04003EAA RID: 16042
		public Image[] CPImage;

		// Token: 0x04003EAB RID: 16043
		public TMP_Text orbitAltitude;

		// Token: 0x04003EAC RID: 16044
		public TooltipTrigger tip;

		// Token: 0x04003EAD RID: 16045
		private SpaceObjectDetailController controller;
	}
}
