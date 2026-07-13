using System;
using System.Text;
using ModelShark;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000850 RID: 2128
	internal class ShipPersonnelGridItemController : MonoBehaviour
	{
		// Token: 0x06004DEB RID: 19947 RVA: 0x00217464 File Offset: 0x00215664
		public void UpdateGridItem(TIOfficerState officer, bool dead = false)
		{
			GameControl.assetLoader.LoadAssetForImageAssignment(officer.template.GetIconPath(officer.rank), this.icon);
			this.tooltip.SetDelegate("BodyText", () => this.OfficerTip(officer));
			this.kiaIcon.enabled = dead;
		}

		// Token: 0x06004DEC RID: 19948 RVA: 0x002174D8 File Offset: 0x002156D8
		public void UpdateGridItem(CouncilorView councilorView)
		{
			GameControl.assetLoader.LoadAssetForImageAssignment(councilorView.mapIconResourcePathCurrent, this.icon);
			this.tooltip.SetDelegate("BodyText", () => this.CouncilorTip(councilorView));
			this.kiaIcon.enabled = false;
		}

		// Token: 0x06004DED RID: 19949 RVA: 0x0021753C File Offset: 0x0021573C
		private string OfficerTip(TIOfficerState officer)
		{
			if (this.kiaIcon.enabled)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(officer.DisplayNameAndJob);
				stringBuilder.AppendLine(Loc.T("TIOfficerTemplate.KilledInAction"));
				stringBuilder.AppendLine(officer.template.description);
				stringBuilder.Append(officer.template.EffectsAtRankString(officer.rank));
				return stringBuilder.ToString();
			}
			return officer.FullDescription;
		}

		// Token: 0x06004DEE RID: 19950 RVA: 0x002175AF File Offset: 0x002157AF
		private string CouncilorTip(CouncilorView councilorView)
		{
			return councilorView.councilor.displayName;
		}

		// Token: 0x04003171 RID: 12657
		public Image icon;

		// Token: 0x04003172 RID: 12658
		public Image kiaIcon;

		// Token: 0x04003173 RID: 12659
		public TooltipTrigger tooltip;
	}
}
