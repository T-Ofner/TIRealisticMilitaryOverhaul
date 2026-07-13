using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using Unity.Entities;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000595 RID: 1429
	public class HabSiteCouncilorGridItemController : MonoBehaviour
	{
		// Token: 0x06002674 RID: 9844 RVA: 0x000D16DB File Offset: 0x000CF8DB
		public void Init(CouncilorView councilor)
		{
			this.spaceObjectSelection = World.Active.GetExistingManager<SpaceObjectSelection>();
			this.councilor = councilor;
		}

		// Token: 0x06002675 RID: 9845 RVA: 0x000D16F4 File Offset: 0x000CF8F4
		public void UpdateGridItem()
		{
			TIFactionState factionCurrent = this.councilor.factionCurrent;
			this.backgroundImage.color = ((factionCurrent == null) ? Color.clear : factionCurrent.template.color);
			string mapIconResourcePathCurrent = this.councilor.mapIconResourcePathCurrent;
			if (mapIconResourcePathCurrent == string.Empty)
			{
				Log.Error("Iconpath empty for councilor " + this.councilor.councilor.displayName, Array.Empty<object>());
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(mapIconResourcePathCurrent, this.councilorIcon);
			this.tooltip.SetDelegate("BodyText", () => this.councilor.displayNameCurrent);
		}

		// Token: 0x06002676 RID: 9846 RVA: 0x000D179D File Offset: 0x000CF99D
		public void OnClicked()
		{
			this.spaceObjectSelection.BlockThisFrame = true;
			SoundEffectController.PlaySelectSound(this.councilor.councilor);
			GameControl.eventManager.TriggerEvent(new CouncilorMapItemSelected(this.councilor.councilor), null, Array.Empty<object>());
		}

		// Token: 0x04001C46 RID: 7238
		private CouncilorView councilor;

		// Token: 0x04001C47 RID: 7239
		public Image backgroundImage;

		// Token: 0x04001C48 RID: 7240
		public Image councilorIcon;

		// Token: 0x04001C49 RID: 7241
		public TooltipTrigger tooltip;

		// Token: 0x04001C4A RID: 7242
		private SpaceObjectSelection spaceObjectSelection;
	}
}
