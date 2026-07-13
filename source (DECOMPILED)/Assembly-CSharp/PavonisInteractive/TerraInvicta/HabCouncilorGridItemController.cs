using System;
using System.Collections.Generic;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200085E RID: 2142
	public class HabCouncilorGridItemController : MonoBehaviour
	{
		// Token: 0x06004F41 RID: 20289 RVA: 0x00222888 File Offset: 0x00220A88
		public void UpdateGridItem(TIFactionState viewingFaction, TICouncilorState councilor)
		{
			this.heldCouncilor = councilor;
			this.heldFaction = viewingFaction;
			CouncilorView viewofCouncilor = viewingFaction.GetViewofCouncilor(councilor);
			TIFactionState factionCurrent = viewofCouncilor.factionCurrent;
			this.councilorIconBackground.color = ((factionCurrent == null) ? Color.clear : factionCurrent.template.color);
			GameControl.assetLoader.LoadAssetForImageAssignment(viewofCouncilor.mapIconResourcePathMemory, this.councilorIcon);
			this.councilorTooltip.SetText("BodyText", viewofCouncilor.displayNameMemory);
			this.councilorIconBackground.gameObject.SetActive(true);
		}

		// Token: 0x06004F42 RID: 20290 RVA: 0x00222918 File Offset: 0x00220B18
		public void UpdateGridItem(List<TIOfficerState> officers)
		{
			this.councilorIconBackground.gameObject.SetActive(false);
			GameControl.assetLoader.LoadAssetForImageAssignment(officers.MaxBy<TIOfficerState, int>((TIOfficerState x) => x.rank).GetIconPath(), this.councilorIcon);
			this.councilorTooltip.SetDelegate("BodyText", delegate
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (TIOfficerState tiofficerState in officers)
				{
					stringBuilder.AppendLine(tiofficerState.DisplayNameAndJob);
				}
				return stringBuilder.ToString();
			});
		}

		// Token: 0x06004F43 RID: 20291 RVA: 0x002229A0 File Offset: 0x00220BA0
		public void onClickHabCouncilorGridItem()
		{
			if (this.heldCouncilor != null)
			{
				if (this.heldCouncilor.faction == this.heldFaction)
				{
					SoundEffectController.PlaySelectSound(this.heldCouncilor);
				}
				TIUtilities.GotoGameState(this.heldCouncilor, true, true, true);
			}
		}

		// Token: 0x04003290 RID: 12944
		private TICouncilorState heldCouncilor;

		// Token: 0x04003291 RID: 12945
		private TIFactionState heldFaction;

		// Token: 0x04003292 RID: 12946
		public Image councilorIcon;

		// Token: 0x04003293 RID: 12947
		public TooltipTrigger councilorTooltip;

		// Token: 0x04003294 RID: 12948
		public Image councilorIconBackground;
	}
}
