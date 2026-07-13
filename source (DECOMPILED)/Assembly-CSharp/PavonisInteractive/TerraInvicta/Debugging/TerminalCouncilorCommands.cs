using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Systems.UI;
using PavonisInteractive.TerraInvicta.Tasks;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Debugging
{
	// Token: 0x02000908 RID: 2312
	public class TerminalCouncilorCommands
	{
		// Token: 0x0600583E RID: 22590 RVA: 0x00285359 File Offset: 0x00283559
		public TerminalCouncilorCommands(TerminalController terminalController)
		{
			this.terminalController = terminalController;
			this.RegisterCommands();
		}

		// Token: 0x0600583F RID: 22591 RVA: 0x00285370 File Offset: 0x00283570
		private void RegisterCommands()
		{
			this.terminalController.RegisterCommand("giveorg", new CommandHandler(this.GiveOrg), "Add councilor first and last name OR faction dataName and unique org dataName to give an org to a councilor/faction: 'giveorg John Thomas,CentralIntelligenceAgency'");
			this.terminalController.RegisterCommand("killstate", new CommandHandler(this.KillState), "Kill the current UI Selected State (army, councilor, fleet, hab)");
			this.terminalController.RegisterCommand("killasset", new CommandHandler(this.KillAsset), "Kill the current UI Selected Asset (army, councilor, fleet");
			this.terminalController.RegisterCommand("forcemissions", new CommandHandler(this.ForceMissions), "Force Missions to complete(using for testing victory missions, may break other things; Use again to toggle)");
			this.terminalController.RegisterCommand("nosecrets", new CommandHandler(this.NoSecrets), "Set active player intel on all factions to max");
			this.terminalController.RegisterCommand("watchfactions", new CommandHandler(this.WatchHumanFactions), "Set active player intel on top-level human faction data to max");
			this.terminalController.RegisterCommand("designships", new CommandHandler(this.DesignShips), "Force all AI factions to update their ship designs");
			this.terminalController.RegisterCommand("dumpdesigns", new CommandHandler(this.DumpDesigns), "Summarize All ship designs in AI Log, option include faction");
			this.terminalController.RegisterCommand("setfaction", new CommandHandler(this.SetFaction), "Change active player faction. Not fully supported; can inspect some updated UIs but save and reload to play.");
			this.terminalController.RegisterCommand("detainme", new CommandHandler(this.DetainCouncilor), "Detain selected councilor to the assigned faction: detainme ResistCouncil");
			this.terminalController.RegisterCommand("addtrait", new CommandHandler(this.AddTrait), "Give trait to selected councilor");
			this.terminalController.RegisterCommand("removetrait", new CommandHandler(this.RemoveTrait), "Remove trait from selected councilor");
			this.terminalController.RegisterCommand("sight", new CommandHandler(this.SightAlienMissions), "Sight all alien missions");
			this.terminalController.RegisterCommand("teleport", new CommandHandler(this.TeleportCouncilor), "Teleport councilor (full name) to selected asset");
			this.terminalController.RegisterCommand("givexp", new CommandHandler(this.GiveXP), "Give XP to selected councilor: giveXP 200");
			this.terminalController.RegisterCommand("turnfaction", new CommandHandler(this.TurnFaction), "Compromise Faction: turnfaction SubmitCouncil");
		}

		// Token: 0x06005840 RID: 22592 RVA: 0x00285590 File Offset: 0x00283790
		public void TurnFaction(string[] args)
		{
			if (args.Length < 1)
			{
				this.terminalController.OutputError("Requires a faction dataName");
				return;
			}
			TIFactionState tifactionState = GameStateManager.FindByTemplate<TIFactionState>(args[0], false);
			if (tifactionState != null && tifactionState.councilors.Count > 0)
			{
				tifactionState.councilors.SelectRandomItem<TICouncilorState>().TurnCouncilor(GameControl.control.activePlayer);
			}
		}

		// Token: 0x06005841 RID: 22593 RVA: 0x002855F0 File Offset: 0x002837F0
		private void TeleportCouncilor(string[] args)
		{
			if (args.Length < 1)
			{
				this.terminalController.OutputError("Requires councilor first and last name");
			}
			TICouncilorState ticouncilorState = GameStateManager.IterateByClass<TICouncilorState>(false).FirstOrDefault<TICouncilorState>((TICouncilorState x) => x.displayName == args[0]);
			TIGameState uiselectedAssetState = GeneralControlsController.UISelectedAssetState;
			if (uiselectedAssetState != null)
			{
				if (uiselectedAssetState.hasEarthMapObject)
				{
					ticouncilorState.SetLocation(uiselectedAssetState.ref_region);
					return;
				}
				if (uiselectedAssetState.isSpaceFleetState)
				{
					ticouncilorState.SetLocation(uiselectedAssetState.ref_fleet.ships[0]);
					return;
				}
				if (uiselectedAssetState.ref_hab != null)
				{
					ticouncilorState.SetLocation(uiselectedAssetState.ref_hab);
					return;
				}
			}
			else
			{
				TIGameState uiotherSelectedState = GeneralControlsController.UIOtherSelectedState;
				if (uiotherSelectedState != null)
				{
					if (uiotherSelectedState.hasEarthMapObject)
					{
						ticouncilorState.SetLocation(uiotherSelectedState.ref_region);
						return;
					}
					if (uiotherSelectedState.isSpaceFleetState)
					{
						ticouncilorState.SetLocation(uiotherSelectedState.ref_fleet.ships[0]);
						return;
					}
					if (uiotherSelectedState.ref_hab != null)
					{
						ticouncilorState.SetLocation(uiotherSelectedState.ref_hab);
					}
				}
			}
		}

		// Token: 0x06005842 RID: 22594 RVA: 0x002856FC File Offset: 0x002838FC
		private void GiveOrg(string[] args)
		{
			if (args.Length < 2)
			{
				this.terminalController.OutputError("Requires councilor first and last name or faction name and org dataName, separated by a comma.");
				return;
			}
			TICouncilorState ticouncilorState = GameStateManager.IterateByClass<TICouncilorState>(false).FirstOrDefault<TICouncilorState>((TICouncilorState x) => x.displayName == args[0]);
			TIFactionState tifactionState = ((ticouncilorState != null) ? ticouncilorState.faction : null);
			if (ticouncilorState == null)
			{
				tifactionState = GameStateManager.FindByTemplate<TIFactionState>(args[0], false);
				if (tifactionState == null)
				{
					this.terminalController.OutputError("Bad councilor / faction name " + args[0] + " entered.");
					return;
				}
			}
			TIOrgState tiorgState = GameStateManager.IterateByClass<TIOrgState>(false).FirstOrDefault<TIOrgState>((TIOrgState x) => x.templateName == args[1]);
			if (tiorgState == null)
			{
				TIOrgTemplate tiorgTemplate = TemplateManager.Find<TIOrgTemplate>(args[1], false);
				if (tiorgTemplate == null)
				{
					this.terminalController.OutputError("Could not find org " + args[1]);
					return;
				}
				tifactionState.GrantNewOrgToCouncilor(ticouncilorState ?? tifactionState.councilors[0], tiorgTemplate.dataName);
			}
			else
			{
				TIFactionState factionOrbit = tiorgState.factionOrbit;
				if (factionOrbit != null)
				{
					factionOrbit.LoseOrg(tiorgState);
				}
				if (ticouncilorState == null)
				{
					tifactionState.AddOrgToFactionPool(tiorgState, null);
					foreach (TIFactionState tifactionState2 in GameStateManager.AllFactions())
					{
						if (tifactionState2.availableOrgs.Contains(tiorgState))
						{
							tifactionState2.availableOrgs.Remove(tiorgState);
							Debug.LogError("Removing cheated org from market of faction: " + tifactionState2.displayName);
						}
					}
				}
				else
				{
					List<TIOrgState> list;
					ticouncilorState.StealOrg(tiorgState, out list);
				}
			}
			if (((tiorgState != null) ? tiorgState.factionOrbit : null) == null)
			{
				Log.Error("No faction for cheated org", Array.Empty<object>());
				tiorgState.SetFactionOrbit(((ticouncilorState != null) ? ticouncilorState.faction : null) ?? tifactionState);
			}
		}

		// Token: 0x06005843 RID: 22595 RVA: 0x002858D0 File Offset: 0x00283AD0
		private void KillState(string[] args)
		{
			TIGameState uiotherSelectedState = GeneralControlsController.UIOtherSelectedState;
			if (uiotherSelectedState != null)
			{
				if (uiotherSelectedState.isArmyState)
				{
					uiotherSelectedState.ref_army.TakeDamage(1f, GameControl.control.activePlayer, null, false);
					return;
				}
				if (uiotherSelectedState.isCouncilorState)
				{
					uiotherSelectedState.ref_councilor.KillCouncilor(false, GameControl.control.activePlayer);
					return;
				}
				if (uiotherSelectedState.isSpaceFleetState)
				{
					using (List<TISpaceShipState>.Enumerator enumerator = new List<TISpaceShipState>(uiotherSelectedState.ref_fleet.ships).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							TISpaceShipState tispaceShipState = enumerator.Current;
							tispaceShipState.DestroyShip(true, null);
						}
						return;
					}
				}
				if (uiotherSelectedState.isHabState)
				{
					uiotherSelectedState.ref_hab.DestroyHab((uiotherSelectedState.ref_faction == GameControl.control.activePlayer) ? GameStateManager.AlienProxy() : GameControl.control.activePlayer, 0.25f, false, null, 0f);
					return;
				}
				if (uiotherSelectedState.isRegionSpaceFacility)
				{
					uiotherSelectedState.ref_regionSpaceFacility.region.DestroySpaceFacility(uiotherSelectedState.ref_regionSpaceFacility.spaceFacilityType, false);
					return;
				}
			}
			else
			{
				this.terminalController.OutputError("No selected state to kill");
			}
		}

		// Token: 0x06005844 RID: 22596 RVA: 0x00285A0C File Offset: 0x00283C0C
		private void KillAsset(string[] args)
		{
			TIGameState uiselectedAssetState = GeneralControlsController.UISelectedAssetState;
			if (uiselectedAssetState != null)
			{
				if (uiselectedAssetState.isArmyState)
				{
					uiselectedAssetState.ref_army.TakeDamage(1f, GameStateManager.AlienProxy(), null, false);
				}
				if (uiselectedAssetState.isCouncilorState)
				{
					uiselectedAssetState.ref_councilor.KillCouncilor(false, null);
				}
				if (!uiselectedAssetState.isSpaceFleetState)
				{
					return;
				}
				using (List<TISpaceShipState>.Enumerator enumerator = new List<TISpaceShipState>(uiselectedAssetState.ref_fleet.ships).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TISpaceShipState tispaceShipState = enumerator.Current;
						tispaceShipState.DestroyShip(true, null);
					}
					return;
				}
			}
			this.terminalController.OutputError("No selected asset to kill");
		}

		// Token: 0x06005845 RID: 22597 RVA: 0x00285AC4 File Offset: 0x00283CC4
		private void ForceMissions(string[] args)
		{
			CouncilorMissionCanvasController component = GameControl.control._canvasStack.CouncilorMissionController.GameObject.GetComponent<CouncilorMissionCanvasController>();
			if (!component.forceAllowMissions)
			{
				component.forceAllowMissions = true;
				return;
			}
			component.forceAllowMissions = false;
		}

		// Token: 0x06005846 RID: 22598 RVA: 0x00285B04 File Offset: 0x00283D04
		private void WatchHumanFactions(string[] args)
		{
			foreach (TIFactionState tifactionState in GameStateManager.AllHumanFactions())
			{
				GameControl.control.activePlayer.SetIntel(tifactionState, 1f, null, false);
			}
		}

		// Token: 0x06005847 RID: 22599 RVA: 0x00285B40 File Offset: 0x00283D40
		private void NoSecrets(string[] args)
		{
			foreach (TIFactionState tifactionState in GameStateManager.AllFactions())
			{
				GameControl.control.activePlayer.SetIntel(tifactionState, 1f, null, false);
				foreach (TICouncilorState ticouncilorState in tifactionState.councilors)
				{
					GameControl.control.activePlayer.SetIntel(ticouncilorState, 1f, null, false);
				}
			}
			if (args.Length != 0 && args[0] == "1")
			{
				foreach (TISpaceBodyState tispaceBodyState in GameStateManager.IterateByClass<TISpaceBodyState>(false))
				{
					GameControl.control.activePlayer.ProspectSpaceBody(tispaceBodyState);
				}
			}
		}

		// Token: 0x06005848 RID: 22600 RVA: 0x00285C34 File Offset: 0x00283E34
		private void DesignShips(string[] args)
		{
			TIFactionState tifactionState = GameStateManager.FindByTemplate<TIFactionState>(args[0], false);
			if (tifactionState != null && tifactionState.player.isAI)
			{
				List<string> list = tifactionState.shipDesigns.Select<TISpaceShipTemplate, string>((TISpaceShipTemplate x) => x.dataName).ToList<string>();
				AIDailyFactionPlanner.DesignShips(tifactionState, null);
				using (IEnumerator<TISpaceShipTemplate> enumerator = tifactionState.shipDesigns.OrderBy<TISpaceShipTemplate, ShipRole>((TISpaceShipTemplate x) => x.role).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TISpaceShipTemplate tispaceShipTemplate = enumerator.Current;
						if (!list.Contains(tispaceShipTemplate.dataName))
						{
							TIFactionState.LogAI("NEW: " + tispaceShipTemplate.DebugSummary(), false);
						}
						else
						{
							TIFactionState.LogAI("OLD: " + tispaceShipTemplate.DebugSummary(), false);
						}
					}
					return;
				}
			}
			this.terminalController.OutputError("Could not find faction " + args[0]);
		}

		// Token: 0x06005849 RID: 22601 RVA: 0x00285D4C File Offset: 0x00283F4C
		private void DumpDesigns(string[] args)
		{
			List<TIFactionState> list = new List<TIFactionState>();
			if (args.Length != 0)
			{
				TIFactionState tifactionState = GameStateManager.FindByTemplate<TIFactionState>(args[0], false);
				if (tifactionState != null)
				{
					list.Add(tifactionState);
				}
			}
			if (list.Count == 0)
			{
				list.AddRange(GameStateManager.AllFactions());
			}
			foreach (TIFactionState tifactionState2 in list)
			{
				foreach (TISpaceShipTemplate tispaceShipTemplate in tifactionState2.shipDesigns)
				{
					TIFactionState.LogAI(tispaceShipTemplate.DebugSummary(), false);
				}
			}
		}

		// Token: 0x0600584A RID: 22602 RVA: 0x00285E10 File Offset: 0x00284010
		private void SetFaction(string[] args)
		{
			TIFactionState tifactionState = GameStateManager.FindByTemplate<TIFactionState>(args[0], false);
			if (tifactionState != null && tifactionState.player.isAI)
			{
				GameControl.SetActivePlayer(tifactionState);
				World.Active.GetExistingManager<CanvasManager>().ResetActivePlayerDuringRunTime();
				SpaceObjectSymbolController[] array = global::UnityEngine.Object.FindObjectsOfType<SpaceObjectSymbolController>(true);
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActivePlayer();
				}
				SingleMarkerController[] array2 = global::UnityEngine.Object.FindObjectsOfType<SingleMarkerController>(true);
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].SetActivePlayer(false);
				}
				HabSiteController[] array3 = global::UnityEngine.Object.FindObjectsOfType<HabSiteController>(true);
				for (int i = 0; i < array3.Length; i++)
				{
					array3[i].SetActivePlayer(false);
				}
				return;
			}
			this.terminalController.OutputError("Could not find AI faction " + args[0]);
		}

		// Token: 0x0600584B RID: 22603 RVA: 0x00285EC8 File Offset: 0x002840C8
		private void DetainCouncilor(string[] args)
		{
			TIFactionState tifactionState = null;
			if (args.Length >= 1)
			{
				tifactionState = GameStateManager.FindByTemplate<TIFactionState>(args[0], false);
			}
			if (tifactionState == null)
			{
				tifactionState = GameControl.control.activePlayer;
			}
			if (!(tifactionState != null))
			{
				this.terminalController.OutputError("No faction selected");
				return;
			}
			if (GeneralControlsController.UISelectedAssetState.isCouncilorState && tifactionState != GeneralControlsController.UISelectedAssetState.ref_faction)
			{
				GeneralControlsController.UISelectedAssetState.ref_councilor.DetainCouncilor(tifactionState, 2f, 1f, true);
				return;
			}
			if (GeneralControlsController.UIOtherSelectedState.isCouncilorState && tifactionState != GeneralControlsController.UIOtherSelectedState.ref_faction)
			{
				GeneralControlsController.UIOtherSelectedState.ref_councilor.DetainCouncilor(tifactionState, 2f, 1f, true);
				return;
			}
			this.terminalController.OutputError("No councilor targeted");
		}

		// Token: 0x0600584C RID: 22604 RVA: 0x00285FA0 File Offset: 0x002841A0
		private void AddTrait(string[] args)
		{
			if (args.Length < 1)
			{
				this.terminalController.OutputError("No trait template name specified");
				return;
			}
			TITraitTemplate titraitTemplate = TemplateManager.Find<TITraitTemplate>(args[0], false);
			if (titraitTemplate == null)
			{
				this.terminalController.OutputError("No trait found");
				return;
			}
			TICouncilorState ticouncilorState = GeneralControlsController.UISelectedAssetState as TICouncilorState;
			if (ticouncilorState == null)
			{
				ticouncilorState = GeneralControlsController.UIOtherSelectedState as TICouncilorState;
			}
			if (ticouncilorState != null)
			{
				ticouncilorState.AddTrait(titraitTemplate, false);
				return;
			}
			this.terminalController.OutputError("No councilor selected");
		}

		// Token: 0x0600584D RID: 22605 RVA: 0x00286028 File Offset: 0x00284228
		private void RemoveTrait(string[] args)
		{
			if (args.Length >= 1)
			{
				TITraitTemplate titraitTemplate = TemplateManager.Find<TITraitTemplate>(args[0], false);
				if (titraitTemplate != null)
				{
					TICouncilorState ticouncilorState = GeneralControlsController.UISelectedAssetState as TICouncilorState;
					if (ticouncilorState == null)
					{
						ticouncilorState = GeneralControlsController.UIOtherSelectedState as TICouncilorState;
					}
					if (!(ticouncilorState != null))
					{
						this.terminalController.OutputError("No councilor selected");
						return;
					}
					if (!ticouncilorState.RemoveTrait(titraitTemplate))
					{
						this.terminalController.OutputError("Trait not found on councilor");
						return;
					}
				}
				else
				{
					this.terminalController.OutputError("No trait found");
				}
				return;
			}
			this.terminalController.OutputError("No trait template name specified");
		}

		// Token: 0x0600584E RID: 22606 RVA: 0x002860C0 File Offset: 0x002842C0
		private void SightAlienMissions(string[] args)
		{
			foreach (TICouncilorState ticouncilorState in GameStateManager.AlienFaction().councilors)
			{
				if (ticouncilorState.OnEarth && ticouncilorState.HasMission)
				{
					ticouncilorState.ref_region.ref_regionAlienActivity.ActivitySightedByFaction(GameControl.control.activePlayer, ticouncilorState.activeMission.missionTemplate, ticouncilorState.activeMission.target.ref_councilor, ticouncilorState.activeMission.target.ref_faction, ticouncilorState.activeMission);
				}
			}
		}

		// Token: 0x0600584F RID: 22607 RVA: 0x0028616C File Offset: 0x0028436C
		private void GiveXP(string[] args)
		{
			int num = 0;
			if (args.Length >= 1)
			{
				num = int.Parse(args[0]);
			}
			TICouncilorState ticouncilorState = GeneralControlsController.UISelectedAssetState as TICouncilorState;
			if (ticouncilorState == null)
			{
				ticouncilorState = GeneralControlsController.UIOtherSelectedState as TICouncilorState;
			}
			if (ticouncilorState != null)
			{
				ticouncilorState.ChangeXP(num);
			}
		}

		// Token: 0x04003FD9 RID: 16345
		private TerminalController terminalController;
	}
}
