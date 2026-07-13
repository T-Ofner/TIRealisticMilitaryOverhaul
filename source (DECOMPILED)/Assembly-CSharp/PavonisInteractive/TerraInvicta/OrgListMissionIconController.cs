using System;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200083D RID: 2109
	public class OrgListMissionIconController : MonoBehaviour
	{
		// Token: 0x06004C82 RID: 19586 RVA: 0x00206F18 File Offset: 0x00205118
		public void SetListItem(TIMissionTemplate mission)
		{
			GameControl.assetLoader.LoadAssetForImageAssignment(mission.missionIconImagePath_Off, this.icon);
		}

		// Token: 0x04002EBA RID: 11962
		public Image icon;
	}
}
