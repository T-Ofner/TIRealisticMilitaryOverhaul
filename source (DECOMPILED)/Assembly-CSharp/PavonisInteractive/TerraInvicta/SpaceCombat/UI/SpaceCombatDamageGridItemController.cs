using System;
using System.Text;
using ModelShark;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta.SpaceCombat.UI
{
	// Token: 0x02000A00 RID: 2560
	public class SpaceCombatDamageGridItemController : MonoBehaviour
	{
		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x06006353 RID: 25427 RVA: 0x002E71FF File Offset: 0x002E53FF
		// (set) Token: 0x06006354 RID: 25428 RVA: 0x002E7207 File Offset: 0x002E5407
		[HideInInspector]
		public ShipSystem attachedSystem { get; private set; }

		// Token: 0x170010ED RID: 4333
		// (get) Token: 0x06006355 RID: 25429 RVA: 0x002E7210 File Offset: 0x002E5410
		// (set) Token: 0x06006356 RID: 25430 RVA: 0x002E7218 File Offset: 0x002E5418
		[HideInInspector]
		public ModuleDataEntry attachedModule { get; private set; }

		// Token: 0x06006357 RID: 25431 RVA: 0x002E7221 File Offset: 0x002E5421
		private string damageIconStr(float damagePct)
		{
			if (damagePct <= 0f)
			{
				return "ui_spacecombat/ICO_battle_comp_A";
			}
			if (damagePct >= 1f)
			{
				return "ui_spacecombat/ICO_battle_comp_C";
			}
			return "ui_spacecombat/ICO_battle_comp_B";
		}

		// Token: 0x06006358 RID: 25432 RVA: 0x002E7244 File Offset: 0x002E5444
		private string SetTooltip()
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = this.which;
			float num2;
			if (num == 1)
			{
				num2 = this.ship.GetSystemFunction(this.attachedSystem);
				stringBuilder.AppendLine(Loc.T(new StringBuilder("UI.SpaceCombat.").Append(this.attachedSystem.ToString()).ToString()));
				stringBuilder.AppendLine(num2.ToPercent(TIUtilities.DecimalPlaces_P((double)num2, 1, 0)));
				stringBuilder.AppendLine(Loc.T(new StringBuilder("UI.SpaceCombat.Description.").Append(this.attachedSystem.ToString()).ToString()));
				switch (this.attachedSystem)
				{
				case ShipSystem.NoseStructure:
				{
					stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.NoseArmorIntegrity"));
					float armorIntegrity = this.ship.armor[ArmorFacing.Nose].GetArmorIntegrity();
					stringBuilder.AppendLine(armorIntegrity.ToPercent(TIUtilities.DecimalPlaces_P((double)armorIntegrity, 7, 0)));
					stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.ArmorValue", new object[] { this.ship.armor[ArmorFacing.Nose].armorValue }));
					stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.Description.ArmorIntegrity"));
					break;
				}
				case ShipSystem.CentralStructure:
				{
					stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.PortArmorIntegrity"));
					float armorIntegrity2 = this.ship.armor[ArmorFacing.Left].GetArmorIntegrity();
					stringBuilder.AppendLine(armorIntegrity2.ToPercent(TIUtilities.DecimalPlaces_P((double)armorIntegrity2, 7, 0)));
					stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.ArmorValue", new object[] { this.ship.armor[ArmorFacing.Left].armorValue }));
					stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.StarboardArmorIntegrity"));
					float armorIntegrity3 = this.ship.armor[ArmorFacing.Right].GetArmorIntegrity();
					stringBuilder.AppendLine(armorIntegrity3.ToPercent(TIUtilities.DecimalPlaces_P((double)armorIntegrity3, 7, 0)));
					stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.ArmorValue", new object[] { this.ship.armor[ArmorFacing.Right].armorValue }));
					stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.Description.ArmorIntegrity"));
					break;
				}
				case ShipSystem.TailStructure:
				{
					stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.TailArmorIntegrity"));
					float armorIntegrity4 = this.ship.armor[ArmorFacing.Tail].GetArmorIntegrity();
					stringBuilder.AppendLine(armorIntegrity4.ToPercent(TIUtilities.DecimalPlaces_P((double)armorIntegrity4, 7, 0)));
					stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.ArmorValue", new object[] { this.ship.armor[ArmorFacing.Tail].armorValue }));
					stringBuilder.AppendLine(Loc.T("UI.SpaceCombat.Description.ArmorIntegrity"));
					break;
				}
				}
				return stringBuilder.ToString();
			}
			if (num != 2)
			{
				return string.Empty;
			}
			num2 = this.ship.GetPartFunction(this.attachedModule);
			stringBuilder.AppendLine(this.attachedModule.moduleTemplate.displayName);
			stringBuilder.Append(num2.ToPercent(TIUtilities.DecimalPlaces_P((double)num2, 1, 0)));
			if (!this.ship.FireControlActive() && this.attachedModule.weaponTemplate != null)
			{
				stringBuilder.Append(" (").Append(Loc.T("UI.SpaceCombat.FireControl")).Append(")");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06006359 RID: 25433 RVA: 0x002E75CA File Offset: 0x002E57CA
		public void PreInitialize(Vector2Int coordinates)
		{
			this.coordinates = coordinates;
		}

		// Token: 0x0600635A RID: 25434 RVA: 0x002E75D3 File Offset: 0x002E57D3
		public void Initialize()
		{
			this.Clear();
			if (this.recentDamageAnimatior != null)
			{
				GameControl.eventManager.AddListener<GameTimeSpeedChanged>(new EventManager.EventDelegate<GameTimeSpeedChanged>(this.OnGameTimeSpeedChanged), null, null, true, false);
			}
		}

		// Token: 0x0600635B RID: 25435 RVA: 0x002E7604 File Offset: 0x002E5804
		public void Clear()
		{
			this.damageIcon.enabled = false;
			this.damConIcon.enabled = false;
			this.damConDisabledIcon.enabled = false;
			this.damageDetailText.enabled = false;
			this.which = 0;
			if (this.recentDamageAnimatior != null)
			{
				this.recentDamageAnimatior.Play("Idle");
			}
			GameControl.eventManager.RemoveListener<GameTimeSpeedChanged>(new EventManager.EventDelegate<GameTimeSpeedChanged>(this.OnGameTimeSpeedChanged), null);
		}

		// Token: 0x0600635C RID: 25436 RVA: 0x002E7680 File Offset: 0x002E5880
		public void Initialize(TISpaceShipState ship, ShipSystem attachedSystem)
		{
			this.attachedSystem = attachedSystem;
			this.ship = ship;
			this.damageIcon.enabled = true;
			this.damConIcon.enabled = false;
			this.damConDisabledIcon.enabled = false;
			this.damageDetailText.enabled = true;
			this.damageDetailText.SetDelegate("BodyText", () => this.SetTooltip());
			this.which = 1;
			this.UpdateListItem();
			if (this.recentDamageAnimatior != null)
			{
				GameControl.eventManager.AddListener<GameTimeSpeedChanged>(new EventManager.EventDelegate<GameTimeSpeedChanged>(this.OnGameTimeSpeedChanged), null, null, true, false);
			}
		}

		// Token: 0x0600635D RID: 25437 RVA: 0x002E771C File Offset: 0x002E591C
		public void Initialize(TISpaceShipState ship, ModuleDataEntry attachedModule)
		{
			this.attachedModule = attachedModule;
			this.ship = ship;
			this.damageIcon.enabled = true;
			this.damConIcon.enabled = false;
			this.damageDetailText.enabled = true;
			this.damageDetailText.SetDelegate("BodyText", () => this.SetTooltip());
			this.which = 2;
			this.UpdateListItem();
			if (this.recentDamageAnimatior != null)
			{
				GameControl.eventManager.AddListener<GameTimeSpeedChanged>(new EventManager.EventDelegate<GameTimeSpeedChanged>(this.OnGameTimeSpeedChanged), null, null, true, false);
			}
		}

		// Token: 0x0600635E RID: 25438 RVA: 0x002E77AC File Offset: 0x002E59AC
		public void UpdateListItem()
		{
			int num = this.which;
			if (num == 1)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(this.damageIconStr(this.ship.GetSystemDamage(this.attachedSystem)), this.damageIcon);
				return;
			}
			if (num != 2)
			{
				return;
			}
			GameControl.assetLoader.LoadAssetForImageAssignment(this.damageIconStr(this.ship.GetPartDamage(this.attachedModule)), this.damageIcon);
		}

		// Token: 0x0600635F RID: 25439 RVA: 0x002E7818 File Offset: 0x002E5A18
		public void SetRepairStatus(bool value, bool isDamConSuspended)
		{
			this.damConIcon.enabled = value;
			if (value)
			{
				this.damConDisabledIcon.enabled = isDamConSuspended;
			}
		}

		// Token: 0x06006360 RID: 25440 RVA: 0x002E7835 File Offset: 0x002E5A35
		public void TookDamage(bool repaired)
		{
			if (repaired)
			{
				return;
			}
			if (this.recentDamageAnimatior != null)
			{
				this.recentDamageAnimatior.SetTrigger("Damaged");
			}
		}

		// Token: 0x06006361 RID: 25441 RVA: 0x002E785C File Offset: 0x002E5A5C
		private void OnGameTimeSpeedChanged(GameTimeSpeedChanged e)
		{
			if (TIGlobalValuesState.isSpaceCombatEnabled)
			{
				if (GameControl.spaceCombat.combatHUD.clockController.IsPaused)
				{
					this.recentDamageAnimatior.speed = 0f;
					return;
				}
				if (this.recentDamageAnimatior.speed == 0f)
				{
					this.recentDamageAnimatior.speed = 1f;
				}
			}
		}

		// Token: 0x06006362 RID: 25442 RVA: 0x002E78B9 File Offset: 0x002E5AB9
		private void OnDestroy()
		{
			GameControl.eventManager.RemoveListener<GameTimeSpeedChanged>(new EventManager.EventDelegate<GameTimeSpeedChanged>(this.OnGameTimeSpeedChanged), null);
		}

		// Token: 0x04004607 RID: 17927
		public Image damageIcon;

		// Token: 0x04004608 RID: 17928
		public Image damConIcon;

		// Token: 0x04004609 RID: 17929
		public Image damConDisabledIcon;

		// Token: 0x0400460A RID: 17930
		public TooltipTrigger damageDetailText;

		// Token: 0x0400460B RID: 17931
		public TMP_Text overlayText;

		// Token: 0x0400460C RID: 17932
		public Animator recentDamageAnimatior;

		// Token: 0x0400460D RID: 17933
		private TISpaceShipState ship;

		// Token: 0x04004610 RID: 17936
		private int which;

		// Token: 0x04004611 RID: 17937
		public Vector2Int coordinates;
	}
}
