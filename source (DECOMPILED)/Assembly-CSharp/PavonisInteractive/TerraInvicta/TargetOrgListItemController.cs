using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200083F RID: 2111
	public class TargetOrgListItemController : MonoBehaviour
	{
		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06004C86 RID: 19590 RVA: 0x00206FB2 File Offset: 0x002051B2
		// (set) Token: 0x06004C87 RID: 19591 RVA: 0x00206FBA File Offset: 0x002051BA
		public float toHitValue { get; private set; }

		// Token: 0x06004C88 RID: 19592 RVA: 0x00206FC4 File Offset: 0x002051C4
		public void SetListItem(TargetOrgListItem_Data data)
		{
			this.controller = data.controller;
			this.org = data.org;
			this.selectButtonText.SetText(data.selectButtonText);
			if (data.targetingCouncilor != null && data.missionTemplate != null && data.validTarget)
			{
				this.selectButton.interactable = true;
				this.toHitValue = data.toHitValue;
				this.successChance.SetText(data.successChance);
				this.warningIcon.enabled = !data.targetingCouncilor.CanAddExternalOrgValidatedForFaction(this.org);
			}
			else
			{
				this.toHitValue = -1f;
				this.selectButton.interactable = false;
				this.successChance.SetText(string.Empty);
				this.warningIcon.enabled = false;
			}
			this.orgName.SetText(data.orgName);
			this.orgIcon.sprite = data.orgIcon;
			this.orgIcon.enabled = true;
			this.orgDescription.SetDelegate("BodyText", () => this.org.description(true, GameControl.control.activePlayer, true, true));
			this.orgDescription.SetImage("Icon", this.orgIcon.sprite);
			this.orgDescription.enabled = true;
			this.tier.SetText(data.tier);
			if (this.org.assignedCouncilor != null)
			{
				this.owningCouncilorForeground.sprite = data.owningCouncilorForeground;
				this.owningCouncilorBackground.color = data.owningCouncilorBackgroundColor;
				this.owningCouncilorForeground.enabled = true;
				this.owningCouncilorBackground.enabled = true;
			}
			else
			{
				this.owningCouncilorForeground.sprite = data.owningCouncilorForeground;
				this.owningCouncilorForeground.enabled = true;
				this.owningCouncilorBackground.enabled = false;
			}
			this.persuasion.SetText(data.persuasion);
			this.investigation.SetText(data.investigation);
			this.espionage.SetText(data.espionage);
			this.command.SetText(data.command);
			this.administration.SetText(data.administration);
			this.science.SetText(data.science);
			this.security.SetText(data.security);
			this.money.SetText(data.money);
			this.influence.SetText(data.influence);
			this.ops.SetText(data.ops);
			this.research.SetText(data.research);
			this.boost.SetText(data.boost);
			this.missionControl.SetText(data.missionControl);
			this.projects.SetText(data.projects);
			this.priority_ECO.SetText(data.priority_ECO);
			this.priority_WEL.SetText(data.priority_WEL);
			this.priority_ENV.SetText(data.priority_ENV);
			this.priority_KNO.SetText(data.priority_KNO);
			this.priority_GOV.SetText(data.priority_GOV);
			this.priority_UNI.SetText(data.priority_UNI);
			this.priority_MIL.SetText(data.priority_MIL);
			this.priority_OPP.SetText(data.priority_OPP);
			this.priority_FUN.SetText(data.priority_FUN);
			this.priority_SPO.SetText(data.priority_SPO);
			this.priority_FLI.SetText(data.priority_FLI);
			this.priority_MC.SetText(data.priority_MC);
			this.miningBonus.SetText(data.miningBonus);
			this.techBonus.SetText(data.techBonus);
			this.missionIcons.SetListSize<OrgListMissionIconController>(this.org.missionsGranted.Count, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.missionIcons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (TargetOrgListItemController.<>o__47.<>p__0 == null)
					{
						TargetOrgListItemController.<>o__47.<>p__0 = CallSite<Func<CallSite, object, OrgListMissionIconController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(OrgListMissionIconController), typeof(TargetOrgListItemController)));
					}
					TargetOrgListItemController.<>o__47.<>p__0.Target(TargetOrgListItemController.<>o__47.<>p__0, enumerator.Current).SetListItem(this.org.missionsGranted[num++]);
				}
			}
			this.missionsTip.SetDelegate("BodyText", delegate
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.org.missionsGranted.Count; i++)
				{
					stringBuilder.AppendLine(this.org.missionsGranted[i].displayName);
					if (i < this.org.missionsGranted.Count - 1)
					{
						stringBuilder.AppendLine();
					}
				}
				return stringBuilder.ToString();
			});
			base.gameObject.SetActive(true);
		}

		// Token: 0x06004C89 RID: 19593 RVA: 0x0020744C File Offset: 0x0020564C
		public void TurnOffListItem()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x06004C8A RID: 19594 RVA: 0x0020745C File Offset: 0x0020565C
		public void OnSelectButtonPressed()
		{
			SoundEffectController.PlaySelectSound(this.org);
			GameControl.eventManager.TriggerEvent(new OrgSelectedEvent(this.org), null, Array.Empty<object>());
			if (this.org.assignedCouncilor != null)
			{
				this.controller.CouncilorSelected(this.org.assignedCouncilor);
			}
			if (this.org.homeRegion != null)
			{
				TIUtilities.GotoGameState(this.org.homeRegion, true, false, false, false, false, -1f);
			}
		}

		// Token: 0x04002EC0 RID: 11968
		private CouncilorMissionCanvasController controller;

		// Token: 0x04002EC1 RID: 11969
		public Button selectButton;

		// Token: 0x04002EC2 RID: 11970
		public TMP_Text selectButtonText;

		// Token: 0x04002EC3 RID: 11971
		public TMP_Text successChance;

		// Token: 0x04002EC4 RID: 11972
		public Image warningIcon;

		// Token: 0x04002EC5 RID: 11973
		public Image owningCouncilorBackground;

		// Token: 0x04002EC6 RID: 11974
		public Image owningCouncilorForeground;

		// Token: 0x04002EC7 RID: 11975
		public Image orgIcon;

		// Token: 0x04002EC8 RID: 11976
		public TMP_Text tier;

		// Token: 0x04002EC9 RID: 11977
		public TMP_Text orgName;

		// Token: 0x04002ECA RID: 11978
		public TooltipTrigger orgDescription;

		// Token: 0x04002ECB RID: 11979
		public TMP_Text persuasion;

		// Token: 0x04002ECC RID: 11980
		public TMP_Text investigation;

		// Token: 0x04002ECD RID: 11981
		public TMP_Text espionage;

		// Token: 0x04002ECE RID: 11982
		public TMP_Text command;

		// Token: 0x04002ECF RID: 11983
		public TMP_Text administration;

		// Token: 0x04002ED0 RID: 11984
		public TMP_Text science;

		// Token: 0x04002ED1 RID: 11985
		public TMP_Text security;

		// Token: 0x04002ED2 RID: 11986
		public TMP_Text money;

		// Token: 0x04002ED3 RID: 11987
		public TMP_Text influence;

		// Token: 0x04002ED4 RID: 11988
		public TMP_Text ops;

		// Token: 0x04002ED5 RID: 11989
		public TMP_Text research;

		// Token: 0x04002ED6 RID: 11990
		public TMP_Text boost;

		// Token: 0x04002ED7 RID: 11991
		public TMP_Text missionControl;

		// Token: 0x04002ED8 RID: 11992
		public TMP_Text projects;

		// Token: 0x04002ED9 RID: 11993
		public TMP_Text priority_ECO;

		// Token: 0x04002EDA RID: 11994
		public TMP_Text priority_WEL;

		// Token: 0x04002EDB RID: 11995
		public TMP_Text priority_ENV;

		// Token: 0x04002EDC RID: 11996
		public TMP_Text priority_KNO;

		// Token: 0x04002EDD RID: 11997
		public TMP_Text priority_GOV;

		// Token: 0x04002EDE RID: 11998
		public TMP_Text priority_UNI;

		// Token: 0x04002EDF RID: 11999
		public TMP_Text priority_MIL;

		// Token: 0x04002EE0 RID: 12000
		public TMP_Text priority_OPP;

		// Token: 0x04002EE1 RID: 12001
		public TMP_Text priority_FUN;

		// Token: 0x04002EE2 RID: 12002
		public TMP_Text priority_SPO;

		// Token: 0x04002EE3 RID: 12003
		public TMP_Text priority_FLI;

		// Token: 0x04002EE4 RID: 12004
		public TMP_Text priority_MC;

		// Token: 0x04002EE5 RID: 12005
		public TMP_Text miningBonus;

		// Token: 0x04002EE6 RID: 12006
		public TMP_Text techBonus;

		// Token: 0x04002EE7 RID: 12007
		public ListManagerBase missionIcons;

		// Token: 0x04002EE8 RID: 12008
		public HorizontalLayoutGroup missionIconsGroup;

		// Token: 0x04002EE9 RID: 12009
		public TooltipTrigger missionsTip;

		// Token: 0x04002EEA RID: 12010
		private TIOrgState org;
	}
}
