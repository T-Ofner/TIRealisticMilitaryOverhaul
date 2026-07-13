using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using PavonisInteractive.TerraInvicta.Tasks;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200077F RID: 1919
	public class TIPromptQueueState : TIGameState
	{
		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06003CBF RID: 15551 RVA: 0x0017C3CC File Offset: 0x0017A5CC
		// (set) Token: 0x06003CC0 RID: 15552 RVA: 0x0017C3D4 File Offset: 0x0017A5D4
		public List<Prompt> activePlayerNationPromptList { get; private set; }

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06003CC1 RID: 15553 RVA: 0x0017C3DD File Offset: 0x0017A5DD
		// (set) Token: 0x06003CC2 RID: 15554 RVA: 0x0017C3E5 File Offset: 0x0017A5E5
		public List<Prompt> activePlayerFactionPromptList { get; private set; }

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06003CC3 RID: 15555 RVA: 0x0017C3EE File Offset: 0x0017A5EE
		public bool anyBlocking
		{
			get
			{
				return this.nationList.Count > 0 || this.factionList.Count > 0;
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06003CC4 RID: 15556 RVA: 0x0017C40E File Offset: 0x0017A60E
		public static bool anyBlockingPrompt
		{
			get
			{
				return GameStateManager.PromptQueue().anyBlocking;
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06003CC5 RID: 15557 RVA: 0x0017C41A File Offset: 0x0017A61A
		public bool anyActivePlayerBlocking
		{
			get
			{
				return this.activePlayerNationPromptList.Count > 0 || this.activePlayerFactionPromptList.Count > 0;
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06003CC6 RID: 15558 RVA: 0x0017C43A File Offset: 0x0017A63A
		public static bool anyActivePlayerBlockingPrompt
		{
			get
			{
				return GameStateManager.PromptQueue().anyActivePlayerBlocking;
			}
		}

		// Token: 0x06003CC7 RID: 15559 RVA: 0x0017C448 File Offset: 0x0017A648
		public override void PostGameStateCreateInit_OnCreationOnly_1()
		{
			if (!this.gameStateSubjectCreated)
			{
				this.nationList = new List<Prompt>();
				this.factionList = new List<Prompt>();
				this.activePlayerNationPromptList = new List<Prompt>();
				this.activePlayerFactionPromptList = new List<Prompt>();
			}
			if (this.gameTime == null)
			{
				this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			}
		}

		// Token: 0x06003CC8 RID: 15560 RVA: 0x0017C4A4 File Offset: 0x0017A6A4
		public override void PostGlobalGameStateCreateInit_2()
		{
			this.projectSelectionStrategy = new StratProjectSelector();
			this.techSelectionStrategy = new StratTechSelector();
			this.policyResponseSelectionStrategy = new StratPolicyResponseSelector();
			this.combatInitStrategy = new StratCombatInitStrategy();
			this.narrativeResponseStrategy = new StratNarrativeResponseSelector();
			this.globalValues = GameStateManager.GlobalValues();
			this.councilorMissionPlanner = AICouncilorMissionPlanner.singleton;
		}

		// Token: 0x06003CC9 RID: 15561 RVA: 0x0017C4FE File Offset: 0x0017A6FE
		public override void PostCanvasManagerCreateInit_3()
		{
			GameControl.eventManager.TriggerEvent(new BlockingPromptUpdated(), null, Array.Empty<object>());
		}

		// Token: 0x06003CCA RID: 15562 RVA: 0x0017C518 File Offset: 0x0017A718
		public override void PostAllStartUpInit_5()
		{
			foreach (Prompt prompt in this.nationList.ToList<Prompt>())
			{
				if (!TIGameState.Valid(prompt.actingState) || !TIGameState.Valid(prompt.promptingGameState) || (prompt.relatedGameState != null && !TIGameState.Valid(prompt.relatedGameState)))
				{
					Log.Error("Prompt left with bad game state. Deleting.", Array.Empty<object>());
					this.nationList.Remove(prompt);
				}
			}
			if (this.gameStateSubjectCreated && this.activePlayerNationPromptList.Count > 0)
			{
				GameControl.eventManager.TriggerEvent(new BlockingPromptOnStartup(), null, Array.Empty<object>());
			}
			this.gameStateSubjectCreated = true;
		}

		// Token: 0x06003CCB RID: 15563 RVA: 0x0017C5F0 File Offset: 0x0017A7F0
		public static string GetBlockingDetailStr()
		{
			TIPromptQueueState tipromptQueueState = GameStateManager.FindGameState<TIPromptQueueState>();
			StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.GeneralControls.TimeIsBlocked"));
			foreach (Prompt prompt in tipromptQueueState.activePlayerFactionPromptList)
			{
				stringBuilder.AppendLine(Loc.T(new StringBuilder("UI.GeneralControls.").Append(prompt.name).ToString()));
			}
			foreach (Prompt prompt2 in tipromptQueueState.activePlayerNationPromptList)
			{
				stringBuilder.AppendLine(Loc.T(new StringBuilder("UI.GeneralControls.").Append(prompt2.name).ToString()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003CCC RID: 15564 RVA: 0x0017C6E4 File Offset: 0x0017A8E4
		public void AddPrompt(Prompt newPrompt)
		{
			if (newPrompt.actingState.isFactionState)
			{
				if (!this.factionList.Contains(newPrompt))
				{
					this.factionList.Add(newPrompt);
					if (newPrompt.actingState == GameControl.control.activePlayer)
					{
						this.activePlayerFactionPromptList.Add(newPrompt);
						GameControl.eventManager.TriggerEvent(new BlockingPromptUpdated(), null, Array.Empty<object>());
						return;
					}
				}
			}
			else
			{
				TINationState ref_nation = newPrompt.actingState.ref_nation;
				if (ref_nation != null && !this.nationList.Contains(newPrompt))
				{
					this.nationList.Add(newPrompt);
					if (ref_nation.executiveFaction == GameControl.control.activePlayer)
					{
						this.activePlayerNationPromptList.Add(newPrompt);
						GameControl.eventManager.TriggerEvent(new BlockingPromptUpdated(), null, Array.Empty<object>());
					}
				}
			}
		}

		// Token: 0x06003CCD RID: 15565 RVA: 0x0017C7C4 File Offset: 0x0017A9C4
		public void AddPrompt(TIGameState actingState, TIGameState promptingGameState, TIGameState relatedGameState, string name, int value = 0)
		{
			if (actingState.isFactionState)
			{
				Prompt prompt = new Prompt(actingState, promptingGameState, relatedGameState, name, value);
				if (!this.factionList.Contains(prompt))
				{
					this.factionList.Add(prompt);
					if (actingState == GameControl.control.activePlayer)
					{
						this.activePlayerFactionPromptList.Add(prompt);
						GameControl.eventManager.TriggerEvent(new BlockingPromptUpdated(), null, Array.Empty<object>());
						return;
					}
				}
			}
			else
			{
				TINationState ref_nation = actingState.ref_nation;
				Prompt prompt2 = new Prompt(ref_nation, promptingGameState, relatedGameState, name, value);
				if (ref_nation != null)
				{
					if (this.nationList.Contains(prompt2))
					{
						Log.Error("Duplicate Prompt: " + prompt2.ToString(), Array.Empty<object>());
						return;
					}
					this.nationList.Add(prompt2);
					if (ref_nation.executiveFaction == GameControl.control.activePlayer)
					{
						this.activePlayerNationPromptList.Add(prompt2);
						GameControl.eventManager.TriggerEvent(new BlockingPromptUpdated(), null, Array.Empty<object>());
						return;
					}
				}
				else
				{
					Log.Error("Invalid Prompt: " + prompt2.ToString(), Array.Empty<object>());
				}
			}
		}

		// Token: 0x06003CCE RID: 15566 RVA: 0x0017C8EF File Offset: 0x0017AAEF
		public static void AddPromptStatic(Prompt prompt)
		{
			GameStateManager.FindGameState<TIPromptQueueState>().AddPrompt(prompt);
		}

		// Token: 0x06003CCF RID: 15567 RVA: 0x0017C8FC File Offset: 0x0017AAFC
		public static void AddPromptStatic(TIGameState actingState, TIGameState promptingGameState, TIGameState relatedGameState, string name, int value = 0)
		{
			GameStateManager.FindGameState<TIPromptQueueState>().AddPrompt(actingState, promptingGameState, relatedGameState, name, value);
		}

		// Token: 0x06003CD0 RID: 15568 RVA: 0x0017C910 File Offset: 0x0017AB10
		public bool RemovePrompt(Prompt prompt)
		{
			bool flag = false;
			if (prompt.actingState.isFactionState)
			{
				flag = this.factionList.Remove(prompt);
				if (prompt.actingState == GameControl.control.activePlayer)
				{
					this.activePlayerFactionPromptList.Remove(prompt);
					GameControl.eventManager.TriggerEvent(new BlockingPromptUpdated(), null, Array.Empty<object>());
				}
			}
			else
			{
				TIPolityState tipolityState = prompt.actingState as TIPolityState;
				if (tipolityState != null)
				{
					flag = this.nationList.Remove(prompt);
					if (tipolityState.ref_nation.executiveFaction == GameControl.control.activePlayer || (tipolityState.ref_nation.executiveFaction == null && !tipolityState.ref_nation.extant))
					{
						this.activePlayerNationPromptList.Remove(prompt);
						GameControl.eventManager.TriggerEvent(new BlockingPromptUpdated(), null, Array.Empty<object>());
					}
				}
			}
			if (!this.factionList.Any<Prompt>() && !this.nationList.Any<Prompt>())
			{
				GameControl.eventManager.TriggerEvent(new PromptQueueCleared(), null, Array.Empty<object>());
			}
			return flag;
		}

		// Token: 0x06003CD1 RID: 15569 RVA: 0x0017CA2D File Offset: 0x0017AC2D
		public void RemovePrompt(TIGameState actingState, TIGameState promptingGameState, TIGameState relatedGameState, string name, int value = 0)
		{
			this.RemovePrompt(new Prompt(actingState, promptingGameState, relatedGameState, name, value));
		}

		// Token: 0x06003CD2 RID: 15570 RVA: 0x0017CA42 File Offset: 0x0017AC42
		public static void RemovePromptStatic(Prompt prompt)
		{
			GameStateManager.PromptQueue().RemovePrompt(prompt);
		}

		// Token: 0x06003CD3 RID: 15571 RVA: 0x0017CA50 File Offset: 0x0017AC50
		public static void RemovePromptStatic(TIGameState actingState, TIGameState promptingGameState, TIGameState relatedGameState, string name, int value = 0)
		{
			TIPromptQueueState.RemovePromptStatic(new Prompt(actingState, promptingGameState, relatedGameState, name, value));
		}

		// Token: 0x06003CD4 RID: 15572 RVA: 0x0017CA62 File Offset: 0x0017AC62
		public bool HasPrompt(Prompt promptToCheck)
		{
			if (promptToCheck.actingState.isFactionState)
			{
				return this.factionList.Contains(promptToCheck);
			}
			return promptToCheck.actingState is TIPolityState && this.nationList.Contains(promptToCheck);
		}

		// Token: 0x06003CD5 RID: 15573 RVA: 0x0017CA9B File Offset: 0x0017AC9B
		public bool HasPrompt(TIGameState actingState, TIGameState promptingGameState, TIGameState relatedGameState, string name, int value = 0)
		{
			return this.HasPrompt(new Prompt(actingState, promptingGameState, relatedGameState, name, value));
		}

		// Token: 0x06003CD6 RID: 15574 RVA: 0x0017CAAF File Offset: 0x0017ACAF
		public static bool HasPromptStatic(Prompt promptToCheck)
		{
			return GameStateManager.PromptQueue().HasPrompt(promptToCheck);
		}

		// Token: 0x06003CD7 RID: 15575 RVA: 0x0017CABC File Offset: 0x0017ACBC
		public static bool HasPromptStatic(TIGameState actingState, TIGameState promptingGameState, TIGameState relatedGameState, string name, int value = 0)
		{
			return TIPromptQueueState.HasPromptStatic(new Prompt(actingState, promptingGameState, relatedGameState, name, value));
		}

		// Token: 0x06003CD8 RID: 15576 RVA: 0x0017CAD0 File Offset: 0x0017ACD0
		public bool HasAnyPromptofType(string name, bool factionOnly = false, bool nationOnly = false)
		{
			return (!nationOnly && this.factionList.Any<Prompt>((Prompt x) => x.name == name)) || (!factionOnly && this.nationList.Any<Prompt>((Prompt x) => x.name == name));
		}

		// Token: 0x06003CD9 RID: 15577 RVA: 0x0017CB24 File Offset: 0x0017AD24
		public void HandlePrompts()
		{
			foreach (Prompt prompt in new List<Prompt>(this.factionList))
			{
				TIFactionState ref_faction = prompt.actingState.ref_faction;
				if (ref_faction.player.isAI)
				{
					string text = prompt.name;
					if (text != null)
					{
						uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
						if (num <= 629440155U)
						{
							if (num <= 282092187U)
							{
								if (num != 31176079U)
								{
									if (num != 215492961U)
									{
										if (num == 282092187U)
										{
											if (text == "PromptSelectTech")
											{
												this.HandleSelectTech(ref_faction, prompt.value);
											}
										}
									}
									else if (text == "PromptFactionContactRespondToOffer")
									{
										TIMissionState timissionState = prompt.relatedGameState as TIMissionState;
										this.HandleFactionContactRespondToOffer(ref_faction, timissionState.target.ref_faction, timissionState);
									}
								}
								else if (text == "PromptStealProject")
								{
									TIMissionState timissionState2 = prompt.relatedGameState as TIMissionState;
									this.HandleStealProject(ref_faction, timissionState2.councilor, timissionState2.target, timissionState2);
								}
							}
							else if (num != 492343306U)
							{
								if (num != 610075336U)
								{
									if (num == 629440155U)
									{
										if (text == "PromptSelectSpaceCombatStance")
										{
											this.HandleSelectSpaceCombatStance(ref_faction, prompt.relatedGameState as TISpaceCombatState);
										}
									}
								}
								else if (text == "PromptSelectProject")
								{
									this.HandleSelectProject(ref_faction, prompt.value);
								}
							}
							else if (text == "PromptSelectSpaceCombatBid")
							{
								this.HandleSelectSpaceCombatBid(ref_faction, prompt.relatedGameState as TISpaceCombatState);
							}
						}
						else if (num <= 2071856233U)
						{
							if (num != 1482437579U)
							{
								if (num != 1947397857U)
								{
									if (num == 2071856233U)
									{
										if (text == "PromptFactionContactMakeOffer")
										{
											TIMissionState timissionState3 = prompt.relatedGameState as TIMissionState;
											this.HandleFactionContactMakeOffer(ref_faction, timissionState3.target.ref_faction, timissionState3);
										}
									}
								}
								else if (text == "PromptDropOrgs")
								{
									this.HandleDropUnassignedOrgs(ref_faction);
								}
							}
							else if (text == "PromptAddressNarrativeEvent")
							{
								this.HandleRespondToNarrativeEvent(prompt, ref_faction, prompt.promptingGameState, prompt.relatedGameState);
							}
						}
						else if (num != 2075706110U)
						{
							if (num != 3207435152U)
							{
								if (num == 4042397024U)
								{
									if (text == "PromptSabotageProject")
									{
										TIMissionState timissionState4 = prompt.relatedGameState as TIMissionState;
										this.HandleSabotageProject(ref_faction, timissionState4.councilor, timissionState4.target, timissionState4);
									}
								}
							}
							else if (text == "PromptSelectCouncilorMissions")
							{
								this.HandlePlanMissions(ref_faction, prompt);
								return;
							}
						}
						else if (text == "PromptChangeTrajectory")
						{
							TIFactionState tifactionState = ref_faction;
							TISpaceFleetState ref_fleet = prompt.promptingGameState.ref_fleet;
							TIGameState relatedGameState = prompt.relatedGameState;
							this.HandlePromptChangeTrajectory(tifactionState, ref_fleet, (relatedGameState != null) ? relatedGameState.ref_fleet : null, prompt.promptingGameState.ref_fleet.proposedTrajectories);
						}
					}
				}
			}
			foreach (Prompt prompt2 in new List<Prompt>(this.nationList))
			{
				TINationState ref_nation = prompt2.actingState.ref_nation;
				if (ref_nation.executiveFaction == null || ref_nation.executiveFaction.player.isAI)
				{
					string text = prompt2.name;
					if (text != null)
					{
						uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
						if (num <= 2900450226U)
						{
							if (num <= 2355149519U)
							{
								if (num != 1481396765U)
								{
									if (num != 1482437579U)
									{
										if (num == 2355149519U)
										{
											if (text == "PromptRespondToEndRivalryCall")
											{
												this.HandleEndRivalry(ref_nation, prompt2.promptingGameState as TINationState);
											}
										}
									}
									else if (text == "PromptAddressNarrativeEvent")
									{
										this.HandleRespondToNarrativeEvent(prompt2, ref_nation, prompt2.promptingGameState, prompt2.relatedGameState);
									}
								}
								else if (text == "PromptSelectPolicy")
								{
									this.HandleSelectPolicy(ref_nation, prompt2.promptingGameState as TIFactionState, prompt2.relatedGameState as TICouncilorState);
								}
							}
							else if (num != 2737292978U)
							{
								if (num != 2883068329U)
								{
									if (num == 2900450226U)
									{
										if (text == "PromptRespondToTransferRegionCall")
										{
											this.HandleRegionDemanded(ref_nation, prompt2.promptingGameState.ref_nation, prompt2.relatedGameState.ref_region);
										}
									}
								}
								else if (text == "PromptNationLeavesDarkFederation_Violent")
								{
									this.HandleNationLeavesMyDarkFederation_Violent(ref_nation, prompt2.promptingGameState.ref_nation, prompt2);
								}
							}
							else if (text == "PromptRespondToFormAllianceCall")
							{
								this.HandleProposedAlliance(ref_nation, prompt2.promptingGameState as TINationState);
							}
						}
						else if (num <= 3716459916U)
						{
							if (num != 2995569124U)
							{
								if (num != 3394191324U)
								{
									if (num == 3716459916U)
									{
										if (text == "PromptRespondToJoinFederationCall")
										{
											this.HandleFederation(ref_nation, prompt2.promptingGameState.ref_nation);
										}
									}
								}
								else if (text == "PromptArmyOrderedToDepart")
								{
									this.HandleResponseToArmyBooted(prompt2);
								}
							}
							else if (text == "PromptNationLeavesDarkFederation_Policy")
							{
								this.HandleNationLeavesMyDarkFederation_Policy(ref_nation, prompt2.promptingGameState.ref_nation, prompt2);
							}
						}
						else if (num != 3757877436U)
						{
							if (num != 4016174268U)
							{
								if (num == 4202808030U)
								{
									if (text == "PromptRespondToUnificationCall")
									{
										this.HandleUnification(ref_nation, prompt2.promptingGameState as TINationState);
									}
								}
							}
							else if (text == "PromptRespondToAllyOffensiveWarCall")
							{
								this.HandleCallToOffensiveWar(ref_nation, prompt2.promptingGameState as TINationState, prompt2.relatedGameState as TIWarState);
							}
						}
						else if (text == "PromptRespondToEndWarCall")
						{
							if (!prompt2.relatedGameState.deleted)
							{
								this.HandleEndWar(ref_nation, prompt2.promptingGameState as TINationState, prompt2.relatedGameState as TIWarState);
							}
							else
							{
								Log.Error("tried to resolve EndWar prompt on a deleted, nonexistant war", Array.Empty<object>());
								this.nationList.Remove(prompt2);
							}
						}
					}
				}
				else if (!this.activePlayerNationPromptList.Contains(prompt2))
				{
					Log.Error("Bad Player Prompt " + prompt2.name + ". Game may be in bad state.", Array.Empty<object>());
					this.nationList.Remove(prompt2);
				}
			}
		}

		// Token: 0x06003CDA RID: 15578 RVA: 0x0017D2F4 File Offset: 0x0017B4F4
		public static bool PlayerMissionPrompt(Prompt prompt)
		{
			string name = prompt.name;
			return name != null && (name == "PromptSabotageProject" || name == "PromptStealProject" || name == "PromptFactionContactMakeOffer");
		}

		// Token: 0x06003CDB RID: 15579 RVA: 0x0017D338 File Offset: 0x0017B538
		public static bool PlayerOperationPrompt(Prompt prompt)
		{
			string name = prompt.name;
			return name != null && name == "PromptChangeTrajectory";
		}

		// Token: 0x06003CDC RID: 15580 RVA: 0x0017D360 File Offset: 0x0017B560
		public static bool ActivePlayerHasSaveBlockingPrompt()
		{
			TIPromptQueueState tipromptQueueState = GameStateManager.FindGameState<TIPromptQueueState>();
			List<Prompt> list = new List<Prompt>(tipromptQueueState.activePlayerFactionPromptList);
			list.AddRange(tipromptQueueState.activePlayerNationPromptList);
			foreach (Prompt prompt in list)
			{
				string name = prompt.name;
				if (name != null)
				{
					uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
					if (num <= 2462446810U)
					{
						if (num <= 629440155U)
						{
							if (num <= 215492961U)
							{
								if (num != 31176079U)
								{
									if (num != 215492961U)
									{
										continue;
									}
									if (!(name == "PromptFactionContactRespondToOffer"))
									{
										continue;
									}
								}
								else if (!(name == "PromptStealProject"))
								{
									continue;
								}
							}
							else if (num != 492343306U)
							{
								if (num != 629440155U)
								{
									continue;
								}
								if (!(name == "PromptSelectSpaceCombatStance"))
								{
									continue;
								}
							}
							else if (!(name == "PromptSelectSpaceCombatBid"))
							{
								continue;
							}
						}
						else if (num <= 1482437579U)
						{
							if (num != 1481396765U)
							{
								if (num != 1482437579U)
								{
									continue;
								}
								if (!(name == "PromptAddressNarrativeEvent"))
								{
									continue;
								}
							}
							else if (!(name == "PromptSelectPolicy"))
							{
								continue;
							}
						}
						else if (num != 2071856233U)
						{
							if (num != 2355149519U)
							{
								if (num != 2462446810U)
								{
									continue;
								}
								if (!(name == "PromptSelectTrajectory"))
								{
									continue;
								}
							}
							else if (!(name == "PromptRespondToEndRivalryCall"))
							{
								continue;
							}
						}
						else if (!(name == "PromptFactionContactMakeOffer"))
						{
							continue;
						}
					}
					else if (num <= 2995569124U)
					{
						if (num <= 2737292978U)
						{
							if (num != 2623500372U)
							{
								if (num != 2737292978U)
								{
									continue;
								}
								if (!(name == "PromptRespondToFormAllianceCall"))
								{
									continue;
								}
							}
							else if (!(name == "PromptBeginCombat"))
							{
								continue;
							}
						}
						else if (num != 2883068329U)
						{
							if (num != 2900450226U)
							{
								if (num != 2995569124U)
								{
									continue;
								}
								if (!(name == "PromptNationLeavesDarkFederation_Policy"))
								{
									continue;
								}
							}
							else if (!(name == "PromptRespondToTransferRegionCall"))
							{
								continue;
							}
						}
						else if (!(name == "PromptNationLeavesDarkFederation_Violent"))
						{
							continue;
						}
					}
					else if (num <= 3757877436U)
					{
						if (num != 3394191324U)
						{
							if (num != 3757877436U)
							{
								continue;
							}
							if (!(name == "PromptRespondToEndWarCall"))
							{
								continue;
							}
						}
						else if (!(name == "PromptArmyOrderedToDepart"))
						{
							continue;
						}
					}
					else if (num != 4016174268U)
					{
						if (num != 4042397024U)
						{
							if (num != 4202808030U)
							{
								continue;
							}
							if (!(name == "PromptRespondToUnificationCall"))
							{
								continue;
							}
						}
						else if (!(name == "PromptSabotageProject"))
						{
							continue;
						}
					}
					else if (!(name == "PromptRespondToAllyOffensiveWarCall"))
					{
						continue;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003CDD RID: 15581 RVA: 0x0017D690 File Offset: 0x0017B890
		private void HandleSelectPolicy(TINationState nation, TIFactionState faction, TICouncilorState triggeringCouncilor)
		{
			IPlayerActionRunner playerActionRunner = GameControl.playerManager.FindPlayerComponent(faction);
			List<PolicyOptionWithTarget> plannedPolicies = faction.plannedPolicies;
			PolicyOptionWithTarget[] array = ((plannedPolicies != null) ? plannedPolicies.Where<PolicyOptionWithTarget>((PolicyOptionWithTarget x) => x.actingNation == nation).ToArray<PolicyOptionWithTarget>() : null);
			if (array != null && array.Any<PolicyOptionWithTarget>())
			{
				for (int i = 0; i < array.Count<PolicyOptionWithTarget>(); i++)
				{
					PolicyOptionWithTarget policyOptionWithTarget = array[i];
					if (!EqualityComparer<PolicyOptionWithTarget>.Default.Equals(policyOptionWithTarget, null) && policyOptionWithTarget.policy.Allowed(nation) && policyOptionWithTarget.policy.GetPossibleTargets(nation).Contains(policyOptionWithTarget.target))
					{
						TINationState tinationState = null;
						if (policyOptionWithTarget.target.isWarState)
						{
							tinationState = policyOptionWithTarget.target.ref_war.EnemyWarLeader(policyOptionWithTarget.actingNation, false);
						}
						else if (policyOptionWithTarget.target.isNationState)
						{
							tinationState = policyOptionWithTarget.target.ref_nation;
						}
						if (!(tinationState != null) || AICouncilorMissionPlanner.ScorePolicyOption(policyOptionWithTarget, faction, 10, null, null) > 0f)
						{
							playerActionRunner.StartAction(new ConfirmPolicyAction(nation, faction, policyOptionWithTarget.target, triggeringCouncilor, policyOptionWithTarget.policy));
							return;
						}
					}
				}
			}
			playerActionRunner.StartAction(new ConfirmPolicyAction(nation, faction, faction, triggeringCouncilor, new CancelOption()));
		}

		// Token: 0x06003CDE RID: 15582 RVA: 0x0017D7F8 File Offset: 0x0017B9F8
		private void HandleSelectTech(TIFactionState faction, int slot)
		{
			IPlayerActionRunner playerActionRunner = GameControl.playerManager.FindPlayerComponent(faction);
			TITechTemplate titechTemplate = this.techSelectionStrategy.SelectTech(faction);
			if (slot < 0 || slot > 2)
			{
				Log.Error(faction.displayName + " trying to pick tech when all slots assigned ", Array.Empty<object>());
			}
			PlayerAction playerAction = new SelectTechAction(faction, slot, titechTemplate);
			playerActionRunner.StartAction(playerAction);
		}

		// Token: 0x06003CDF RID: 15583 RVA: 0x0017D850 File Offset: 0x0017BA50
		private void HandleSelectProject(TIFactionState faction, int slot)
		{
			IPlayerActionRunner playerActionRunner = GameControl.playerManager.FindPlayerComponent(faction);
			TIProjectTemplate tiprojectTemplate = this.projectSelectionStrategy.SelectProject(faction, slot);
			playerActionRunner.StartAction(new SelectProjectForDevelopmentAction(faction, slot, tiprojectTemplate));
		}

		// Token: 0x06003CE0 RID: 15584 RVA: 0x0017D883 File Offset: 0x0017BA83
		private void HandleMissionPhasePrep(TIFactionState faction, Prompt prompt)
		{
			this.councilorMissionPlanner.MissionPhasePrepCoroutine(faction);
			this.RemovePrompt(prompt);
		}

		// Token: 0x06003CE1 RID: 15585 RVA: 0x0017D899 File Offset: 0x0017BA99
		private void HandlePlanMissions(TIFactionState faction, Prompt prompt)
		{
			this.councilorMissionPlanner.PlanMissionsCoroutine(faction);
			this.RemovePrompt(prompt);
		}

		// Token: 0x06003CE2 RID: 15586 RVA: 0x0017D8B0 File Offset: 0x0017BAB0
		private void HandleSelectSpaceCombatStance(TIFactionState faction, TISpaceCombatState combatState)
		{
			IPlayerActionRunner playerActionRunner = GameControl.playerManager.FindPlayerComponent(faction);
			Dictionary<TINationState, PlannedFighters> dictionary = new Dictionary<TINationState, PlannedFighters>();
			if (combatState.CanContributeSTOFightersToCombat(faction))
			{
				dictionary = AIDailyFactionPlanner.DetermineSTOFighterPlan(faction, combatState.fleets, combatState.hab, true, false);
			}
			CombatStance combatStance = this.combatInitStrategy.SelectStance(faction, combatState, dictionary);
			if (combatStance == CombatStance.Evade)
			{
				dictionary.Clear();
			}
			if (dictionary.Values.Sum<PlannedFighters>((PlannedFighters x) => x.count) > 0)
			{
				faction.playerControl.StartAction(new SetSTOFightersForCombatAction(combatState, faction, dictionary));
			}
			playerActionRunner.StartAction(new SelectCombatStance(combatState, faction, combatStance));
		}

		// Token: 0x06003CE3 RID: 15587 RVA: 0x0017D954 File Offset: 0x0017BB54
		private void HandleSelectSpaceCombatBid(TIFactionState faction, TISpaceCombatState combatState)
		{
			IPlayerActionRunner playerActionRunner = GameControl.playerManager.FindPlayerComponent(faction);
			CombatStance combatStance;
			List<TISpaceShipState> list;
			float num = this.combatInitStrategy.SelectBid_kps(faction, combatState, out combatStance, out list);
			if (combatStance == CombatStance.ExtendedPursuit_Envelop || combatStance == CombatStance.ExtendedPursuit_Stretch)
			{
				playerActionRunner.StartAction(new SelectCombatBid(combatState, faction, num, combatStance, list));
				return;
			}
			playerActionRunner.StartAction(new SelectCombatBid(combatState, faction, num, CombatStance.NotYetSet, new List<TISpaceShipState>()));
		}

		// Token: 0x06003CE4 RID: 15588 RVA: 0x0017D9AC File Offset: 0x0017BBAC
		private void HandleRespondToNarrativeEvent(Prompt prompt, TIFactionState faction, TIGameState eventTarget, TIGameState secondaryTarget)
		{
			IPlayerActionRunner playerActionRunner = GameControl.playerManager.FindPlayerComponent(faction);
			TINarrativeEventTemplate narrativeEvent = TIGlobalValuesState.GetCurrentNarrativeEvent(prompt).narrativeEvent;
			if (narrativeEvent == null || !TIGameState.Valid(eventTarget))
			{
				Log.Warn("Removed null narrative evente prompt with dataName " + TIGlobalValuesState.GetCurrentNarrativeEvent(prompt).dataName, Array.Empty<object>());
				this.RemovePrompt(faction, eventTarget, secondaryTarget, "PromptAddressNarrativeEvent", 0);
				TIGlobalValuesState.ClearNarrativeEvent(prompt);
				return;
			}
			int num = this.narrativeResponseStrategy.SelectOption(faction, eventTarget, secondaryTarget, narrativeEvent);
			playerActionRunner.StartAction(new SelectNarrativeEventOption(faction, eventTarget, secondaryTarget, narrativeEvent, num, TIGlobalValuesState.GetCurrentNarrativeEvent(prompt).allTargetsandSeconds, prompt));
		}

		// Token: 0x06003CE5 RID: 15589 RVA: 0x0017DA44 File Offset: 0x0017BC44
		private void HandleStealProject(TIFactionState promptedFaction, TICouncilorState councilor, TIGameState target, TIMissionState mission)
		{
			TIFactionState faction = councilor.faction;
			if (!(faction != null))
			{
				TIPromptQueueState.RemovePromptStatic(promptedFaction, mission.councilor, mission, "PromptStealProject", 0);
				return;
			}
			IPlayerActionRunner playerActionRunner = GameControl.playerManager.FindPlayerComponent(faction);
			List<TIProjectTemplate> list = target.ref_faction.StealableProjects(faction);
			if (list.Count > 0)
			{
				TIProjectTemplate tiprojectTemplate = AIEvaluators.SelectProject(faction, list, false, false);
				playerActionRunner.StartAction(new StealProjectAction(mission, tiprojectTemplate));
				return;
			}
			TIPromptQueueState.RemovePromptStatic(faction, mission.councilor, mission, "PromptStealProject", 0);
			Log.Warn("HandleStealProject against " + target.ref_faction.displayName + " found no project to steal", Array.Empty<object>());
		}

		// Token: 0x06003CE6 RID: 15590 RVA: 0x0017DAEC File Offset: 0x0017BCEC
		private void HandleSabotageProject(TIFactionState promptedFaction, TICouncilorState councilor, TIGameState target, TIMissionState mission)
		{
			TIFactionState faction = councilor.faction;
			TIFactionState tifactionState = ((target != null) ? target.ref_faction : null);
			if (!(faction != null) || !(tifactionState != null))
			{
				TIPromptQueueState.RemovePromptStatic(promptedFaction, mission.councilor, mission, "PromptSabotageProject", 0);
				return;
			}
			IPlayerActionRunner playerActionRunner = GameControl.playerManager.FindPlayerComponent(faction);
			List<TIProjectTemplate> vulnerableProjects = target.ref_faction.ProjectsVulnerableToSabotage(faction).ToList<TIProjectTemplate>();
			if (vulnerableProjects.Count > 0)
			{
				IEnumerable<ProjectProgress> enumerable = target.ref_faction.currentProjectProgress.Where<ProjectProgress>((ProjectProgress x) => vulnerableProjects.Contains(x.projectTemplate));
				TIProjectTemplate tiprojectTemplate;
				if (enumerable == null)
				{
					tiprojectTemplate = null;
				}
				else
				{
					tiprojectTemplate = enumerable.MaxBy<ProjectProgress, float>((ProjectProgress x) => x.accumulatedResearch).projectTemplate;
				}
				TIProjectTemplate tiprojectTemplate2 = tiprojectTemplate;
				playerActionRunner.StartAction(new SabotageProjectAction(mission, tiprojectTemplate2));
				return;
			}
			TIPromptQueueState.RemovePromptStatic(promptedFaction, mission.councilor, mission, "PromptSabotageProject", 0);
		}

		// Token: 0x06003CE7 RID: 15591 RVA: 0x0017DBE8 File Offset: 0x0017BDE8
		private void HandleFactionContactMakeOffer(TIFactionState contactingFaction, TIFactionState contactedFaction, TIMissionState mission)
		{
			if (contactedFaction == GameControl.control.activePlayer)
			{
				GameControl.eventManager.TriggerEvent(new TradeToPlayerInitiated(mission, mission.target.ref_councilor, contactedFaction), null, Array.Empty<object>());
				TIPromptQueueState.RemovePromptStatic(mission.councilor.faction, mission.councilor, mission, "PromptFactionContactMakeOffer", 0);
				TIPromptQueueState.AddPromptStatic(contactedFaction, mission.target.ref_councilor, mission, "PromptFactionContactMakeOffer", 0);
			}
			if (contactingFaction != GameControl.control.activePlayer && contactedFaction != GameControl.control.activePlayer)
			{
				TradeAI.PrepareCachesForTrading(contactingFaction, contactedFaction);
				TradeOffer.TradeAgreement tradeAgreement = TradeAI.CreateTradeAgreement(contactingFaction, contactedFaction);
				TradeOffer offer = tradeAgreement.GetOffer(contactingFaction);
				TradeOffer offer2 = tradeAgreement.GetOffer(contactedFaction);
				if (TradeAI.ScoreAgreement(tradeAgreement, contactedFaction) > 0f)
				{
					mission.ref_faction.playerControl.StartAction(new DiplomacyTradeAction(mission.ref_faction, contactedFaction, offer, offer2, 1f));
				}
				TIPromptQueueState.RemovePromptStatic(mission.councilor.faction, mission.councilor, mission, "PromptFactionContactMakeOffer", 0);
			}
		}

		// Token: 0x06003CE8 RID: 15592 RVA: 0x0017DCF4 File Offset: 0x0017BEF4
		private void HandleFactionContactRespondToOffer(TIFactionState contactingFaction, TIFactionState contactedFaction, TIMissionState mission)
		{
			TIPromptQueueState.RemovePromptStatic(mission.councilor.faction, mission.councilor, mission, "PromptFactionContactRespondToOffer", 0);
		}

		// Token: 0x06003CE9 RID: 15593 RVA: 0x0017DD14 File Offset: 0x0017BF14
		private void HandleDropUnassignedOrgs(TIFactionState faction)
		{
			List<TIMissionTemplate> list = faction.RequiredMissions(true);
			List<TIMissionTemplate> list2 = faction.MissingRequiredMissions(list);
			bool currentlyDetectingHydra = faction.currentlyDetectingHydra;
			int count = faction.GoalsOfType(GoalType.WarOnFaction, false, true).Count;
			Dictionary<TICouncilorState, Dictionary<FactionResource, float>> dictionary = faction.councilors.ToDictionary<TICouncilorState, TICouncilorState, Dictionary<FactionResource, float>>((TICouncilorState x) => x, (TICouncilorState y) => TIFactionState.councilorResources.ToDictionary<FactionResource, FactionResource, float>((FactionResource z) => z, (FactionResource z) => y.GetMonthlyIncome(z)));
			AIDailyFactionPlanner.TransferOrgsFromPool(faction, new Dictionary<TIOrgState, TICouncilorState>(), list, list2, ref dictionary, currentlyDetectingHydra, count, AIDailyFactionPlanner.AI_ControllingNeutralPowers(faction));
			int num = faction.UnassignedPoolOverage();
			if (num > 0)
			{
				AIDailyFactionPlanner.SellOrgs(faction, list, num);
			}
			this.RemovePrompt(faction, faction, null, "PromptDropOrgs", 0);
		}

		// Token: 0x06003CEA RID: 15594 RVA: 0x0017DDD0 File Offset: 0x0017BFD0
		private void HandlePromptChangeTrajectory(TIFactionState faction, TISpaceFleetState maneuveringFleet, TISpaceFleetState targetFleet, Trajectory[] validTrajectories = null)
		{
			bool flag = false;
			if (validTrajectories == null || validTrajectories.Length == 0)
			{
				flag = true;
			}
			else
			{
				maneuveringFleet.AssignTrajectory(validTrajectories[0]);
				maneuveringFleet.LaunchFleet(true);
			}
			if (flag && maneuveringFleet.trajectory != null)
			{
				maneuveringFleet.trajectory.DeTargetFleet();
				maneuveringFleet.LaunchFleet(true);
				Trajectory destinationFleetTrajectory = maneuveringFleet.trajectory.destinationFleetTrajectory;
				if (destinationFleetTrajectory != null && destinationFleetTrajectory.launchTime < TITimeState.Now() && destinationFleetTrajectory.arrivalTime > TITimeState.Now())
				{
					Trajectory trajectory = maneuveringFleet.trajectory;
					Trajectory destinationFleetTrajectory2 = maneuveringFleet.trajectory.destinationFleetTrajectory;
					trajectory.nextTrajectory = ((destinationFleetTrajectory2 != null) ? destinationFleetTrajectory2.ShallowCopy(maneuveringFleet) : null);
				}
			}
			maneuveringFleet.destroyProposedTrajectories();
			this.RemovePrompt(faction, maneuveringFleet, targetFleet, "PromptChangeTrajectory", 0);
		}

		// Token: 0x06003CEB RID: 15595 RVA: 0x0017DE85 File Offset: 0x0017C085
		private IPlayerActionRunner GetNationRunner(TINationState respondingNation)
		{
			if (!(respondingNation.executiveFaction != null))
			{
				return GameControl.playerManager.FindPlayerComponent(GameControl.control.activePlayer);
			}
			return GameControl.playerManager.FindPlayerComponent(respondingNation.executiveFaction);
		}

		// Token: 0x06003CEC RID: 15596 RVA: 0x0017DEBC File Offset: 0x0017C0BC
		private void HandleProposedAlliance(TINationState respondingNation, TINationState promptingNation)
		{
			TIPolicyOptionWithConfirm tipolicyOptionWithConfirm = (TIPolicyOptionWithConfirm)PolicyManager.policies[PolicyType.ProposeAllianceOption];
			bool flag = this.policyResponseSelectionStrategy.SelectPolicyReply(promptingNation, respondingNation, tipolicyOptionWithConfirm);
			this.GetNationRunner(respondingNation).StartAction(new RespondToPolicyProposalAction(respondingNation, promptingNation, null, tipolicyOptionWithConfirm, flag));
		}

		// Token: 0x06003CED RID: 15597 RVA: 0x0017DF00 File Offset: 0x0017C100
		private void HandleEndWar(TINationState respondingNation, TINationState promptingNation, TIWarState war)
		{
			TIPolicyOptionWithConfirm tipolicyOptionWithConfirm = (TIPolicyOptionWithConfirm)PolicyManager.policies[PolicyType.EndWarOption];
			bool flag = this.policyResponseSelectionStrategy.SelectPolicyReply(promptingNation, respondingNation, war, tipolicyOptionWithConfirm);
			this.GetNationRunner(respondingNation).StartAction(new RespondToPolicyProposalAction(respondingNation, promptingNation, war, tipolicyOptionWithConfirm, flag));
		}

		// Token: 0x06003CEE RID: 15598 RVA: 0x0017DF44 File Offset: 0x0017C144
		private void HandleEndRivalry(TINationState respondingNation, TINationState promptingNation)
		{
			TIPolicyOptionWithConfirm tipolicyOptionWithConfirm = (TIPolicyOptionWithConfirm)PolicyManager.policies[PolicyType.EndRivalryOption];
			bool flag = this.policyResponseSelectionStrategy.SelectPolicyReply(promptingNation, respondingNation, tipolicyOptionWithConfirm);
			this.GetNationRunner(respondingNation).StartAction(new RespondToPolicyProposalAction(respondingNation, promptingNation, null, tipolicyOptionWithConfirm, flag));
		}

		// Token: 0x06003CEF RID: 15599 RVA: 0x0017DF88 File Offset: 0x0017C188
		private void HandleFederation(TINationState respondingNation, TINationState promptingNation)
		{
			TIPolicyOptionWithConfirm tipolicyOptionWithConfirm = (TIPolicyOptionWithConfirm)PolicyManager.policies[PolicyType.JoinFederationOption];
			bool flag = this.policyResponseSelectionStrategy.SelectPolicyReply(promptingNation, respondingNation, tipolicyOptionWithConfirm);
			this.GetNationRunner(respondingNation).StartAction(new RespondToPolicyProposalAction(respondingNation, promptingNation, null, tipolicyOptionWithConfirm, flag));
		}

		// Token: 0x06003CF0 RID: 15600 RVA: 0x0017DFCC File Offset: 0x0017C1CC
		private void HandleUnification(TINationState respondingNation, TINationState promptingNation)
		{
			TIPolicyOptionWithConfirm tipolicyOptionWithConfirm = (TIPolicyOptionWithConfirm)PolicyManager.policies[PolicyType.UnificationOption];
			bool flag = this.policyResponseSelectionStrategy.SelectPolicyReply(promptingNation, respondingNation, tipolicyOptionWithConfirm);
			this.GetNationRunner(respondingNation).StartAction(new RespondToPolicyProposalAction(respondingNation, promptingNation, null, tipolicyOptionWithConfirm, flag));
		}

		// Token: 0x06003CF1 RID: 15601 RVA: 0x0017E010 File Offset: 0x0017C210
		private void HandleRegionDemanded(TINationState respondingNation, TINationState promptingNation, TIRegionState region)
		{
			TIPolicyOptionWithConfirm tipolicyOptionWithConfirm = (TIPolicyOptionWithConfirm)PolicyManager.policies[PolicyType.TransferRegionsOption];
			bool flag = this.policyResponseSelectionStrategy.SelectPolicyReply(promptingNation, respondingNation, tipolicyOptionWithConfirm, region);
			this.GetNationRunner(respondingNation).StartAction(new RespondToPolicyProposalAction(respondingNation, promptingNation, region, tipolicyOptionWithConfirm, flag));
		}

		// Token: 0x06003CF2 RID: 15602 RVA: 0x0017E058 File Offset: 0x0017C258
		private void HandleCallToOffensiveWar(TINationState respondingNation, TINationState promptingNation, TIWarState war)
		{
			float num;
			List<TINationState> list;
			bool flag = AIEvaluators.AIWillingToJoinOffensiveAllysWar(respondingNation, promptingNation, war.defender) && AIEvaluators.AIAlliesCollectivelyWillingToJoinOffensiveWar(promptingNation, war.defender, out num, out list);
			this.GetNationRunner(respondingNation).StartAction(new RespondToCallAllyAction(respondingNation, promptingNation, war, flag));
			TIPromptQueueState.RemovePromptStatic(respondingNation, promptingNation, war, "PromptRespondToAllyOffensiveWarCall", 0);
			GeneralControlsController.UpdateBlockedPause();
		}

		// Token: 0x06003CF3 RID: 15603 RVA: 0x0017E0B0 File Offset: 0x0017C2B0
		private void HandleNationLeavesMyDarkFederation_Violent(TINationState fedLeader, TINationState departingNation, Prompt nationPrompt)
		{
			if (fedLeader.AllowedWarTarget_NoRivalryCheck(fedLeader, fedLeader.WarCapableAllies))
			{
				float num = AICouncilorMissionPlanner.ScorePolicyOption(new PolicyOptionWithTarget(fedLeader, PolicyType.WarOption, departingNation), fedLeader.executiveFaction, departingNation.numControlPoints_unclamped * 3, null, new Dictionary<TINationState, float> { 
				{
					departingNation,
					AIEvaluators.EvaluateNation(fedLeader.executiveFaction, departingNation)
				} });
				if (num > 0f && TIUtilities.RandomFloatValue() < num / 500f)
				{
					this.GetNationRunner(fedLeader).StartAction(new ConfirmPolicyAction(fedLeader, fedLeader.executiveFaction, departingNation, null, new WarOption()));
				}
			}
			TIPromptQueueState.RemovePromptStatic(nationPrompt);
		}

		// Token: 0x06003CF4 RID: 15604 RVA: 0x0017E13C File Offset: 0x0017C33C
		private void HandleNationLeavesMyDarkFederation_Policy(TINationState fedLeader, TINationState departingNation, Prompt nationPrompt)
		{
			TIPolicyOptionWithConfirm tipolicyOptionWithConfirm = (TIPolicyOptionWithConfirm)PolicyManager.policies[PolicyType.LeaveFederationOption];
			bool flag = this.policyResponseSelectionStrategy.SelectPolicyReply(departingNation, fedLeader, tipolicyOptionWithConfirm);
			this.GetNationRunner(fedLeader).StartAction(new RespondToPolicyProposalAction(fedLeader, departingNation, fedLeader.federation, tipolicyOptionWithConfirm, flag));
			TIPromptQueueState.RemovePromptStatic(nationPrompt);
			GeneralControlsController.UpdateBlockedPause();
		}

		// Token: 0x06003CF5 RID: 15605 RVA: 0x0017E190 File Offset: 0x0017C390
		private void HandleRespondToNarrativeEvent(Prompt prompt, TINationState nation, TIGameState eventTarget, TIGameState secondaryTarget)
		{
			TINarrativeEventTemplate narrativeEvent = TIGlobalValuesState.GetCurrentNarrativeEvent(prompt).narrativeEvent;
			if (narrativeEvent != null)
			{
				int num = this.narrativeResponseStrategy.SelectOption(nation, eventTarget, secondaryTarget, narrativeEvent);
				this.globalValues.ExecuteNarrativeEventOption(TIGlobalValuesState.GetCurrentNarrativeEvent(prompt).narrativeEvent, nation, eventTarget, secondaryTarget, num, TIGlobalValuesState.GetCurrentNarrativeEvent(prompt).allTargetsandSeconds, prompt);
			}
			else
			{
				Log.Debug("Missing event template for HandleRespondToNarrativeEvent", Array.Empty<object>());
			}
			this.RemovePrompt(nation, eventTarget, secondaryTarget, "PromptAddressNarrativeEvent", 0);
		}

		// Token: 0x06003CF6 RID: 15606 RVA: 0x0017E20C File Offset: 0x0017C40C
		private void HandleResponseToArmyBooted(Prompt prompt)
		{
			ArmyOrderedToDepartOptions armyOrderedToDepartOptions = ArmyOrderedToDepartOptions.Depart;
			TINationState ref_nation = prompt.actingState.ref_nation;
			TIFactionState executiveFaction = prompt.actingState.ref_nation.executiveFaction;
			TINationState ref_nation2 = prompt.promptingGameState.ref_nation;
			if (executiveFaction != null)
			{
				if (ref_nation.CanAllyForRemoveArmyPrompt(ref_nation2) && AIEvaluators.ScoreFormAlliance(ref_nation, ref_nation2, executiveFaction == ref_nation2.executiveFaction, true) * new ProposeAllianceOption().AIAgreeChance_Prospective(ref_nation, ref_nation2) > 10f)
				{
					armyOrderedToDepartOptions = ArmyOrderedToDepartOptions.OfferAlliance;
				}
				if (armyOrderedToDepartOptions == ArmyOrderedToDepartOptions.Depart && ref_nation.CanDeclareWarForRemoveArmyPrompt(ref_nation2, prompt.relatedGameState != null) && AIEvaluators.ScoreIncreasingConflict(ref_nation, ref_nation2, executiveFaction == ref_nation2.executiveFaction, PolicyType.WarOption) > 50f)
				{
					armyOrderedToDepartOptions = ArmyOrderedToDepartOptions.DeclareWar;
				}
			}
			prompt.actingState.ref_nation.HandlePromptArmyOrderedToDepartDecision(prompt.promptingGameState.ref_nation, armyOrderedToDepartOptions, prompt);
		}

		// Token: 0x06003CF7 RID: 15607 RVA: 0x0017E2D8 File Offset: 0x0017C4D8
		public string DumpActivePlayerPrompts()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Prompt prompt in this.activePlayerFactionPromptList)
			{
				stringBuilder.AppendLine(prompt.ToString());
			}
			foreach (Prompt prompt2 in this.activePlayerNationPromptList)
			{
				stringBuilder.AppendLine(prompt2.ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040025FD RID: 9725
		[SerializeField]
		private List<Prompt> nationList;

		// Token: 0x040025FE RID: 9726
		[SerializeField]
		private List<Prompt> factionList;

		// Token: 0x04002601 RID: 9729
		private IProjectSelectionStrategy projectSelectionStrategy;

		// Token: 0x04002602 RID: 9730
		private ITechSelectionStrategy techSelectionStrategy;

		// Token: 0x04002603 RID: 9731
		private IPolicyResponseSelectionStrategy policyResponseSelectionStrategy;

		// Token: 0x04002604 RID: 9732
		private ICombatInitStrategy combatInitStrategy;

		// Token: 0x04002605 RID: 9733
		private INarrativeResponseSelectionStrategy narrativeResponseStrategy;

		// Token: 0x04002606 RID: 9734
		[SerializeField]
		private bool gameStateSubjectCreated;

		// Token: 0x04002607 RID: 9735
		[Inject]
		private GameTimeManager gameTime;

		// Token: 0x04002608 RID: 9736
		private TIGlobalValuesState globalValues;

		// Token: 0x04002609 RID: 9737
		private AICouncilorMissionPlanner councilorMissionPlanner;
	}
}
