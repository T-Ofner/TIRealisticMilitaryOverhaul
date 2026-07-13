using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using FullSerializer;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Components;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using PavonisInteractive.TerraInvicta.Tasks;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200079C RID: 1948
	public class TIHabState : TISpaceAssetState, OfficerCarrierState
	{
		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06003F44 RID: 16196 RVA: 0x00196556 File Offset: 0x00194756
		// (set) Token: 0x06003F45 RID: 16197 RVA: 0x0019655E File Offset: 0x0019475E
		public HabType habType { get; private set; }

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06003F46 RID: 16198 RVA: 0x00196567 File Offset: 0x00194767
		// (set) Token: 0x06003F47 RID: 16199 RVA: 0x0019656F File Offset: 0x0019476F
		public int tier { get; private set; }

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06003F48 RID: 16200 RVA: 0x00196578 File Offset: 0x00194778
		// (set) Token: 0x06003F49 RID: 16201 RVA: 0x00196580 File Offset: 0x00194780
		public List<TICouncilorState> advisingCouncilors { get; private set; }

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06003F4A RID: 16202 RVA: 0x00196589 File Offset: 0x00194789
		// (set) Token: 0x06003F4B RID: 16203 RVA: 0x00196591 File Offset: 0x00194791
		public List<TISpaceFleetState> dockedFleets { get; private set; }

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06003F4C RID: 16204 RVA: 0x0019659A File Offset: 0x0019479A
		// (set) Token: 0x06003F4D RID: 16205 RVA: 0x001965A2 File Offset: 0x001947A2
		public TIHabState.RingStruct ringStruct { get; private set; }

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06003F4E RID: 16206 RVA: 0x001965AB File Offset: 0x001947AB
		// (set) Token: 0x06003F4F RID: 16207 RVA: 0x001965B3 File Offset: 0x001947B3
		public TIHabState.BaseConnectionStruct connStruct { get; private set; }

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06003F50 RID: 16208 RVA: 0x001965BC File Offset: 0x001947BC
		// (set) Token: 0x06003F51 RID: 16209 RVA: 0x001965C4 File Offset: 0x001947C4
		public bool underAssault { get; private set; }

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06003F52 RID: 16210 RVA: 0x001965CD File Offset: 0x001947CD
		// (set) Token: 0x06003F53 RID: 16211 RVA: 0x001965D5 File Offset: 0x001947D5
		public TIDateTime coreDefendExpiration { get; private set; }

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06003F54 RID: 16212 RVA: 0x001965DE File Offset: 0x001947DE
		// (set) Token: 0x06003F55 RID: 16213 RVA: 0x001965E6 File Offset: 0x001947E6
		[SerializeField]
		public bool createdFromTemplate { get; private set; }

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06003F56 RID: 16214 RVA: 0x001965EF File Offset: 0x001947EF
		// (set) Token: 0x06003F57 RID: 16215 RVA: 0x001965F7 File Offset: 0x001947F7
		[SerializeField]
		public bool inEarthLEO { get; private set; }

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06003F58 RID: 16216 RVA: 0x00196600 File Offset: 0x00194800
		// (set) Token: 0x06003F59 RID: 16217 RVA: 0x00196608 File Offset: 0x00194808
		public bool staticHab { get; private set; }

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06003F5A RID: 16218 RVA: 0x00196614 File Offset: 0x00194814
		// (set) Token: 0x06003F5B RID: 16219 RVA: 0x00196669 File Offset: 0x00194869
		public HabSchematic HabSchematic
		{
			get
			{
				if (this.habSchematic != null)
				{
					this.HabSchematic = this.habSchematic;
					this.habSchematic = null;
				}
				if (this.habSchematic_SaveRepair == null && this.habSchematicTemplateName != null)
				{
					this.habSchematic_SaveRepair = TemplateManager.Find<TIHabSchematicTemplate>(this.habSchematicTemplateName, false).HabSchematic;
				}
				return this.habSchematic_SaveRepair;
			}
			set
			{
				this.habSchematic_SaveRepair = value;
				HabSchematic habSchematic = this.habSchematic_SaveRepair;
				string text;
				if (habSchematic == null)
				{
					text = null;
				}
				else
				{
					TIHabSchematicTemplate template = habSchematic.Template;
					text = ((template != null) ? template.dataName : null);
				}
				this.habSchematicTemplateName = text;
				this.HabSchematicAssignedDate = TITimeState.Now();
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06003F5C RID: 16220 RVA: 0x001966A1 File Offset: 0x001948A1
		public IEnumerable<TISpaceFleetState> ConflictFleets
		{
			get
			{
				return this.conflictFleets;
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06003F5D RID: 16221 RVA: 0x001966A9 File Offset: 0x001948A9
		public override bool isHabState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06003F5E RID: 16222 RVA: 0x001966AC File Offset: 0x001948AC
		public override Searchable searchable
		{
			get
			{
				return Searchable.withIntel;
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06003F5F RID: 16223 RVA: 0x001966AF File Offset: 0x001948AF
		public override TIHabState ref_hab
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06003F60 RID: 16224 RVA: 0x001966B2 File Offset: 0x001948B2
		public override TIOrbitState ref_orbit
		{
			get
			{
				if (!this.IsStation)
				{
					return null;
				}
				return base.orbitState;
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06003F61 RID: 16225 RVA: 0x001966C4 File Offset: 0x001948C4
		public override TISpaceBodyState ref_spaceBody
		{
			get
			{
				if (!this.IsBase)
				{
					return base.orbitState.ref_spaceBody;
				}
				return this.habSite.parentBody;
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06003F62 RID: 16226 RVA: 0x001966E5 File Offset: 0x001948E5
		public override TIFactionState ref_faction
		{
			get
			{
				return base.faction;
			}
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06003F63 RID: 16227 RVA: 0x001966ED File Offset: 0x001948ED
		public override TIHabSiteState ref_habSite
		{
			get
			{
				return this.habSite;
			}
		}

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06003F64 RID: 16228 RVA: 0x001966F5 File Offset: 0x001948F5
		public override TISpaceObjectState ref_spaceObject
		{
			get
			{
				if (!this.IsBase)
				{
					return this;
				}
				return this.habSite.parentBody;
			}
		}

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06003F65 RID: 16229 RVA: 0x0019670C File Offset: 0x0019490C
		public override TINaturalSpaceObjectState ref_naturalSpaceObject
		{
			get
			{
				TINaturalSpaceObjectState tinaturalSpaceObjectState2;
				try
				{
					TINaturalSpaceObjectState tinaturalSpaceObjectState;
					if (!this.IsBase)
					{
						TIOrbitState orbitState = base.orbitState;
						tinaturalSpaceObjectState = ((orbitState != null) ? orbitState.barycenter : null) ?? null;
					}
					else
					{
						tinaturalSpaceObjectState = this.habSite.parentBody;
					}
					tinaturalSpaceObjectState2 = tinaturalSpaceObjectState;
				}
				catch
				{
					tinaturalSpaceObjectState2 = (this.IsBase ? this.habSite.parentBody : base.orbitState.barycenter);
				}
				return tinaturalSpaceObjectState2;
			}
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06003F66 RID: 16230 RVA: 0x00196780 File Offset: 0x00194980
		public override TILagrangePointState ref_lagrangePoint
		{
			get
			{
				if (!this.IsStation || !base.orbitState.barycenter.isLagrangePointState)
				{
					return null;
				}
				return base.orbitState.barycenter.ref_lagrangePoint;
			}
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06003F67 RID: 16231 RVA: 0x001967AE File Offset: 0x001949AE
		public override TISpaceAssetState ref_spaceAsset
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06003F68 RID: 16232 RVA: 0x001967B1 File Offset: 0x001949B1
		public TIGameState GetTargetableState()
		{
			if (!this.IsBase)
			{
				return this;
			}
			return null;
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06003F69 RID: 16233 RVA: 0x001967BE File Offset: 0x001949BE
		// (set) Token: 0x06003F6A RID: 16234 RVA: 0x001967C6 File Offset: 0x001949C6
		public bool underBombardment { get; private set; }

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06003F6B RID: 16235 RVA: 0x001967CF File Offset: 0x001949CF
		public bool IsBase
		{
			get
			{
				return this.habType == HabType.Base;
			}
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06003F6C RID: 16236 RVA: 0x001967DA File Offset: 0x001949DA
		public bool IsStation
		{
			get
			{
				return this.habType == HabType.Station;
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06003F6D RID: 16237 RVA: 0x001967E5 File Offset: 0x001949E5
		public int numActiveSectors
		{
			get
			{
				return this.sectors.Count<TISectorState>((TISectorState x) => x.active);
			}
		}

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x06003F6E RID: 16238 RVA: 0x00196811 File Offset: 0x00194A11
		public List<TISectorState> activeSectors
		{
			get
			{
				return this.sectors.Where<TISectorState>((TISectorState x) => x.active).ToList<TISectorState>();
			}
		}

		// Token: 0x06003F6F RID: 16239 RVA: 0x00196842 File Offset: 0x00194A42
		public List<TIHabModuleState> AllModuleStates()
		{
			return this.sectors.SelectMany<TISectorState, TIHabModuleState>((TISectorState x) => x.habModules).ToList<TIHabModuleState>();
		}

		// Token: 0x06003F70 RID: 16240 RVA: 0x00196874 File Offset: 0x00194A74
		public List<TIHabModuleState> AllModules()
		{
			return (from x in this.activeSectors.SelectMany<TISectorState, TIHabModuleState>((TISectorState x) => x.habModules)
				where !x.empty
				select x).ToList<TIHabModuleState>();
		}

		// Token: 0x06003F71 RID: 16241 RVA: 0x001968D4 File Offset: 0x00194AD4
		public List<TIHabModuleState> CompletedModules()
		{
			return (from x in this.activeSectors.SelectMany<TISectorState, TIHabModuleState>((TISectorState x) => x.habModules)
				where x.completed
				select x).ToList<TIHabModuleState>();
		}

		// Token: 0x06003F72 RID: 16242 RVA: 0x00196934 File Offset: 0x00194B34
		public List<TIHabModuleState> OkayModules()
		{
			if (this.okayModulesCachedFrame != TIFrameCounter.FrameCount)
			{
				this.cachedOkayModules = (from x in this.activeSectors.SelectMany<TISectorState, TIHabModuleState>((TISectorState x) => x.habModules)
					where x.okay
					select x).ToList<TIHabModuleState>();
				this.okayModulesCachedFrame = TIFrameCounter.FrameCount;
			}
			return this.cachedOkayModules;
		}

		// Token: 0x06003F73 RID: 16243 RVA: 0x001969B8 File Offset: 0x00194BB8
		public List<TIHabModuleState> FunctionalModules()
		{
			if (this.functionalModulesCachedFrame != TIFrameCounter.FrameCount)
			{
				this.cachedFunctionalModules = (from x in this.activeSectors.SelectMany<TISectorState, TIHabModuleState>((TISectorState x) => x.habModules)
					where x.functional
					select x).ToList<TIHabModuleState>();
				this.functionalModulesCachedFrame = TIFrameCounter.FrameCount;
			}
			return this.cachedFunctionalModules;
		}

		// Token: 0x06003F74 RID: 16244 RVA: 0x00196A3C File Offset: 0x00194C3C
		public List<TIHabModuleState> ActiveModules()
		{
			return (from x in this.activeSectors.SelectMany<TISectorState, TIHabModuleState>((TISectorState x) => x.habModules)
				where x.active
				select x).ToList<TIHabModuleState>();
		}

		// Token: 0x06003F75 RID: 16245 RVA: 0x00196A9C File Offset: 0x00194C9C
		public List<TIHabModuleState> UnpoweredModules()
		{
			return (from x in this.FunctionalModules()
				where !x.powered
				select x).ToList<TIHabModuleState>();
		}

		// Token: 0x06003F76 RID: 16246 RVA: 0x00196ACD File Offset: 0x00194CCD
		public List<TIHabModuleState> ActiveCombatModules()
		{
			return (from x in this.ActiveModules()
				where x.moduleTemplate.spaceCombatModule
				select x).ToList<TIHabModuleState>();
		}

		// Token: 0x06003F77 RID: 16247 RVA: 0x00196AFE File Offset: 0x00194CFE
		public List<TIHabModuleState> FunctionalCombatModules()
		{
			return (from x in this.FunctionalModules()
				where x.moduleTemplate.spaceCombatModule
				select x).ToList<TIHabModuleState>();
		}

		// Token: 0x06003F78 RID: 16248 RVA: 0x00196B30 File Offset: 0x00194D30
		public List<TIHabModuleState> UnderConstructionModules()
		{
			return (from x in this.activeSectors.SelectMany<TISectorState, TIHabModuleState>((TISectorState x) => x.habModules)
				where x.underConstruction
				select x).ToList<TIHabModuleState>();
		}

		// Token: 0x06003F79 RID: 16249 RVA: 0x00196B90 File Offset: 0x00194D90
		public List<TIHabModuleState> PresentModules()
		{
			return (from x in this.activeSectors.SelectMany<TISectorState, TIHabModuleState>((TISectorState x) => x.habModules)
				where x.present
				select x).ToList<TIHabModuleState>();
		}

		// Token: 0x06003F7A RID: 16250 RVA: 0x00196BF0 File Offset: 0x00194DF0
		public List<TIHabModuleState> AvailableSlots()
		{
			return (from x in this.activeSectors.SelectMany<TISectorState, TIHabModuleState>((TISectorState x) => x.habModules)
				where x.empty || x.destroyed
				select x).ToList<TIHabModuleState>();
		}

		// Token: 0x06003F7B RID: 16251 RVA: 0x00196C50 File Offset: 0x00194E50
		public List<TIHabModuleState> AllSlots()
		{
			return this.activeSectors.SelectMany<TISectorState, TIHabModuleState>((TISectorState x) => x.habModules).ToList<TIHabModuleState>();
		}

		// Token: 0x06003F7C RID: 16252 RVA: 0x00196C81 File Offset: 0x00194E81
		public List<TIHabModuleState> CompletedShipyards()
		{
			return base.faction.nShipyardQueues.Keys.Where<TIHabModuleState>((TIHabModuleState x) => x.hab == this).ToList<TIHabModuleState>();
		}

		// Token: 0x06003F7D RID: 16253 RVA: 0x00196CA9 File Offset: 0x00194EA9
		public void SetModulesDirty()
		{
			this.okayModulesCachedFrame = -1;
			this.functionalModulesCachedFrame = -1;
		}

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x06003F7E RID: 16254 RVA: 0x00196CB9 File Offset: 0x00194EB9
		public TIHabModuleState MineSlot
		{
			get
			{
				if (!this.IsBase)
				{
					return null;
				}
				return this.GetModule(0, 1);
			}
		}

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x06003F7F RID: 16255 RVA: 0x00196CCD File Offset: 0x00194ECD
		public TIHabModuleState CoreSlot
		{
			get
			{
				return this.GetModule(0, 0);
			}
		}

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x06003F80 RID: 16256 RVA: 0x00196CD7 File Offset: 0x00194ED7
		public int numCompletedModules
		{
			get
			{
				return this.sectors.Sum<TISectorState>((TISectorState x) => x.numFunctionalModules);
			}
		}

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06003F81 RID: 16257 RVA: 0x00196D03 File Offset: 0x00194F03
		public TISectorState coreSector
		{
			get
			{
				return this.sectors[0];
			}
		}

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06003F82 RID: 16258 RVA: 0x00196D11 File Offset: 0x00194F11
		public TIHabModuleState coreModule
		{
			get
			{
				return this.sectors[0].habModules[0];
			}
		}

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06003F83 RID: 16259 RVA: 0x00196D2A File Offset: 0x00194F2A
		public TIFactionState coreFaction
		{
			get
			{
				return this.sectors[0].faction;
			}
		}

		// Token: 0x06003F84 RID: 16260 RVA: 0x00196D3D File Offset: 0x00194F3D
		public bool CanSellResources(TIFactionState faction)
		{
			return this.IsStation && base.orbitState.isEarthLEO && this.anyCoreCompleted && this.ref_factions.Contains(faction);
		}

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06003F85 RID: 16261 RVA: 0x00196D6A File Offset: 0x00194F6A
		public new TIHabTemplate template
		{
			get
			{
				return this.GetMyTemplate<TIHabTemplate>();
			}
		}

		// Token: 0x06003F86 RID: 16262 RVA: 0x00196D72 File Offset: 0x00194F72
		public override bool IsAlien()
		{
			return this.coreModule.IsAlien();
		}

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06003F87 RID: 16263 RVA: 0x00196D7F File Offset: 0x00194F7F
		public override SpaceObjectType objectType
		{
			get
			{
				return SpaceObjectType.Hab;
			}
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06003F88 RID: 16264 RVA: 0x00196D84 File Offset: 0x00194F84
		public override string iconResource
		{
			get
			{
				if (!this.IsBase)
				{
					return this.sectors[0].faction.template.stationIcon;
				}
				return this.sectors[0].faction.template.baseIcon;
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06003F89 RID: 16265 RVA: 0x00196DD0 File Offset: 0x00194FD0
		public override string modelResource
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06003F8A RID: 16266 RVA: 0x00196DD3 File Offset: 0x00194FD3
		public override double meanRadius_km
		{
			get
			{
				return this.meanRadius_m / 1000.0;
			}
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06003F8B RID: 16267 RVA: 0x00196DE5 File Offset: 0x00194FE5
		public override double meanRadius_m
		{
			get
			{
				return 525.0;
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x06003F8C RID: 16268 RVA: 0x00196DF0 File Offset: 0x00194FF0
		public override float modelScale
		{
			get
			{
				return 525f;
			}
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06003F8D RID: 16269 RVA: 0x00196DF7 File Offset: 0x00194FF7
		public override TISpaceGameState location
		{
			get
			{
				if (!this.IsBase)
				{
					return base.orbitState;
				}
				return this.habSite;
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06003F8E RID: 16270 RVA: 0x00196E0E File Offset: 0x0019500E
		public int maxCouncilors
		{
			get
			{
				if (!this.anyCoreCompleted)
				{
					return 0;
				}
				return (2 + this.numCompletedModules) * ((this.tier - 1) * 20);
			}
		}

		// Token: 0x06003F8F RID: 16271 RVA: 0x00196E30 File Offset: 0x00195030
		public bool HasAnyFunctionalModules(bool skipCoreModule = false)
		{
			return this.sectors.Any<TISectorState>((TISectorState x) => x.HasAnyFunctionalModules(skipCoreModule));
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06003F90 RID: 16272 RVA: 0x00196E61 File Offset: 0x00195061
		public bool irradiated
		{
			get
			{
				if (!this.IsStation)
				{
					return this.habSite.irradiated;
				}
				return base.orbitState.irradiated;
			}
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06003F91 RID: 16273 RVA: 0x00196E82 File Offset: 0x00195082
		public float irradiatedMultiplier
		{
			get
			{
				return TIHabState.GetIrradiatedMultiplier(this.location);
			}
		}

		// Token: 0x06003F92 RID: 16274 RVA: 0x00196E8F File Offset: 0x0019508F
		public static bool IsMineSlot(int sector, int slot, HabType habType)
		{
			return habType == HabType.Base && sector == 0 && slot == 1;
		}

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06003F93 RID: 16275 RVA: 0x00196E9E File Offset: 0x0019509E
		public double localGravity_gs
		{
			get
			{
				if (!this.IsBase || !(this.habSite != null))
				{
					return 0.0;
				}
				return this.habSite.surfaceGravity_g;
			}
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06003F94 RID: 16276 RVA: 0x00196ECB File Offset: 0x001950CB
		public override double mass_kg
		{
			get
			{
				return (double)this.AllModules().Sum<TIHabModuleState>((TIHabModuleState x) => x.moduleTemplate.Mass_tons(this.irradiatedMultiplier, this.ref_spaceBody, this.ref_naturalSpaceObject, base.faction) * 1000f);
			}
		}

		// Token: 0x06003F95 RID: 16277 RVA: 0x00196EE5 File Offset: 0x001950E5
		public TIHabModuleState GetModule(int sector, int moduleNum)
		{
			return this.sectors[sector].habModules[moduleNum];
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06003F96 RID: 16278 RVA: 0x00196EFE File Offset: 0x001950FE
		public bool decommissioning
		{
			get
			{
				return this.coreModule.decommissioning;
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06003F97 RID: 16279 RVA: 0x00196F0C File Offset: 0x0019510C
		public bool HasMine
		{
			get
			{
				return !this.sectors[0].habModules[1].empty && this.sectors[0].habModules[1].moduleTemplate.mine;
			}
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06003F98 RID: 16280 RVA: 0x00196F5A File Offset: 0x0019515A
		public bool HasMineFunctional
		{
			get
			{
				return this.HasMine && this.sectors[0].habModules[1].functional;
			}
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06003F99 RID: 16281 RVA: 0x00196F82 File Offset: 0x00195182
		public bool HasActiveMine
		{
			get
			{
				return this.HasMine && this.sectors[0].habModules[1].active;
			}
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06003F9A RID: 16282 RVA: 0x00196FAC File Offset: 0x001951AC
		public bool HasInactiveButPowerableMine
		{
			get
			{
				return this.HasMine && this.mine.okay && !this.mine.underConstruction && !this.mine.active && this.NetPower(false, false) >= -this.mine.moduleTemplate.ProspectivePower(this);
			}
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06003F9B RID: 16283 RVA: 0x00197009 File Offset: 0x00195209
		public TIHabModuleState mine
		{
			get
			{
				if (!this.IsBase)
				{
					return null;
				}
				return this.sectors[0].habModules[1];
			}
		}

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x06003F9C RID: 16284 RVA: 0x0019702C File Offset: 0x0019522C
		public int crew
		{
			get
			{
				return this.OkayModules().Sum<TIHabModuleState>((TIHabModuleState x) => x.crew);
			}
		}

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x06003F9D RID: 16285 RVA: 0x00197058 File Offset: 0x00195258
		public override TISpaceObjectState GetSunOrbitingRelatedObject
		{
			get
			{
				if (!this.IsBase)
				{
					return base.GetSunOrbitingRelatedObject;
				}
				return this.habSite.parentBody.GetSunOrbitingRelatedObject;
			}
		}

		// Token: 0x06003F9E RID: 16286 RVA: 0x0019707C File Offset: 0x0019527C
		public override float CombatRange_km()
		{
			float num = 0f;
			foreach (TIHabModuleState tihabModuleState in this.ActiveCombatModules())
			{
				float spaceCombatRange = tihabModuleState.GetSpaceCombatRange();
				if (spaceCombatRange > num)
				{
					num = spaceCombatRange;
				}
			}
			return num;
		}

		// Token: 0x06003F9F RID: 16287 RVA: 0x001970DC File Offset: 0x001952DC
		public int MissionControlCost(bool allowNegativeReturn, TIFactionState faction = null)
		{
			if (faction == null && this.coreFaction != null)
			{
				faction = this.coreFaction;
			}
			if (!allowNegativeReturn)
			{
				return Mathf.Max(-1 * (int)this.GetAnnualNetResourceIncome(faction, FactionResource.MissionControl), 0);
			}
			return -1 * (int)this.GetAnnualNetResourceIncome(faction, FactionResource.MissionControl);
		}

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x06003FA0 RID: 16288 RVA: 0x00197128 File Offset: 0x00195328
		public int maxTier
		{
			get
			{
				return this.ref_naturalSpaceObject.maxHabTier;
			}
		}

		// Token: 0x06003FA1 RID: 16289 RVA: 0x00197135 File Offset: 0x00195335
		public static int maxModules(int tier)
		{
			switch (tier)
			{
			default:
				return 5;
			case 2:
				return 13;
			case 3:
				return 21;
			}
		}

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x06003FA2 RID: 16290 RVA: 0x00197154 File Offset: 0x00195354
		public string LocationName
		{
			get
			{
				if (this.IsStation)
				{
					return base.orbitState.displayName;
				}
				if (!this.IsBase)
				{
					return string.Empty;
				}
				if (this.habSite.parentBody.isaMoon)
				{
					return Loc.T("UI.Habs.ExtendedBaseLocationName", new object[]
					{
						this.habSite.displayName,
						this.habSite.parentBody.displayName,
						this.habSite.parentBody.barycenter.displayName
					});
				}
				return Loc.T("UI.Habs.BaseLocationName", new object[]
				{
					this.habSite.displayName,
					this.habSite.parentBody.displayName,
					this.habSite.parentBody.barycenter.displayName
				});
			}
		}

		// Token: 0x06003FA3 RID: 16291 RVA: 0x0019722C File Offset: 0x0019542C
		public static bool IsModuleAllowedForHab(TIFactionState faction, TIGameState location, TIHabModuleTemplate moduleTemplate, IEnumerable<TIHabModuleTemplate> existingModules = null, bool skipOnePerHabUpgradeCheckForDowngrade = false)
		{
			HabType habType = ((location.ref_habSite != null) ? HabType.Base : HabType.Station);
			int num;
			if (location.isHabState && existingModules == null)
			{
				existingModules = from x in location.ref_hab.OkayModules()
					select x.moduleTemplate;
				num = location.ref_hab.tier;
			}
			else
			{
				int? num2;
				if (existingModules == null)
				{
					num2 = null;
				}
				else
				{
					TIHabModuleTemplate tihabModuleTemplate = existingModules.FirstOrDefault<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.coreModule);
					num2 = ((tihabModuleTemplate != null) ? new int?(tihabModuleTemplate.tier) : null);
				}
				int? num3 = num2;
				num = num3.GetValueOrDefault();
			}
			int num4 = num;
			if (num4 == 0)
			{
				if (habType == HabType.Base)
				{
					num4 = faction.MaxBaseTier;
				}
				else
				{
					num4 = faction.MaxStationTier;
				}
			}
			if (moduleTemplate.onePerHab)
			{
				TIHabModuleTemplate tihabModuleTemplate2 = existingModules.FirstOrDefault<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.SharesUpgradePath(moduleTemplate));
				if (tihabModuleTemplate2 != null && (skipOnePerHabUpgradeCheckForDowngrade || tihabModuleTemplate2.tier >= moduleTemplate.tier))
				{
					return false;
				}
			}
			bool? flag;
			if (existingModules == null)
			{
				flag = null;
			}
			else
			{
				TIHabModuleTemplate tihabModuleTemplate3 = existingModules.FirstOrDefault<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.coreModule);
				flag = ((tihabModuleTemplate3 != null) ? new bool?(tihabModuleTemplate3.automated) : null);
			}
			bool? flag2 = flag;
			bool valueOrDefault = flag2.GetValueOrDefault();
			return moduleTemplate.tier <= location.ref_naturalSpaceObject.maxHabTier && ((!moduleTemplate.coreModule && moduleTemplate.tier <= num4) || (moduleTemplate.coreModule && moduleTemplate.tier > num)) && moduleTemplate.IsForHabType(habType) && moduleTemplate.automated == valueOrDefault && moduleTemplate.FactionCanBuild(faction) && moduleTemplate.AllowedLocation(location, location.isHabState ? location.ref_hab : null);
		}

		// Token: 0x06003FA4 RID: 16292 RVA: 0x0019744F File Offset: 0x0019564F
		public bool IsModuleAllowedForThisHab(TIFactionState faction, TIHabModuleTemplate moduleTemplate, bool downGradingOnePerHabModule = false)
		{
			return TIHabState.IsModuleAllowedForHab(faction, this, moduleTemplate, null, downGradingOnePerHabModule);
		}

		// Token: 0x06003FA5 RID: 16293 RVA: 0x0019745C File Offset: 0x0019565C
		public List<TIHabModuleTemplate> AllowedModules(TIFactionState faction)
		{
			if (!this.decommissioning && !this.underBombardment && !this.underAssault)
			{
				return TemplateManager.HabModuleTemplates.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => this.IsModuleAllowedForThisHab(faction, x, false)).ToList<TIHabModuleTemplate>();
			}
			return new List<TIHabModuleTemplate>();
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06003FA6 RID: 16294 RVA: 0x001974B8 File Offset: 0x001956B8
		public double altitude
		{
			get
			{
				if (this.IsStation)
				{
					double num = base.orbitState.semiMajorAxis_km;
					if (this.barycenter.isSpaceBodyState)
					{
						num -= this.barycenter.meanRadius_km;
					}
					return num;
				}
				return 0.0;
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06003FA7 RID: 16295 RVA: 0x00197500 File Offset: 0x00195700
		public string description
		{
			get
			{
				if (this.IsStation)
				{
					switch (this.tier)
					{
					case 1:
						return Loc.T("UI.Habs.Tier1Station");
					case 2:
						return Loc.T("UI.Habs.Tier2Station");
					case 3:
						return Loc.T("UI.Habs.Tier3Station");
					case 4:
						return Loc.T("UI.Habs.Tier4Station");
					}
				}
				else
				{
					switch (this.tier)
					{
					case 1:
						return Loc.T("UI.Habs.Tier1Base");
					case 2:
						return Loc.T("UI.Habs.Tier2Base");
					case 3:
						return Loc.T("UI.Habs.Tier3Base");
					case 4:
						return Loc.T("UI.Habs.Tier4Base");
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x06003FA8 RID: 16296 RVA: 0x001975B4 File Offset: 0x001957B4
		public bool ModuleFunctioning(TIHabModuleTemplate moduleTemplate, bool includeUpgradePrereqs = false)
		{
			foreach (TIHabModuleState tihabModuleState in this.FunctionalModules())
			{
				if (tihabModuleState.moduleTemplate == moduleTemplate || (includeUpgradePrereqs && tihabModuleState.moduleTemplate.UpgradesTo == moduleTemplate))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003FA9 RID: 16297 RVA: 0x00197624 File Offset: 0x00195824
		public bool ModuleUpgradePrereqModuleAlreadyOnHab(TIHabModuleTemplate candidateUpgradeModuleTemplate)
		{
			if (candidateUpgradeModuleTemplate.UpgradesFrom == null)
			{
				return false;
			}
			using (List<TIHabModuleState>.Enumerator enumerator = this.CompletedModules().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.moduleTemplate == candidateUpgradeModuleTemplate.UpgradesFrom)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06003FAA RID: 16298 RVA: 0x00197690 File Offset: 0x00195890
		public bool HasAnyActiveModuleInUpgradeChain(TIHabModuleTemplate moduleTemplate)
		{
			foreach (TIHabModuleState tihabModuleState in this.ActiveModules())
			{
				if (tihabModuleState.moduleTemplate == moduleTemplate)
				{
					return true;
				}
				switch (moduleTemplate.tier)
				{
				case 1:
				{
					if (tihabModuleState.moduleTemplate.UpgradesFrom == moduleTemplate)
					{
						return true;
					}
					TIHabModuleTemplate upgradesFrom = tihabModuleState.moduleTemplate.UpgradesFrom;
					if (((upgradesFrom != null) ? upgradesFrom.UpgradesFrom : null) == moduleTemplate)
					{
						return true;
					}
					break;
				}
				case 2:
					if (tihabModuleState.moduleTemplate.UpgradesFrom == moduleTemplate)
					{
						return true;
					}
					if (tihabModuleState.moduleTemplate.UpgradesTo == moduleTemplate)
					{
						return true;
					}
					break;
				case 3:
				{
					if (tihabModuleState.moduleTemplate.UpgradesTo == moduleTemplate)
					{
						return true;
					}
					TIHabModuleTemplate upgradesTo = tihabModuleState.moduleTemplate.UpgradesTo;
					if (((upgradesTo != null) ? upgradesTo.UpgradesTo : null) == moduleTemplate)
					{
						return true;
					}
					break;
				}
				}
			}
			return false;
		}

		// Token: 0x06003FAB RID: 16299 RVA: 0x0019779C File Offset: 0x0019599C
		public bool GetUpgradeModuleLocation(TIHabModuleTemplate candidateUpgradeModuleTemplate, out int sector, out int moduleSlot)
		{
			sector = -1;
			moduleSlot = -1;
			foreach (TIHabModuleState tihabModuleState in this.CompletedModules())
			{
				if (tihabModuleState.moduleTemplate == candidateUpgradeModuleTemplate.UpgradesFrom)
				{
					sector = tihabModuleState.sectorNum;
					moduleSlot = tihabModuleState.slot;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003FAC RID: 16300 RVA: 0x00197814 File Offset: 0x00195A14
		public bool OnlyUpgradeAllowed(TIHabModuleTemplate moduleTemplate)
		{
			if (moduleTemplate.onePerHab)
			{
				foreach (TIHabModuleState tihabModuleState in this.AllModules())
				{
					if (tihabModuleState.moduleTemplate == moduleTemplate)
					{
						return true;
					}
					switch (moduleTemplate.tier)
					{
					case 1:
					{
						if (tihabModuleState.moduleTemplate.UpgradesFrom == moduleTemplate)
						{
							return true;
						}
						TIHabModuleTemplate upgradesFrom = tihabModuleState.moduleTemplate.UpgradesFrom;
						if (((upgradesFrom != null) ? upgradesFrom.UpgradesFrom : null) == moduleTemplate)
						{
							return true;
						}
						break;
					}
					case 2:
						if (tihabModuleState.moduleTemplate.UpgradesFrom == moduleTemplate)
						{
							return true;
						}
						if (tihabModuleState.moduleTemplate.UpgradesTo == moduleTemplate)
						{
							return true;
						}
						break;
					case 3:
					{
						if (tihabModuleState.moduleTemplate.UpgradesTo == moduleTemplate)
						{
							return true;
						}
						TIHabModuleTemplate upgradesTo = tihabModuleState.moduleTemplate.UpgradesTo;
						if (((upgradesTo != null) ? upgradesTo.UpgradesTo : null) == moduleTemplate)
						{
							return true;
						}
						break;
					}
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06003FAD RID: 16301 RVA: 0x0019792C File Offset: 0x00195B2C
		public List<TIHabModuleState> ModulesElgibleForUpgradeTo(TIHabModuleTemplate candidateUpgradeModuleTemplate)
		{
			List<TIHabModuleState> list = new List<TIHabModuleState>();
			foreach (TIHabModuleState tihabModuleState in this.CompletedModules())
			{
				if (tihabModuleState.moduleTemplate == candidateUpgradeModuleTemplate.UpgradesFrom)
				{
					list.Add(tihabModuleState);
				}
			}
			return list;
		}

		// Token: 0x06003FAE RID: 16302 RVA: 0x00197994 File Offset: 0x00195B94
		public TIHabModuleState GetSlotForNewModule(TIHabModuleTemplate moduleTemplate, bool allowUpgrades = true, IEnumerable<TIHabModuleState> slots = null)
		{
			if (moduleTemplate.coreModule)
			{
				return this.CoreSlot;
			}
			if (moduleTemplate.mine)
			{
				return this.MineSlot;
			}
			if (slots == null)
			{
				slots = this.AllModules();
			}
			if (moduleTemplate.onePerHab)
			{
				TIHabModuleState tihabModuleState = slots.Where<TIHabModuleState>((TIHabModuleState x) => !x.empty).FirstOrDefault<TIHabModuleState>((TIHabModuleState x) => x.moduleTemplate.SharesUpgradePath(moduleTemplate));
				if (tihabModuleState != null)
				{
					return tihabModuleState;
				}
			}
			int num;
			int num2;
			if (allowUpgrades && this.GetUpgradeModuleLocation(moduleTemplate, out num, out num2))
			{
				return this.GetModule(num, num2);
			}
			return (from x in this.AvailableSlots()
				where x != this.CoreSlot && x != this.MineSlot
				select x).FirstOrDefault<TIHabModuleState>();
		}

		// Token: 0x06003FAF RID: 16303 RVA: 0x00197A71 File Offset: 0x00195C71
		public override float SpaceCombatValue()
		{
			return this.ActiveModules().Sum<TIHabModuleState>((TIHabModuleState x) => x.SpaceCombatValue());
		}

		// Token: 0x06003FB0 RID: 16304 RVA: 0x00197A9D File Offset: 0x00195C9D
		public float FleetTargetingBonus()
		{
			return this.ActiveModules().Sum<TIHabModuleState>((TIHabModuleState x) => x.FleetTargetingBonus());
		}

		// Token: 0x06003FB1 RID: 16305 RVA: 0x00197AC9 File Offset: 0x00195CC9
		public float FleetECMBonus()
		{
			return this.ActiveModules().Sum<TIHabModuleState>((TIHabModuleState x) => x.FleetECMBonus());
		}

		// Token: 0x06003FB2 RID: 16306 RVA: 0x00197AF5 File Offset: 0x00195CF5
		public float AggregateDefensiveScore_Station()
		{
			return this.PerceivedAggregateDefensiveScore_Station(null);
		}

		// Token: 0x06003FB3 RID: 16307 RVA: 0x00197B00 File Offset: 0x00195D00
		public float PerceivedAggregateDefensiveScore_Station(TIFactionState enemyFaction)
		{
			float num = this.SpaceCombatValue();
			float num2 = this.SpaceCombatValueFromDefendingFleets();
			if (enemyFaction != null)
			{
				num2 *= enemyFaction.GetPerceivedEnemyFleetStrengthFactor(base.faction);
			}
			float num3 = Mathf.Max(num, num2);
			if (num3 <= 0f)
			{
				return 0f;
			}
			return num3 * Mathf.Pow((num + num2) / num3, 0.25f);
		}

		// Token: 0x06003FB4 RID: 16308 RVA: 0x00197B5C File Offset: 0x00195D5C
		public bool IsSafeToVisit(TISpaceFleetState fleet)
		{
			float num = AIEvaluators.GetRiskAdjustedThreatLevelAtLocation(fleet.faction, this.location, true) * 1.2f;
			float num2 = fleet.SpaceCombatValue();
			if (fleet.faction.permanentAlly(base.faction))
			{
				num2 += this.SpaceCombatValue();
			}
			if (num2 > num)
			{
				return true;
			}
			if (base.ref_system.isEarth)
			{
				return true;
			}
			if ((from x in base.ref_system.habsInSystem
				where fleet.faction.permanentAlly(x.faction)
				where x.AllowsResupply(fleet.faction, false, false)
				select x).Any<TIHabState>())
			{
				return true;
			}
			return (from x in base.ref_system.habsInSystem
				where x.IsStation
				where x.faction.IsActiveHumanFaction
				where !GameStateManager.AlienFaction().permanentAlly(x.faction)
				select x.faction).Distinct<TIFactionState>().ToList<TIFactionState>().Count >= 3;
		}

		// Token: 0x06003FB5 RID: 16309 RVA: 0x00197CBC File Offset: 0x00195EBC
		public bool AllowsShipConstruction(TIFactionState faction = null, bool checkInactives = false, bool checkUnderConstruction = false)
		{
			if (faction == null || faction == this.coreFaction)
			{
				List<TIHabModuleState> list;
				if (checkUnderConstruction)
				{
					list = this.AllModules();
				}
				else
				{
					list = (checkInactives ? this.FunctionalModules() : this.ActiveModules());
				}
				using (List<TIHabModuleState>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.moduleTemplate.allowsShipConstruction)
						{
							return true;
						}
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06003FB6 RID: 16310 RVA: 0x00197D4C File Offset: 0x00195F4C
		public int ResupplySpeedDivisor()
		{
			int num = 0;
			foreach (TIHabModuleState tihabModuleState in this.ActiveModules())
			{
				if (tihabModuleState.moduleTemplate.allowsResupply)
				{
					if (tihabModuleState.moduleTemplate.allowsShipConstruction)
					{
						num += tihabModuleState.moduleTemplate.tier;
					}
					else
					{
						num += tihabModuleState.moduleTemplate.tier * 2;
					}
				}
			}
			return Mathf.Max(num, 1);
		}

		// Token: 0x06003FB7 RID: 16311 RVA: 0x00197DDC File Offset: 0x00195FDC
		public float DaysUntilCanStartResupply()
		{
			TIDateTime tidateTime = null;
			foreach (TISpaceFleetState tispaceFleetState in this.dockedFleets)
			{
				foreach (OperationData operationData in tispaceFleetState.CurrentOperations())
				{
					if (operationData.operation is ResupplyOperation && (tidateTime == null || operationData.completionDate > tidateTime))
					{
						tidateTime = operationData.completionDate;
					}
				}
			}
			if (tidateTime == null)
			{
				return 0f;
			}
			return (float)tidateTime.DifferenceInDays(TITimeState.Now());
		}

		// Token: 0x06003FB8 RID: 16312 RVA: 0x00197EAC File Offset: 0x001960AC
		public bool CanFullyRepairFleet(TISpaceFleetState fleet)
		{
			return fleet.faction == base.faction && fleet.ships.All<TISpaceShipState>((TISpaceShipState x) => this.CanFullyRepairShip(x));
		}

		// Token: 0x06003FB9 RID: 16313 RVA: 0x00197EDA File Offset: 0x001960DA
		public bool CanPartiallyRepairFleet(TISpaceFleetState fleet)
		{
			return fleet.faction == base.faction && fleet.ships.Any<TISpaceShipState>((TISpaceShipState x) => this.CanPartiallyRepairShip(x));
		}

		// Token: 0x06003FBA RID: 16314 RVA: 0x00197F08 File Offset: 0x00196108
		public bool CanPartiallyRepairShip(TISpaceShipState ship)
		{
			if (this.AllowsShipConstruction(ship.faction, false, false))
			{
				if (ship.DamagedSystems().Count <= 0)
				{
					if (!ship.armor.Values.Any<TISpaceShipState.ArmorData>((TISpaceShipState.ArmorData x) => x.damaged))
					{
						return ship.damagedParts.Any<DamagedShipPartData>((DamagedShipPartData x) => this.CanBuildAndRepairShipPart(x.module.moduleTemplate));
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06003FBB RID: 16315 RVA: 0x00197F7F File Offset: 0x0019617F
		private bool CanFullyRepairShip(TISpaceShipState ship)
		{
			return this.AllowsShipConstruction(ship.faction, false, false) && ship.damagedParts.All<DamagedShipPartData>((DamagedShipPartData x) => this.CanBuildAndRepairShipPart(x.module.moduleTemplate));
		}

		// Token: 0x06003FBC RID: 16316 RVA: 0x00197FAC File Offset: 0x001961AC
		public bool CanBuildAndRepairShipPart(TIShipPartTemplate part)
		{
			if (part.isUtilityModule)
			{
				if (part.ref_utilityModule.specialModuleRules.Contains(SpecialModuleRule.RepairOnlyWhenMarineModulePresent))
				{
					return this.ActiveSpecialAbilities(base.faction).Contains(HabModuleSpecialRule.RepairsMarineShipModules);
				}
				if (part.ref_utilityModule.specialModuleRules.Contains(SpecialModuleRule.RepairOnlyWhenConstructionModulePresent))
				{
					return this.ActiveSpecialAbilities(base.faction).Contains(HabModuleSpecialRule.RepairsHabKitShipModules);
				}
			}
			return true;
		}

		// Token: 0x06003FBD RID: 16317 RVA: 0x00198014 File Offset: 0x00196214
		public void CompleteShipConstruction(TISpaceShipState newShip, TISpaceShipState refitFrom = null)
		{
			foreach (ModuleDataEntry moduleDataEntry in newShip.utilityModules)
			{
				if (!this.CanBuildAndRepairShipPart(moduleDataEntry.moduleTemplate))
				{
					if (refitFrom != null)
					{
						newShip.SetPartDamage(moduleDataEntry, refitFrom.GetPartDamage(moduleDataEntry), false);
					}
					else
					{
						newShip.SetPartDamage(moduleDataEntry, 1f, false);
					}
				}
			}
		}

		// Token: 0x06003FBE RID: 16318 RVA: 0x00198098 File Offset: 0x00196298
		public int RepairSpeedDivisor()
		{
			int num = 0;
			foreach (TIHabModuleState tihabModuleState in this.ActiveModules())
			{
				if (tihabModuleState.moduleTemplate.allowsShipConstruction)
				{
					num += tihabModuleState.moduleTemplate.tier;
				}
			}
			return Mathf.Max(num, 1);
		}

		// Token: 0x06003FBF RID: 16319 RVA: 0x00198108 File Offset: 0x00196308
		public float DaysUntilCanStartRepair()
		{
			TIDateTime tidateTime = null;
			foreach (TISpaceFleetState tispaceFleetState in this.dockedFleets)
			{
				foreach (OperationData operationData in tispaceFleetState.CurrentOperations())
				{
					if (operationData.operation is RepairFleetOperation && (tidateTime == null || operationData.completionDate > tidateTime))
					{
						tidateTime = operationData.completionDate;
					}
				}
			}
			if (tidateTime == null)
			{
				return 0f;
			}
			return (float)tidateTime.DifferenceInDays(TITimeState.Now());
		}

		// Token: 0x06003FC0 RID: 16320 RVA: 0x001981D8 File Offset: 0x001963D8
		public bool AllowsResupply(TIFactionState checkingFaction, bool allowHumanTheft, bool checkInactives = false)
		{
			if (checkingFaction == this.coreFaction)
			{
				using (List<TIHabModuleState>.Enumerator enumerator = (checkInactives ? this.FunctionalModules() : this.ActiveModules()).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.moduleTemplate.allowsResupply)
						{
							return true;
						}
					}
				}
				return false;
			}
			if (allowHumanTheft)
			{
			}
			return false;
		}

		// Token: 0x06003FC1 RID: 16321 RVA: 0x00198254 File Offset: 0x00196454
		public void UpdateAllModuleConstructionTimes()
		{
			float moduleConstructionTimeModifier = this.GetModuleConstructionTimeModifier(false, null);
			foreach (TIHabModuleState tihabModuleState in this.UnderConstructionModules())
			{
				if (tihabModuleState.baseBuildDuration_days > 0f && moduleConstructionTimeModifier != tihabModuleState.appliedBuildConstructionBonus)
				{
					float num;
					float num2;
					if (this.gameTime.Now <= tihabModuleState.startBuildDate)
					{
						num = tihabModuleState.baseBuildDuration_days * tihabModuleState.appliedBuildConstructionBonus;
						num2 = tihabModuleState.baseBuildDuration_days * moduleConstructionTimeModifier;
					}
					else
					{
						num = (float)(tihabModuleState.completionDate - this.gameTime.Now).TotalDays;
						num2 = num / tihabModuleState.appliedBuildConstructionBonus * moduleConstructionTimeModifier;
					}
					tihabModuleState.ChangeFutureCompletionDate(num2 - num);
					tihabModuleState.appliedBuildConstructionBonus = moduleConstructionTimeModifier;
				}
			}
		}

		// Token: 0x06003FC2 RID: 16322 RVA: 0x00198338 File Offset: 0x00196538
		public float GetModuleConstructionTimeModifier(bool checkInactives = false, TIHabModuleState excludeModule = null)
		{
			float num = 1f;
			IEnumerable<TIHabModuleState> enumerable = (checkInactives ? this.FunctionalModules() : this.ActiveModules()).Where<TIHabModuleState>((TIHabModuleState x) => x.moduleTemplate.moduleConstructionSpeedModifier != 1f);
			List<TIHabModuleState> list;
			if (enumerable == null)
			{
				list = null;
			}
			else
			{
				list = enumerable.OrderBy<TIHabModuleState, float>((TIHabModuleState x) => x.moduleTemplate.moduleConstructionSpeedModifier).ToList<TIHabModuleState>();
			}
			float num2 = 1f;
			foreach (TIHabModuleState tihabModuleState in list)
			{
				if (tihabModuleState != excludeModule)
				{
					float moduleConstructionSpeedModifier = tihabModuleState.moduleTemplate.moduleConstructionSpeedModifier;
					if (moduleConstructionSpeedModifier > 0f)
					{
						if (moduleConstructionSpeedModifier < 1f)
						{
							float num3 = (1f - tihabModuleState.moduleTemplate.moduleConstructionSpeedModifier) / (num2 * num2);
							num *= 1f - num3;
							num2 += 1f;
						}
						else
						{
							num *= tihabModuleState.moduleTemplate.moduleConstructionSpeedModifier;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06003FC3 RID: 16323 RVA: 0x00198454 File Offset: 0x00196654
		public bool DropTroops(TIFactionState faction)
		{
			if (faction == base.faction)
			{
				return this.ActiveModules().Any<TIHabModuleState>((TIHabModuleState x) => x.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.DropTroops));
			}
			return false;
		}

		// Token: 0x06003FC4 RID: 16324 RVA: 0x00198490 File Offset: 0x00196690
		public List<HabModuleSpecialRule> ActiveSpecialAbilities(TIFactionState faction)
		{
			return this.ActiveModules().SelectMany<TIHabModuleState, HabModuleSpecialRule>((TIHabModuleState x) => x.moduleTemplate.SpecialRules).Distinct<HabModuleSpecialRule>()
				.ToList<HabModuleSpecialRule>();
		}

		// Token: 0x06003FC5 RID: 16325 RVA: 0x001984C6 File Offset: 0x001966C6
		public List<HabModuleSpecialRule> SpecialAbilities(TIFactionState faction)
		{
			return this.FunctionalModules().SelectMany<TIHabModuleState, HabModuleSpecialRule>((TIHabModuleState x) => x.moduleTemplate.SpecialRules).Distinct<HabModuleSpecialRule>()
				.ToList<HabModuleSpecialRule>();
		}

		// Token: 0x06003FC6 RID: 16326 RVA: 0x001984FC File Offset: 0x001966FC
		public List<TISpaceShipTemplate> ShipsBeingBuiltAtHab(TIFactionState faction)
		{
			List<TISpaceShipTemplate> list = new List<TISpaceShipTemplate>();
			foreach (TIHabModuleState tihabModuleState in faction.nShipyardQueues.Keys.Where<TIHabModuleState>((TIHabModuleState x) => x.hab == this).ToList<TIHabModuleState>())
			{
				List<ShipConstructionQueueItem> list2 = faction.nShipyardQueues[tihabModuleState];
				if (list2.Count > 0 && list2[0].costPaid)
				{
					list.Add(faction.nShipyardQueues[tihabModuleState][0].shipDesign);
				}
			}
			return list;
		}

		// Token: 0x06003FC7 RID: 16327 RVA: 0x001985AC File Offset: 0x001967AC
		public IEnumerable<ShipConstructionQueueItem> AllShipConstructionQueueItems(TIFactionState faction)
		{
			return this.CompletedShipyards().SelectMany<TIHabModuleState, ShipConstructionQueueItem>(delegate(TIHabModuleState shipyard)
			{
				List<ShipConstructionQueueItem> list;
				if (faction.nShipyardQueues.TryGetValue(shipyard, out list))
				{
					return list;
				}
				return Enumerable.Empty<ShipConstructionQueueItem>();
			});
		}

		// Token: 0x06003FC8 RID: 16328 RVA: 0x001985E0 File Offset: 0x001967E0
		public bool HasResourceIncomeForFaction(FactionResource resource, TIFactionState faction)
		{
			foreach (TISectorState tisectorState in this.sectors)
			{
				if (tisectorState.faction == faction && tisectorState.HasIncome(resource))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003FC9 RID: 16329 RVA: 0x0019864C File Offset: 0x0019684C
		public bool AtLeastOneSectorHasIncome(FactionResource resource)
		{
			for (int i = 0; i < this.sectors.Count; i++)
			{
				if (this.sectors[i].HasIncome(resource))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003FCA RID: 16330 RVA: 0x00198688 File Offset: 0x00196888
		public float GetNetTechBonusByFaction(TechCategory category, TIFactionState faction, bool includeInactives)
		{
			float num = 0f;
			if (this.coreFaction == faction)
			{
				foreach (TIHabModuleState tihabModuleState in (includeInactives ? this.FunctionalModules() : this.ActiveModules()))
				{
					num += tihabModuleState.moduleTemplate.GetTechBonusByCategory(category);
				}
			}
			return num;
		}

		// Token: 0x06003FCB RID: 16331 RVA: 0x00198704 File Offset: 0x00196904
		public bool AtLeastOneCoreSectorHasTechBonus(TechCategory techCategory, bool includeInactives)
		{
			using (List<TIHabModuleState>.Enumerator enumerator = (includeInactives ? this.FunctionalModules() : this.ActiveModules()).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.moduleTemplate.GetTechBonusByCategory(techCategory) > 0f)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06003FCC RID: 16332 RVA: 0x00198774 File Offset: 0x00196974
		public static float GetIrradiatedMultiplier(TISpaceGameState location)
		{
			TIOrbitState tiorbitState = location as TIOrbitState;
			if (tiorbitState != null)
			{
				return tiorbitState.irradiatedValue;
			}
			TIHabSiteState tihabSiteState = location as TIHabSiteState;
			if (tihabSiteState != null)
			{
				return tihabSiteState.parentBody.irradiatedMultiplier;
			}
			if (location.ref_spaceBody != null)
			{
				return location.ref_spaceBody.irradiatedMultiplier;
			}
			return 1f;
		}

		// Token: 0x06003FCD RID: 16333 RVA: 0x001987C8 File Offset: 0x001969C8
		public override void InitWithTemplate(TIDataTemplate rawTemplate)
		{
			TIHabTemplate tihabTemplate = rawTemplate as TIHabTemplate;
			this.templateName = tihabTemplate.dataName;
			this.SetDisplayName(tihabTemplate.displayName);
			this.tier = tihabTemplate.tier;
			this.habType = tihabTemplate.habType;
			this.sectors = new List<TISectorState>();
			this.councilorsOnBoard = new List<TICouncilorState>();
			base.epoch_DateTime = new TIDateTime();
			this.dockedFleets = new List<TISpaceFleetState>();
			this.createdFromTemplate = true;
		}

		// Token: 0x06003FCE RID: 16334 RVA: 0x00198840 File Offset: 0x00196A40
		public override void PostGameStateCreateInit_OnCreationOnly_1()
		{
			if (this.gameTime == null)
			{
				this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			}
			if (!this.gameStateSubjectCreated && this.createdFromTemplate)
			{
				int num = 0;
				if (base.faction == null)
				{
					base.faction = GameStateManager.FindByTemplate<TIFactionState>(this.template.sectors[0].faction, false);
				}
				foreach (SectorTemplate sectorTemplate in this.template.sectors)
				{
					TIFactionState tifactionState = GameStateManager.FindByTemplate<TIFactionState>(sectorTemplate.faction, false);
					if (tifactionState == null && !string.IsNullOrEmpty(sectorTemplate.faction))
					{
						if (num == 0)
						{
							Dictionary<TIFactionState, int> numHabs = GameStateManager.AllHumanFactions().ToDictionary<TIFactionState, TIFactionState, int>((TIFactionState x) => x, (TIFactionState x) => x.habs.Count);
							int min = numHabs.Values.Min();
							base.faction = numHabs.Keys.Where<TIFactionState>((TIFactionState x) => numHabs[x] == min).SelectRandomItem<TIFactionState>();
							Log.Info(string.Concat(new string[]
							{
								"Config gives ",
								this.displayName,
								" to non-existent ",
								sectorTemplate.faction,
								". Giving to randomly selected NPC human faction ",
								base.faction.displayName,
								" instead."
							}), Array.Empty<object>());
						}
						tifactionState = base.faction;
					}
					else if (num == 0)
					{
						base.faction = tifactionState;
					}
					this.InitializeSector(tifactionState, num);
					int num2 = 0;
					foreach (string text in sectorTemplate.habModuleNames)
					{
						if (!string.IsNullOrEmpty(text))
						{
							this.sectors[num].habModules[num2].SetCompletedModule(text, true);
						}
						num2++;
					}
					num++;
				}
				this.UpdateAllModuleConnectors();
			}
		}

		// Token: 0x06003FCF RID: 16335 RVA: 0x00198A70 File Offset: 0x00196C70
		public override void PostGlobalGameStateCreateInit_2()
		{
			base.PostGlobalGameStateCreateInit_2();
			if (!this.gameStateSubjectCreated)
			{
				if (this.IsStation)
				{
					TIOrbitState tiorbitState = GameStateManager.FindByTemplate<TIOrbitState>(this.template.orbitTemplateName, false);
					if (tiorbitState != null)
					{
						if (this.template.meanAnomalyAtEpoch_Deg == null)
						{
							base.SetRandomizedOrbitFromState(tiorbitState, true);
						}
						else
						{
							base.AssumeOrbitFromState(tiorbitState, this.template.MeanAnomalyAtEpoch_Rad, TITimeState.Now());
						}
					}
					else if (!string.IsNullOrEmpty(this.template.orbitTemplateName))
					{
						Log.Error("Bad orbitState " + this.template.orbitTemplateName + " defined in template " + this.template.dataName, Array.Empty<object>());
					}
				}
				else if (this.IsBase)
				{
					this.habSite = GameStateManager.FindByTemplate<TIHabSiteState>(this.template.habSite, false);
					if (this.habSite != null)
					{
						this.habSite.hab = this;
						this.barycenter = this.habSite.parentBody;
					}
				}
			}
			else
			{
				if (this.dockedFleets != null)
				{
					List<TISpaceFleetState> list = new List<TISpaceFleetState>(this.dockedFleets);
					bool flag = false;
					using (List<TISpaceFleetState>.Enumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							TISpaceFleetState fleet = enumerator.Current;
							if (fleet.faction == null || fleet.ships == null || fleet.ships.Count == 0 || fleet.dockedLocation != this)
							{
								Log.Warn("Bad fleet " + fleet.ID.ToString() + " at " + this.displayName, Array.Empty<object>());
								this.RemoveDockedFleet(fleet);
							}
							if (list.Where<TISpaceFleetState>((TISpaceFleetState x) => x == fleet).Count<TISpaceFleetState>() > 1)
							{
								Log.Error(string.Concat(new string[] { "Fleet ", fleet.displayName, " is registered docked at ", this.displayName, " multiple times. If you see this message in a game started in 0.2.07+, please report it." }), Array.Empty<object>());
								flag = true;
							}
						}
					}
					if (flag)
					{
						this.dockedFleets = this.dockedFleets.Distinct<TISpaceFleetState>().ToList<TISpaceFleetState>();
					}
				}
				foreach (TIHabModuleState tihabModuleState in this.CompletedModules())
				{
					if (tihabModuleState.isCombatModule)
					{
						tihabModuleState.SetSpaceCombatWeapons(this.ref_faction);
					}
				}
			}
			this.InitializeIncomes();
		}

		// Token: 0x06003FD0 RID: 16336 RVA: 0x00198D70 File Offset: 0x00196F70
		public override void PostAllStartUpInit_5()
		{
			bool flag = !this.gameStateSubjectCreated;
			this.OnHabCreated();
			if (this.createdFromTemplate)
			{
				TIGlobalValuesState.GlobalValues.CheckGlobalMilestoneOnHabFounding(this, true);
			}
			if (base.faction.player.isAI || flag)
			{
				this.UpdatePowerManagement(true, null, base.faction.player.isAI);
			}
			else if (this.NetPower(false, false) < 0)
			{
				this.UpdatePowerManagement(false, null, base.faction.player.isAI);
			}
			this.UpdateCurrentAnnualNetResourceIncomes(false);
			if (this.dockedFleets.Any<TISpaceFleetState>() && this.dockedFleets.Any<TISpaceFleetState>((TISpaceFleetState x) => !this.dockedFleets.First<TISpaceFleetState>().faction.permanentAlly(x.faction)))
			{
				foreach (TISpaceFleetState tispaceFleetState in this.dockedFleets.Where<TISpaceFleetState>((TISpaceFleetState x) => !base.faction.permanentAlly(x.faction)).ToList<TISpaceFleetState>())
				{
					Log.Error(string.Concat(new string[] { "Fleet ", tispaceFleetState.displayName, " is docked at ", this.displayName, " alongside enemy fleets. If you see this message in a game started in 0.2.07+, please report it." }), Array.Empty<object>());
					tispaceFleetState.DepartFromDockingLocation();
				}
			}
			this.enemyFleetInLineOfSight = new Dictionary<TISpaceFleetState, bool>();
			bool underBombardment = this.underBombardment;
			this.underBombardment = this.underBombardment && GameStateManager.IterateByClass<TISpaceFleetState>(false).Any<TISpaceFleetState>((TISpaceFleetState x) => x.bombardmentTarget == this);
			if (underBombardment != this.underBombardment)
			{
				Log.Error("Hab " + this.displayName + " recorded as under bombardment, but no fleet is bombarding it.", Array.Empty<object>());
			}
		}

		// Token: 0x06003FD1 RID: 16337 RVA: 0x00198F20 File Offset: 0x00197120
		public override void PostVisualizerCreationInit_7()
		{
			GameControl.eventManager.TriggerEvent(new HabCreated(this), null, new object[] { this, base.faction, this.ref_naturalSpaceObject, this.ref_habSite }.Where<object>((object x) => x != null).ToArray<object>());
		}

		// Token: 0x06003FD2 RID: 16338 RVA: 0x00198F8C File Offset: 0x0019718C
		public override void PostEverythingSaveRepair_8()
		{
			if (this.dockedFleets.Any<TISpaceFleetState>((TISpaceFleetState x) => !x.faction.permanentAlly(base.faction)))
			{
				if (this.ActiveModules().Any<TIHabModuleState>((TIHabModuleState x) => x.isCombatModule) && this.habType == HabType.Station)
				{
					this.dockedFleets.First<TISpaceFleetState>((TISpaceFleetState x) => !x.faction.permanentAlly(base.faction)).InitiateCombat(this.dockedFleets.FirstOrDefault<TISpaceFleetState>((TISpaceFleetState x) => x.faction.permanentAlly(base.faction)), this, false);
				}
			}
		}

		// Token: 0x06003FD3 RID: 16339 RVA: 0x0019901C File Offset: 0x0019721C
		public void InitializeNewHab(TIFactionState faction, TIGameState exactLocation, TIGameState founder, int tierSetting, float deliveryTime_days, List<string> additionalModuleNames = null)
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			this.tier = Mathf.Abs(tierSetting);
			this.habType = (exactLocation.isOrbitState ? HabType.Station : HabType.Base);
			this.createdFromTemplate = false;
			this.sectors = new List<TISectorState>();
			if (this.habType == HabType.Base && TIGlobalConfig.globalConfig.useSiteNameWhenNamingBases)
			{
				this.SetDisplayName(Loc.T("UI.Habs.BaseSiteName", new object[] { exactLocation.ref_habSite.displayName }));
			}
			else
			{
				this.SetDisplayName(TISpaceAssetState.GetRandomAssetName(this, faction));
			}
			base.faction = faction;
			this.InitializeSector(faction, 0);
			if (this.IsStation)
			{
				this.InitializeSector((this.tier >= 3) ? faction : null, 1);
				this.InitializeSector((this.tier >= 2) ? faction : null, 2);
				this.InitializeSector((this.tier >= 3) ? faction : null, 3);
				this.InitializeSector((this.tier >= 2) ? faction : null, 4);
				base.epoch_DateTime = new TIDateTime();
				if (!this.IsAlien())
				{
					switch (tierSetting)
					{
					case -1:
						this.ConstructFoundingModule("AutomatedPlatformCore", 0, 0, deliveryTime_days);
						break;
					case 1:
						this.ConstructFoundingModule("PlatformCore", 0, 0, deliveryTime_days);
						break;
					case 2:
						this.ConstructFoundingModule("OrbitalCore", 0, 0, deliveryTime_days);
						break;
					case 3:
						this.ConstructFoundingModule("RingCore", 0, 0, deliveryTime_days);
						break;
					}
				}
				else
				{
					switch (tierSetting)
					{
					case 1:
						this.ConstructFoundingModule("AlienPlatformCore", 0, 0, deliveryTime_days);
						break;
					case 2:
						this.ConstructFoundingModule("AlienOrbitalCore", 0, 0, deliveryTime_days);
						break;
					case 3:
						this.ConstructFoundingModule("AlienRingCore", 0, 0, deliveryTime_days);
						break;
					}
				}
				TIOrbitState ref_orbit = exactLocation.ref_orbit;
				base.SetRandomizedOrbitFromState(ref_orbit, true);
				if (founder.isSpaceFleetState)
				{
					this._meanAnomalyAtEpoch_Rad = ref_orbit.TestAndCorrectAnomalyToAvoidOverlap(this, founder.ref_fleet.meanAnomalyAtEpoch_Rad, false, true);
				}
				else
				{
					float circumference_km = ref_orbit.circumference_km;
					float desiredDistance = circumference_km / (float)(3 * ref_orbit.template.stationCapacity);
					Func<TIHabState, bool> <>9__1;
					for (int i = 0; i < 36; i++)
					{
						IEnumerable<TIHabState> stationsInOrbit = ref_orbit.stationsInOrbit;
						Func<TIHabState, bool> func;
						if ((func = <>9__1) == null)
						{
							func = (<>9__1 = (TIHabState x) => TISpaceObjectState.ExactDistanceBetweenTwoSpaceObjects_m(x, this) < (double)desiredDistance);
						}
						if (!stationsInOrbit.Any<TIHabState>(func))
						{
							break;
						}
						this._meanAnomalyAtEpoch_Rad += 0.08726000040769577;
					}
				}
				new List<TIFactionGoalState>();
				this.ringStruct = default(TIHabState.RingStruct);
			}
			else if (this.IsBase)
			{
				this.InitializeSector((this.tier >= 2) ? faction : null, 1);
				this.InitializeSector((this.tier >= 2) ? faction : null, 2);
				this.InitializeSector((this.tier >= 3) ? faction : null, 3);
				this.InitializeSector((this.tier >= 3) ? faction : null, 4);
				if (!this.IsAlien())
				{
					switch (tierSetting)
					{
					case -1:
						this.ConstructFoundingModule("AutomatedOutpostCore", 0, 0, deliveryTime_days);
						break;
					case 1:
						this.ConstructFoundingModule("OutpostCore", 0, 0, deliveryTime_days);
						break;
					case 2:
						this.ConstructFoundingModule("SettlementCore", 0, 0, deliveryTime_days);
						break;
					case 3:
						this.ConstructFoundingModule("ColonyCore", 0, 0, deliveryTime_days);
						break;
					}
				}
				else
				{
					switch (tierSetting)
					{
					case 1:
						this.ConstructFoundingModule("AlienOutpostCore", 0, 0, deliveryTime_days);
						break;
					case 2:
						this.ConstructFoundingModule("AlienSettlementCore", 0, 0, deliveryTime_days);
						break;
					case 3:
						this.ConstructFoundingModule("AlienColonyCore", 0, 0, deliveryTime_days);
						break;
					}
				}
				this.connStruct = default(TIHabState.BaseConnectionStruct);
				this.habSite = exactLocation.ref_habSite;
				this.habSite.hab = this;
				this.barycenter = this.habSite.parentBody;
			}
			if (additionalModuleNames != null)
			{
				int num = (this.IsBase ? 2 : 1);
				int num2 = 0;
				bool flag = false;
				foreach (string text in additionalModuleNames)
				{
					this.ConstructFoundingModule(text, num2, num++, deliveryTime_days);
					if (TemplateManager.Find<TIHabModuleTemplate>(text, false).SpecialRules.Contains(HabModuleSpecialRule.StaticHab))
					{
						flag = true;
					}
					if (num > this.sectors[num2].slots - 1)
					{
						foreach (TISectorState tisectorState in this.sectors)
						{
							if (tisectorState.active)
							{
								if (tisectorState.habModules.All<TIHabModuleState>((TIHabModuleState x) => x.empty))
								{
									num2 = this.sectors.IndexOf(tisectorState);
									break;
								}
							}
						}
						num = 0;
					}
				}
				if (flag)
				{
					this.staticHab = true;
				}
			}
			this.InitializeIncomes();
			this.OnHabCreated();
			if (this.IsStation && founder.isSpaceFleetState)
			{
				founder.ref_fleet.Dock(this, false);
			}
			GameControl.eventManager.TriggerEvent(new HabCreated(this), null, new object[] { this, faction, this.ref_naturalSpaceObject, this.ref_habSite }.Where<object>((object x) => x != null).ToArray<object>());
			this.councilorsOnBoard = new List<TICouncilorState>();
			this.UpdatePowerManagement(true, null, faction.player.isAI);
			this.CreateVisualizer(null);
		}

		// Token: 0x06003FD4 RID: 16340 RVA: 0x001995CC File Offset: 0x001977CC
		public override void CreateVisualizer(TIDataTemplate myTemplate)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.IsStation ? AssetCacheManager.stationPrefab : AssetCacheManager.basePrefab);
			gameObject.name = base.ID.ToString();
			gameObject.SetActive(false);
			if (this.IsStation)
			{
				HabComponent component = gameObject.GetComponent<HabComponent>();
				component.InitStation();
				HabModule3D habModule3D;
				component.modules.TryGetValue("S0_M0", out habModule3D);
				if (habModule3D != null)
				{
					habModule3D.HideModule();
				}
				base.controller = gameObject.GetComponent<SpaceObjectController>();
				base.controller.GetComponent<HabComponent>().Initialize(this);
				base.controller.Initialize(this);
				component.Update3DModel();
				GameControl.solarSystem.AddObject(gameObject, true);
				base.controller.modelLink = base.controller.gameObject.GetComponentOnChild<Transform>("Model").gameObject;
				base.controller.SetAmbientAudioClip();
				gameObject.GetComponentInChildren<HabModelController>().Initialize(this, true, base.controller);
				base.controller.modelLink.SetActive(false);
			}
			else
			{
				gameObject.GetComponent<HabComponent>().Initialize(this);
				GameControl.solarSystem.AddObject(gameObject, true);
				GameObject gameObject2 = this.habSite.parentBody.gameObjectLink;
				if (gameObject2 == null)
				{
					gameObject2 = GameObject.Find(this.habSite.parentBody.ID.ToString());
				}
				gameObject.transform.SetParent(gameObject2.transform);
				this.baseObject = gameObject;
			}
			gameObject.layer = LayerMask.NameToLayer("Solar System");
			gameObject.SetActive(true);
		}

		// Token: 0x06003FD5 RID: 16341 RVA: 0x0019975C File Offset: 0x0019795C
		public void InitializeSector(TIFactionState faction, int sectorNum)
		{
			TISectorState tisectorState = GameStateManager.CreateNewGameState<TISectorState>();
			tisectorState.Initialize();
			tisectorState.SetFaction(faction);
			tisectorState.hab = this;
			tisectorState.slots = ((this.sectors.Count == 0) ? 5 : 4);
			tisectorState.habModules = new List<TIHabModuleState>();
			tisectorState.sectorNum = sectorNum;
			this.sectors.Add(tisectorState);
			tisectorState.SetDisplayName();
			for (int i = 0; i < tisectorState.slots; i++)
			{
				TIHabModuleState tihabModuleState = GameStateManager.CreateNewGameState<TIHabModuleState>();
				tihabModuleState.InitializeEmpty(tisectorState, i);
				tisectorState.habModules.Add(tihabModuleState);
			}
		}

		// Token: 0x06003FD6 RID: 16342 RVA: 0x001997EC File Offset: 0x001979EC
		public void InitializeIncomes()
		{
			this.netAnnualIncomes = new Dictionary<TIFactionState, Dictionary<FactionResource, float>>();
			foreach (TIFactionState tifactionState in this.ref_factions)
			{
				this.netAnnualIncomes[tifactionState] = TIResourcesCost.habResources.ToDictionary<FactionResource, FactionResource, float>((FactionResource x) => x, (FactionResource value) => 0f);
			}
			this.administrationModuleModifier = 1f;
		}

		// Token: 0x06003FD7 RID: 16343 RVA: 0x001998A4 File Offset: 0x00197AA4
		public void OnHabCreated()
		{
			if (!this.gameStateSubjectCreated)
			{
				foreach (TIFactionState tifactionState in GameStateManager.AllFactions())
				{
					tifactionState.SetIntel(this, base.IntelOnCreation(tifactionState, this.sectors[0].faction), null, false);
				}
			}
			if (this.dockedFleets == null)
			{
				this.dockedFleets = new List<TISpaceFleetState>();
			}
			if (this.advisingCouncilors == null)
			{
				this.advisingCouncilors = new List<TICouncilorState>();
			}
			if (this.officersOnBoard == null)
			{
				this.officersOnBoard = (this.officersOnBoard = new List<TIOfficerState>());
			}
			this.gameStateSubjectCreated = true;
			Quaternion quaternion = Quaternion.Euler(Vector3.up - Vector3.forward);
			Vector3d zero = Vector3d.zero;
			if (this._dockedShipAbovePositions == null)
			{
				int i = 2;
				int num = 2;
				int num2 = 0;
				this._dockedShipAbovePositions = new TIConeLayoutState(in zero, in quaternion, in i, in num, in num2);
			}
			this.inEarthLEO = this.IsStation && base.orbitState.isEarthLEO;
		}

		// Token: 0x06003FD8 RID: 16344 RVA: 0x001999A4 File Offset: 0x00197BA4
		public void SetFaction(TIFactionState faction)
		{
			if (base.faction != faction)
			{
				if (base.faction.primaryHab == this)
				{
					base.faction.primaryHab = null;
				}
				foreach (TISpaceFleetState tispaceFleetState in base.faction.fleets)
				{
					tispaceFleetState.SetHomePort(null);
				}
				if (this.IsBase && !faction.Prospected(this.ref_habSite))
				{
					faction.ProspectSpaceBody(this.ref_spaceBody);
				}
			}
			base.faction = faction;
			if (!this.netAnnualIncomes.ContainsKey(faction))
			{
				this.netAnnualIncomes.Add(faction, new Dictionary<FactionResource, float>());
				this.netAnnualIncomes[faction] = TIResourcesCost.habResources.ToDictionary<FactionResource, FactionResource, float>((FactionResource x) => x, (FactionResource value) => 0f);
			}
			this.UpdateCurrentAnnualNetResourceIncomes(false);
			faction.SetResourceIncomeDataDirty();
		}

		// Token: 0x06003FD9 RID: 16345 RVA: 0x00199AD0 File Offset: 0x00197CD0
		public void SetCustomIconString(string iconString)
		{
			this.customHabIconResource = iconString;
			GameControl.eventManager.TriggerEvent(new HabSymbolAssigned(this), null, new object[] { this });
		}

		// Token: 0x06003FDA RID: 16346 RVA: 0x00199AF4 File Offset: 0x00197CF4
		public string CaptureHab(TIFactionState capturingFaction, int successLevel, bool traded = false, bool defected = false, Dictionary<TIFactionState, string> factionStrings = null)
		{
			if (base.faction != null && base.faction.AISavingTarget.active)
			{
				TIGameState location = base.faction.AISavingTarget.location;
				if (((location != null) ? location.ref_hab : null) == this)
				{
					base.faction.AIClearSavingTarget("Hab captured");
				}
			}
			if (this.SpaceCombatValue() > 0f)
			{
				foreach (TISpaceFleetState tispaceFleetState in this.dockedFleets.ToList<TISpaceFleetState>())
				{
					if (!capturingFaction.permanentAlly(tispaceFleetState.faction))
					{
						tispaceFleetState.DepartFromDockingLocation();
					}
				}
			}
			string empty = string.Empty;
			TIFactionState ref_faction = this.ref_faction;
			float num = this.GetNetCurrentMonthlyIncome(ref_faction, FactionResource.Research, true, false) * 12f;
			float netCurrentMonthlyIncome = this.GetNetCurrentMonthlyIncome(ref_faction, FactionResource.Research, true, false);
			List<TIProjectTemplate> list = ref_faction.StealableProjects(capturingFaction);
			List<TISpaceShipTemplate> list2 = this.ShipsBeingBuiltAtHab(ref_faction);
			bool flag = list2.Any<TISpaceShipTemplate>((TISpaceShipTemplate x) => x.requiresExotics);
			float num2 = 0f;
			float num3 = 0f;
			if (!this.IsAlien() && capturingFaction != GameStateManager.AlienFaction())
			{
				switch (successLevel)
				{
				case -1:
					capturingFaction.GainIntel(ref_faction, (float)(2 * this.tier), null, false);
					num3 = 0.5f;
					break;
				case 0:
					capturingFaction.GainIntel(ref_faction, (float)(5 * this.tier), null, false);
					num3 = 0.4f;
					break;
				case 1:
					capturingFaction.GainIntel(ref_faction, (float)(10 * this.tier), null, false);
					ref_faction.TransferResourceToFaction(num * 0.25f, FactionResource.Research, capturingFaction);
					num3 = 0.3f;
					break;
				case 2:
					capturingFaction.GainIntel(ref_faction, (float)(15 * this.tier), null, false);
					ref_faction.TransferResourceToFaction(num * 0.5f, FactionResource.Research, capturingFaction);
					this.ResolveDefendHabEffect(capturingFaction, 3);
					if (netCurrentMonthlyIncome > 0f && list.Count > 0)
					{
						TIProjectTemplate tiprojectTemplate = list.SelectRandomItem<TIProjectTemplate>();
						capturingFaction.OnProjectComplete(tiprojectTemplate, capturingFaction.GetSlotForProject(tiprojectTemplate), false, false);
					}
					break;
				case 3:
					capturingFaction.GainIntel(ref_faction, (float)(20 * this.tier), null, false);
					ref_faction.TransferResourceToFaction(num * 0.75f, FactionResource.Research, capturingFaction);
					if (netCurrentMonthlyIncome > 0f && list.Count > 0)
					{
						TIProjectTemplate tiprojectTemplate2 = list.SelectRandomItem<TIProjectTemplate>();
						capturingFaction.OnProjectComplete(tiprojectTemplate2, capturingFaction.GetSlotForProject(tiprojectTemplate2), false, false);
					}
					num3 = 0.1f;
					break;
				case 4:
					capturingFaction.GainIntel(ref_faction, (float)(30 * this.tier), null, false);
					ref_faction.TransferResourceToFaction(num, FactionResource.Research, capturingFaction);
					this.ResolveDefendHabEffect(capturingFaction, 6);
					if (netCurrentMonthlyIncome > 0f && list.Count > 0)
					{
						TIProjectTemplate tiprojectTemplate3 = list.SelectRandomItem<TIProjectTemplate>();
						capturingFaction.OnProjectComplete(tiprojectTemplate3, capturingFaction.GetSlotForProject(tiprojectTemplate3), false, false);
					}
					break;
				}
				List<TIHabModuleState> list3 = new List<TIHabModuleState>();
				foreach (TIHabModuleState tihabModuleState in this.AllModules())
				{
					if (tihabModuleState.decommissioning)
					{
						tihabModuleState.CancelDecommissionModule();
					}
				}
				foreach (TIHabModuleState tihabModuleState2 in this.OkayModules())
				{
					if (tihabModuleState2.moduleTemplate.objectiveModule)
					{
						list3.Add(tihabModuleState2);
					}
					else if (!tihabModuleState2.moduleTemplate.coreModule && (successLevel == 3 || successLevel <= 1))
					{
						if (tihabModuleState2.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.DropTroops))
						{
							list3.Add(tihabModuleState2);
						}
						else if (TIUtilities.RandomFloatValue() < num3)
						{
							list3.Add(tihabModuleState2);
						}
					}
				}
				int num4 = 0;
				int num5 = 0;
				foreach (TIHabModuleState tihabModuleState3 in list3)
				{
					this.DestroyModule(capturingFaction, tihabModuleState3, out num4, out num5, true, true, true, (float)(tihabModuleState3.okay ? 1 : 0), false, false, true);
				}
				base.faction.ResetPrimaryHab();
				if (num4 > 0)
				{
					capturingFaction.CommitAtrocity(num4, TIFactionState.AtrocityCause.DestroyedCivilianModules, false, 0.333f);
				}
				if (num5 > 0)
				{
					base.faction.CommitAtrocity(0, TIFactionState.AtrocityCause.LostCivilianModules, true, 0.333f);
				}
				foreach (TISectorState tisectorState in this.sectors)
				{
					if (tisectorState.faction != null)
					{
						tisectorState.SetFaction(capturingFaction);
					}
				}
				foreach (TISpaceFleetState tispaceFleetState2 in GameStateManager.IterateByClass<TISpaceFleetState>(true))
				{
					if (tispaceFleetState2.homeport == this && tispaceFleetState2.faction != capturingFaction)
					{
						tispaceFleetState2.SetHomePort(null);
					}
				}
				if (!traded)
				{
					if (defected)
					{
						TINotificationQueueState.LogHabDefected(this, capturingFaction, ref_faction, list3.Count > 0);
					}
					else
					{
						TINotificationQueueState.LogHabAcquired(this, capturingFaction, ref_faction, list3.Count > 0, successLevel == 3 || successLevel <= 1, successLevel <= 0, factionStrings);
					}
					TINotificationQueueState.LogOurHabControlled(ref_faction, capturingFaction, this);
					AIDailyFactionPlanner.AIReaction(AIReactionEvent.MyHabCaptured, this, ref_faction);
				}
				IEnumerable<TICouncilorState> enumerable = GameStateManager.IterateByClass<TICouncilorState>(false);
				Func<TICouncilorState, bool> <>9__1;
				Func<TICouncilorState, bool> func;
				if ((func = <>9__1) == null)
				{
					func = (<>9__1 = (TICouncilorState x) => x.faction != null && x.detained && x.location.ref_hab == this);
				}
				using (IEnumerator<TICouncilorState> enumerator5 = enumerable.Where<TICouncilorState>(func).GetEnumerator())
				{
					while (enumerator5.MoveNext())
					{
						TICouncilorState ticouncilorState = enumerator5.Current;
						ticouncilorState.ReleaseCouncilor(false);
					}
					goto IL_0733;
				}
			}
			bool flag2 = this.IsAlien();
			if (flag2)
			{
				List<HabModuleSpecialRule> list4 = this.ActiveSpecialAbilities(ref_faction);
				capturingFaction.CompleteMilestone(CampaignMilestone.AccessAlienTech);
				capturingFaction.CompleteMilestone(CampaignMilestone.AccessGriffinCorpus);
				capturingFaction.GainIntel(ref_faction, (float)(5 * (1 + successLevel) * this.tier), null, false);
				num2 += TemplateManager.global.ExoticsPerAlienHabTier * (float)this.tier * (float)(1 + successLevel) * (0.8f + TIUtilities.RandomRange(0f, 0.4f));
				flag = flag || num2 > 0f;
				if (this.tier >= 2)
				{
					capturingFaction.CompleteMilestone(CampaignMilestone.AccessHydraCorpus);
				}
				if (successLevel >= 3)
				{
					capturingFaction.CompleteMilestone(CampaignMilestone.AccessLiveGriffin);
				}
				if ((successLevel >= 3 && this.tier >= 2) || GameStateManager.AlienFaction().CouncilorsOnEarth.Count == 0)
				{
					capturingFaction.CompleteMilestone(CampaignMilestone.AccessLiveHydra);
				}
				if (list4.Contains(HabModuleSpecialRule.Griffins))
				{
					capturingFaction.CompleteMilestone(CampaignMilestone.AccessLiveGriffin);
				}
				if (list4.Contains(HabModuleSpecialRule.Salamanders))
				{
					capturingFaction.CompleteMilestone(CampaignMilestone.AccessSalamanderCorpus);
					capturingFaction.CompleteMilestone(CampaignMilestone.AccessLiveSalamander);
				}
				if (list4.Contains(HabModuleSpecialRule.WarDogs))
				{
					capturingFaction.CompleteMilestone(CampaignMilestone.AccessWarDogCorpus);
				}
				if (list2.Count > 0)
				{
					capturingFaction.CompleteMilestone(CampaignMilestone.AccessAlienShip);
				}
			}
			if (list2.Count > 0)
			{
				num2 += list2.Sum<TISpaceShipTemplate>((TISpaceShipTemplate x) => x.spaceResourceConstructionCost(false, null, false, true, false).GetSingleCostValue(FactionResource.Exotics) * Mathf.Clamp((float)successLevel / 4f, 0f, 1f));
				bool flag3 = flag || num2 > 0f;
			}
			this.DestroyHab(capturingFaction, (float)(2 + successLevel) / 10f, false, null, num2);
			if (flag2)
			{
				capturingFaction.FixAssessedAlienHateToActualValue();
			}
			IL_0733:
			ref_faction.FactionExposed(capturingFaction);
			capturingFaction.SetMissionControlUsageDataDirty();
			ref_faction.SetMissionControlUsageDataDirty();
			return empty;
		}

		// Token: 0x06003FDB RID: 16347 RVA: 0x0019A2A0 File Offset: 0x001984A0
		public TIHabModuleState SelectModuleToDestroy()
		{
			return (from x in this.OkayModules()
				where !x.ref_habModule.moduleTemplate.coreModule && !x.ref_habModule.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.AlienWormhole)
				select x).SelectRandomItem<TIHabModuleState>();
		}

		// Token: 0x06003FDC RID: 16348 RVA: 0x0019A2D1 File Offset: 0x001984D1
		public TIHabModuleState SelectModuleToDestroy_Marines()
		{
			return (from x in this.OkayModules()
				where x.ref_habModule.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.DropTroops)
				select x).SelectRandomItem<TIHabModuleState>();
		}

		// Token: 0x06003FDD RID: 16349 RVA: 0x0019A302 File Offset: 0x00198502
		public TIHabModuleState SelectModuleToDestroy_Power()
		{
			return (from x in this.OkayModules()
				where x.ref_habModule.moduleTemplate.powerSource
				select x).SelectRandomItem<TIHabModuleState>();
		}

		// Token: 0x06003FDE RID: 16350 RVA: 0x0019A333 File Offset: 0x00198533
		public IEnumerator DestroyModuleFromCombatDelayed(TIFactionState destroyer, TIHabModuleState moduleToDestroy, float delay)
		{
			yield return delay;
			this.DestroyModule(destroyer, moduleToDestroy, false, false, true, 0f, true, false);
			yield break;
		}

		// Token: 0x06003FDF RID: 16351 RVA: 0x0019A358 File Offset: 0x00198558
		public bool DestroyModule(TIFactionState destroyer, TIHabModuleState moduleToDestroy, bool suppressLogging = false, bool skipFullDestructioncheck = false, bool alwaysAlert = true, float hate = 0f, bool skipRepowerOrder = false, bool fromMission = false)
		{
			int num;
			int num2;
			return this.DestroyModule(destroyer, moduleToDestroy, out num, out num2, suppressLogging, skipFullDestructioncheck, alwaysAlert, hate, skipRepowerOrder, fromMission, false);
		}

		// Token: 0x06003FE0 RID: 16352 RVA: 0x0019A380 File Offset: 0x00198580
		public bool DestroyModule(TIFactionState destroyer, TIHabModuleState moduleToDestroy, out int accumulatedAtrocities_Killer, out int accumulatedAtrocities_Loser, bool suppressLogging = false, bool skipFullDestructioncheck = false, bool alwaysAlert = true, float hate = 0f, bool skipRepowerOrder = false, bool fromMission = false, bool dontProcessAtrocitiesLocally = false)
		{
			bool flag = false;
			accumulatedAtrocities_Killer = 0;
			accumulatedAtrocities_Loser = 0;
			if (moduleToDestroy.okay)
			{
				if (base.faction.IsAlienFaction && this == base.faction.primaryHab && moduleToDestroy.moduleTemplate != null && (moduleToDestroy.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.AlienWormhole) || moduleToDestroy.moduleTemplate.coreModule))
				{
					return false;
				}
				if (!suppressLogging)
				{
					if (moduleToDestroy.moduleTemplate.alertWorthy || alwaysAlert)
					{
						TINotificationQueueState.LogOurCriticalHabModuleDestroyed(moduleToDestroy, destroyer, hate, fromMission);
					}
					else
					{
						TINotificationQueueState.LogOurHabModuleDestroyed(moduleToDestroy, destroyer, hate, fromMission, "");
					}
				}
				if (moduleToDestroy.moduleTemplate.missionControl != 0)
				{
					moduleToDestroy.sector.faction.SetMissionControlUsageDataDirty();
				}
				if (destroyer != null && hate > 0f)
				{
					base.faction.GainFactionHate(destroyer, (float)moduleToDestroy.tier * TemplateManager.global.factionHateMultiplierPerModuleDestroyedPerTier, false, "Hab Module Destroyed", true);
					int num = moduleToDestroy.AtrocitiesToDestroy();
					int num2 = moduleToDestroy.AtrocitiesToLose();
					if (dontProcessAtrocitiesLocally)
					{
						accumulatedAtrocities_Killer += num;
						accumulatedAtrocities_Loser += num2;
					}
					else
					{
						if (num > 0)
						{
							destroyer.CommitAtrocity(num, TIFactionState.AtrocityCause.DestroyedCivilianModules, false, 0.333f);
						}
						if (num2 > 0)
						{
							base.faction.CommitAtrocity(0, TIFactionState.AtrocityCause.LostCivilianModules, true, 0.333f);
						}
					}
				}
				moduleToDestroy.DestroyModule();
				GameControl.eventManager.TriggerEvent(new HabModuleDestroyed(moduleToDestroy, TIGlobalValuesState.isSpaceCombatEnabled), null, new object[] { this });
				flag = true;
			}
			if (!skipFullDestructioncheck && this.OkayModules().Count == 0)
			{
				this.DestroyHab(destroyer, 0f, false, null, 0f);
				return true;
			}
			if (!skipRepowerOrder)
			{
				this.UpdatePowerManagement(false, null, base.faction.player.isAI);
				base.faction.ResetPrimaryHab();
			}
			return flag;
		}

		// Token: 0x06003FE1 RID: 16353 RVA: 0x0019A532 File Offset: 0x00198732
		public int AtrocitiesFromDestruction()
		{
			return this.FunctionalModules().Sum<TIHabModuleState>((TIHabModuleState x) => x.AtrocitiesToDestroy());
		}

		// Token: 0x06003FE2 RID: 16354 RVA: 0x0019A55E File Offset: 0x0019875E
		public int AtrocitiesFromLoss()
		{
			return this.FunctionalModules().Sum<TIHabModuleState>((TIHabModuleState x) => x.AtrocitiesToLose());
		}

		// Token: 0x06003FE3 RID: 16355 RVA: 0x0019A58A File Offset: 0x0019878A
		public void PostCombat()
		{
			this.UpdatePowerManagement(false, null, base.faction.player.isAI);
		}

		// Token: 0x06003FE4 RID: 16356 RVA: 0x0019A5A4 File Offset: 0x001987A4
		public bool CoreInTransit()
		{
			if (!this.anyCoreCompleted)
			{
				TIHabModuleState coreModule = this.coreModule;
				bool flag;
				if (coreModule == null)
				{
					flag = false;
				}
				else
				{
					DateTime startBuildDate = coreModule.startBuildDate;
					flag = true;
				}
				if (flag)
				{
					return new TIDateTime(this.coreModule.startBuildDate) > TITimeState.Now();
				}
			}
			return false;
		}

		// Token: 0x06003FE5 RID: 16357 RVA: 0x0019A5E0 File Offset: 0x001987E0
		public void DestroyHab(TIFactionState destroyer, float recoveryMultiplier, bool peacefulDecommission = false, TISpaceFleetState destroyingFleet = null, float bonusExotics = 0f)
		{
			TIFactionState faction = base.faction;
			int tier = this.tier;
			if (faction != null && faction.AISavingTarget.active)
			{
				TIGameState location = faction.AISavingTarget.location;
				if (((location != null) ? location.ref_hab : null) == this)
				{
					faction.AIClearSavingTarget("Hab destroyed");
				}
			}
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			if (!peacefulDecommission)
			{
				if (destroyer != null && destroyer != faction && recoveryMultiplier > 0f)
				{
					recoveryMultiplier = Mathf.Clamp(recoveryMultiplier, 0f, 1f);
					List<TIHabModuleState> list = this.FunctionalModules();
					if (faction.IsAlienFaction && this == faction.primaryHab)
					{
						list.RemoveAll((TIHabModuleState x) => x.moduleTemplate.coreModule);
						list.RemoveAll((TIHabModuleState x) => x.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.AlienWormhole));
					}
					foreach (TIHabModuleState tihabModuleState in list)
					{
						tiresourcesCost.SumCosts_NoDuration(tihabModuleState.moduleTemplate.BuildMaterials(this.irradiatedMultiplier, this.ref_spaceBody, this.ref_naturalSpaceObject, faction, recoveryMultiplier).ToResourcesCost(1f));
					}
					if (bonusExotics > 0f)
					{
						tiresourcesCost.AddCost(FactionResource.Exotics, bonusExotics, false);
					}
					tiresourcesCost.RefundCost(destroyer, "Hab Destruction Salvage");
				}
				new Dictionary<TISpaceFleetState, Vector3>().Keys.GetEnumerator();
				if (destroyer != faction)
				{
					faction.GainFactionHate(destroyer, 1f + TemplateManager.global.factionHateForHabDestructionOperationPerTier * (float)this.tier, false, "My hab destroyed", true);
				}
				if (!this.coreModule.moduleTemplate.automated && this.coreModule.priorModuleTemplate != null && !this.coreModule.priorModuleTemplate.automated)
				{
					TITraitTemplate.ProcessLoyaltyChangeFromTraits(faction, SpecialTraitRule.LoyaltyLossOnFactionHabDestroyedPerTier, this.tier);
				}
			}
			float num = 0f;
			bool flag = this.anyCoreCompleted;
			bool flag2 = !this.CoreInTransit();
			int num2 = 0;
			int num3 = 0;
			foreach (TIHabModuleState tihabModuleState2 in this.AllModules())
			{
				if (tihabModuleState2.functional)
				{
					num += (float)(tihabModuleState2.tier * tihabModuleState2.tier);
					if (tihabModuleState2.moduleTemplate.mine)
					{
						num += (float)tihabModuleState2.tier;
					}
					else if (tihabModuleState2.moduleTemplate.constructionModule)
					{
						num += (float)tihabModuleState2.tier;
					}
				}
				else if (tihabModuleState2.underConstruction)
				{
					if (tihabModuleState2.priorModuleTemplate != null)
					{
						num += (float)Mathf.Min(tihabModuleState2.tier * tihabModuleState2.tier, tihabModuleState2.priorModuleTemplate.tier * tihabModuleState2.priorModuleTemplate.tier);
					}
					else if (this.anyCoreCompleted)
					{
						num += (float)(tihabModuleState2.tier * tihabModuleState2.tier) / (16f * TemplateManager.global.AI_GetHateBurnoffFromKillingHabmodulesDivisor(faction.IsAlienFaction));
					}
				}
				int num4;
				bool flag3 = this.DestroyModule(destroyer, tihabModuleState2, out num4, out num2, true, true, true, 1f, false, false, true);
				num3 += num4;
				if (flag3)
				{
					TINotificationQueueState.CleanQueueOfArchivedState(tihabModuleState2, this.IsStation ? base.orbitState.ref_gameState : this.habSite.ref_gameState);
				}
			}
			if (num3 > 0)
			{
				destroyer.CommitAtrocity(num3, TIFactionState.AtrocityCause.DestroyedCivilianModules, false, 0.333f);
			}
			if (num2 > 0)
			{
				faction.CommitAtrocity(0, TIFactionState.AtrocityCause.LostCivilianModules, true, 0.333f);
			}
			if (faction.IsAlienFaction && this == faction.primaryHab)
			{
				TINotificationQueueState.LogHabDestroyed(this, destroyer, faction, tiresourcesCost);
				return;
			}
			TINotificationQueueState.CleanQueueOfArchivedState(this, this.IsStation ? base.orbitState.ref_gameState : this.habSite.ref_gameState);
			if (!peacefulDecommission && destroyer != null)
			{
				float num5;
				if (flag)
				{
					num5 = (float)this.tier;
				}
				else if (flag2)
				{
					num5 = (float)this.tier / 2f;
				}
				else
				{
					num5 = 0f;
				}
				destroyer.RegisterKill(this, Mathf.Max(num5, num / TemplateManager.global.AI_GetHateBurnoffFromKillingHabmodulesDivisor(destroyer.IsAlienFaction)));
			}
			TIFactionState[] array = GameStateManager.AllFactions();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].CleanStateFromGoalTargets(this);
			}
			if (this.underBombardment)
			{
				foreach (TISpaceFleetState tispaceFleetState in this.ref_spaceBody.fleetsInOrbit.Where<TISpaceFleetState>(delegate(TISpaceFleetState x)
				{
					TIGameState bombardmentTarget = x.bombardmentTarget;
					return ((bombardmentTarget != null) ? bombardmentTarget.ref_hab : null) == this;
				}))
				{
					tispaceFleetState.ForceEndBombardment(TISpaceFleetState.EndBombardmentReason.TargetDestroyed);
				}
			}
			foreach (TIMissionState timissionState in GameStateManager.AllActiveMissions())
			{
				if (timissionState.target.ref_hab == this && !GameStateManager.MissionPhase().currentlyResolvingMissions.Contains(timissionState))
				{
					timissionState.ResolveMission(TIMissionState.AbortReason.TargetHabDestroyed, "");
				}
			}
			foreach (TISpaceFleetState tispaceFleetState2 in this.dockedFleets)
			{
				tispaceFleetState2.ForceCancelCurrentOperations();
			}
			foreach (TISpaceFleetState tispaceFleetState3 in faction.fleets)
			{
				if (tispaceFleetState3.homeport == this)
				{
					tispaceFleetState3.SetHomePort(null);
				}
			}
			base.ArchiveState(true);
			List<TISpaceFleetState> list2 = new List<TISpaceFleetState>(this.dockedFleets);
			using (List<TICouncilorState>.Enumerator enumerator5 = GameStateManager.IterateByClass<TICouncilorState>(false).ToList<TICouncilorState>().GetEnumerator())
			{
				while (enumerator5.MoveNext())
				{
					TICouncilorState councilor = enumerator5.Current;
					if (this.councilorsOnBoard.Contains(councilor) || councilor.location == this)
					{
						if (councilor.faction == null)
						{
							councilor.Retire();
						}
						else
						{
							List<TISpaceFleetState> list3 = list2.Where<TISpaceFleetState>((TISpaceFleetState x) => x.faction == councilor.faction && x.ships.Count > 0).ToList<TISpaceFleetState>();
							if (list3.Count > 0)
							{
								councilor.SetLocation(list3.MaxBy<TISpaceFleetState, float>((TISpaceFleetState x) => x.currentDeltaV_kps).ships[0]);
							}
							else
							{
								bool flag4 = councilor.traits.Any<TITraitTemplate>((TITraitTemplate x) => x.specialTraitRule == SpecialTraitRule.Undercover);
								list3 = list2.Where<TISpaceFleetState>((TISpaceFleetState x) => !x.IsAlien()).ToList<TISpaceFleetState>();
								if (flag4 && list3.Count > 0)
								{
									councilor.SetLocation(list3.MaxBy<TISpaceFleetState, float>((TISpaceFleetState x) => x.currentDeltaV_kps).ships[0]);
								}
								else if (this.ref_spaceBody != null && (this.ref_spaceBody.isEarth || this.ref_spaceBody.isLuna))
								{
									councilor.SetLocation(GameStateManager.AllRegions().SelectRandomItem<TIRegionState>());
								}
								else if (!peacefulDecommission)
								{
									councilor.KillCouncilor(true, destroyer);
								}
								else
								{
									List<TIHabState> list4 = this.ref_naturalSpaceObject.habsInSystem.Where<TIHabState>((TIHabState x) => x != this).ToList<TIHabState>();
									if (list4.Count > 0)
									{
										List<TIHabState> list5 = list4.Where<TIHabState>((TIHabState x) => x.faction == councilor.faction).ToList<TIHabState>();
										if (list5.Count > 0)
										{
											councilor.SetLocation(list5.SelectRandomItem<TIHabState>());
										}
										else if (!councilor.isAlien)
										{
											List<TIHabState> list6 = list4.Where<TIHabState>((TIHabState x) => x.tier > 1).ToList<TIHabState>();
											if (list6.Count > 0)
											{
												councilor.SetLocation(list6.SelectRandomItem<TIHabState>());
											}
											else if (flag4)
											{
												councilor.SetLocation(list4.SelectRandomItem<TIHabState>());
											}
											else
											{
												councilor.KillCouncilor(false, null);
											}
										}
										else
										{
											councilor.KillCouncilor(false, null);
										}
									}
									else if (councilor.faction == faction || flag4 || this.tier > 1)
									{
										councilor.SetLocation(GameStateManager.AllRegions().SelectRandomItem<TIRegionState>());
									}
									else
									{
										councilor.KillCouncilor(false, null);
									}
								}
							}
						}
					}
				}
			}
			if (this.officersOnBoard.Count > 0)
			{
				if (!peacefulDecommission)
				{
					this.officersOnBoard.ToList<TIOfficerState>().ForEach(delegate(TIOfficerState x)
					{
						x.DeleteOfficer(true);
					});
				}
				else
				{
					foreach (TIOfficerState tiofficerState in this.officersOnBoard.ToList<TIOfficerState>())
					{
						if (!tiofficerState.Escape(false, false))
						{
							tiofficerState.DeleteOfficer(false);
						}
					}
				}
			}
			foreach (TISpaceFleetState tispaceFleetState4 in list2)
			{
				if (this.IsStation)
				{
					tispaceFleetState4.DepartFromDockingLocation();
					tispaceFleetState4.AssumeMatchingOrbitFromState(this, false);
					tispaceFleetState4.dockedLocation = null;
				}
				else
				{
					tispaceFleetState4.Land(this.habSite);
				}
			}
			if (!peacefulDecommission)
			{
				TINotificationQueueState.LogHabDestroyed(this, destroyer, faction, tiresourcesCost);
				TINotificationQueueState.LogOurHabDestroyed(this, destroyer, destroyingFleet);
				if (destroyer.IsAlienFaction)
				{
					GameStateManager.AllFactions().ToList<TIFactionState>().ForEach(delegate(TIFactionState x)
					{
						x.CompleteMilestone(CampaignMilestone.AliensAttackInSpace);
					});
				}
				faction.NeverForget(this, destroyer);
			}
			GameControl.eventManager.TriggerEvent(new HabDestroyed(this, list2.FirstOrDefault<TISpaceFleetState>()), null, new object[] { this, this.ref_naturalSpaceObject, this.ref_orbit, this.ref_habSite }.Where<object>((object x) => x != null).ToArray<object>());
			if (this.habSite != null)
			{
				this.habSite.hab = null;
			}
			if (base.orbitState != null)
			{
				base.orbitState.assetsInOrbit.Remove(this);
				if (!peacefulDecommission)
				{
					base.orbitState.DestroyedAssetsChange(tier);
				}
			}
			array = GameStateManager.AllFactions();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ExpireIntel(this, true);
			}
			foreach (TISpaceFleetState tispaceFleetState5 in GameStateManager.IterateByClass<TISpaceFleetState>(true))
			{
				int num6 = 100;
				Trajectory trajectory = tispaceFleetState5.trajectory;
				while (trajectory != null && num6 > 0)
				{
					num6--;
					if (trajectory.destination == this)
					{
						trajectory.DestinationDestroyed();
						if (tispaceFleetState5.inTransfer && tispaceFleetState5.trajectory == trajectory)
						{
							tispaceFleetState5.RefreshTrajectory();
							GameControl.eventManager.TriggerEvent(new StartFleetOperation(tispaceFleetState5, TemplateManager.Find<TIOperationTemplate>("TransferOperation", true), tispaceFleetState5.trajectory.destinationOrbit), null, new object[] { tispaceFleetState5 });
						}
					}
					trajectory = trajectory.nextTrajectory;
				}
				if (tispaceFleetState5.homeport == this)
				{
					tispaceFleetState5.SetHomePort(null);
				}
				if (tispaceFleetState5.dockedLocation == this)
				{
					if (this.IsStation)
					{
						tispaceFleetState5.dockedLocation = null;
						tispaceFleetState5.AssumeMatchingOrbitFromState(this, false);
					}
					else
					{
						tispaceFleetState5.Land(this.habSite);
					}
				}
			}
			foreach (TIHabModuleState tihabModuleState3 in new List<TIHabModuleState>(this.AllModuleStates()))
			{
				tihabModuleState3.ArchiveState(true);
				GameStateManager.RemoveGameState<TIHabModuleState>(tihabModuleState3.ID, false);
			}
			new List<TISectorState>(this.sectors);
			foreach (TISectorState tisectorState in this.sectors)
			{
				TIFactionState faction2 = tisectorState.faction;
				if (faction2 != null)
				{
					faction2.habSectors.Remove(tisectorState);
				}
				tisectorState.habModules.Clear();
				tisectorState.ArchiveState(true);
				GameStateManager.RemoveGameState<TISectorState>(tisectorState.ID, false);
			}
			this.habSite = null;
			this.anyCoreCompleted = false;
			this.sectors.Clear();
			faction.habs.Remove(this);
			GameStateManager.AllFactions().SelectMany<TIFactionState, TISpaceFleetState>((TIFactionState x) => x.fleets).ToList<TISpaceFleetState>()
				.ForEach(delegate(TISpaceFleetState x)
				{
					x.RemoveFailedAttackRecord(this);
				});
			faction.ResetPrimaryHab();
			if (this.IsStation)
			{
				base.gameObjectLink.Remove<HabBuildComponent>(false);
				base.gameObjectLink.GetComponent<HabComponent>().enabled = false;
				base.gameObjectLink.GetComponent<SpaceObjectComponent>().enabled = false;
				global::UnityEngine.Object.Destroy(this.baseObject, 5f);
				if (base.controller.orbitTrailLink != null)
				{
					global::UnityEngine.Object.Destroy(base.controller.orbitTrailLink);
				}
			}
			else
			{
				this.baseObject.GetComponent<HabBuildComponent>().enabled = false;
				if (peacefulDecommission)
				{
					this.baseObject.Remove<HabBuildComponent>(false);
					global::UnityEngine.Object.Destroy(this.baseObject, 5f);
				}
				else
				{
					this.baseObject.Remove<HabBuildComponent>(false);
					global::UnityEngine.Object.Destroy(this.baseObject);
				}
			}
			base.ArchiveState(true);
			GameStateManager.RemoveGameState<TIHabState>(base.ID, false);
			faction.SetMissionControlUsageDataDirty();
		}

		// Token: 0x06003FE6 RID: 16358 RVA: 0x0019B514 File Offset: 0x00199714
		public void BeginDecommissionModule(TIHabModuleState module)
		{
			GameControl.eventManager.TriggerEvent(new HabModuleDecommissionStatusChange(module), null, Array.Empty<object>());
			module.BeginDecomissionModule();
		}

		// Token: 0x06003FE7 RID: 16359 RVA: 0x0019B534 File Offset: 0x00199734
		public void CompleteDecommissionModule(TIHabModuleState module, bool clearPriorModule)
		{
			bool coreModule = module.moduleTemplate.coreModule;
			module.CompleteDecommissionModule(clearPriorModule);
			if (coreModule)
			{
				this.DecommissionHab();
				return;
			}
			this.UpdateAllModuleConnectors();
			this.ValidateLocalPopulationRequirementsForAllNearbyHabs();
			GameControl.eventManager.TriggerEvent(new HabModuleConstructionStatusChange(module), null, new object[]
			{
				module,
				module.sector,
				this,
				module.sector.faction
			});
			base.faction.ResetPrimaryHab();
		}

		// Token: 0x06003FE8 RID: 16360 RVA: 0x0019B5AC File Offset: 0x001997AC
		public TIResourcesCost DecommissionHabCost()
		{
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			foreach (TIHabModuleState tihabModuleState in this.OkayModules())
			{
				tiresourcesCost.SumCosts_NoDuration(tihabModuleState.DecommissionModuleCost());
			}
			tiresourcesCost.SetCompletionTime_Days(this.coreModule.DecommissionDuration_days());
			return tiresourcesCost;
		}

		// Token: 0x06003FE9 RID: 16361 RVA: 0x0019B61C File Offset: 0x0019981C
		public bool CanDecommissionHab()
		{
			return !this.decommissioning && !this.underBombardment && !this.underAssault;
		}

		// Token: 0x06003FEA RID: 16362 RVA: 0x0019B63C File Offset: 0x0019983C
		public TIResourcesCost DecommissionHabRefund()
		{
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			foreach (TIHabModuleState tihabModuleState in this.OkayModules())
			{
				tiresourcesCost.SumCosts_NoDuration(tihabModuleState.DecomissionModuleResourceRefund());
			}
			return tiresourcesCost;
		}

		// Token: 0x06003FEB RID: 16363 RVA: 0x0019B69C File Offset: 0x0019989C
		public void BeginDecommissionHab()
		{
			if (this.coreDefended)
			{
				this.ExpireDefense(false);
			}
			this.anyCoreCompleted = false;
			foreach (TIHabModuleState tihabModuleState in this.OkayModules())
			{
				this.BeginDecommissionModule(tihabModuleState);
			}
			GameControl.eventManager.TriggerEvent(new HabDecommissionStatusChange(this), null, Array.Empty<object>());
		}

		// Token: 0x06003FEC RID: 16364 RVA: 0x0019B71C File Offset: 0x0019991C
		public void DecommissionHab()
		{
			TINotificationQueueState.LogDecommissionHabComplete(this);
			this.DestroyHab(base.faction, 0f, true, null, 0f);
		}

		// Token: 0x06003FED RID: 16365 RVA: 0x0019B73C File Offset: 0x0019993C
		public void ConstructFoundingModule(string moduleTemplateName, int sector, int slot, float deliveryAndBuildTime_days)
		{
			TIHabModuleTemplate tihabModuleTemplate = TemplateManager.Find<TIHabModuleTemplate>(moduleTemplateName, false);
			if (tihabModuleTemplate.mine)
			{
				sector = 0;
				slot = 1;
			}
			if (deliveryAndBuildTime_days <= 0f)
			{
				deliveryAndBuildTime_days = tihabModuleTemplate.buildTime_Days * TIGlobalValuesState.GetHabModuleConstructionTimeSettingsModifier(base.faction);
			}
			this.sectors[sector].habModules[slot].InitiateConstructModule(moduleTemplateName, null, (double)deliveryAndBuildTime_days);
		}

		// Token: 0x06003FEE RID: 16366 RVA: 0x0019B7A0 File Offset: 0x001999A0
		public void InitiateModuleConstruction(TISectorState sector, int slot, TIHabModuleTemplate moduleTemplate, TIResourcesCost cost)
		{
			if (sector == null || sector.faction == null || sector.habModules == null || sector.habModules.Count <= slot)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				return;
			}
			TIHabModuleState tihabModuleState = sector.habModules[slot];
			if (tihabModuleState.hasModule)
			{
				if (tihabModuleState.active && !tihabModuleState.moduleTemplate.coreModule)
				{
					tihabModuleState.SetPowerStatus(false, false);
				}
				if (sector.faction.nShipyardQueues.ContainsKey(tihabModuleState) && !moduleTemplate.allowsShipConstruction)
				{
					sector.faction.RemoveShipyardFromFaction(tihabModuleState, true);
				}
				this.ValidateLocalPopulationRequirementsForAllNearbyHabs();
			}
			tihabModuleState.InitiateConstructModule(moduleTemplate.dataName, cost, (double)cost.completionTime_days);
			cost.PayCost(sector.faction, "Construct Hab Module");
			base.faction.RecordExpenditure(TIFactionState.Expenditure.HabConstruction, cost);
			this.UpdateAllModuleConnectors();
			this.UpdatePowerManagement(false, null, base.faction.player.isAI);
			if (!base.faction.IsAlienFaction)
			{
				foreach (TIObjectiveTemplate tiobjectiveTemplate in base.faction.GetObjectivesByTypeAndStatus(ObjectiveType.Campaign, ObjectiveStatus.Unlocked))
				{
					if (!string.IsNullOrEmpty(tiobjectiveTemplate.targetHabModuleName) && tihabModuleState.moduleTemplate == tiobjectiveTemplate.targetHabModuleTemplate)
					{
						base.faction.primaryHab = this;
					}
				}
			}
			GameControl.eventManager.TriggerEvent(new HabModuleConstructionStatusChange(tihabModuleState), null, new object[] { tihabModuleState, sector, this, sector.faction });
			if (moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.Solar_Power_Variable_Output))
			{
				base.faction.CompleteMilestone(CampaignMilestone.TutorialBuildStationPower);
			}
			if (moduleTemplate.incomeResearch_month > 0f && moduleTemplate.techBonuses.Length != 0)
			{
				base.faction.CompleteMilestone(CampaignMilestone.TutorialBuildStationLab);
			}
		}

		// Token: 0x06003FEF RID: 16367 RVA: 0x0019B980 File Offset: 0x00199B80
		public void CompleteModuleConstruction(TIHabModuleState module)
		{
			bool flag = false;
			if (module.moduleTemplate != null)
			{
				flag = module.ModulePower() >= 0 || this.EnoughPowerForModule(module);
			}
			module.CompleteConstruction(false);
			if (module.moduleTemplate != null)
			{
				module.SetPowerStatus(flag, false);
				if (module.moduleTemplate.coreModule)
				{
					this.UpdatePowerManagement(true, null, this.coreFaction.player.isAI);
				}
				else if (module.moduleTemplate.powerSource)
				{
					this.UpdatePowerManagement(true, module, this.coreFaction.player.isAI);
				}
				if (module.moduleTemplate.alertWorthy)
				{
					TINotificationQueueState.LogCriticalHabModuleComplete(module.sector, module.moduleTemplate);
				}
				else
				{
					TINotificationQueueState.LogHabModuleComplete(module.sector, module.moduleTemplate, "");
				}
				if (module.moduleTemplate.coreModule)
				{
					int tier = this.tier;
					this.tier = module.moduleTemplate.tier;
					if (this.IsStation)
					{
						if (tier == 1 && this.tier > 1)
						{
							this.sectors[2].SetFaction(this.sectors[0].faction);
							this.sectors[4].SetFaction(this.sectors[0].faction);
						}
						if (this.tier == 3 && tier < 3)
						{
							this.sectors[1].SetFaction(this.sectors[0].faction);
							this.sectors[3].SetFaction(this.sectors[0].faction);
						}
					}
					else
					{
						if (tier == 1 && this.tier > 1)
						{
							this.sectors[1].SetFaction(this.sectors[0].faction);
							this.sectors[2].SetFaction(this.sectors[0].faction);
						}
						if (this.tier == 3 && tier < 3)
						{
							this.sectors[3].SetFaction(this.sectors[0].faction);
							this.sectors[4].SetFaction(this.sectors[0].faction);
						}
					}
				}
			}
			if (base.faction.isActivePlayer && !this.barycenter.isEarth && !this.barycenter.GetSunOrbitingRelatedObject.isEarth && this.barycenter.Populous())
			{
				base.faction.UnlockAchievement("spacebodyPopulation");
			}
			module.sector.habModules[module.slot] = module;
			this.UpdateAllModuleConnectors();
			GameControl.eventManager.TriggerEvent(new HabModuleConstructionStatusChange(module), null, new object[]
			{
				module.sector,
				this,
				module.sector.faction
			});
		}

		// Token: 0x06003FF0 RID: 16368 RVA: 0x0019BC64 File Offset: 0x00199E64
		public void UpdateAllModuleConnectors()
		{
			for (int i = 0; i < this.sectors.Count; i++)
			{
				TISectorState tisectorState = this.sectors[i];
				for (int j = 0; j < tisectorState.habModules.Count; j++)
				{
					tisectorState.habModules[j] = TISectorState.UpdateModuleConnectorMap(this, tisectorState.habModules[j]);
				}
			}
			if (this.IsStation)
			{
				this.ringStruct = this.ActivateRings();
				return;
			}
			this.connStruct = this.ActivateBaseConnections();
		}

		// Token: 0x06003FF1 RID: 16369 RVA: 0x0019BCEC File Offset: 0x00199EEC
		public TIHabState.RingStruct ActivateRings()
		{
			TIHabState.RingStruct ringStruct = default(TIHabState.RingStruct);
			if (this.sectors[4].habModules[1].hasModule && this.sectors[1].habModules[3].hasModule)
			{
				ringStruct.NW = true;
			}
			if (this.sectors[4].habModules[3].hasModule && this.sectors[3].habModules[1].hasModule)
			{
				ringStruct.SW = true;
			}
			if (this.sectors[2].habModules[3].hasModule && this.sectors[1].habModules[1].hasModule)
			{
				ringStruct.NE = true;
			}
			if (this.sectors[2].habModules[1].hasModule && this.sectors[3].habModules[3].hasModule)
			{
				ringStruct.SE = true;
			}
			return ringStruct;
		}

		// Token: 0x06003FF2 RID: 16370 RVA: 0x0019BE14 File Offset: 0x0019A014
		public TIHabState.BaseConnectionStruct ActivateBaseConnections()
		{
			TIHabState.BaseConnectionStruct baseConnectionStruct = default(TIHabState.BaseConnectionStruct);
			if (this.sectors[0].habModules[1].hasModule)
			{
				baseConnectionStruct.C42 = false;
			}
			if (this.sectors[2].habModules[3].hasModule && this.sectors[4].habModules[2].hasModule)
			{
				baseConnectionStruct.C16 = true;
			}
			if (this.sectors[1].habModules[1].hasModule && this.sectors[3].habModules[2].hasModule)
			{
				baseConnectionStruct.C76 = true;
			}
			if (this.sectors[4].HasAnyModules())
			{
				baseConnectionStruct.C36 = true;
				baseConnectionStruct.C46 = true;
			}
			if (this.sectors[3].HasAnyModules())
			{
				baseConnectionStruct.C56 = true;
				baseConnectionStruct.C46 = true;
			}
			return baseConnectionStruct;
		}

		// Token: 0x06003FF3 RID: 16371 RVA: 0x0019BF20 File Offset: 0x0019A120
		public List<TIHabModuleState> RebuildCandidates()
		{
			List<TIHabModuleState> list = new List<TIHabModuleState>();
			List<TIHabModuleTemplate> list2 = this.AllowedModules(base.faction);
			foreach (TIHabModuleState tihabModuleState in this.AllModules())
			{
				if (tihabModuleState.destroyed && tihabModuleState.priorModuleTemplate != null && list2.Contains(tihabModuleState.priorModuleTemplate))
				{
					list.Add(tihabModuleState);
				}
			}
			return list;
		}

		// Token: 0x06003FF4 RID: 16372 RVA: 0x0019BFA8 File Offset: 0x0019A1A8
		public TIResourcesCost FullRebuildCost()
		{
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			foreach (TIHabModuleState tihabModuleState in this.RebuildCandidates())
			{
				tiresourcesCost.SumCosts_NoDuration(tihabModuleState.priorModuleTemplate.CostFromSpace(base.faction, this, false, false, 0, false));
			}
			return tiresourcesCost;
		}

		// Token: 0x06003FF5 RID: 16373 RVA: 0x0019C018 File Offset: 0x0019A218
		public List<TIHabModuleState> UpgradeCandidates()
		{
			List<TIHabModuleState> list = new List<TIHabModuleState>();
			if (this.underBombardment || this.underAssault || this.decommissioning)
			{
				return list;
			}
			foreach (TIHabModuleState tihabModuleState in this.AllModules())
			{
				if (tihabModuleState.CanUpgrade(base.faction))
				{
					list.Add(tihabModuleState);
				}
			}
			return list;
		}

		// Token: 0x06003FF6 RID: 16374 RVA: 0x0019C09C File Offset: 0x0019A29C
		public TIResourcesCost FullUpgradeCost()
		{
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			foreach (TIHabModuleState tihabModuleState in this.UpgradeCandidates())
			{
				tiresourcesCost.SumCosts_NoDuration(tihabModuleState.moduleTemplate.UpgradesTo.CostFromSpace(base.faction, this, true, false, 0, false));
			}
			return tiresourcesCost;
		}

		// Token: 0x06003FF7 RID: 16375 RVA: 0x0019C110 File Offset: 0x0019A310
		public List<TIHabModuleState> UpgradeCandidates(TIHabModuleTemplate template)
		{
			List<TIHabModuleState> list = new List<TIHabModuleState>();
			if (this.underAssault || this.underBombardment || this.decommissioning)
			{
				return list;
			}
			IEnumerable<TIHabModuleState> enumerable = this.AllModules();
			Func<TIHabModuleState, bool> <>9__0;
			Func<TIHabModuleState, bool> func;
			if ((func = <>9__0) == null)
			{
				func = (<>9__0 = (TIHabModuleState x) => x.moduleTemplate == template);
			}
			foreach (TIHabModuleState tihabModuleState in enumerable.Where<TIHabModuleState>(func))
			{
				if (tihabModuleState.CanUpgrade(base.faction))
				{
					list.Add(tihabModuleState);
				}
			}
			return list;
		}

		// Token: 0x06003FF8 RID: 16376 RVA: 0x0019C1C0 File Offset: 0x0019A3C0
		public TIResourcesCost FullUpgradeCost(TIHabModuleTemplate template, bool allowSubstitutions)
		{
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			foreach (TIHabModuleState tihabModuleState in this.UpgradeCandidates(template))
			{
				tiresourcesCost.SumCosts_NoDuration(tihabModuleState.moduleTemplate.UpgradesTo.CostFromSpace(base.faction, this, true, allowSubstitutions, 0, false));
			}
			return tiresourcesCost;
		}

		// Token: 0x06003FF9 RID: 16377 RVA: 0x0019C238 File Offset: 0x0019A438
		public TIHabTemplate ConvertToTemplate(TIFactionState faction)
		{
			TIHabTemplate tihabTemplate = new TIHabTemplate();
			tihabTemplate.RenameDataName(new StringBuilder(faction.templateName).Append("HabTemplate").Append(faction.savedHabDesigns).ToString());
			string tryDisplayName = Loc.T("UI.Habs.HabTemplateName", new object[] { this.displayName, this.description });
			if (faction.habDesigns.Any<TIHabTemplate>((TIHabTemplate x) => x.displayName == tryDisplayName))
			{
				tryDisplayName = new StringBuilder(tryDisplayName).Append("-").Append(TITimeState.Now().ToCustomDateString()).ToString();
				if (faction.habDesigns.Any<TIHabTemplate>((TIHabTemplate x) => x.displayName == tryDisplayName))
				{
					tryDisplayName = new StringBuilder(tryDisplayName).Append("-").Append(this.OkayModules().Count).ToString();
				}
				tihabTemplate.SetDisplayName(tryDisplayName);
			}
			else
			{
				tihabTemplate.SetDisplayName(tryDisplayName);
			}
			tihabTemplate.habType = this.habType;
			tihabTemplate.tier = this.coreModule.tier;
			tihabTemplate.alien = this.IsAlien();
			if (this.IsBase)
			{
				tihabTemplate.habSite = this.habSite.templateName;
			}
			else
			{
				tihabTemplate.orbitTemplateName = base.orbitState.templateName;
			}
			tihabTemplate.sectors = new SectorTemplate[5];
			for (int i = 0; i < this.sectors.Count; i++)
			{
				tihabTemplate.sectors[i].habModuleNames = new string[(i == 0) ? 5 : 4];
				for (int j = 0; j < this.sectors[i].habModules.Count; j++)
				{
					TIHabModuleState tihabModuleState = this.sectors[i].habModules[j];
					if (tihabModuleState.okay && tihabModuleState.moduleTemplate.FactionCanBuild(faction))
					{
						tihabTemplate.sectors[i].habModuleNames[j] = this.sectors[i].habModules[j].moduleTemplate.dataName;
					}
					else
					{
						tihabTemplate.sectors[i].habModuleNames[j] = string.Empty;
					}
				}
			}
			string text;
			if (tihabTemplate.IsValid(out text))
			{
				return tihabTemplate;
			}
			return null;
		}

		// Token: 0x06003FFA RID: 16378 RVA: 0x0019C4A7 File Offset: 0x0019A6A7
		public bool CanApplySavedTemplate(TIHabTemplate newTemplate)
		{
			return newTemplate.habType == this.habType && !this.underBombardment && !this.underAssault && !this.decommissioning;
		}

		// Token: 0x06003FFB RID: 16379 RVA: 0x0019C4D4 File Offset: 0x0019A6D4
		public List<TIHabModuleTemplate> ApplySavedTemplate(TIHabTemplate newTemplate, bool prospectiveOnly, bool replaceExisting, out TIResourcesCost baselineCost, out float netPower, out List<TIHabModuleTemplate> rejectedModules)
		{
			TIHabState.<>c__DisplayClass283_0 CS$<>8__locals1;
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.replaceExisting = replaceExisting;
			CS$<>8__locals1.prospectiveOnly = prospectiveOnly;
			baselineCost = new TIResourcesCost();
			netPower = (float)this.NetPower(true, false);
			CS$<>8__locals1.returnValue = new List<TIHabModuleTemplate>();
			rejectedModules = new List<TIHabModuleTemplate>();
			List<TIHabState.ModulePlacementOrder> list = new List<TIHabState.ModulePlacementOrder>();
			CS$<>8__locals1.allowedModules = from x in this.AllowedModules(base.faction)
				select x.dataName;
			if (this.CanApplySavedTemplate(newTemplate))
			{
				for (int i = 0; i < newTemplate.sectors.Length; i++)
				{
					TIHabModuleTemplate[] habModules = newTemplate.sectors[i].habModules;
					for (int j = 0; j < habModules.Length; j++)
					{
						if (habModules[j] != null && this.sectors[i].faction == base.faction && !this.<ApplySavedTemplate>g__TryInstallModule|283_1(habModules[j], i, j, ref rejectedModules, ref netPower, ref baselineCost, ref CS$<>8__locals1) && !habModules[j].coreModule)
						{
							list.Add(new TIHabState.ModulePlacementOrder(habModules[j].dataName, i, j));
						}
					}
				}
				if (list.Count > 0)
				{
					CS$<>8__locals1.allowedModules = from x in this.AllowedModules(base.faction)
						select x.dataName;
					foreach (TIHabState.ModulePlacementOrder modulePlacementOrder in list)
					{
						this.<ApplySavedTemplate>g__TryInstallModule|283_1(TemplateManager.Find<TIHabModuleTemplate>(modulePlacementOrder.module, false), modulePlacementOrder.sector, modulePlacementOrder.slot, ref rejectedModules, ref netPower, ref baselineCost, ref CS$<>8__locals1);
					}
				}
			}
			return CS$<>8__locals1.returnValue;
		}

		// Token: 0x06003FFC RID: 16380 RVA: 0x0019C6B4 File Offset: 0x0019A8B4
		public void UpdatePowerAndResourceValues_N(bool turnEverythingOn = false, TIHabModuleState modulePowerJustSet = null)
		{
			this.UpdatePowerManagement(turnEverythingOn, modulePowerJustSet, base.faction.player.isAI);
		}

		// Token: 0x06003FFD RID: 16381 RVA: 0x0019C6CE File Offset: 0x0019A8CE
		public float GetAnnualNetResourceIncome(TIFactionState faction, FactionResource resource)
		{
			if (this.netAnnualIncomes.Keys.Contains(faction))
			{
				return this.netAnnualIncomes[faction][resource];
			}
			return 0f;
		}

		// Token: 0x06003FFE RID: 16382 RVA: 0x0019C6FC File Offset: 0x0019A8FC
		public void UpdateCurrentAnnualNetResourceIncomes(bool suppressFactionResourcesUpdatedEvent = false)
		{
			foreach (TIFactionState tifactionState in this.ref_factions)
			{
				this.netAnnualIncomes[tifactionState] = this.netAnnualIncomes[tifactionState].ToDictionary<KeyValuePair<FactionResource, float>, FactionResource, float>((KeyValuePair<FactionResource, float> x) => x.Key, (KeyValuePair<FactionResource, float> p) => 0f);
				this.administrationModuleModifier = 1f;
				foreach (TIHabModuleState tihabModuleState in this.ActiveModules())
				{
					if (tihabModuleState.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.Efficiency))
					{
						this.administrationModuleModifier *= 1f + tihabModuleState.moduleTemplate.specialRulesValue;
					}
				}
				foreach (FactionResource factionResource in TIResourcesCost.habResources)
				{
					if (TIResourcesCost.unAccumulatableResources.Contains(factionResource))
					{
						this.netAnnualIncomes[tifactionState][factionResource] = this.GetNetCurrentMonthlyIncome(this.coreFaction, factionResource, false, false);
					}
					else
					{
						this.netAnnualIncomes[tifactionState][factionResource] = this.GetNetCurrentMonthlyIncome(this.coreFaction, factionResource, false, false) * 12f;
					}
				}
				if (!suppressFactionResourcesUpdatedEvent)
				{
					tifactionState.SetResourceIncomeDataDirty();
				}
				tifactionState.SetMissionControlUsageDataDirty();
			}
		}

		// Token: 0x06003FFF RID: 16383 RVA: 0x0019C8EC File Offset: 0x0019AAEC
		public int FarmCrewDiscount()
		{
			if (!this.anyCoreCompleted)
			{
				return 0;
			}
			return (int)(from x in this.ActiveModules()
				where x.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.Farm)
				select x).Sum<TIHabModuleState>((TIHabModuleState x) => x.moduleTemplate.specialRulesValue);
		}

		// Token: 0x06004000 RID: 16384 RVA: 0x0019C952 File Offset: 0x0019AB52
		public float FarmCrewCoveredPct()
		{
			if (this.crew <= 0)
			{
				return 0f;
			}
			return Mathf.Clamp01((float)this.FarmCrewDiscount() / (float)this.crew);
		}

		// Token: 0x06004001 RID: 16385 RVA: 0x0019C978 File Offset: 0x0019AB78
		public float GetMonthlySupportCost(FactionResource resource, bool includeInactivesIncomeAndSupport = false)
		{
			float num = 0f;
			float num2 = 0f;
			foreach (TIHabModuleState tihabModuleState in this.OkayModules())
			{
				if ((this.anyCoreCompleted && tihabModuleState.active) || (resource == FactionResource.MissionControl && this.coreModule == tihabModuleState) || includeInactivesIncomeAndSupport)
				{
					num += tihabModuleState.moduleTemplate.MonthlySupportCost(resource, true, base.faction, this);
					if (tihabModuleState.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.Farm))
					{
						num2 += tihabModuleState.moduleTemplate.specialRulesValue;
					}
				}
				else
				{
					num += tihabModuleState.moduleTemplate.MonthlyCrewSupportCost(resource, base.faction, this);
				}
			}
			if (resource != FactionResource.Water)
			{
				if (resource == FactionResource.Volatiles)
				{
					num2 = Mathf.Min(num2, (float)this.crew);
					num -= num2 * TemplateManager.global.crewVolatilesConsumptionTons_year * TemplateManager.global.spaceResourceToTons / 12f;
				}
			}
			else
			{
				num2 = Mathf.Min(num2, (float)this.crew);
				num -= num2 * TemplateManager.global.crewWaterConsumptionTons_year * TemplateManager.global.spaceResourceToTons / 12f;
			}
			num = Mathf.Max(num, 0f);
			return num;
		}

		// Token: 0x06004002 RID: 16386 RVA: 0x0019CAC8 File Offset: 0x0019ACC8
		public float GetNetCurrentMonthlyIncome(TIFactionState faction, FactionResource resource, bool includeInactivesIncomeAndSupport, bool useCache = false)
		{
			if (useCache)
			{
				Dictionary<FactionResource, float> dictionary;
				float num;
				if (this.netAnnualIncomes.TryGetValue(faction, out dictionary) && dictionary.TryGetValue(resource, out num))
				{
					if (resource != FactionResource.Projects && resource != FactionResource.MissionControl)
					{
						num /= 12f;
					}
					return num;
				}
				Log.Error("netAnnualIncomes Cache did not contain the queried data.", Array.Empty<object>());
			}
			decimal num2 = 0m;
			decimal num3 = 0m;
			int num4 = 0;
			if (faction == this.coreFaction)
			{
				foreach (TIHabModuleState tihabModuleState in this.OkayModules())
				{
					if ((this.anyCoreCompleted && tihabModuleState.active) || (resource == FactionResource.MissionControl && this.coreModule == tihabModuleState) || includeInactivesIncomeAndSupport)
					{
						num2 += (decimal)tihabModuleState.moduleTemplate.MonthlyResourceIncome(resource, this, faction);
						num3 += (decimal)tihabModuleState.moduleTemplate.MonthlySupportCost(resource, true, faction, this);
						if (tihabModuleState.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.Farm))
						{
							num4 += (int)tihabModuleState.moduleTemplate.specialRulesValue;
						}
					}
					else
					{
						decimal num5 = num3;
						TIHabModuleTemplate moduleTemplate = tihabModuleState.moduleTemplate;
						num3 = num5 + (decimal)((moduleTemplate != null) ? moduleTemplate.MonthlyCrewSupportCost(resource, faction, this) : 0f);
					}
				}
			}
			switch (resource)
			{
			case FactionResource.Money:
				num2 *= (decimal)this.AdministrationAdviserMultiplier;
				num2 *= (decimal)this.administrationModuleModifier;
				break;
			case FactionResource.Influence:
			case FactionResource.Operations:
			case FactionResource.Exotics:
				num2 *= (decimal)this.administrationModuleModifier;
				break;
			case FactionResource.Research:
				num2 *= (decimal)this.ScienceAdviserMultiplier;
				num2 *= (decimal)this.administrationModuleModifier;
				break;
			case FactionResource.Water:
				num4 = Mathf.Min(num4, this.crew);
				num2 *= (decimal)this.AdministrationAdviserMultiplier;
				num2 *= (decimal)this.administrationModuleModifier;
				num3 -= (decimal)((float)num4 * TemplateManager.global.crewWaterConsumptionTons_year * TemplateManager.global.spaceResourceToTons / 12f);
				break;
			case FactionResource.Volatiles:
				num4 = Mathf.Min(num4, this.crew);
				num2 *= (decimal)this.AdministrationAdviserMultiplier;
				num2 *= (decimal)this.administrationModuleModifier;
				num3 -= (decimal)((float)num4 * TemplateManager.global.crewVolatilesConsumptionTons_year * TemplateManager.global.spaceResourceToTons / 12f);
				break;
			case FactionResource.Metals:
			case FactionResource.NobleMetals:
			case FactionResource.Fissiles:
				num2 *= (decimal)this.AdministrationAdviserMultiplier;
				num2 *= (decimal)this.administrationModuleModifier;
				break;
			}
			num3 = Math.Max(num3, 0m);
			return (float)(num2 - num3);
		}

		// Token: 0x06004003 RID: 16387 RVA: 0x0019CDD8 File Offset: 0x0019AFD8
		public float GetMonthlyRevenue(FactionResource resource, bool dontRecalculate = false)
		{
			if (TIFrameCounter.FrameCount != this.monthlyRevenueCachedFrame)
			{
				this.cachedMonthlyRevenue.Clear();
				this.monthlyRevenueCachedFrame = TIFrameCounter.FrameCount;
			}
			float num;
			if (!dontRecalculate || !this.cachedMonthlyRevenue.TryGetValue(resource, out num))
			{
				num = (this.cachedMonthlyRevenue[resource] = (from x in this.ActiveModules()
					select x.moduleTemplate.MonthlyResourceRevenue(resource, this, this.faction)).Sum());
			}
			return num;
		}

		// Token: 0x06004004 RID: 16388 RVA: 0x0019CE64 File Offset: 0x0019B064
		public float GetMonthlyRevenue_WithAdviser(FactionResource resource)
		{
			float num = this.GetMonthlyRevenue(resource, false);
			switch (resource)
			{
			case FactionResource.Money:
				num *= this.AdministrationAdviserMultiplier;
				num *= this.administrationModuleModifier;
				break;
			case FactionResource.Influence:
			case FactionResource.Operations:
			case FactionResource.Exotics:
				num *= this.administrationModuleModifier;
				break;
			case FactionResource.Research:
				num *= this.ScienceAdviserMultiplier;
				num *= this.administrationModuleModifier;
				break;
			case FactionResource.Water:
				num *= this.AdministrationAdviserMultiplier;
				num *= this.administrationModuleModifier;
				break;
			case FactionResource.Volatiles:
				num *= this.AdministrationAdviserMultiplier;
				num *= this.administrationModuleModifier;
				break;
			case FactionResource.Metals:
			case FactionResource.NobleMetals:
			case FactionResource.Fissiles:
				num *= this.AdministrationAdviserMultiplier;
				num *= this.administrationModuleModifier;
				break;
			}
			return num;
		}

		// Token: 0x06004005 RID: 16389 RVA: 0x0019CF2A File Offset: 0x0019B12A
		public float GetYearlyRevenue(FactionResource resource, bool dontRecalculate = false)
		{
			if (resource == FactionResource.MissionControl || resource == FactionResource.Projects)
			{
				return this.GetMonthlyRevenue(resource, dontRecalculate);
			}
			return this.GetMonthlyRevenue(resource, dontRecalculate) * 12f;
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06004006 RID: 16390 RVA: 0x0019CF4B File Offset: 0x0019B14B
		public int controlPointCapacityValue
		{
			get
			{
				return this.sectors.Sum<TISectorState>((TISectorState x) => x.controlPointCapacityValue);
			}
		}

		// Token: 0x06004007 RID: 16391 RVA: 0x0019CF77 File Offset: 0x0019B177
		public void ResetIcon()
		{
			this._icon = null;
		}

		// Token: 0x06004008 RID: 16392 RVA: 0x0019CF80 File Offset: 0x0019B180
		public int NetPower(bool includeUnderConstruction, bool includeDeactivated)
		{
			int num = 0;
			foreach (TISectorState tisectorState in this.sectors)
			{
				num += tisectorState.SectorNetPowerValue(includeUnderConstruction, includeDeactivated);
			}
			return num;
		}

		// Token: 0x06004009 RID: 16393 RVA: 0x0019CFDC File Offset: 0x0019B1DC
		public bool EnoughPowerForModule(TIHabModuleState module)
		{
			if (module.sector == null)
			{
				Log.Error("Module sectorState is null in EnoughOrganicPowerForModule", Array.Empty<object>());
				return false;
			}
			return this.NetPower(false, false) >= -1 * module.ModulePower();
		}

		// Token: 0x0600400A RID: 16394 RVA: 0x0019D014 File Offset: 0x0019B214
		private void TurnOnPowerModulesToResolveDeficit(ref int netPower)
		{
			if (netPower >= 0)
			{
				return;
			}
			foreach (TIHabModuleState tihabModuleState in (from x in this.UnpoweredModules()
				where x.PowerProvider()
				select x).ToList<TIHabModuleState>())
			{
				tihabModuleState.SetPowerStatus(true, true);
				netPower += tihabModuleState.ModulePower();
				if (netPower >= 0)
				{
					break;
				}
			}
			this.UpdateCurrentAnnualNetResourceIncomes(false);
		}

		// Token: 0x0600400B RID: 16395 RVA: 0x0019D0B0 File Offset: 0x0019B2B0
		public void ResetPower()
		{
			foreach (TIHabModuleState tihabModuleState in from x in this.ActiveModules()
				where !x.moduleTemplate.PowerFirst
				where !x.moduleTemplate.coreModule
				where !x.PowerProvider()
				select x)
			{
				tihabModuleState.SetPowerStatus(false, true);
			}
			this.UpdatePowerManagement(true, null, true);
		}

		// Token: 0x0600400C RID: 16396 RVA: 0x0019D174 File Offset: 0x0019B374
		public void ValidateLocalPopulationRequirementsForAllNearbyHabs()
		{
			if (!this.location.ref_naturalSpaceObject.GetSunOrbitingRelatedObject.isEarth)
			{
				List<TIFactionState> list = new List<TIFactionState>();
				List<TIHabState> list2 = new List<TIHabState>();
				ulong population = this.location.ref_naturalSpaceObject.population;
				bool flag = population >= TemplateManager.global.colonizedSpaceObjectValue;
				bool flag2 = population >= TemplateManager.global.populousSpaceObjectValue;
				if (!flag)
				{
					using (List<TIHabState>.Enumerator enumerator = this.location.ref_naturalSpaceObject.habs.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							TIHabState tihabState = enumerator.Current;
							if (!tihabState.IsAlien())
							{
								foreach (TIHabModuleState tihabModuleState in tihabState.ActiveModules())
								{
									if (tihabModuleState.moduleTemplate.specialRules.Contains(HabModuleSpecialRule.Requires_Inhabited_Body) || tihabModuleState.moduleTemplate.specialRules.Contains(HabModuleSpecialRule.Requires_Colonized_Body))
									{
										tihabModuleState.SetPowerStatus(false, true);
										list2.Add(tihabState);
										list.Add(tihabState.faction);
									}
								}
							}
						}
						goto IL_01D0;
					}
				}
				if (!flag2)
				{
					foreach (TIHabState tihabState2 in this.location.ref_naturalSpaceObject.habs)
					{
						if (!tihabState2.IsAlien())
						{
							foreach (TIHabModuleState tihabModuleState2 in tihabState2.ActiveModules())
							{
								if (tihabModuleState2.moduleTemplate.specialRules.Contains(HabModuleSpecialRule.Requires_Inhabited_Body))
								{
									tihabModuleState2.SetPowerStatus(false, true);
									list2.Add(tihabState2);
									list.Add(tihabState2.faction);
								}
							}
						}
					}
				}
				IL_01D0:
				foreach (TIHabState tihabState3 in list2.Distinct<TIHabState>())
				{
					tihabState3.UpdateCurrentAnnualNetResourceIncomes(false);
				}
				using (IEnumerator<TIFactionState> enumerator4 = list.Distinct<TIFactionState>().GetEnumerator())
				{
					while (enumerator4.MoveNext())
					{
						TIFactionState faction = enumerator4.Current;
						TINotificationQueueState.LogHabModuleForcedOffDueToPopulationChanges(faction, this.location.ref_naturalSpaceObject, list2.Where<TIHabState>((TIHabState x) => x.faction == faction).ToList<TIHabState>());
					}
				}
			}
		}

		// Token: 0x0600400D RID: 16397 RVA: 0x0019D43C File Offset: 0x0019B63C
		public void UpdatePowerManagement(bool turnEverythingPossibleOn = false, TIHabModuleState moduleJustPowerSet = null, bool AI = false)
		{
			TIHabState.<>c__DisplayClass305_0 CS$<>8__locals1 = new TIHabState.<>c__DisplayClass305_0();
			CS$<>8__locals1.turnEverythingPossibleOn = turnEverythingPossibleOn;
			CS$<>8__locals1.moduleJustPowerSet = moduleJustPowerSet;
			CS$<>8__locals1.<>4__this = this;
			int num = this.NetPower(false, false);
			if (CS$<>8__locals1.moduleJustPowerSet != null && CS$<>8__locals1.moduleJustPowerSet.powered && num < 0)
			{
				this.TurnOnPowerModulesToResolveDeficit(ref num);
			}
			CS$<>8__locals1.netPowerIgnoringOptionalModules = num;
			foreach (TIHabModuleState tihabModuleState in from x in this.ActiveModules()
				where x.PowerConsumer() && !x.moduleTemplate.PowerFirst
				select x)
			{
				CS$<>8__locals1.netPowerIgnoringOptionalModules -= tihabModuleState.ModulePower();
			}
			IOrderedEnumerable<TIHabModuleState> orderedEnumerable = (from x in this.AllModules()
				where x.present && !x.underConstruction && !x.powered && !x.decommissioning && x.PowerConsumer() && x.moduleTemplate.PowerFirst
				where -x.ModulePower() <= CS$<>8__locals1.netPowerIgnoringOptionalModules
				select x).OrderByDescending<TIHabModuleState, int>(new Func<TIHabModuleState, int>(CS$<>8__locals1.<UpdatePowerManagement>g__GetPowerPriority|0));
			while (orderedEnumerable.Any<TIHabModuleState>())
			{
				TIHabModuleState tihabModuleState2 = orderedEnumerable.First<TIHabModuleState>();
				int num2 = tihabModuleState2.ModulePower();
				List<TIHabModuleState> list = (from x in this.ActiveModules()
					where x.PowerConsumer() && !x.moduleTemplate.PowerFirst
					select x).OrderBy<TIHabModuleState, int>(new Func<TIHabModuleState, int>(CS$<>8__locals1.<UpdatePowerManagement>g__GetPowerPriority|0)).ToList<TIHabModuleState>();
				while (-num2 > num)
				{
					TIHabModuleState tihabModuleState3 = list.First<TIHabModuleState>();
					list.Remove(tihabModuleState3);
					tihabModuleState3.SetPowerStatus(false, true);
					num -= tihabModuleState3.ModulePower();
				}
				tihabModuleState2.SetPowerStatus(true, true);
				num += num2;
				CS$<>8__locals1.netPowerIgnoringOptionalModules += num2;
			}
			List<TIHabModuleState> list2 = (from x in this.UnpoweredModules()
				where CS$<>8__locals1.turnEverythingPossibleOn || x.moduleTemplate.PowerFirst
				select x).ToList<TIHabModuleState>();
			if (CS$<>8__locals1.moduleJustPowerSet != null && !CS$<>8__locals1.moduleJustPowerSet.powered && !CS$<>8__locals1.moduleJustPowerSet.moduleTemplate.PowerFirst)
			{
				list2 = list2.Where<TIHabModuleState>((TIHabModuleState x) => x != CS$<>8__locals1.moduleJustPowerSet).ToList<TIHabModuleState>();
			}
			int num3 = num + list2.Sum<TIHabModuleState>((TIHabModuleState x) => x.ModulePower());
			if (num3 < 0)
			{
				this.TurnOnPowerModulesToResolveDeficit(ref num3);
				num = this.NetPower(false, false);
			}
			foreach (TIHabModuleState tihabModuleState4 in list2.OrderByDescending<TIHabModuleState, int>(new Func<TIHabModuleState, int>(CS$<>8__locals1.<UpdatePowerManagement>g__GetPowerPriority|0)).ToList<TIHabModuleState>())
			{
				if (!tihabModuleState4.powered && (!tihabModuleState4.PowerConsumer() || tihabModuleState4.PowerConsumed() <= num))
				{
					tihabModuleState4.SetPowerStatus(true, true);
					num += tihabModuleState4.ModulePower();
				}
			}
			if (num < 0)
			{
				Queue<TIHabModuleState> queue = new Queue<TIHabModuleState>((from x in this.ActiveModules()
					where x.PowerConsumer()
					select x).OrderBy<TIHabModuleState, int>(new Func<TIHabModuleState, int>(CS$<>8__locals1.<UpdatePowerManagement>g__GetPowerPriority|0)));
				while (num < 0 && queue.Any<TIHabModuleState>())
				{
					TIHabModuleState tihabModuleState5 = queue.Dequeue();
					num += tihabModuleState5.PowerConsumed();
					tihabModuleState5.SetPowerStatus(false, true);
				}
			}
			this.UpdateCurrentAnnualNetResourceIncomes(false);
			base.faction.SetMissionControlUsageDataDirty();
			base.faction.SetResourceIncomeDataDirty();
			GameControl.eventManager.TriggerEvent(new HabPowerManagementUpdated(this), null, new object[] { this });
			if (this.dockedFleets.Any<TISpaceFleetState>((TISpaceFleetState x) => !x.faction.permanentAlly(CS$<>8__locals1.<>4__this.faction)))
			{
				bool flag = this.ActiveModules().Any<TIHabModuleState>((TIHabModuleState x) => x.isCombatModule);
				if (GameControl.loadcycle100 && flag && this.habType == HabType.Station)
				{
					this.dockedFleets.First<TISpaceFleetState>((TISpaceFleetState x) => !x.faction.permanentAlly(CS$<>8__locals1.<>4__this.faction)).InitiateCombat(this.dockedFleets.FirstOrDefault<TISpaceFleetState>((TISpaceFleetState x) => x.faction.permanentAlly(CS$<>8__locals1.<>4__this.faction)), this, false);
					return;
				}
				if (flag || this.AssaultCombatValue(true) > 0f)
				{
					foreach (TISpaceFleetState tispaceFleetState in this.dockedFleets)
					{
						if (!tispaceFleetState.faction.permanentAlly(base.faction))
						{
							if (tispaceFleetState.IsResupplying())
							{
								foreach (TISpaceShipState tispaceShipState in tispaceFleetState.ships)
								{
									tispaceShipState.plannedResupplyAndRepair.CancelResupply(tispaceFleetState.faction);
								}
							}
							if (tispaceFleetState.IsRepairing())
							{
								foreach (TISpaceShipState tispaceShipState2 in tispaceFleetState.ships)
								{
									tispaceShipState2.plannedResupplyAndRepair.CancelRepair(tispaceFleetState.faction);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600400E RID: 16398 RVA: 0x0019D980 File Offset: 0x0019BB80
		public List<HabModuleSpecialRule> HabConstructHabOptions(TIFactionState faction, bool includeInactives = false, bool includeUnderConstruction = false)
		{
			List<HabModuleSpecialRule> list = new List<HabModuleSpecialRule>();
			List<TIHabModuleState> list2 = new List<TIHabModuleState>();
			if (faction == this.coreFaction)
			{
				if (includeUnderConstruction)
				{
					list2 = (from x in this.AllModules()
						where x.okay
						select x).ToList<TIHabModuleState>();
				}
				else if (includeInactives)
				{
					list2 = this.FunctionalModules();
				}
				else
				{
					list2 = this.ActiveModules();
				}
			}
			foreach (TIHabModuleTemplate tihabModuleTemplate in list2.Select<TIHabModuleState, TIHabModuleTemplate>((TIHabModuleState x) => x.moduleTemplate))
			{
				if (!list.Contains(HabModuleSpecialRule.CanFoundTier1Habs) && tihabModuleTemplate.SpecialRules.Contains(HabModuleSpecialRule.CanFoundTier1Habs))
				{
					list.Add(HabModuleSpecialRule.CanFoundTier1Habs);
				}
				if (!list.Contains(HabModuleSpecialRule.CanFoundTier2Habs) && tihabModuleTemplate.SpecialRules.Contains(HabModuleSpecialRule.CanFoundTier2Habs))
				{
					list.Add(HabModuleSpecialRule.CanFoundTier2Habs);
				}
				if (!list.Contains(HabModuleSpecialRule.CanFoundTier3Habs) && tihabModuleTemplate.SpecialRules.Contains(HabModuleSpecialRule.CanFoundTier3Habs))
				{
					list.Add(HabModuleSpecialRule.CanFoundTier3Habs);
				}
			}
			return list.Distinct<HabModuleSpecialRule>().ToList<HabModuleSpecialRule>();
		}

		// Token: 0x0600400F RID: 16399 RVA: 0x0019DAB4 File Offset: 0x0019BCB4
		public float MarineModuleCombatValue()
		{
			if (!this.decommissioning)
			{
				float num = 0f;
				foreach (TIHabModuleState tihabModuleState in this.FunctionalModules())
				{
					foreach (HabModuleSpecialRule habModuleSpecialRule in tihabModuleState.moduleTemplate.SpecialRules)
					{
						if (habModuleSpecialRule - HabModuleSpecialRule.MarinePlatoon <= 5)
						{
							num += tihabModuleState.moduleTemplate.specialRulesValue;
						}
					}
				}
				return num;
			}
			return 0f;
		}

		// Token: 0x06004010 RID: 16400 RVA: 0x0019DB70 File Offset: 0x0019BD70
		public override float AssaultCombatValue(bool defense)
		{
			if (!this.decommissioning)
			{
				float num = (float)((this.IsBase && defense) ? this.coreModule.tier : 0);
				foreach (TIHabModuleState tihabModuleState in this.ActiveModules())
				{
					foreach (HabModuleSpecialRule habModuleSpecialRule in tihabModuleState.moduleTemplate.SpecialRules)
					{
						if (habModuleSpecialRule - HabModuleSpecialRule.MarinePlatoon <= 5)
						{
							num += tihabModuleState.moduleTemplate.specialRulesValue;
						}
					}
				}
				if (num > 0f)
				{
					num *= this.CommandAdviserMultiplier;
				}
				num += TIEffectsState.SumEffectsModifiers(Context.SpaceAssaultBonus, base.faction, num, null);
				return num;
			}
			return 0f;
		}

		// Token: 0x06004011 RID: 16401 RVA: 0x0019DC68 File Offset: 0x0019BE68
		public float ModifiedDefenseCombatValue(bool againstAirAssault)
		{
			float num = 0f;
			num = this.AssaultCombatValue(true);
			num -= (float)base.faction.MissionControlShortage;
			num -= base.faction.DailyHabBoostShortage();
			if (base.faction.Insolvent)
			{
				num += base.faction.GetMonthlyIncome(FactionResource.Money, false, false) / 10f;
			}
			foreach (TISpaceFleetState tispaceFleetState in this.dockedFleets)
			{
				if (tispaceFleetState.faction == base.faction)
				{
					num += tispaceFleetState.AssaultCombatValue(true);
				}
			}
			if (!this.decommissioning)
			{
				if (againstAirAssault && this.IsBase)
				{
					num += (float)this.ActiveCombatModules().Sum<TIHabModuleState>((TIHabModuleState x) => x.tier);
				}
				num += TIMissionModifier.CouncilCollectiveDefense(base.faction, CouncilorAttribute.Command);
			}
			num += this.GetProtectionBonus(CouncilorAttribute.Command);
			return num;
		}

		// Token: 0x06004012 RID: 16402 RVA: 0x0019DD7C File Offset: 0x0019BF7C
		public void ArriveCouncilor(TICouncilorState councilor)
		{
			if (!this.councilorsOnBoard.Contains(councilor))
			{
				this.councilorsOnBoard.Add(councilor);
			}
		}

		// Token: 0x06004013 RID: 16403 RVA: 0x0019DD98 File Offset: 0x0019BF98
		public void DepartCouncilor(TICouncilorState councilor)
		{
			this.councilorsOnBoard.Remove(councilor);
		}

		// Token: 0x06004014 RID: 16404 RVA: 0x0019DDA8 File Offset: 0x0019BFA8
		public List<TICouncilorState> councilorsPresent(TIFactionState limitToFaction = null)
		{
			List<TICouncilorState> list = new List<TICouncilorState>();
			foreach (TICouncilorState ticouncilorState in this.councilorsOnBoard.Where<TICouncilorState>((TICouncilorState x) => x.faction != null))
			{
				if (limitToFaction == null || ticouncilorState.faction == limitToFaction)
				{
					list.Add(ticouncilorState);
				}
			}
			return list;
		}

		// Token: 0x06004015 RID: 16405 RVA: 0x0019DE38 File Offset: 0x0019C038
		public List<TICouncilorState> CouncilorsPresentAndKnownToFaction(TIFactionState faction, bool skipOurFaction = false, TIFactionState limitOutputToFaction = null)
		{
			List<TICouncilorState> list = new List<TICouncilorState>();
			foreach (TICouncilorState ticouncilorState in this.councilorsPresent(limitOutputToFaction))
			{
				if (faction.HasIntelOnCouncilorLocation(ticouncilorState) && (!skipOurFaction || faction != ticouncilorState.faction))
				{
					list.Add(ticouncilorState);
				}
			}
			return list;
		}

		// Token: 0x06004016 RID: 16406 RVA: 0x0019DEB0 File Offset: 0x0019C0B0
		public void AddAdvisingCouncilor(TICouncilorState councilor)
		{
			this.advisingCouncilors.Add(councilor);
			this.UpdateCurrentAnnualNetResourceIncomes(false);
		}

		// Token: 0x06004017 RID: 16407 RVA: 0x0019DEC5 File Offset: 0x0019C0C5
		public void RemoveAdvisingCouncilor(TICouncilorState councilor)
		{
			this.advisingCouncilors.Remove(councilor);
			this.UpdateCurrentAnnualNetResourceIncomes(false);
		}

		// Token: 0x06004018 RID: 16408 RVA: 0x0019DEDB File Offset: 0x0019C0DB
		public void ClearAdvisingCouncilors()
		{
			if (this.advisingCouncilors.Count == 0)
			{
				return;
			}
			this.advisingCouncilors.Clear();
			this.UpdateCurrentAnnualNetResourceIncomes(false);
		}

		// Token: 0x06004019 RID: 16409 RVA: 0x0019DF00 File Offset: 0x0019C100
		public float GetAdvisingAttribute(CouncilorAttribute attribute)
		{
			float num = 0f;
			if (this.advisingCouncilors.Count > 0)
			{
				TICouncilorState[] array = (from x in this.advisingCouncilors
					where x.active
					orderby x.GetAttribute(attribute, true, true, true, false, false, false) descending
					select x).ToArray<TICouncilorState>();
				for (int i = 0; i < array.Length; i++)
				{
					num += array[i].AdvisingBonus(attribute) / (float)(i + 1);
				}
				return num;
			}
			return 0f;
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x0600401A RID: 16410 RVA: 0x0019DF9A File Offset: 0x0019C19A
		public float AdministrationAdviserMultiplier
		{
			get
			{
				return 1f + this.GetAdvisingAttribute(CouncilorAttribute.Administration);
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x0600401B RID: 16411 RVA: 0x0019DFA9 File Offset: 0x0019C1A9
		public float CommandAdviserMultiplier
		{
			get
			{
				return 1f + this.GetAdvisingAttribute(CouncilorAttribute.Command);
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x0600401C RID: 16412 RVA: 0x0019DFB8 File Offset: 0x0019C1B8
		public float ScienceAdviserMultiplier
		{
			get
			{
				return 1f + this.GetAdvisingAttribute(CouncilorAttribute.Science);
			}
		}

		// Token: 0x0600401D RID: 16413 RVA: 0x0019DFC7 File Offset: 0x0019C1C7
		public void AddDockedFleet(TISpaceFleetState fleet)
		{
			if (!this.dockedFleets.Contains(fleet))
			{
				this.dockedFleets.Add(fleet);
			}
		}

		// Token: 0x0600401E RID: 16414 RVA: 0x0019DFE3 File Offset: 0x0019C1E3
		public bool RemoveDockedFleet(TISpaceFleetState fleet)
		{
			if (this.dockedFleets.Remove(fleet))
			{
				if (this.IsStation)
				{
					this._dockedShipAbovePositions.RemoveItem(fleet);
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600401F RID: 16415 RVA: 0x0019E00A File Offset: 0x0019C20A
		public bool CanDefendHabWithSTOFighters()
		{
			return this.inEarthLEO && base.faction.CanLaunchSTOFighters && base.faction.GetCurrentResourceAmount(FactionResource.Boost) >= base.faction.cachedSTOFighterMinimumBoost;
		}

		// Token: 0x06004020 RID: 16416 RVA: 0x0019E040 File Offset: 0x0019C240
		public bool DockingRequiresCombat(TISpaceFleetState fleet, bool checkForSTODefenses)
		{
			if (!fleet.faction.permanentAlly(base.faction))
			{
				if (this.SpaceCombatValue() > 0f)
				{
					return true;
				}
				if (checkForSTODefenses && this.CanDefendHabWithSTOFighters())
				{
					return true;
				}
			}
			return this.dockedFleets.Any<TISpaceFleetState>((TISpaceFleetState x) => !fleet.faction.permanentAlly(x.faction));
		}

		// Token: 0x06004021 RID: 16417 RVA: 0x0019E0A5 File Offset: 0x0019C2A5
		public bool CanDock(TISpaceFleetState fleet, bool checkForSTODefenses)
		{
			return !this.DockingRequiresCombat(fleet, checkForSTODefenses);
		}

		// Token: 0x06004022 RID: 16418 RVA: 0x0019E0B2 File Offset: 0x0019C2B2
		public void DockFleet(TISpaceFleetState fleet, out Vector3d offset)
		{
			this.AddDockedFleet(fleet);
			if (this.IsBase)
			{
				this.habSite.LandFleet(fleet);
			}
			this._dockedShipAbovePositions.TryAddItem(fleet, out offset);
		}

		// Token: 0x06004023 RID: 16419 RVA: 0x0019E0DD File Offset: 0x0019C2DD
		public void LaunchFleet(TISpaceFleetState fleet)
		{
			this.RemoveDockedFleet(fleet);
			if (this.IsBase)
			{
				this.habSite.LaunchFleet(fleet);
			}
		}

		// Token: 0x06004024 RID: 16420 RVA: 0x0019E0FB File Offset: 0x0019C2FB
		public float SpaceCombatValueFromDockedFleets()
		{
			return this.dockedFleets.Where<TISpaceFleetState>((TISpaceFleetState x) => x.faction.permanentAlly(base.faction)).Sum<TISpaceFleetState>((TISpaceFleetState x) => x.SpaceCombatValue());
		}

		// Token: 0x06004025 RID: 16421 RVA: 0x0019E138 File Offset: 0x0019C338
		public float SpaceCombatValueFromDefendingFleets()
		{
			return TIFactionState.GetDefenders(this).Sum<TISpaceFleetState>((TISpaceFleetState x) => x.SpaceCombatValue());
		}

		// Token: 0x06004026 RID: 16422 RVA: 0x0019E164 File Offset: 0x0019C364
		public float AssaultCombatValueFromDockedFleets(TIFactionState fleetFaction, bool defense)
		{
			float num = 0f;
			foreach (TISpaceFleetState tispaceFleetState in this.dockedFleets)
			{
				if (fleetFaction == tispaceFleetState.faction)
				{
					num += tispaceFleetState.AssaultCombatValue(defense);
				}
			}
			return num;
		}

		// Token: 0x06004027 RID: 16423 RVA: 0x0019E1D0 File Offset: 0x0019C3D0
		public void TakeDamageFromParticipatingInAssault_Offense(TIMissionOutcome outcome, TIFactionState defender)
		{
			float num = 0f;
			if (outcome != TIMissionOutcome.CriticalFailure)
			{
				if (outcome == TIMissionOutcome.Failure)
				{
					num = 0.1f;
				}
			}
			else
			{
				num = 0.5f;
			}
			if (num > 0f)
			{
				foreach (TIHabModuleState tihabModuleState in (from x in this.ActiveModules()
					where x.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.DropTroops)
					select x).ToList<TIHabModuleState>())
				{
					if (TIUtilities.RandomFloatValue() < num / (float)tihabModuleState.tier)
					{
						this.DestroyModule(defender, tihabModuleState, false, true, false, 0f, false, false);
					}
				}
			}
		}

		// Token: 0x06004028 RID: 16424 RVA: 0x0019E28C File Offset: 0x0019C48C
		public void TakeDamageFromParticipatingInAssault_Defense(TIMissionOutcome outcome, TIFactionState attacker)
		{
			float num = 0f;
			if (outcome == TIMissionOutcome.Failure && (base.faction.MissionControlShortage > 0 || base.faction.GetCurrentResourceAmount(FactionResource.Money) < 0f))
			{
				num = 0.1f;
			}
			if (num > 0f)
			{
				foreach (TIHabModuleState tihabModuleState in (from x in this.ActiveModules()
					where x.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.DropTroops)
					select x).ToList<TIHabModuleState>())
				{
					if (TIUtilities.RandomFloatValue() < num)
					{
						this.DestroyModule(attacker, tihabModuleState, false, true, false, 0f, false, false);
					}
				}
			}
		}

		// Token: 0x06004029 RID: 16425 RVA: 0x0019E358 File Offset: 0x0019C558
		public override List<TISpaceFleetState> GetNearbyIdleAlliedFleets(TIDateTime time = null)
		{
			TIHabState.<>c__DisplayClass336_0 CS$<>8__locals1 = new TIHabState.<>c__DisplayClass336_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.time = time;
			if (CS$<>8__locals1.time == null)
			{
				CS$<>8__locals1.time = TITimeState.Now();
			}
			IEnumerable<TISpaceFleetState> enumerable = from x in GameStateManager.IterateByClass<TISpaceFleetState>(false)
				where x != CS$<>8__locals1.<>4__this && x.faction == CS$<>8__locals1.<>4__this.faction && (!x.transferAssigned || x.trajectory.launchTime > TITimeState.Now())
				select x;
			if (this.IsBase)
			{
				return enumerable.Where<TISpaceFleetState>((TISpaceFleetState x) => x.dockedOrLanded && CS$<>8__locals1.<>4__this == x.dockedLocation).ToList<TISpaceFleetState>();
			}
			TINaturalSpaceObjectState ourBarycenter;
			OrbitalElementsState ourOrbitElements;
			bool flag;
			this.getOrbitalElementsState(TITimeState.Now(), out ourOrbitElements, out ourBarycenter, out flag);
			Vector3d ourLocalPosition = this.ToLocalCartesianStateAtTime(CS$<>8__locals1.time).position;
			return enumerable.Where<TISpaceFleetState>(delegate(TISpaceFleetState x)
			{
				if (x.dockedOrLanded)
				{
					return x.dockedLocation == x;
				}
				bool flag2 = CS$<>8__locals1.<>4__this.orbitState == x.orbitState;
				if (!flag2)
				{
					OrbitalElementsState orbitalElementsState;
					TINaturalSpaceObjectState tinaturalSpaceObjectState;
					bool flag3;
					x.getOrbitalElementsState(TITimeState.Now(), out orbitalElementsState, out tinaturalSpaceObjectState, out flag3);
					if (ourBarycenter == tinaturalSpaceObjectState && ourOrbitElements.Approximately(orbitalElementsState, 0.0))
					{
						Vector3d position = x.ToLocalCartesianStateAtTime(CS$<>8__locals1.time).position;
						if ((ourLocalPosition - position).magnitude < 5000.0)
						{
							flag2 = true;
						}
					}
				}
				return flag2;
			}).ToList<TISpaceFleetState>();
		}

		// Token: 0x0600402A RID: 16426 RVA: 0x0019E423 File Offset: 0x0019C623
		public void AddConflictFleet(TISpaceFleetState fleet)
		{
			this.conflictFleets.Add(fleet);
		}

		// Token: 0x0600402B RID: 16427 RVA: 0x0019E432 File Offset: 0x0019C632
		public bool IsConflictFleet(TISpaceFleetState fleet)
		{
			return this.conflictFleets.Contains(fleet);
		}

		// Token: 0x0600402C RID: 16428 RVA: 0x0019E440 File Offset: 0x0019C640
		public bool IsThreateningFleet(TISpaceFleetState fleet)
		{
			return TIGameState.Valid(fleet) && TIGameState.Valid(this) && !fleet.faction.permanentAlly(base.faction) && !(fleet.ref_system != base.ref_system) && (this.IsConflictFleet(fleet) || base.faction.enemyWarFactions.Contains(fleet.faction));
		}

		// Token: 0x0600402D RID: 16429 RVA: 0x0019E4AA File Offset: 0x0019C6AA
		public bool CanStoreOfficer(bool swap, int additionalProposedTransfersToHab)
		{
			return this.officersOnBoard.Count + additionalProposedTransfersToHab - (swap ? 1 : 0) < this.MaxOfficerStorageAllowed();
		}

		// Token: 0x0600402E RID: 16430 RVA: 0x0019E4C9 File Offset: 0x0019C6C9
		public int MaxOfficerStorageAllowed()
		{
			return Mathf.RoundToInt((float)this.crew * 0.1f);
		}

		// Token: 0x0600402F RID: 16431 RVA: 0x0019E4DD File Offset: 0x0019C6DD
		public TIGameState GetState()
		{
			return this;
		}

		// Token: 0x06004030 RID: 16432 RVA: 0x0019E4E0 File Offset: 0x0019C6E0
		public List<TIOfficerState> GetOfficers()
		{
			return this.officersOnBoard;
		}

		// Token: 0x06004031 RID: 16433 RVA: 0x0019E4E8 File Offset: 0x0019C6E8
		public void UpdateDefendHabStatus()
		{
			if (this.coreDefended && TITimeState.Now() > this.coreDefendExpiration)
			{
				this.ExpireDefense(true);
			}
		}

		// Token: 0x06004032 RID: 16434 RVA: 0x0019E50C File Offset: 0x0019C70C
		public string ResolveDefendHabEffect(TIFactionState faction, int duration_months)
		{
			this.UpdateDefendHabStatus();
			TIDateTime tidateTime;
			if (this.coreDefended)
			{
				tidateTime = this.coreDefendExpiration;
			}
			else
			{
				tidateTime = TITimeState.Now();
			}
			tidateTime.AddMonths(duration_months);
			this.coreDefended = true;
			this.SetDefenseExpiry(tidateTime);
			GameControl.eventManager.TriggerEvent(new HabDefendInterestsUpdated(this), null, new object[] { this });
			return this.coreDefendExpiration.ToCustomDateString();
		}

		// Token: 0x06004033 RID: 16435 RVA: 0x0019E571 File Offset: 0x0019C771
		public void ExpireDefense(bool notify)
		{
			this.coreDefended = false;
			GameControl.eventManager.TriggerEvent(new HabDefendInterestsUpdated(this), null, new object[] { this });
			this.coreDefendExpiration = null;
			if (notify)
			{
				TINotificationQueueState.LogHabDefendInterestEnds(this);
			}
		}

		// Token: 0x06004034 RID: 16436 RVA: 0x0019E5A5 File Offset: 0x0019C7A5
		public void SetDefenseExpiry(TIDateTime expiry)
		{
			this.coreDefendExpiration = TIControlPoint.FindMissionPhaseAfter(expiry);
			this.coreDefendExpiration.AddSeconds(-60.0);
		}

		// Token: 0x06004035 RID: 16437 RVA: 0x0019E5C8 File Offset: 0x0019C7C8
		public List<TICouncilorState> GetProtectors()
		{
			List<TICouncilorState> list = new List<TICouncilorState>();
			foreach (TICouncilorState ticouncilorState in GameStateManager.AllFactions().SelectMany<TIFactionState, TICouncilorState>((TIFactionState x) => x.councilors))
			{
				if (ticouncilorState.active && ticouncilorState.location == this && ticouncilorState.protectingTarget == this)
				{
					list.Add(ticouncilorState);
				}
			}
			return list;
		}

		// Token: 0x06004036 RID: 16438 RVA: 0x0019E664 File Offset: 0x0019C864
		public float GetProtectionBonus(CouncilorAttribute attribute)
		{
			float num = 0f;
			foreach (TICouncilorState ticouncilorState in this.GetProtectors())
			{
				num += (float)ticouncilorState.GetAttribute(attribute, true, true, true, false, false, false);
			}
			return num;
		}

		// Token: 0x06004037 RID: 16439 RVA: 0x0019E6C8 File Offset: 0x0019C8C8
		public float GetLEOLabBonus(HabModuleSpecialRule rule, bool includeNonActive = false)
		{
			if (this.IsStation && base.orbitState.isEarthLEO)
			{
				float num;
				if (includeNonActive)
				{
					num = (from x in this.OkayModules()
						where x.moduleTemplate.specialRules.Contains(rule)
						select x).Sum<TIHabModuleState>((TIHabModuleState x) => x.moduleTemplate.specialRulesValue);
				}
				else
				{
					num = (from x in this.ActiveModules()
						where x.moduleTemplate.specialRules.Contains(rule)
						select x).Sum<TIHabModuleState>((TIHabModuleState x) => x.moduleTemplate.specialRulesValue);
				}
				switch (rule)
				{
				case HabModuleSpecialRule.LEOBonusArmyCombatValue:
				case HabModuleSpecialRule.LEOBonusPropagandaStrength:
				case HabModuleSpecialRule.LEOBonusMiltech:
				case HabModuleSpecialRule.LEOBonusWelfare:
				case HabModuleSpecialRule.LEOBonusLaunchFacilities:
				case HabModuleSpecialRule.LEOBonusKnowledge:
				case HabModuleSpecialRule.LEOBonusMissionControl:
				case HabModuleSpecialRule.LEOBonusEconomy:
				case HabModuleSpecialRule.LEOBonusUnity:
				case HabModuleSpecialRule.LEOBonusOppression:
				case HabModuleSpecialRule.LEOBonusEnvironment:
				case HabModuleSpecialRule.LEOBonusGovernment:
					return num;
				case HabModuleSpecialRule.LEOBonusAlienDetection:
				case HabModuleSpecialRule.LEOBonusHumanDetection:
					return (float)this.tier;
				}
			}
			return 0f;
		}

		// Token: 0x06004038 RID: 16440 RVA: 0x0019E7E0 File Offset: 0x0019C9E0
		public void SetUnderAssault(TIGameState assaulter, bool setting, bool alert)
		{
			bool underAssault = this.underAssault;
			this.underAssault = setting;
			if (underAssault != this.underAssault)
			{
				if (this.underAssault)
				{
					if (alert && assaulter.ref_faction != null)
					{
						TINotificationQueueState.LogMyHabAssaultInitiated(this, assaulter.ref_faction);
					}
					GameControl.eventManager.TriggerEvent(new BeginHabAssault(assaulter, this), null, new object[] { assaulter, this, this.ref_naturalSpaceObject });
					return;
				}
				GameControl.eventManager.TriggerEvent(new EndHabAssault(assaulter, this), null, new object[] { assaulter, this, this.ref_naturalSpaceObject });
			}
		}

		// Token: 0x06004039 RID: 16441 RVA: 0x0019E87C File Offset: 0x0019CA7C
		public void SetUnderBombardment()
		{
			if (!this.underBombardment)
			{
				List<TIHabModuleState> list = this.ActiveCombatModules();
				if (list.Count > 0)
				{
					foreach (TIHabModuleState tihabModuleState in list)
					{
						tihabModuleState.InitializeForBombardment();
					}
				}
				foreach (TIHabModuleState tihabModuleState2 in this.FunctionalModules())
				{
					tihabModuleState2.ResetBombadardmentArmor();
				}
			}
			this.underBombardment = true;
		}

		// Token: 0x0600403A RID: 16442 RVA: 0x0019E928 File Offset: 0x0019CB28
		public bool CheckLOSToOrbitalTarget(TISpaceFleetState fleet, TIDateTime time)
		{
			if (this.cachedLOSCheckTime != time || !this.enemyFleetInLineOfSight.ContainsKey(fleet))
			{
				this.enemyFleetInLineOfSight[fleet] = TISpaceShipState.BombardmentTargetInLineOfSight(fleet.ships[0], this, time);
				this.cachedLOSCheckTime = new TIDateTime(time);
			}
			return this.enemyFleetInLineOfSight[fleet];
		}

		// Token: 0x0600403B RID: 16443 RVA: 0x0019E988 File Offset: 0x0019CB88
		public void TryClearBombardmentStatus(TISpaceFleetState endingFleet)
		{
			List<TISpaceFleetState> fleetsInInterfaceOrbits = this.ref_spaceBody.fleetsInInterfaceOrbits;
			fleetsInInterfaceOrbits.Remove(endingFleet);
			this.underBombardment = fleetsInInterfaceOrbits.Any<TISpaceFleetState>((TISpaceFleetState x) => TIGameState.Valid(x) && x.bombardmentTarget != null && x.bombardmentTarget.ref_hab == this);
			if (!this.underBombardment)
			{
				this.enemyFleetInLineOfSight.Clear();
			}
		}

		// Token: 0x0600403C RID: 16444 RVA: 0x0019E9D4 File Offset: 0x0019CBD4
		public string GetLocalizedHabModuleList()
		{
			StringBuilder stringBuilder = new StringBuilder(this.displayName).AppendLine();
			stringBuilder.AppendLine();
			foreach (TIHabModuleState tihabModuleState in this.AllModules())
			{
				stringBuilder.AppendLine(tihabModuleState.displayName);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600403D RID: 16445 RVA: 0x0019EA4C File Offset: 0x0019CC4C
		public string BuildShortHabSummary(TIFactionState viewingFaction)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!this.IsAlien())
			{
				if (this.crew > 0)
				{
					stringBuilder.Append(TemplateManager.global.populationInlineSpritePath).Append(this.crew.ToString()).Append(" ");
				}
				foreach (FactionResource factionResource in Enums.FactionResources)
				{
					float netCurrentMonthlyIncome = this.GetNetCurrentMonthlyIncome(this.coreFaction, factionResource, false, false);
					if (netCurrentMonthlyIncome != 0f)
					{
						stringBuilder.Append(TIUtilities.InlineResourceStr(factionResource)).Append(TIUtilities.FormatSmallNumber(netCurrentMonthlyIncome, 7, 0, true, false)).Append(" ");
					}
				}
				foreach (TechCategory techCategory in Enums.TechCategories)
				{
					float netTechBonusByFaction = this.GetNetTechBonusByFaction(techCategory, this.coreFaction, false);
					if (netTechBonusByFaction != 0f)
					{
						stringBuilder.Append(TIGenericTechTemplate.categoryInlineSprite(techCategory)).Append(netTechBonusByFaction.ToPercent("P0")).Append(" ");
					}
				}
			}
			if (this.AllowsResupply(this.coreFaction, false, false))
			{
				stringBuilder.Append(TemplateManager.global.habResupplyPresentInlineSpritePath);
			}
			if (this.AllowsShipConstruction(this.coreFaction, false, false))
			{
				stringBuilder.Append(TemplateManager.global.habShipyardPresentInlineSpritePath);
			}
			if (this.GetModuleConstructionTimeModifier(false, null) < 1f)
			{
				stringBuilder.Append(TemplateManager.global.habModuleConstructionInlineSpritePath);
			}
			float num = this.SpaceCombatValue();
			if (num > 0f)
			{
				stringBuilder.Append(TemplateManager.global.habDefenseScoreInlineSpritePath).Append(num.ToString("N0"));
			}
			float num2 = this.AssaultCombatValue(true);
			if (num2 > 0f)
			{
				stringBuilder.Append(TemplateManager.global.spaceAssaultValueInlineSpritePath).Append(num2.ToString("N0"));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004050 RID: 16464 RVA: 0x0019EDDC File Offset: 0x0019CFDC
		[CompilerGenerated]
		private bool <ApplySavedTemplate>g__TryInstallModule|283_1(TIHabModuleTemplate proposedTemplate, int k, int i, ref List<TIHabModuleTemplate> rejectedModules, ref float netPower, ref TIResourcesCost baselineCost, ref TIHabState.<>c__DisplayClass283_0 A_7)
		{
			if (A_7.allowedModules.Contains(proposedTemplate.dataName) && this.sectors[k].ValidModuleForSlot(proposedTemplate, i))
			{
				bool flag = false;
				bool flag2 = false;
				if (this.sectors[k].habModules[i].empty || this.sectors[k].habModules[i].destroyed || this.sectors[k].habModules[i].decommissioning)
				{
					flag = true;
				}
				else if (this.sectors[k].habModules[i].CanUpgrade(base.faction) && proposedTemplate.UpgradesFrom == this.sectors[k].habModules[i].moduleTemplate)
				{
					flag2 = true;
				}
				if ((flag || flag2 || (A_7.replaceExisting && this.sectors[k].habModules[i].moduleTemplate.dataName != proposedTemplate.dataName)) && (!proposedTemplate.powerSource || proposedTemplate.IsNonSolarPower || proposedTemplate.ProspectivePower(this) > 0))
				{
					A_7.returnValue.Add(proposedTemplate);
					netPower += (float)proposedTemplate.ProspectivePower(this);
					if ((flag2 && this.sectors[k].habModules[i].powered) || this.sectors[k].habModules[i].underConstruction)
					{
						netPower -= (float)this.sectors[k].habModules[i].ModulePower();
					}
					TIResourcesCost tiresourcesCost = proposedTemplate.CostFromSpace(base.faction, this, flag2, false, 0, false);
					baselineCost.SumCosts_NoDuration(tiresourcesCost);
					TIResourcesCost tiresourcesCost2;
					if (base.faction.UnlockedSpaceResources && base.faction.HasAnySpaceResources)
					{
						tiresourcesCost2 = new TIResourcesCost(tiresourcesCost);
						if (!tiresourcesCost2.CanAfford(base.faction, 1f, null, float.PositiveInfinity))
						{
							tiresourcesCost2 = proposedTemplate.CostFromSpace(base.faction, this, flag2, true, 0, false);
						}
					}
					else
					{
						tiresourcesCost2 = proposedTemplate.CostFromEarth(base.faction, this, flag2);
					}
					if (!A_7.prospectiveOnly && tiresourcesCost2.CanAfford(base.faction, 1f, null, float.PositiveInfinity))
					{
						base.faction.playerControl.StartAction(new BuildHabModuleAction(proposedTemplate, this.sectors[k], i, tiresourcesCost2, delegate
						{
						}));
					}
				}
				else
				{
					rejectedModules.Add(proposedTemplate);
				}
				return true;
			}
			return false;
		}

		// Token: 0x040026D5 RID: 9941
		public const int maxSectors = 5;

		// Token: 0x040026D6 RID: 9942
		public const int maxSectorIdx = 4;

		// Token: 0x040026D7 RID: 9943
		public List<TISectorState> sectors;

		// Token: 0x040026D8 RID: 9944
		public List<TIHabDistrictState> districts;

		// Token: 0x040026DA RID: 9946
		public TIHabSiteState habSite;

		// Token: 0x040026DC RID: 9948
		public List<TICouncilorState> councilorsOnBoard;

		// Token: 0x040026DD RID: 9949
		public List<TIOfficerState> officersOnBoard;

		// Token: 0x040026E0 RID: 9952
		public string customHabIconResource = "";

		// Token: 0x040026E3 RID: 9955
		public bool anyCoreCompleted;

		// Token: 0x040026E4 RID: 9956
		public bool coreDefended;

		// Token: 0x040026E7 RID: 9959
		[SerializeField]
		private bool gameStateSubjectCreated;

		// Token: 0x040026E9 RID: 9961
		public TIConeLayoutState _dockedShipAbovePositions;

		// Token: 0x040026EB RID: 9963
		[fsIgnore]
		private Dictionary<TIFactionState, Dictionary<FactionResource, float>> netAnnualIncomes;

		// Token: 0x040026EC RID: 9964
		private float administrationModuleModifier;

		// Token: 0x040026ED RID: 9965
		[SerializeField]
		private string habSchematicTemplateName;

		// Token: 0x040026EE RID: 9966
		public TIDateTime HabSchematicAssignedDate;

		// Token: 0x040026EF RID: 9967
		[SerializeField]
		private HabSchematic habSchematic;

		// Token: 0x040026F0 RID: 9968
		private HabSchematic habSchematic_SaveRepair;

		// Token: 0x040026F2 RID: 9970
		[SerializeField]
		private HashSet<TISpaceFleetState> conflictFleets = new HashSet<TISpaceFleetState>();

		// Token: 0x040026F4 RID: 9972
		private GameObject baseObject;

		// Token: 0x040026F5 RID: 9973
		private List<TIHabModuleState> cachedOkayModules;

		// Token: 0x040026F6 RID: 9974
		private int okayModulesCachedFrame = -1;

		// Token: 0x040026F7 RID: 9975
		private List<TIHabModuleState> cachedFunctionalModules;

		// Token: 0x040026F8 RID: 9976
		private int functionalModulesCachedFrame = -1;

		// Token: 0x040026F9 RID: 9977
		private const bool allowSupplyTheft = false;

		// Token: 0x040026FA RID: 9978
		public readonly List<FactionResource> FarmProvidedResources = new List<FactionResource>
		{
			FactionResource.Water,
			FactionResource.Volatiles
		};

		// Token: 0x040026FB RID: 9979
		private Dictionary<FactionResource, float> cachedMonthlyRevenue = new Dictionary<FactionResource, float>();

		// Token: 0x040026FC RID: 9980
		private int monthlyRevenueCachedFrame;

		// Token: 0x040026FD RID: 9981
		private Dictionary<TISpaceFleetState, bool> enemyFleetInLineOfSight = new Dictionary<TISpaceFleetState, bool>();

		// Token: 0x040026FE RID: 9982
		private TIDateTime cachedLOSCheckTime;

		// Token: 0x040026FF RID: 9983
		public static readonly HabMetric[] HabMetrics = (HabMetric[])Enum.GetValues(typeof(HabMetric));

		// Token: 0x02000EDB RID: 3803
		public struct RingStruct
		{
			// Token: 0x04005A7D RID: 23165
			public bool NE;

			// Token: 0x04005A7E RID: 23166
			public bool NW;

			// Token: 0x04005A7F RID: 23167
			public bool SE;

			// Token: 0x04005A80 RID: 23168
			public bool SW;
		}

		// Token: 0x02000EDC RID: 3804
		public struct BaseConnectionStruct
		{
			// Token: 0x04005A81 RID: 23169
			public bool C42;

			// Token: 0x04005A82 RID: 23170
			public bool C16;

			// Token: 0x04005A83 RID: 23171
			public bool C36;

			// Token: 0x04005A84 RID: 23172
			public bool C46;

			// Token: 0x04005A85 RID: 23173
			public bool C56;

			// Token: 0x04005A86 RID: 23174
			public bool C76;
		}

		// Token: 0x02000EDD RID: 3805
		private struct ModulePlacementOrder
		{
			// Token: 0x06007A4C RID: 31308 RVA: 0x00315355 File Offset: 0x00313555
			public ModulePlacementOrder(string module, int sector, int slot)
			{
				this.module = module;
				this.sector = sector;
				this.slot = slot;
			}

			// Token: 0x04005A87 RID: 23175
			public string module;

			// Token: 0x04005A88 RID: 23176
			public int sector;

			// Token: 0x04005A89 RID: 23177
			public int slot;
		}
	}
}
