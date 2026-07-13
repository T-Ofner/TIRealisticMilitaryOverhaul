using System;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.UI;
using TMPro;
using Unity.Entities;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200085B RID: 2139
	public class TargetingListItemController : MonoBehaviour
	{
		// Token: 0x06004F31 RID: 20273 RVA: 0x00222398 File Offset: 0x00220598
		public void OnTargetingItemSelected()
		{
			CanvasManager existingManager = World.Active.GetExistingManager<CanvasManager>();
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			(existingManager.OperationCanvasController as OperationCanvasController).CloseForReverseSelection();
			(existingManager.CouncilorMissionController as CouncilorMissionCanvasController).ReverseSelectionTriggered(this.heldMission, this.heldCouncilor, this.heldTarget);
		}

		// Token: 0x06004F32 RID: 20274 RVA: 0x002223EC File Offset: 0x002205EC
		public void UpdateListItem(TIMissionTemplate mission, TICouncilorState councilor, string successChance, TIGameState target)
		{
			this.heldMission = mission;
			this.heldCouncilor = councilor;
			this.heldTarget = target;
			this.councilorName.SetText(councilor.displayName);
			StringBuilder stringBuilder = new StringBuilder(mission.displayName);
			if (mission.primaryResource != FactionResource.None)
			{
				stringBuilder.Append(" ").Append(TIUtilities.InlineResourceStr(mission.primaryResource));
			}
			this.missionName.SetText(stringBuilder);
			this.successChanceText.SetText(successChance);
			GameControl.assetLoader.LoadAssetForImageAssignment(councilor.iconResource, this.councilorImage);
			if (councilor.HasMission)
			{
				this.councilorBackgroundImage.color = Color.black;
			}
			else
			{
				this.councilorBackgroundImage.color = councilor.faction.template.color;
			}
			this.tooltip.SetImage("Icon", GameControl.assetLoader.LoadAsset<Sprite>(mission.missionIconImagePath_Off));
			this.tooltip.SetDelegate("BodyText", () => mission.description);
		}

		// Token: 0x04003285 RID: 12933
		public TMP_Text councilorName;

		// Token: 0x04003286 RID: 12934
		public TMP_Text missionName;

		// Token: 0x04003287 RID: 12935
		public TMP_Text successChanceText;

		// Token: 0x04003288 RID: 12936
		public Image councilorImage;

		// Token: 0x04003289 RID: 12937
		public Image councilorBackgroundImage;

		// Token: 0x0400328A RID: 12938
		public TooltipTrigger tooltip;

		// Token: 0x0400328B RID: 12939
		private TIMissionTemplate heldMission;

		// Token: 0x0400328C RID: 12940
		private TICouncilorState heldCouncilor;

		// Token: 0x0400328D RID: 12941
		private TIGameState heldTarget;
	}
}
