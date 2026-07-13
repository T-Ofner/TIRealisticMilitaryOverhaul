using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FullSerializer;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200079A RID: 1946
	public class TIHabModuleState : TIGameState, CombatWeaponCarrierState, CombatTargetableState
	{
		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06003E72 RID: 15986 RVA: 0x001929EB File Offset: 0x00190BEB
		// (set) Token: 0x06003E73 RID: 15987 RVA: 0x001929F3 File Offset: 0x00190BF3
		public bool constructionCompleted { get; private set; }

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06003E74 RID: 15988 RVA: 0x001929FC File Offset: 0x00190BFC
		// (set) Token: 0x06003E75 RID: 15989 RVA: 0x00192A04 File Offset: 0x00190C04
		public DateTime completionDate { get; private set; }

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06003E76 RID: 15990 RVA: 0x00192A0D File Offset: 0x00190C0D
		// (set) Token: 0x06003E77 RID: 15991 RVA: 0x00192A15 File Offset: 0x00190C15
		public bool decommissioning { get; private set; }

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06003E78 RID: 15992 RVA: 0x00192A1E File Offset: 0x00190C1E
		// (set) Token: 0x06003E79 RID: 15993 RVA: 0x00192A26 File Offset: 0x00190C26
		public DateTime decommissionDate { get; private set; }

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x06003E7A RID: 15994 RVA: 0x00192A2F File Offset: 0x00190C2F
		// (set) Token: 0x06003E7B RID: 15995 RVA: 0x00192A37 File Offset: 0x00190C37
		public bool powered { get; private set; }

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06003E7C RID: 15996 RVA: 0x00192A40 File Offset: 0x00190C40
		// (set) Token: 0x06003E7D RID: 15997 RVA: 0x00192A48 File Offset: 0x00190C48
		public int slot { get; private set; }

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06003E7E RID: 15998 RVA: 0x00192A51 File Offset: 0x00190C51
		// (set) Token: 0x06003E7F RID: 15999 RVA: 0x00192A59 File Offset: 0x00190C59
		public TISectorState sector { get; private set; }

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06003E80 RID: 16000 RVA: 0x00192A62 File Offset: 0x00190C62
		// (set) Token: 0x06003E81 RID: 16001 RVA: 0x00192A6A File Offset: 0x00190C6A
		public bool destroyed { get; private set; }

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06003E82 RID: 16002 RVA: 0x00192A73 File Offset: 0x00190C73
		public bool isCombatModule
		{
			get
			{
				TIHabModuleTemplate moduleTemplate = this.moduleTemplate;
				return moduleTemplate != null && moduleTemplate.spaceCombatModule;
			}
		}

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06003E83 RID: 16003 RVA: 0x00192A86 File Offset: 0x00190C86
		// (set) Token: 0x06003E84 RID: 16004 RVA: 0x00192A8E File Offset: 0x00190C8E
		public string defenseWeaponTemplateName { get; private set; }

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06003E85 RID: 16005 RVA: 0x00192A97 File Offset: 0x00190C97
		// (set) Token: 0x06003E86 RID: 16006 RVA: 0x00192A9F File Offset: 0x00190C9F
		public string defenseWeaponTemplateName_gun { get; private set; }

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06003E87 RID: 16007 RVA: 0x00192AA8 File Offset: 0x00190CA8
		// (set) Token: 0x06003E88 RID: 16008 RVA: 0x00192AB0 File Offset: 0x00190CB0
		public string defenseWeaponTemplateName_plasma { get; private set; }

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06003E89 RID: 16009 RVA: 0x00192AB9 File Offset: 0x00190CB9
		// (set) Token: 0x06003E8A RID: 16010 RVA: 0x00192AC1 File Offset: 0x00190CC1
		public float _spaceCombatValue { get; private set; }

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06003E8B RID: 16011 RVA: 0x00192ACA File Offset: 0x00190CCA
		// (set) Token: 0x06003E8C RID: 16012 RVA: 0x00192AD2 File Offset: 0x00190CD2
		public string priorModuleTemplateName { get; private set; }

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06003E8D RID: 16013 RVA: 0x00192ADB File Offset: 0x00190CDB
		// (set) Token: 0x06003E8E RID: 16014 RVA: 0x00192AE3 File Offset: 0x00190CE3
		public bool priorModuleCompleted { get; private set; }

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06003E8F RID: 16015 RVA: 0x00192AEC File Offset: 0x00190CEC
		// (set) Token: 0x06003E90 RID: 16016 RVA: 0x00192AF4 File Offset: 0x00190CF4
		public TIDateTime priorModuleCompletionDate { get; private set; }

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06003E91 RID: 16017 RVA: 0x00192AFD File Offset: 0x00190CFD
		// (set) Token: 0x06003E92 RID: 16018 RVA: 0x00192B05 File Offset: 0x00190D05
		public TIDateTime abilityCooldownEnds { get; private set; }

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06003E93 RID: 16019 RVA: 0x00192B0E File Offset: 0x00190D0E
		// (set) Token: 0x06003E94 RID: 16020 RVA: 0x00192B16 File Offset: 0x00190D16
		[fsIgnore]
		public TIHabModuleTemplate moduleTemplate { get; private set; }

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06003E95 RID: 16021 RVA: 0x00192B1F File Offset: 0x00190D1F
		// (set) Token: 0x06003E96 RID: 16022 RVA: 0x00192B27 File Offset: 0x00190D27
		[fsIgnore]
		public TIShipWeaponTemplate defenseWeapon { get; private set; }

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06003E97 RID: 16023 RVA: 0x00192B30 File Offset: 0x00190D30
		// (set) Token: 0x06003E98 RID: 16024 RVA: 0x00192B38 File Offset: 0x00190D38
		[fsIgnore]
		public TIShipWeaponTemplate defenseWeapon_gun { get; private set; }

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06003E99 RID: 16025 RVA: 0x00192B41 File Offset: 0x00190D41
		// (set) Token: 0x06003E9A RID: 16026 RVA: 0x00192B49 File Offset: 0x00190D49
		[fsIgnore]
		public TIShipWeaponTemplate defenseWeapon_plasma { get; private set; }

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06003E9B RID: 16027 RVA: 0x00192B52 File Offset: 0x00190D52
		public bool empty
		{
			get
			{
				return this.templateName == null || this.templateName == string.Empty;
			}
		}

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06003E9C RID: 16028 RVA: 0x00192B6E File Offset: 0x00190D6E
		public bool underConstruction
		{
			get
			{
				return !this.empty && !this.constructionCompleted;
			}
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06003E9D RID: 16029 RVA: 0x00192B83 File Offset: 0x00190D83
		public bool hasModule
		{
			get
			{
				return !this.empty;
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06003E9E RID: 16030 RVA: 0x00192B8E File Offset: 0x00190D8E
		public bool completed
		{
			get
			{
				return !this.empty && this.constructionCompleted;
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06003E9F RID: 16031 RVA: 0x00192BA0 File Offset: 0x00190DA0
		public bool okay
		{
			get
			{
				return !this.empty && !this.destroyed && !this.decommissioning;
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06003EA0 RID: 16032 RVA: 0x00192BBD File Offset: 0x00190DBD
		public bool functional
		{
			get
			{
				return this.completed && !this.destroyed && !this.decommissioning;
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06003EA1 RID: 16033 RVA: 0x00192BDA File Offset: 0x00190DDA
		public bool active
		{
			get
			{
				return this.functional && this.powered;
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06003EA2 RID: 16034 RVA: 0x00192BEC File Offset: 0x00190DEC
		public bool present
		{
			get
			{
				return !this.empty && !this.destroyed;
			}
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06003EA3 RID: 16035 RVA: 0x00192C01 File Offset: 0x00190E01
		public bool mineLocation
		{
			get
			{
				return this.hab.IsBase && this.sectorNum == 0 && this.slot == 1;
			}
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06003EA4 RID: 16036 RVA: 0x00192C23 File Offset: 0x00190E23
		public int sectorNum
		{
			get
			{
				return this.sector.sectorNum;
			}
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06003EA5 RID: 16037 RVA: 0x00192C30 File Offset: 0x00190E30
		public int tier
		{
			get
			{
				return this.moduleTemplate.tier;
			}
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06003EA6 RID: 16038 RVA: 0x00192C3D File Offset: 0x00190E3D
		public TIHabState hab
		{
			get
			{
				TISectorState sector = this.sector;
				if (sector == null)
				{
					return null;
				}
				return sector.hab;
			}
		}

		// Token: 0x06003EA7 RID: 16039 RVA: 0x00192C50 File Offset: 0x00190E50
		public bool IsAlien()
		{
			return this.ref_faction.IsAlienFaction;
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06003EA8 RID: 16040 RVA: 0x00192C5D File Offset: 0x00190E5D
		public override bool isHabModuleState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003EA9 RID: 16041 RVA: 0x00192C60 File Offset: 0x00190E60
		public bool isShip()
		{
			return false;
		}

		// Token: 0x06003EAA RID: 16042 RVA: 0x00192C63 File Offset: 0x00190E63
		public bool isHabModule()
		{
			return true;
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06003EAB RID: 16043 RVA: 0x00192C66 File Offset: 0x00190E66
		public override TIFactionState ref_faction
		{
			get
			{
				TISectorState sector = this.sector;
				if (sector == null)
				{
					return null;
				}
				return sector.ref_faction;
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06003EAC RID: 16044 RVA: 0x00192C79 File Offset: 0x00190E79
		public override TIHabState ref_hab
		{
			get
			{
				TISectorState sector = this.sector;
				if (sector == null)
				{
					return null;
				}
				return sector.hab;
			}
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06003EAD RID: 16045 RVA: 0x00192C8C File Offset: 0x00190E8C
		public override TIHabSiteState ref_habSite
		{
			get
			{
				TISectorState sector = this.sector;
				if (sector == null)
				{
					return null;
				}
				return sector.ref_habSite;
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06003EAE RID: 16046 RVA: 0x00192C9F File Offset: 0x00190E9F
		public override TIOrbitState ref_orbit
		{
			get
			{
				TISectorState sector = this.sector;
				if (sector == null)
				{
					return null;
				}
				return sector.ref_orbit;
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06003EAF RID: 16047 RVA: 0x00192CB2 File Offset: 0x00190EB2
		public override TINaturalSpaceObjectState ref_naturalSpaceObject
		{
			get
			{
				TISectorState sector = this.sector;
				if (sector == null)
				{
					return null;
				}
				return sector.ref_naturalSpaceObject;
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06003EB0 RID: 16048 RVA: 0x00192CC5 File Offset: 0x00190EC5
		public override TISpaceBodyState ref_spaceBody
		{
			get
			{
				TISectorState sector = this.sector;
				if (sector == null)
				{
					return null;
				}
				return sector.ref_spaceBody;
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06003EB1 RID: 16049 RVA: 0x00192CD8 File Offset: 0x00190ED8
		public override TISpaceObjectState ref_spaceObject
		{
			get
			{
				TISectorState sector = this.sector;
				if (sector == null)
				{
					return null;
				}
				return sector.ref_spaceObject;
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06003EB2 RID: 16050 RVA: 0x00192CEB File Offset: 0x00190EEB
		public override TISpaceAssetState ref_spaceAsset
		{
			get
			{
				TISectorState sector = this.sector;
				if (sector == null)
				{
					return null;
				}
				return sector.ref_spaceAsset;
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06003EB3 RID: 16051 RVA: 0x00192CFE File Offset: 0x00190EFE
		public override TIHabModuleState ref_habModule
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06003EB4 RID: 16052 RVA: 0x00192D01 File Offset: 0x00190F01
		public override bool hasMapObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06003EB5 RID: 16053 RVA: 0x00192D04 File Offset: 0x00190F04
		public override bool inSpace
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003EB6 RID: 16054 RVA: 0x00192D07 File Offset: 0x00190F07
		public TISpaceShipState ref_shipCarrier()
		{
			return null;
		}

		// Token: 0x06003EB7 RID: 16055 RVA: 0x00192D0A File Offset: 0x00190F0A
		public TIHabModuleState ref_habModuleCarrier()
		{
			return this;
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06003EB8 RID: 16056 RVA: 0x00192D0D File Offset: 0x00190F0D
		public int crew
		{
			get
			{
				if (this.moduleTemplate == null || this.destroyed)
				{
					return 0;
				}
				return this.moduleTemplate.crew;
			}
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06003EB9 RID: 16057 RVA: 0x00192D2C File Offset: 0x00190F2C
		public HabModuleController HabModuleController
		{
			get
			{
				return this.hab.controller.GetComponentInChildren<HabModelController>(true).GetModuleControllers().FirstOrDefault<HabModuleController>((HabModuleController x) => x.habModule == this);
			}
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06003EBA RID: 16058 RVA: 0x00192D55 File Offset: 0x00190F55
		public TIHabModuleTemplate priorModuleTemplate
		{
			get
			{
				return TemplateManager.Find<TIHabModuleTemplate>(this.priorModuleTemplateName, false);
			}
		}

		// Token: 0x06003EBB RID: 16059 RVA: 0x00192D64 File Offset: 0x00190F64
		public bool CanUpgrade(TIFactionState faction)
		{
			if (this.constructionCompleted && !this.decommissioning)
			{
				TIHabModuleTemplate tihabModuleTemplate = this.moduleTemplate.UpgradeModuleTemplate(faction, true);
				return tihabModuleTemplate != null && this.hab.IsModuleAllowedForThisHab(faction, tihabModuleTemplate, false) && this.sector.ValidModuleForSlot(tihabModuleTemplate, this.slot);
			}
			return false;
		}

		// Token: 0x06003EBC RID: 16060 RVA: 0x00192DB8 File Offset: 0x00190FB8
		public int AtrocitiesToDestroy()
		{
			if (this.functional)
			{
				if (this.moduleTemplate.specialRules.Contains(HabModuleSpecialRule.AtrocityToKill))
				{
					return 1;
				}
				if (this.moduleTemplate.specialRules.Contains(HabModuleSpecialRule.AtrocityToKill_Populous) && this.ref_naturalSpaceObject.Populous())
				{
					return 1;
				}
			}
			return 0;
		}

		// Token: 0x06003EBD RID: 16061 RVA: 0x00192E07 File Offset: 0x00191007
		public int AtrocitiesToLose()
		{
			if (this.functional && this.moduleTemplate.specialRules.Contains(HabModuleSpecialRule.AtrocityToLose))
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06003EBE RID: 16062 RVA: 0x00192E28 File Offset: 0x00191028
		public void InitializeEmpty(TISectorState sector, int slot)
		{
			this.sector = sector;
			this.slot = slot;
			this.constructionCompleted = false;
			this.decommissioning = false;
			this.powered = false;
			this.destroyed = false;
			this.priorModuleTemplateName = string.Empty;
			this.priorModuleCompleted = false;
			this.templateName = string.Empty;
			this.moduleTemplate = null;
			this._priorModuleTemplate = null;
		}

		// Token: 0x06003EBF RID: 16063 RVA: 0x00192E8A File Offset: 0x0019108A
		public override void PostGlobalGameStateCreateInit_2()
		{
			if (this.moduleTemplate == null && this.templateName != string.Empty)
			{
				this.moduleTemplate = TemplateManager.Find<TIHabModuleTemplate>(this.templateName, false);
			}
		}

		// Token: 0x06003EC0 RID: 16064 RVA: 0x00192EB8 File Offset: 0x001910B8
		public override void PostInitializationInit_4()
		{
			if (this.sector == null || this.sector.deleted || this.hab == null || this.hab.deleted)
			{
				base.ArchiveState(true);
				return;
			}
			if (this.isCombatModule)
			{
				this.SetSpaceCombatWeapons(this.ref_faction);
				if (this.hab.underBombardment)
				{
					this.InitializeForBombardment();
					return;
				}
			}
			else
			{
				this._spaceCombatValue = 0f;
			}
		}

		// Token: 0x06003EC1 RID: 16065 RVA: 0x00192F36 File Offset: 0x00191136
		public bool IsModuleValidForSlot(TIHabModuleTemplate moduleTemplate)
		{
			return this.sector.ValidModuleForSlot(moduleTemplate, this.slot);
		}

		// Token: 0x06003EC2 RID: 16066 RVA: 0x00192F4C File Offset: 0x0019114C
		private void SetModuleTemplate(string newModuleTemplateName)
		{
			if (!string.IsNullOrEmpty(this.templateName) && this.templateName != newModuleTemplateName)
			{
				this.priorModuleTemplateName = this.templateName;
				this._priorModuleTemplate = this.moduleTemplate;
				this.priorModuleCompleted = this.completed;
				this.priorModuleCompletionDate = new TIDateTime(this.completionDate);
			}
			this.templateName = newModuleTemplateName;
			this.moduleTemplate = TemplateManager.Find<TIHabModuleTemplate>(newModuleTemplateName, false);
			if (this.moduleTemplate == null)
			{
				Log.Error("Missing template for moduleName " + this.templateName, Array.Empty<object>());
			}
			this.displayName = this.moduleTemplate.displayName;
		}

		// Token: 0x06003EC3 RID: 16067 RVA: 0x00192FF0 File Offset: 0x001911F0
		public void SetCompletedModule(string moduleTemplateName, bool startup = false)
		{
			this.SetModuleTemplate(moduleTemplateName);
			this.completionDate = World.Active.GetExistingManager<GameTimeManager>().Now;
			this.CompleteConstruction(startup);
			this.destroyed = false;
			this.destroyedTime = null;
		}

		// Token: 0x06003EC4 RID: 16068 RVA: 0x00193024 File Offset: 0x00191224
		public void InitiateConstructModule(string moduleTemplateName, TIResourcesCost cost, double selectedCompletionTime_Days)
		{
			this._spaceCombatValue = 0f;
			this.destroyed = false;
			this.SetModuleTemplate(moduleTemplateName);
			this.constructionCompleted = false;
			this.decommissioning = false;
			this.hab.SetModulesDirty();
			this.SetPowerStatus(false, false);
			if (cost != null)
			{
				this.buildCost = new TIResourcesCost(cost);
			}
			this.baseBuildDuration_days = this.moduleTemplate.buildTime_Days * TIGlobalValuesState.GetHabModuleConstructionTimeSettingsModifier(this.hab.faction) * ((this.moduleTemplate.UpgradesFrom == this.priorModuleTemplate) ? 0.6666667f : 1f);
			this.appliedBuildConstructionBonus = this.hab.GetModuleConstructionTimeModifier(false, null);
			DateTime dateTime = World.Active.GetExistingManager<GameTimeManager>().Now;
			this.completionDate = dateTime.AddDays((selectedCompletionTime_Days >= 0.0) ? selectedCompletionTime_Days : ((double)(this.moduleTemplate.buildTime_Days * TIGlobalValuesState.GetHabModuleConstructionTimeSettingsModifier(this.hab.faction))));
			dateTime = this.completionDate;
			this.startBuildDate = dateTime.AddDays((double)(-(double)this.baseBuildDuration_days * this.appliedBuildConstructionBonus));
		}

		// Token: 0x06003EC5 RID: 16069 RVA: 0x0019313B File Offset: 0x0019133B
		public bool InTransit()
		{
			return this.underConstruction && new TIDateTime(this.startBuildDate) > TITimeState.Now();
		}

		// Token: 0x06003EC6 RID: 16070 RVA: 0x0019315C File Offset: 0x0019135C
		public float PercentBuilt()
		{
			if (!this.underConstruction)
			{
				return 1f;
			}
			if (new TIDateTime(this.startBuildDate) > TITimeState.Now())
			{
				return 0f;
			}
			double totalDays = (this.completionDate - this.startBuildDate).TotalDays;
			return (float)(this.completionDate - TITimeState.SystemNow()).TotalDays / (float)totalDays;
		}

		// Token: 0x06003EC7 RID: 16071 RVA: 0x001931CC File Offset: 0x001913CC
		public void CompleteConstruction(bool startup = false)
		{
			this.constructionCompleted = true;
			TIHabModuleTemplate moduleTemplate = this.moduleTemplate;
			if (moduleTemplate != null && moduleTemplate.coreModule)
			{
				this.hab.anyCoreCompleted = true;
				if (!this.hab.createdFromTemplate)
				{
					TIGlobalValuesState.GlobalValues.CheckGlobalMilestoneOnHabFounding(this.hab, false);
				}
			}
			TIHabModuleTemplate moduleTemplate2 = this.moduleTemplate;
			if (moduleTemplate2 != null && moduleTemplate2.allowsShipConstruction)
			{
				this.sector.faction.AddShipyardToFaction(this, startup);
				if (!startup && this.sector.faction.shipConstructionModules.Count == 1)
				{
					TIFactionState faction = this.sector.faction;
					IEnumerable<TIShipHullTemplate> allowedShipHulls = this.sector.faction.allowedShipHulls;
					faction.updateShipDesignsFlag = allowedShipHulls != null && allowedShipHulls.Count<TIShipHullTemplate>() > 0;
				}
			}
			TIHabModuleTemplate moduleTemplate3 = this.moduleTemplate;
			TIProjectTemplate tiprojectTemplate = ((moduleTemplate3 != null) ? moduleTemplate3.GetProjectUnlocked() : null);
			if (tiprojectTemplate != null && !this.sector.faction.completedProjects.Contains(tiprojectTemplate))
			{
				this.ref_faction.AddAvailableProject(tiprojectTemplate, null);
			}
			if (this.isCombatModule && !startup)
			{
				this.SetSpaceCombatWeapons(this.ref_faction);
			}
			this.hab.SetModulesDirty();
		}

		// Token: 0x06003EC8 RID: 16072 RVA: 0x001932EC File Offset: 0x001914EC
		public void ChangeFutureCompletionDate(float days)
		{
			if (this.completionDate > TITimeState.SystemNow())
			{
				this.completionDate = this.completionDate.AddDays((double)days);
			}
		}

		// Token: 0x06003EC9 RID: 16073 RVA: 0x00193321 File Offset: 0x00191521
		public bool PowerProvider()
		{
			return this.ModulePower() > 0;
		}

		// Token: 0x06003ECA RID: 16074 RVA: 0x0019332C File Offset: 0x0019152C
		public bool PowerConsumer()
		{
			return this.ModulePower() < 0;
		}

		// Token: 0x06003ECB RID: 16075 RVA: 0x00193337 File Offset: 0x00191537
		public int PowerConsumed()
		{
			return this.ModulePower() * -1;
		}

		// Token: 0x06003ECC RID: 16076 RVA: 0x00193344 File Offset: 0x00191544
		public void SetSpaceCombatWeapons(TIFactionState faction)
		{
			this.defenseWeaponTemplateName = faction.GetBestHabWeapon(this.hab.IsBase, this.tier, WeaponClass.Laser, this.hab.ref_spaceBody, null);
			this.defenseWeapon = TemplateManager.Find<TIShipWeaponTemplate>(this.defenseWeaponTemplateName, true);
			this.defenseWeaponTemplateName_gun = faction.GetBestHabWeapon(this.hab.IsBase, this.tier, WeaponClass.Magnetic, this.hab.ref_spaceBody, null);
			this.defenseWeapon_gun = TemplateManager.Find<TIShipWeaponTemplate>(this.defenseWeaponTemplateName_gun, true);
			if (this.moduleTemplate.weaponMounts >= 4)
			{
				this.defenseWeaponTemplateName_plasma = faction.GetBestHabWeapon(this.hab.IsBase, this.tier, WeaponClass.Plasma, this.hab.ref_spaceBody, null);
				this.defenseWeapon_plasma = TemplateManager.Find<TIShipWeaponTemplate>(this.defenseWeaponTemplateName_plasma, true);
			}
			if (this.moduleTemplate != null)
			{
				this._spaceCombatValue = this.moduleTemplate.SpaceCombatValue(faction, this.hab, true);
				return;
			}
			this._spaceCombatValue = 0f;
		}

		// Token: 0x06003ECD RID: 16077 RVA: 0x00193440 File Offset: 0x00191640
		public float GetSpaceCombatRange()
		{
			if (this.isCombatModule && this.ref_faction != null)
			{
				return this.moduleTemplate.NotionalWeaponsList(this.hab.faction, this.hab.IsBase, this.hab.ref_spaceBody, true).Max<TIShipWeaponTemplate>((TIShipWeaponTemplate x) => x.targetingRange_km);
			}
			return 0f;
		}

		// Token: 0x06003ECE RID: 16078 RVA: 0x001934BA File Offset: 0x001916BA
		public float SpaceCombatValue()
		{
			return this._spaceCombatValue;
		}

		// Token: 0x06003ECF RID: 16079 RVA: 0x001934C2 File Offset: 0x001916C2
		public float GetCrossSectionalArea_m2(float angle = -3.4028235E+38f)
		{
			return this.moduleTemplate.GetCrossSectionalArea_m2(angle);
		}

		// Token: 0x06003ED0 RID: 16080 RVA: 0x001934D0 File Offset: 0x001916D0
		public string GetCombatSummary()
		{
			StringBuilder stringBuilder = new StringBuilder(this.hab.displayName).AppendLine();
			stringBuilder.AppendLine(this.displayName);
			stringBuilder.AppendLine();
			if (this.isCombatModule && this.ref_faction != null)
			{
				foreach (TIShipWeaponTemplate tishipWeaponTemplate in this.moduleTemplate.NotionalWeaponsList(this.hab.faction, this.hab.IsBase, this.hab.ref_spaceBody, true))
				{
					stringBuilder.AppendLine(tishipWeaponTemplate.displayName);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003ED1 RID: 16081 RVA: 0x00193598 File Offset: 0x00191798
		public static string FullSummary(TIHabModuleState habModule, bool includeExtended)
		{
			if (!TIGameState.Valid(habModule) || habModule.moduleTemplate == null || habModule.ref_faction == null)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(habModule.moduleTemplate.displayName);
			if (!habModule.IsAlien())
			{
				if (habModule.decommissioning)
				{
					stringBuilder.AppendLine(Loc.T("UI.Habs.Decommissioning", new object[] { new TIDateTime(habModule.decommissionDate).ToCustomDateString() }));
				}
				else
				{
					if (habModule.underConstruction)
					{
						stringBuilder.Append(TemplateManager.global.underConstructionInlineSpritePath).AppendLine(Loc.T("UI.Habs.CompletionDate", new object[] { new TIDateTime(habModule.completionDate).ToCustomDateString() }));
					}
					if (habModule.isCombatModule && habModule.ref_faction != null)
					{
						foreach (TIShipWeaponTemplate tishipWeaponTemplate in habModule.moduleTemplate.NotionalWeaponsList(habModule.GetFaction(), habModule.hab.IsBase, habModule.ref_spaceBody, true))
						{
							stringBuilder.AppendLine(tishipWeaponTemplate.displayName);
						}
					}
					stringBuilder.AppendLine(habModule.moduleTemplate.benefitsAndCostsDescription(habModule.GetFaction(), habModule.hab, false));
					if (includeExtended)
					{
						stringBuilder.AppendLine(habModule.moduleTemplate.extendedDescription);
					}
					else
					{
						stringBuilder.AppendLine(habModule.moduleTemplate.description);
					}
					if (habModule.moduleTemplate.allowsShipConstruction && habModule.GetFaction().nShipyardQueues.ContainsKey(habModule))
					{
						stringBuilder.AppendLine().AppendLine(Loc.T("UI.Habs.ShipyardStatus", new object[] { habModule.GetFaction().nShipyardQueues[habModule].Count.ToString("N0") }));
					}
					if (habModule.moduleTemplate.IsSolarPower && habModule.hab.IsBase && TIHabModuleState.SolarMirrorBonus(habModule.hab, habModule.hab.faction, habModule.tier) > 0)
					{
						stringBuilder.AppendLine(Loc.T("UI.Intel.SolarMirrorBonus_SingleModule", new object[] { TIHabModuleState.SolarMirrorBonus(habModule.hab, habModule.hab.faction, habModule.tier) }));
					}
					if (habModule.destroyed && habModule.priorModuleTemplate != null && !habModule.priorModuleTemplate.destroyed)
					{
						stringBuilder.AppendLine(Loc.T("UI.Habs.PriorModule", new object[] { habModule.priorModuleTemplate.displayName }));
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06003ED2 RID: 16082 RVA: 0x0019384C File Offset: 0x00191A4C
		public string pointDefenseWeaponTemplateName
		{
			get
			{
				if (!this.hab.IsAlien())
				{
					return this.ref_faction.GetBestPointDefenseWeaponTemplateName();
				}
				return "AlienPointDefenseLaserTurret";
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06003ED3 RID: 16083 RVA: 0x0019386C File Offset: 0x00191A6C
		public TIShipWeaponTemplate defenseWeaponTemplate
		{
			get
			{
				return TemplateManager.Find<TIShipWeaponTemplate>(this.defenseWeaponTemplateName, true);
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06003ED4 RID: 16084 RVA: 0x0019387A File Offset: 0x00191A7A
		public TIShipWeaponTemplate defenseWeaponTemplate_gun
		{
			get
			{
				return TemplateManager.Find<TIShipWeaponTemplate>(this.defenseWeaponTemplateName_gun, true);
			}
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06003ED5 RID: 16085 RVA: 0x00193888 File Offset: 0x00191A88
		public TIShipWeaponTemplate defenseWeaponTemplate_plasma
		{
			get
			{
				return TemplateManager.Find<TIShipWeaponTemplate>(this.defenseWeaponTemplateName_plasma, true);
			}
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06003ED6 RID: 16086 RVA: 0x00193896 File Offset: 0x00191A96
		public TIShipWeaponTemplate PointDefenseWeaponTemplate
		{
			get
			{
				return TemplateManager.Find<TIShipWeaponTemplate>(this.pointDefenseWeaponTemplateName, true);
			}
		}

		// Token: 0x06003ED7 RID: 16087 RVA: 0x001938A4 File Offset: 0x00191AA4
		public float TargetingBonus(TIShipWeaponTemplate weapon, TIHabState alliedHab)
		{
			if (!this.active)
			{
				return 0f;
			}
			return this.moduleTemplate.TargetingBonus(this.ref_faction, alliedHab);
		}

		// Token: 0x06003ED8 RID: 16088 RVA: 0x001938C8 File Offset: 0x00191AC8
		public float ECMValue(TIFactionState attacker)
		{
			if (!this.active)
			{
				return 0f;
			}
			float specialRuleValue = this.moduleTemplate.GetSpecialRuleValue(HabModuleSpecialRule.FleetECM);
			return TIEffectsState.SumEffectsModifiers(Context.GlobalECMBonus, this.ref_faction, specialRuleValue, null);
		}

		// Token: 0x06003ED9 RID: 16089 RVA: 0x00193905 File Offset: 0x00191B05
		public float ECMValue(TIFactionState attacker, TIHabState alliedHab)
		{
			if (!this.active)
			{
				return 0f;
			}
			return this.moduleTemplate.ECMValue(this.ref_faction, alliedHab);
		}

		// Token: 0x06003EDA RID: 16090 RVA: 0x00193927 File Offset: 0x00191B27
		public float FleetTargetingBonus()
		{
			return this.moduleTemplate.GetSpecialRuleValue(HabModuleSpecialRule.FleetTargeting);
		}

		// Token: 0x06003EDB RID: 16091 RVA: 0x00193936 File Offset: 0x00191B36
		public float FleetECMBonus()
		{
			return this.moduleTemplate.GetSpecialRuleValue(HabModuleSpecialRule.FleetECM);
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x06003EDC RID: 16092 RVA: 0x00193948 File Offset: 0x00191B48
		public TIShipArmorTemplate armorTemplate
		{
			get
			{
				TIFactionState faction = this.GetFaction();
				bool flag;
				if (this.GetFaction().IsAlienFaction)
				{
					TIGameState ref_naturalSpaceObject = this.hab.ref_naturalSpaceObject;
					TIHabState primaryHab = this.GetFaction().primaryHab;
					flag = ref_naturalSpaceObject == ((primaryHab != null) ? primaryHab.ref_naturalSpaceObject : null);
				}
				else
				{
					flag = false;
				}
				return faction.GetBestArmor(flag);
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x06003EDD RID: 16093 RVA: 0x00193997 File Offset: 0x00191B97
		public float StationModuleArmorPoints
		{
			get
			{
				return this.moduleTemplate.StationModuleArmorPoints;
			}
		}

		// Token: 0x06003EDE RID: 16094 RVA: 0x001939A4 File Offset: 0x00191BA4
		public float AntiBombardmentArmor(bool fullCalculation)
		{
			TIHabModuleTemplate tihabModuleTemplate = null;
			if (this.completed || this.underConstruction)
			{
				tihabModuleTemplate = this.moduleTemplate;
			}
			if (tihabModuleTemplate == null)
			{
				return 0f;
			}
			float num = (float)(2 * tihabModuleTemplate.tier) / this.armorTemplate.mass_damagePoint_kg;
			if (tihabModuleTemplate.spaceCombatModule || tihabModuleTemplate.SpecialRules.Contains(HabModuleSpecialRule.DropTroops))
			{
				num *= ((fullCalculation && this.powered) ? 4f : 2f);
			}
			else if (tihabModuleTemplate.coreModule || this.PowerProvider())
			{
				num *= 2f;
			}
			if (fullCalculation && this.underConstruction)
			{
				float num2 = this.PercentBuilt();
				num *= num2 * num2;
			}
			return num;
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06003EDF RID: 16095 RVA: 0x00193A4C File Offset: 0x00191C4C
		// (set) Token: 0x06003EE0 RID: 16096 RVA: 0x00193A54 File Offset: 0x00191C54
		public float armorChipped { get; private set; }

		// Token: 0x06003EE1 RID: 16097 RVA: 0x00193A5D File Offset: 0x00191C5D
		public void ChipBombardmentArmor(float chipDamage)
		{
			this.armorChipped += chipDamage;
			this.armorChipped = Mathf.Clamp01(this.armorChipped);
		}

		// Token: 0x06003EE2 RID: 16098 RVA: 0x00193A7E File Offset: 0x00191C7E
		public void ResetBombadardmentArmor()
		{
			this.armorChipped = 0f;
		}

		// Token: 0x06003EE3 RID: 16099 RVA: 0x00193A8B File Offset: 0x00191C8B
		public bool CanPower()
		{
			return !this.decommissioning && !this.destroyed && this.MeetsPopulationRequirements() && (this.PowerProvider() || this.hab.NetPower(false, false) >= this.PowerConsumed());
		}

		// Token: 0x06003EE4 RID: 16100 RVA: 0x00193ACC File Offset: 0x00191CCC
		public bool CanDepower()
		{
			int num = this.ModulePower();
			if (this.PowerProvider())
			{
				return this.hab.NetPower(false, false) >= num;
			}
			if (this.moduleTemplate.allowsShipConstruction && this.completed)
			{
				if (this.ref_faction.GetShipyardQueue(this).Count <= 0)
				{
					if (!this.hab.dockedFleets.Any<TISpaceFleetState>((TISpaceFleetState x) => x.IsRepairing()))
					{
						goto IL_007F;
					}
				}
				return false;
			}
			IL_007F:
			if (this.moduleTemplate.allowsResupply && this.completed)
			{
				if (this.hab.dockedFleets.Any<TISpaceFleetState>((TISpaceFleetState x) => x.IsResupplying()))
				{
					return false;
				}
			}
			if (this.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.PowerFirst))
			{
				return this.hab.UnpoweredModules().None<TIHabModuleState>((TIHabModuleState x) => x.PowerProvider()) && this.hab.NetPower(false, false) < 0;
			}
			return true;
		}

		// Token: 0x06003EE5 RID: 16101 RVA: 0x00193BFC File Offset: 0x00191DFC
		public bool MeetsPopulationRequirements()
		{
			return (!this.moduleTemplate.specialRules.Contains(HabModuleSpecialRule.Requires_Colonized_Body) || this.hab.location.ref_naturalSpaceObject.Colonized()) && (!this.moduleTemplate.specialRules.Contains(HabModuleSpecialRule.Requires_Inhabited_Body) || this.hab.location.ref_naturalSpaceObject.Populous());
		}

		// Token: 0x06003EE6 RID: 16102 RVA: 0x00193C60 File Offset: 0x00191E60
		public void SetPowerStatus(bool powerSetting, bool skipFullResourceUpdate = false)
		{
			bool powered = this.powered;
			if (powerSetting == powered || this.moduleTemplate == null)
			{
				return;
			}
			if (this.decommissioning)
			{
				this.powered = false;
			}
			else if (this.hab.anyCoreCompleted)
			{
				if (powerSetting && ((this.PowerConsumer() && this.PowerConsumed() > this.hab.NetPower(false, false)) || !this.MeetsPopulationRequirements()))
				{
					this.powered = false;
				}
				else
				{
					this.powered = powerSetting;
				}
			}
			else
			{
				this.powered = false;
			}
			if (powered != this.powered)
			{
				if (this.active && this.moduleTemplate.objectiveModule)
				{
					this.ref_faction.CheckForObjectivesCompleteViaHabModuleActivated(this);
				}
				if (this.moduleTemplate.incomeProjects > 0)
				{
					this.sector.faction.CheckforHabProjectUnlock();
				}
				if (this.moduleTemplate.moduleConstructionSpeedModifier != 1f)
				{
					this.hab.UpdateAllModuleConstructionTimes();
				}
				if (this.moduleTemplate.specialRules.Contains(HabModuleSpecialRule.HarvestHelium3))
				{
					this.sector.faction.SetHe3Access();
				}
				if (this.moduleTemplate.specialRules.Contains(HabModuleSpecialRule.SolarMirror))
				{
					int num = (int)this.moduleTemplate.specialRulesValue * (this.powered ? 1 : (-1));
					if (this.hab.orbitState.barycenter.isSpaceBodyState)
					{
						this.hab.orbitState.barycenter.ref_spaceBody.ChangeSolarMirrorBonus(num, this.hab.faction);
					}
					else if (this.hab.orbitState.barycenter.isLagrangePointState)
					{
						TILagrangePointState ref_lagrangePoint = this.hab.orbitState.ref_lagrangePoint;
						if (ref_lagrangePoint.secondaryObject.isaMoon)
						{
							ref_lagrangePoint.secondaryObject.ChangeSolarMirrorBonus(num, this.hab.faction);
						}
						else if (ref_lagrangePoint.lagrangeValue == LagrangeValue.L1)
						{
							ref_lagrangePoint.secondaryObject.ChangeSolarMirrorBonus(num, this.hab.faction);
							foreach (TISpaceBodyState tispaceBodyState in ref_lagrangePoint.secondaryObject.naturalSatellites)
							{
								tispaceBodyState.ChangeSolarMirrorBonus(num, this.hab.faction);
							}
						}
					}
				}
				if (this.completed && !powerSetting)
				{
					if (this.moduleTemplate.allowsResupply && !this.hab.AllowsResupply(this.ref_faction, false, false))
					{
						foreach (TISpaceFleetState tispaceFleetState in this.hab.dockedFleets)
						{
							if (tispaceFleetState.IsResupplying())
							{
								tispaceFleetState.CancelOperation(tispaceFleetState.CurrentOperations().First<OperationData>((OperationData x) => x.operation is ResupplyOperation));
							}
						}
					}
					if (this.moduleTemplate.allowsShipConstruction && !this.hab.AllowsShipConstruction(this.ref_faction, false, false))
					{
						foreach (TISpaceFleetState tispaceFleetState2 in this.hab.dockedFleets)
						{
							if (tispaceFleetState2.IsRepairing())
							{
								tispaceFleetState2.CancelOperation(tispaceFleetState2.CurrentOperations().First<OperationData>((OperationData x) => x.operation is RepairFleetOperation));
							}
						}
					}
					if (this.moduleTemplate.spaceCombatModule && this.hab.underBombardment && this.hab.habSite.GetController() != null)
					{
						this.hab.habSite.GetController().CeaseBeamFire(this);
					}
				}
				if (!skipFullResourceUpdate)
				{
					this.sector.hab.UpdateCurrentAnnualNetResourceIncomes(false);
				}
			}
		}

		// Token: 0x06003EE7 RID: 16103 RVA: 0x00194058 File Offset: 0x00192258
		public int ModulePower()
		{
			for (int i = 0; i < this.moduleTemplate.SpecialRules.Count; i++)
			{
				if (this.moduleTemplate.SpecialRules[i] == HabModuleSpecialRule.Solar_Power_Variable_Output)
				{
					return TIHabModuleState.SolarPowerOutput(this.hab, (float)this.moduleTemplate.power, this.ref_faction, this.moduleTemplate.tier, false);
				}
				if (this.moduleTemplate.SpecialRules[i] == HabModuleSpecialRule.Cost_Scales_With_Gravity)
				{
					return TIHabModuleState.EscapeVelocityBasedPowerRequirement(this.hab, this.moduleTemplate, this.ref_faction);
				}
			}
			return this.moduleTemplate.power;
		}

		// Token: 0x06003EE8 RID: 16104 RVA: 0x001940F8 File Offset: 0x001922F8
		public static int SolarPowerOutput(TIGameState location, float powerValue, TIFactionState faction, int tier, bool skipMirrors = false)
		{
			int num = (int)Mathf.Round(TIHabModuleState.NaturalSolarPowerMultiplier(location) * powerValue);
			if (!skipMirrors && (location.isSpaceBodyState || location.isHabSiteState || (location.isHabState && location.ref_hab.IsBase)))
			{
				num += TIHabModuleState.SolarMirrorBonus(location, faction, tier);
			}
			return Mathf.Min(num, (int)(8f * powerValue));
		}

		// Token: 0x06003EE9 RID: 16105 RVA: 0x00194156 File Offset: 0x00192356
		public static int SolarMirrorBonus(TIGameState location, TIFactionState faction, int tier)
		{
			TISpaceBodyState ref_spaceBody = location.ref_spaceBody;
			if (ref_spaceBody == null)
			{
				return 0;
			}
			return ref_spaceBody.solarMirrorBonus[faction] * tier;
		}

		// Token: 0x06003EEA RID: 16106 RVA: 0x00194174 File Offset: 0x00192374
		public static float NaturalSolarPowerMultiplier(TIGameState location)
		{
			if (location.ref_orbit != null)
			{
				return location.ref_orbit.solarMultiplier;
			}
			if (location.ref_habSite != null)
			{
				return location.ref_habSite.solarMultiplier;
			}
			if (location.ref_spaceBody != null)
			{
				return location.ref_spaceBody.solarMultiplier;
			}
			return 0f;
		}

		// Token: 0x06003EEB RID: 16107 RVA: 0x001941D4 File Offset: 0x001923D4
		public static float AtmosphereSolarModifier(TIGameState location)
		{
			switch (location.ref_spaceBody.atmosphere)
			{
			case Atmosphere.Thin:
				return 0.75f;
			case Atmosphere.Standard:
				return 0.5f;
			case Atmosphere.Thick:
				return 0.25f;
			case Atmosphere.Massive:
				return 0f;
			default:
				return 1f;
			}
		}

		// Token: 0x06003EEC RID: 16108 RVA: 0x00194224 File Offset: 0x00192424
		public static float SetLocationSolarPowerMultiplier(TIGameState location)
		{
			float num = 1f;
			double semiMajorAxis_AU = location.ref_naturalSpaceObject.GetSunOrbitingRelatedObject.semiMajorAxis_AU;
			float num2;
			if (location.isHabSiteState || location.isSpaceBodyState || (location.isHabState && location.ref_hab.IsBase))
			{
				switch (location.ref_spaceBody.objectType)
				{
				case SpaceObjectType.Star:
					return 1f;
				case SpaceObjectType.Asteroid:
				case SpaceObjectType.AsteroidalMoon:
					num2 = 0.6f;
					goto IL_0390;
				case SpaceObjectType.Comet:
					num2 = 0.6f;
					num = 0.5f;
					goto IL_0390;
				}
				if (location.isHabSiteState && location.ref_spaceBody.barycenter.isSun && location.ref_spaceBody.tilt_Deg < 5f && Mathf.Abs(location.ref_habSite.latitude) > 85f)
				{
					num2 = 0.5f + Mathf.Abs(location.ref_habSite.latitude) / 360f;
				}
				else
				{
					num2 = 0.5f;
				}
				num = TIHabModuleState.AtmosphereSolarModifier(location);
			}
			else if (location.ref_naturalSpaceObject.isLagrangePointState)
			{
				TILagrangePointState ref_lagrangePoint = location.ref_lagrangePoint;
				TISpaceBodyState secondaryObject = ref_lagrangePoint.secondaryObject;
				if (ref_lagrangePoint.lagrangeValue == LagrangeValue.L2 && secondaryObject.barycenter.isSun)
				{
					double num3 = secondaryObject.semiMajorAxis_km * (secondaryObject.meanRadius_km * 2.0) / (secondaryObject.barycenter.meanRadius_km * 2.0);
					double num4 = secondaryObject.semiMajorAxis_km * (1.0 - secondaryObject.ecc) * Mathd.Pow(secondaryObject.mass_kg / (3.0 * secondaryObject.barycenter.mass_kg), 0.3333333333333333);
					double num5 = secondaryObject.semiMajorAxis_km * Mathd.Pow(secondaryObject.mass_kg / (3.0 * secondaryObject.barycenter.mass_kg), 0.3333333333333333);
					double num6 = secondaryObject.semiMajorAxis_km * (1.0 + secondaryObject.ecc) * Mathd.Pow(secondaryObject.mass_kg / (3.0 * secondaryObject.barycenter.mass_kg), 0.3333333333333333);
					if (num4 > num3)
					{
						num2 = 1f;
					}
					else
					{
						double semiMajorAxis_km = location.ref_orbit.semiMajorAxis_km;
						double num7 = num4 * (secondaryObject.meanRadius_km / num3);
						if (semiMajorAxis_km > num7)
						{
							num2 = 1f;
						}
						else if (num6 < num3)
						{
							num2 = 0.05f;
						}
						else
						{
							num2 = (float)(num5 / num6);
						}
					}
				}
				else
				{
					num2 = 1f;
				}
			}
			else
			{
				TIOrbitState ref_orbit = location.ref_orbit;
				TINaturalSpaceObjectState barycenter = ref_orbit.barycenter;
				double meanRadius_km = barycenter.meanRadius_km;
				double semiMajorAxis_km2 = ref_orbit.semiMajorAxis_km;
				num2 = 1f - (float)(Mathd.Atan(meanRadius_km / semiMajorAxis_km2) / 3.141592653589793);
				if (barycenter.isaMoon && barycenter.inclination_Rad * 57.295780181884766 + (double)barycenter.barycenter.ref_spaceBody.tilt_Deg < 5.0 && barycenter.barycenter.semiMajorAxis_km * (barycenter.barycenter.meanRadius_km * 2.0) / (barycenter.barycenter.barycenter.meanRadius_km * 2.0) > barycenter.semiMajorAxis_km)
				{
					double meanRadius_km2 = barycenter.barycenter.meanRadius_km;
					double semiMajorAxis_km3 = barycenter.semiMajorAxis_km;
					num2 *= 1f - (float)(Mathd.Atan(meanRadius_km2 / semiMajorAxis_km3) / 3.141592653589793);
				}
			}
			IL_0390:
			return (float)((double)(num * num2) / (semiMajorAxis_AU * semiMajorAxis_AU));
		}

		// Token: 0x06003EED RID: 16109 RVA: 0x001945CA File Offset: 0x001927CA
		public static int EscapeVelocityBasedPowerRequirement(TISpaceBodyState body, TIHabModuleTemplate moduleTemplate, TIFactionState faction)
		{
			return (int)((float)moduleTemplate.power / 2f + Mathf.Round((float)moduleTemplate.power / 2f * (float)body.relativeEnergyForMining(faction)));
		}

		// Token: 0x06003EEE RID: 16110 RVA: 0x001945F6 File Offset: 0x001927F6
		public static int EscapeVelocityBasedPowerRequirement(TIHabSiteState site, TIHabModuleTemplate moduleTemplate, TIFactionState faction)
		{
			return TIHabModuleState.EscapeVelocityBasedPowerRequirement(site.parentBody, moduleTemplate, faction);
		}

		// Token: 0x06003EEF RID: 16111 RVA: 0x00194605 File Offset: 0x00192805
		public static int EscapeVelocityBasedPowerRequirement(TIHabState hab, TIHabModuleTemplate moduleTemplate, TIFactionState faction)
		{
			if (hab.IsBase)
			{
				return TIHabModuleState.EscapeVelocityBasedPowerRequirement(hab.habSite, moduleTemplate, faction);
			}
			return moduleTemplate.power;
		}

		// Token: 0x06003EF0 RID: 16112 RVA: 0x00194624 File Offset: 0x00192824
		public void DestroyModule()
		{
			TIHabState hab = this.hab;
			TIFactionState tifactionState = ((hab != null) ? hab.faction : null);
			if (tifactionState != null && tifactionState.AISavingTarget.active)
			{
				TIGameState location = tifactionState.AISavingTarget.location;
				if (((location != null) ? location.ref_habModule : null) == this)
				{
					tifactionState.AIClearSavingTarget("Hab module destroyed");
				}
			}
			if (this.moduleTemplate.allowsShipConstruction)
			{
				this.sector.faction.RemoveShipyardFromFaction(this, false);
			}
			if (this.underConstruction)
			{
				this.completionDate = TITimeState.SystemNow();
			}
			this.SetPowerStatus(false, false);
			this.destroyed = true;
			this.hab.SetModulesDirty();
			this.constructionCompleted = true;
			if (this.moduleTemplate.coreModule)
			{
				this.hab.anyCoreCompleted = false;
			}
			int num = TIUtilities.RandomRange(1, 3);
			string text = new StringBuilder(this.moduleTemplate.alienModule ? "AlienDestroyedModule" : "DestroyedModule").Append(this.moduleTemplate.tier.ToString()).Append(num.ToString()).ToString();
			this.SetModuleTemplate(text);
			this.hab.ValidateLocalPopulationRequirementsForAllNearbyHabs();
			this.SetPowerStatus(true, false);
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06003EF1 RID: 16113 RVA: 0x00194757 File Offset: 0x00192957
		public int controlPointCapacity
		{
			get
			{
				return this.moduleTemplate.ControlPointCapacity(this.hab.inEarthLEO);
			}
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06003EF2 RID: 16114 RVA: 0x00194770 File Offset: 0x00192970
		public bool buildingShip
		{
			get
			{
				return this.active && this.moduleTemplate.allowsShipConstruction && this.hab.faction.nShipyardQueues.ContainsKey(this) && this.hab.faction.nShipyardQueues[this].Count > 0 && this.hab.faction.nShipyardQueues[this][0].costPaid;
			}
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06003EF3 RID: 16115 RVA: 0x001947EC File Offset: 0x001929EC
		public ShipConstructionQueueItem currentShipConstructionQueueItem
		{
			get
			{
				if (!this.active || !this.moduleTemplate.allowsShipConstruction || this.hab.faction.nShipyardQueues[this].Count <= 0)
				{
					return null;
				}
				return this.hab.faction.nShipyardQueues[this][0];
			}
		}

		// Token: 0x06003EF4 RID: 16116 RVA: 0x0019484A File Offset: 0x00192A4A
		public void SetPrimaryAbilityCooldown(int daysFromNow)
		{
			this.abilityCooldownEnds = TITimeState.Now();
			this.abilityCooldownEnds.AddDays((float)daysFromNow);
		}

		// Token: 0x06003EF5 RID: 16117 RVA: 0x00194864 File Offset: 0x00192A64
		public bool PrimaryAbilityOnCooldown()
		{
			return this.abilityCooldownEnds != null && this.abilityCooldownEnds > TITimeState.Now();
		}

		// Token: 0x06003EF6 RID: 16118 RVA: 0x00194888 File Offset: 0x00192A88
		public bool CanDecommissionModule(bool immediateCancel)
		{
			return this.okay && !this.hab.IsAlien() && !this.hab.underBombardment && !this.hab.underAssault && !this.decommissioning && this != this.hab.coreModule && (!this.PowerProvider() || this.hab.NetPower(false, false) >= this.ModulePower() || this.underConstruction || !this.powered) && (!immediateCancel || this.priorModuleTemplate == null || this.hab.IsModuleAllowedForThisHab(this.ref_faction, this.priorModuleTemplate, false));
		}

		// Token: 0x06003EF7 RID: 16119 RVA: 0x0019493C File Offset: 0x00192B3C
		public TIResourcesCost DecommissionModuleCost()
		{
			float num = this.DecommissionDuration_days();
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			if (num > 0f)
			{
				TIResourcesCost tiresourcesCost2 = tiresourcesCost;
				FactionResource factionResource = FactionResource.Boost;
				TIOrbitState ref_orbit = this.ref_orbit;
				tiresourcesCost2.AddCost(factionResource, (ref_orbit != null && ref_orbit.isEarthLEO) ? 0.1f : ((float)TISpaceObjectState.GenericTransferBoostFromEarthSurface(this.ref_faction, this.hab.IsBase ? this.hab.ref_habSite.ref_gameState : this.hab.ref_orbit.ref_gameState, (float)this.crew * TemplateManager.global.scuttlePerCrewMassCost)), true);
				tiresourcesCost.SetCompletionTime_Days(this.DecommissionDuration_days());
			}
			return tiresourcesCost;
		}

		// Token: 0x06003EF8 RID: 16120 RVA: 0x001949DC File Offset: 0x00192BDC
		public TIResourcesCost DecomissionModuleResourceRefund()
		{
			return this.moduleTemplate.BuildMaterials(this.hab.irradiatedMultiplier, this.ref_spaceBody, this.ref_naturalSpaceObject, this.hab.faction, TemplateManager.global.decomissionModuleRefundRate).ToResourcesCost(1f);
		}

		// Token: 0x06003EF9 RID: 16121 RVA: 0x00194A30 File Offset: 0x00192C30
		public void BeginDecomissionModule()
		{
			if (this.moduleTemplate.allowsShipConstruction)
			{
				this.sector.faction.RemoveShipyardFromFaction(this, true);
			}
			this.SetPowerStatus(false, false);
			if (this.DecommissionDuration_days() <= 0f)
			{
				this.hab.CompleteDecommissionModule(this, false);
				TIResourcesCost tiresourcesCost = this.buildCost;
				if (tiresourcesCost != null)
				{
					tiresourcesCost.RefundCost(this.sector.faction, "Decomission Refund");
				}
				if (this.priorModuleTemplate != null)
				{
					if (!this.priorModuleCompleted)
					{
						TIResourcesCost tiresourcesCost2 = new TIResourcesCost();
						tiresourcesCost2.SetCompletionTime_Days((float)this.priorModuleCompletionDate.DifferenceInDays(TITimeState.Now()));
						this.hab.InitiateModuleConstruction(this.sector, this.slot, this.priorModuleTemplate, tiresourcesCost2);
						return;
					}
					this.SetCompletedModule(this.priorModuleTemplate.dataName, false);
					this.SetPowerStatus(this.priorModuleTemplate.PowerFirst, false);
					this.hab.UpdatePowerManagement(false, this, this.ref_faction.player.isAI);
					this.hab.UpdateAllModuleConnectors();
				}
			}
			else
			{
				this.DecommissionModuleCost().PayCost(this.sector.faction, "Decommission");
				TIDateTime tidateTime = TITimeState.Now();
				tidateTime.AddDays(this.DecommissionDuration_days());
				this.decommissionDate = tidateTime.ExportTime();
				this.decommissioning = true;
			}
			this.hab.ValidateLocalPopulationRequirementsForAllNearbyHabs();
			this.constructionCompleted = true;
		}

		// Token: 0x06003EFA RID: 16122 RVA: 0x00194B94 File Offset: 0x00192D94
		public float DecommissionDuration_days()
		{
			TIHabModuleTemplate tihabModuleTemplate = null;
			if (this.moduleTemplate.coreModule || this.constructionCompleted)
			{
				tihabModuleTemplate = this.moduleTemplate;
			}
			else if (this.underConstruction)
			{
				if (this.startBuildDate >= GameStateManager.Time().Time_SystemNow())
				{
					return 0f;
				}
				if (this.priorModuleTemplate == null)
				{
					tihabModuleTemplate = this.moduleTemplate;
				}
				else
				{
					tihabModuleTemplate = this.priorModuleTemplate;
				}
			}
			float num = (float)tihabModuleTemplate.tier * 60f;
			if (this.moduleTemplate.coreModule)
			{
				num += 5f;
			}
			return num;
		}

		// Token: 0x06003EFB RID: 16123 RVA: 0x00194C22 File Offset: 0x00192E22
		public void CancelDecommissionModule()
		{
			this.decommissioning = false;
			if (this.moduleTemplate.allowsShipConstruction)
			{
				this.sector.faction.AddShipyardToFaction(this, false);
			}
		}

		// Token: 0x06003EFC RID: 16124 RVA: 0x00194C4A File Offset: 0x00192E4A
		public void CompleteDecommissionModule(bool clearPriorModule)
		{
			if (!this.moduleTemplate.coreModule)
			{
				this.decommissioning = false;
				TINotificationQueueState.LogDecommissionModuleComplete(this);
				this.templateName = string.Empty;
				this.moduleTemplate = null;
				if (clearPriorModule)
				{
					this.priorModuleTemplateName = string.Empty;
				}
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06003EFD RID: 16125 RVA: 0x00194C88 File Offset: 0x00192E88
		public string baseSTOFireStr
		{
			get
			{
				return new StringBuilder("STOFireMission").Append(base.ID.ToString()).ToString();
			}
		}

		// Token: 0x06003EFE RID: 16126 RVA: 0x00194CBD File Offset: 0x00192EBD
		public void InitializeForBombardment()
		{
			this.SetSpaceCombatWeapons(this.ref_faction);
		}

		// Token: 0x06003EFF RID: 16127 RVA: 0x00194CCC File Offset: 0x00192ECC
		public static TISpaceShipState SelectSTOTarget(TIGameState shooter, TIDateTime time, TISpaceFleetState targetFleet = null)
		{
			List<TISpaceShipState> list = new List<TISpaceShipState>();
			if (targetFleet == null)
			{
				using (List<TISpaceFleetState>.Enumerator enumerator = shooter.ref_spaceBody.fleetsInOrbit.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TISpaceFleetState tispaceFleetState = enumerator.Current;
						if (tispaceFleetState.bombardmentTarget != null && tispaceFleetState.bombardmentTarget.ref_hab == shooter.ref_hab && shooter.ref_hab.CheckLOSToOrbitalTarget(tispaceFleetState, time))
						{
							list.AddRange(tispaceFleetState.ships);
						}
					}
					goto IL_00AF;
				}
			}
			list.AddRange(targetFleet.ships);
			IL_00AF:
			Dictionary<TISpaceShipState, float> targetDict = list.ToDictionary<TISpaceShipState, TISpaceShipState, float>((TISpaceShipState x) => x, (TISpaceShipState x) => x.BombardmentValue(shooter.ref_spaceBody));
			if (list.Count > 0)
			{
				if (targetDict.Values.Any<float>((float x) => x > 0f))
				{
					return list.SelectRandomWeightedItem<TISpaceShipState>((TISpaceShipState x) => targetDict[x], -1f, 1E-37f);
				}
			}
			return null;
		}

		// Token: 0x06003F00 RID: 16128 RVA: 0x00194E28 File Offset: 0x00193028
		public bool OnFireMissionOrder(TISpaceShipState target, TIDateTime time)
		{
			if (target == null)
			{
				target = TIHabModuleState.SelectSTOTarget(this, time, null);
			}
			if (!TIGameState.Valid(target) || !TIGameState.Valid(target.ref_fleet))
			{
				return false;
			}
			if (this.antiBombardmentWeapon == null)
			{
				ModuleDataEntry moduleDataEntry = new ModuleDataEntry(this.defenseWeapon.ref_laserWeapon, 0);
				this.antiBombardmentWeapon = new BeamWeapon(this, moduleDataEntry);
			}
			if (TIUtilities.RandomFloatValue() < 1f + this.TargetingBonus(this.antiBombardmentWeapon.weaponTemplate, this.hab) - target.ECMValue(this.ref_faction, null))
			{
				if (this.ref_naturalSpaceObject != null && this.ref_naturalSpaceObject.controller != null && this.ref_naturalSpaceObject.controller.modelLink != null && this.ref_naturalSpaceObject.controller.modelLink.activeInHierarchy)
				{
					this.hab.habSite.GetController().DisplayBeam(this, target, time);
				}
				if (target.visualizerLink == null || target.visualizerLink.transform == null || target.visualizerLink.transform.parent == null)
				{
					return false;
				}
				StrategyShipController component = target.visualizerLink.transform.parent.GetComponent<StrategyShipController>();
				if (component == null)
				{
					return false;
				}
				this.antiBombardmentWeapon.SetTarget_Strategy(component, component.ShipState.globalPositionAtTime(time));
				BeamWeapon.Beam damageSource = this.antiBombardmentWeapon.GetDamageSource(this, target.fleet.bombardmentAltitude_km);
				float num = component.ApplyDamage(damageSource);
				if (component.ShipState.ShipDestroyed())
				{
					component.ShipState.fleet.AddToBombardmentLog(Loc.T("Bombard.Log.CounterfireKill", new object[]
					{
						time.ToCustomTimeString(),
						this.displayName,
						this.antiBombardmentWeapon.weaponTemplate.displayName,
						component.ShipState.displayName,
						TIUtilities.FormatBigOrSmallNumber(damageSource.damage.amount, 1, 7, 0, false, false),
						TIUtilities.FormatBigOrSmallNumber(num, 1, 7, 0, false, false),
						this.hab.displayName
					}), time);
					TINotificationQueueState.LogShipDestroyedInStrat(component.ShipState, this.hab.habSite.hab.ref_factions, component.ShipState.fleet.location, new Dictionary<TIFactionState, string> { 
					{
						component.ShipState.faction,
						component.ShipState.KillAllOfficersReport()
					} });
					TISpaceShipState shipState = component.ShipState;
					bool flag = true;
					CombatWeaponCarrierState attacker = damageSource.attacker;
					shipState.DestroyShip(flag, (attacker != null) ? attacker.GetFaction() : null);
				}
				else if (num > 0f)
				{
					component.ShipState.fleet.AddToBombardmentLog(Loc.T("Bombard.Log.CounterfireHit", new object[]
					{
						time.ToCustomTimeString(),
						this.displayName,
						this.antiBombardmentWeapon.weaponTemplate.displayName,
						component.ShipState.displayName,
						TIUtilities.FormatBigOrSmallNumber(damageSource.damage.amount, 1, 7, 0, false, false),
						TIUtilities.FormatBigOrSmallNumber(num, 1, 7, 0, false, false),
						this.hab.displayName
					}), time);
				}
				else
				{
					component.ShipState.fleet.AddToBombardmentLog(Loc.T("Bombard.Log.CounterfireAbsorbed", new object[]
					{
						time.ToCustomTimeString(),
						this.displayName,
						this.antiBombardmentWeapon.weaponTemplate.displayName,
						component.ShipState.displayName,
						TIUtilities.FormatBigOrSmallNumber(damageSource.damage.amount, 1, 7, 0, false, false),
						this.hab.displayName
					}), time);
				}
			}
			else
			{
				target.ref_fleet.AddToBombardmentLog(Loc.T("Bombard.Log.ECMPreventedCounterfire", new object[]
				{
					time.ToCustomTimeString(),
					target.displayName
				}), time);
			}
			return true;
		}

		// Token: 0x06003F01 RID: 16129 RVA: 0x00195212 File Offset: 0x00193412
		public TIGameState GetTargetableState()
		{
			return this;
		}

		// Token: 0x06003F02 RID: 16130 RVA: 0x00195215 File Offset: 0x00193415
		public void AddTargetedProjectile(TISpaceCombatProjectileState projectile)
		{
			projectile.EnemyTargetsMe(this);
		}

		// Token: 0x06003F03 RID: 16131 RVA: 0x0019521E File Offset: 0x0019341E
		public TIFactionState GetFaction()
		{
			return this.ref_faction;
		}

		// Token: 0x06003F04 RID: 16132 RVA: 0x00195226 File Offset: 0x00193426
		public float FireControlFunction()
		{
			return 1f;
		}

		// Token: 0x06003F05 RID: 16133 RVA: 0x0019522D File Offset: 0x0019342D
		public bool WeaponIsOperable(ModuleDataEntry moduleData)
		{
			return this.isCombatModule;
		}

		// Token: 0x06003F06 RID: 16134 RVA: 0x00195235 File Offset: 0x00193435
		public bool WeaponCanFire(ModuleDataEntry moduleData)
		{
			return this.WeaponIsOperable(moduleData);
		}

		// Token: 0x06003F07 RID: 16135 RVA: 0x0019523E File Offset: 0x0019343E
		public void FireWeapon(ModuleDataEntry module, TISpaceCombatProjectileState targetedProjectile)
		{
			if (targetedProjectile != null)
			{
				this.AddTargetedProjectile(targetedProjectile);
			}
		}

		// Token: 0x040026A3 RID: 9891
		public bool C0;

		// Token: 0x040026A4 RID: 9892
		public bool N1;

		// Token: 0x040026A5 RID: 9893
		public bool N2;

		// Token: 0x040026A6 RID: 9894
		public bool E1;

		// Token: 0x040026A7 RID: 9895
		public bool E2;

		// Token: 0x040026A8 RID: 9896
		public bool W1;

		// Token: 0x040026A9 RID: 9897
		public bool W2;

		// Token: 0x040026AA RID: 9898
		public bool S1;

		// Token: 0x040026AB RID: 9899
		public bool S2;

		// Token: 0x040026B4 RID: 9908
		public TIResourcesCost buildCost;

		// Token: 0x040026B5 RID: 9909
		public bool shipyardAllowPayFromEarth;

		// Token: 0x040026B6 RID: 9910
		[Obsolete]
		[SerializeField]
		private TIDateTime lastTimeFiredAtShip;

		// Token: 0x040026B8 RID: 9912
		private TIHabModuleTemplate _priorModuleTemplate;

		// Token: 0x040026BC RID: 9916
		public float baseBuildDuration_days = -1f;

		// Token: 0x040026BD RID: 9917
		public float appliedBuildConstructionBonus = 1f;

		// Token: 0x040026BE RID: 9918
		public DateTime startBuildDate;

		// Token: 0x040026C0 RID: 9920
		public const int MAX_SOLAR_POWER_MULTIPLIER = 8;

		// Token: 0x040026C1 RID: 9921
		public const float COMET_SOLAR_POWER_MODIFIER = 0.5f;

		// Token: 0x040026C2 RID: 9922
		private BeamWeapon antiBombardmentWeapon;

		// Token: 0x040026C3 RID: 9923
		public TIDateTime destroyedTime;
	}
}
