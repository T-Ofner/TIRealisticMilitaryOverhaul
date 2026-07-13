using System;
using ModelShark;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000834 RID: 2100
	public class OrganizerCouncilorMissionListItem : MonoBehaviour
	{
		// Token: 0x06004BED RID: 19437 RVA: 0x00200044 File Offset: 0x001FE244
		public void SetListItem(TIMissionTemplate missionTemplate)
		{
			GameControl.assetLoader.LoadAssetForImageAssignment(missionTemplate.missionIconImagePath_Off, this.missionIcon);
			this.missionTooltip.SetDelegate("BodyText", () => missionTemplate.multiLineDescriptionWithModifiers);
		}

		// Token: 0x04002DC9 RID: 11721
		public Image missionIcon;

		// Token: 0x04002DCA RID: 11722
		public TooltipTrigger missionTooltip;
	}
}
