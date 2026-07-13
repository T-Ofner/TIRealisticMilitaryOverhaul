using System;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008CE RID: 2254
	public class SectorsListItemController : MonoBehaviour
	{
		// Token: 0x0600562B RID: 22059 RVA: 0x00275608 File Offset: 0x00273808
		public void UpdateHeaderItem(TISectorState sector)
		{
			GameControl.assetLoader.LoadAssetForImageAssignment(sector.faction.template.stationIcon, this.firstIcon);
			this.firstIcon.gameObject.SetActive(true);
			this.secondIcon.gameObject.SetActive(false);
			this.primaryText.SetText(sector.shortSectorString);
			this.sectorItem = true;
			this.state = sector;
			this.tip.enabled = false;
		}

		// Token: 0x0600562C RID: 22060 RVA: 0x00275684 File Offset: 0x00273884
		public void UpdateListItem(TIHabModuleState module)
		{
			this.firstIcon.gameObject.SetActive(false);
			if (module.underConstruction)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("icons_2d/ICO_under_construction", this.secondIcon);
				this.secondIcon.gameObject.SetActive(true);
			}
			else if (module.decommissioning)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("icons_2d/ICO_none", this.secondIcon);
				this.secondIcon.gameObject.SetActive(true);
			}
			else if (!module.powered)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment("icons_2d/ICO_hab_power_alert", this.secondIcon);
				this.secondIcon.gameObject.SetActive(true);
			}
			else
			{
				this.secondIcon.gameObject.SetActive(false);
			}
			if (module.AtrocitiesToDestroy() > 0 || (module.hab.faction == GameControl.control.activePlayer && module.AtrocitiesToLose() > 0))
			{
				this.primaryText.SetText(new StringBuilder(module.moduleTemplate.displayName).Append(TIGlobalConfig.globalConfig.warningInlineSpritePath).ToString());
			}
			else
			{
				this.primaryText.SetText(module.moduleTemplate.displayName);
			}
			this.sectorItem = false;
			this.state = module;
			this.tip.SetDelegate("BodyText", () => TIHabModuleState.FullSummary(module, false));
			this.tip.enabled = true;
		}

		// Token: 0x0600562D RID: 22061 RVA: 0x00275828 File Offset: 0x00273A28
		public void OnClicked()
		{
			SoundEffectController.PlaySelectSound(this.state.ref_hab);
			if (this.sectorItem)
			{
				if (GeneralControlsController.CurrentlyTargetingStateType(typeof(TISectorState)))
				{
					GameControl.eventManager.TriggerEvent(new SectorSelectedEvent(this.state as TISectorState), null, Array.Empty<object>());
					return;
				}
				GameControl.eventManager.TriggerEvent(new HabDetailRequested(this.state.ref_hab, true), null, Array.Empty<object>());
				return;
			}
			else
			{
				if (GeneralControlsController.CurrentlyTargetingStateType(typeof(TIHabModuleState)))
				{
					GameControl.eventManager.TriggerEvent(new HabModuleSelected(this.state as TIHabModuleState), null, Array.Empty<object>());
					return;
				}
				GameControl.eventManager.TriggerEvent(new HabDetailRequested(this.state.ref_hab, true), null, Array.Empty<object>());
				return;
			}
		}

		// Token: 0x04003D36 RID: 15670
		public Image firstIcon;

		// Token: 0x04003D37 RID: 15671
		public Image secondIcon;

		// Token: 0x04003D38 RID: 15672
		public TMP_Text primaryText;

		// Token: 0x04003D39 RID: 15673
		public bool sectorItem;

		// Token: 0x04003D3A RID: 15674
		public TIGameState state;

		// Token: 0x04003D3B RID: 15675
		public TooltipTrigger tip;
	}
}
