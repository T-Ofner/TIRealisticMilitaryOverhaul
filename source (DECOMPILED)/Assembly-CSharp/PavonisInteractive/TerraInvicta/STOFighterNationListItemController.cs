using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008B5 RID: 2229
	public class STOFighterNationListItemController : MonoBehaviour
	{
		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x060054FE RID: 21758 RVA: 0x00269638 File Offset: 0x00267838
		// (set) Token: 0x060054FF RID: 21759 RVA: 0x00269640 File Offset: 0x00267840
		public TINationState nation { get; protected set; }

		// Token: 0x06005500 RID: 21760 RVA: 0x0026964C File Offset: 0x0026784C
		public void SetListItem(TINationState nation, PrecombatController controller, List<TIShipWeaponTemplate> allowedMissiles)
		{
			this.controller = controller;
			this.nation = nation;
			this.flag.sprite = nation.flag;
			this.nationName.SetText(nation.displayName);
			this.missileDropdown.ClearOptions();
			this.missileList = new Dictionary<int, TIShipWeaponTemplate>();
			int num = 0;
			foreach (TIShipWeaponTemplate tishipWeaponTemplate in allowedMissiles)
			{
				this.missileDropdown.options.Add(new TMP_Dropdown.OptionData
				{
					text = tishipWeaponTemplate.displayName
				});
				this.missileList.Add(num, tishipWeaponTemplate);
				num++;
			}
			this.missileDropdownScrollrect.enabled = true;
			this.copyLoadoutButtonTip.SetDelegate("BodyText", () => Loc.T("UI.Precombat.STOCopyLoadoutTip"));
			this.copyLoadoutButtonTip.enabled = true;
			this.ExternalMissileChange(allowedMissiles.MaxBy<TIShipWeaponTemplate, float>((TIShipWeaponTemplate x) => x.BaseDamageAtRange_points(500f, false)));
			this.fighterReadoutTip.SetDelegate("BodyText", () => this.currentDesign.quickSummary(false, null, false, true, false));
			this.fighterReadoutTip.enabled = true;
			this.SetNumberFighters(controller.STOFighterPlan[nation].count);
		}

		// Token: 0x06005501 RID: 21761 RVA: 0x002697C0 File Offset: 0x002679C0
		public void SetWeapon(TIShipWeaponTemplate missile)
		{
			this.currentDesign = GameControl.control.activePlayer.DesignSTOFighter(this.nation, missile);
			this.missileTip.SetDelegate("BodyText", () => new StringBuilder().AppendLine(missile.displayName).AppendLine(missile.GetDescriptionData(null, null, true, ShipModuleSlotType.HullHardPoint, false)).ToString());
			this.missileTip.enabled = true;
			this.controller.STOFighterPlan[this.nation].SetDesign(this.currentDesign);
			if (this.controller.STOFighterPlan[this.nation].count > 0 && this.controller.AvailableBoostWithFighterPlan(GameControl.control.activePlayer) < 0f)
			{
				float num = Mathf.Abs(this.controller.AvailableBoostWithFighterPlan(GameControl.control.activePlayer)) / this.controller.STOFighterPlan[this.nation].singleFighterBoostCost;
				if ((double)num != Math.Truncate((double)num))
				{
					num += 1f;
				}
				num = (float)((int)Math.Truncate((double)num));
				this.SetNumberFighters(this.controller.STOFighterPlan[this.nation].count - (int)num);
			}
			else
			{
				this.SetNumberFighters(this.controller.STOFighterPlan[this.nation].count);
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(missile.iconResource, this.copyLoadoutButton);
			this.controller.UpdateSTOFighterTotals();
		}

		// Token: 0x06005502 RID: 21762 RVA: 0x00269944 File Offset: 0x00267B44
		public void SetNumberFighters(int value)
		{
			this.controller.STOFighterPlan[this.nation].SetCount(Mathf.Clamp(value, 0, this.nation.availableSTOFighters));
			this.numFighters.SetText(Loc.T("UI.Precombat.SlashValue", new object[]
			{
				value.ToString("N0"),
				this.nation.availableSTOFighters.ToString("N0")
			}));
			if (value == 0)
			{
				this.boostCost.SetText(Loc.T("UI.Precombat.ParensValue", new object[] { TIUtilities.RedLine(this.controller.STOFighterPlan[this.nation].singleFighterBoostCost.ToString("N1")) }));
			}
			else
			{
				this.boostCost.SetText(this.controller.STOFighterPlan[this.nation].boostCost.ToString("N1"));
			}
			this.SetButtons();
			this.controller.UpdateSTOFighterTotals();
		}

		// Token: 0x06005503 RID: 21763 RVA: 0x00269A58 File Offset: 0x00267C58
		public void SetButtons()
		{
			this.minusButton.interactable = this.controller.STOFighterPlan[this.nation].count > 0;
			this.plusButton.interactable = this.controller.STOFighterPlan[this.nation].count < this.nation.availableSTOFighters && this.controller.AvailableBoostWithFighterPlan(GameControl.control.activePlayer) >= this.controller.STOFighterPlan[this.nation].singleFighterBoostCost;
		}

		// Token: 0x06005504 RID: 21764 RVA: 0x00269AF9 File Offset: 0x00267CF9
		public void OnMissileDropdownChanged()
		{
			this.SetWeapon(this.missileList[this.missileDropdown.value]);
		}

		// Token: 0x06005505 RID: 21765 RVA: 0x00269B17 File Offset: 0x00267D17
		public void OnHitPlus()
		{
			this.SetNumberFighters(this.controller.STOFighterPlan[this.nation].count + 1);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		}

		// Token: 0x06005506 RID: 21766 RVA: 0x00269B48 File Offset: 0x00267D48
		public void OnHitMinus()
		{
			this.SetNumberFighters(this.controller.STOFighterPlan[this.nation].count - 1);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
		}

		// Token: 0x06005507 RID: 21767 RVA: 0x00269B7C File Offset: 0x00267D7C
		public void OnHitApplyMissileToAll()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			using (IEnumerator<object> enumerator = this.controller.STONationsLaunchList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (STOFighterNationListItemController.<>o__26.<>p__0 == null)
					{
						STOFighterNationListItemController.<>o__26.<>p__0 = CallSite<Func<CallSite, object, STOFighterNationListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(STOFighterNationListItemController), typeof(STOFighterNationListItemController)));
					}
					STOFighterNationListItemController stofighterNationListItemController = STOFighterNationListItemController.<>o__26.<>p__0.Target(STOFighterNationListItemController.<>o__26.<>p__0, enumerator.Current);
					if (stofighterNationListItemController.nation != this.nation)
					{
						stofighterNationListItemController.ExternalMissileChange(this.missileList[this.missileDropdown.value]);
					}
				}
			}
		}

		// Token: 0x06005508 RID: 21768 RVA: 0x00269C44 File Offset: 0x00267E44
		public void ExternalMissileChange(TIShipWeaponTemplate newMissile)
		{
			this.SetWeapon(newMissile);
			this.missileDropdown.SetValueWithoutNotify(this.missileList.FirstOrDefault<KeyValuePair<int, TIShipWeaponTemplate>>((KeyValuePair<int, TIShipWeaponTemplate> x) => x.Value == newMissile).Key);
			this.missileDropdown.captionText.text = newMissile.displayName;
			this.controller.UpdateSTOFighterTotals();
		}

		// Token: 0x06005509 RID: 21769 RVA: 0x00269CBA File Offset: 0x00267EBA
		public void ExternalFighterCountChange(int newCount)
		{
			this.SetNumberFighters(newCount);
			this.controller.UpdateSTOFighterTotals();
		}

		// Token: 0x04003B42 RID: 15170
		private PrecombatController controller;

		// Token: 0x04003B44 RID: 15172
		public Image flag;

		// Token: 0x04003B45 RID: 15173
		public TMP_Text nationName;

		// Token: 0x04003B46 RID: 15174
		public TMP_Text numFighters;

		// Token: 0x04003B47 RID: 15175
		public TMP_Text boostCost;

		// Token: 0x04003B48 RID: 15176
		public TMP_Dropdown missileDropdown;

		// Token: 0x04003B49 RID: 15177
		public ScrollRect missileDropdownScrollrect;

		// Token: 0x04003B4A RID: 15178
		public Image copyLoadoutButton;

		// Token: 0x04003B4B RID: 15179
		public TooltipTrigger copyLoadoutButtonTip;

		// Token: 0x04003B4C RID: 15180
		public TooltipTrigger fighterReadoutTip;

		// Token: 0x04003B4D RID: 15181
		public TooltipTrigger missileTip;

		// Token: 0x04003B4E RID: 15182
		public Button plusButton;

		// Token: 0x04003B4F RID: 15183
		public Button minusButton;

		// Token: 0x04003B50 RID: 15184
		private Dictionary<int, TIShipWeaponTemplate> missileList;

		// Token: 0x04003B51 RID: 15185
		private TISpaceShipTemplate currentDesign;
	}
}
