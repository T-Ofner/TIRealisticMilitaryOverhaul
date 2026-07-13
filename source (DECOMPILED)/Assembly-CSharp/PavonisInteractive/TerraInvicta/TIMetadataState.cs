using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200077D RID: 1917
	public class TIMetadataState : TIGameState
	{
		// Token: 0x06003BE8 RID: 15336 RVA: 0x0016AE08 File Offset: 0x00169008
		public void SetValues()
		{
			this.selectedFactionsForScenario.Clear();
			TIFactionState activePlayer = GameControl.control.activePlayer;
			this.playerFactionName = activePlayer.displayNameCapitalized;
			this.gameTimeString = World.Active.GetExistingManager<GameTimeManager>().currentTime.ToString();
			this.difficulty = Loc.T(new StringBuilder("UI.Options.Difficulty").Append(GameStateManager.GlobalValues().difficulty.ToString()).ToString());
			this.customDifficulty = GameStateManager.GlobalValues().scenarioCustomizations.customDifficulty;
			this.playedWithMods = GameStateManager.GlobalValues().moddingUsedAnytime;
			this.researchSpeedMultiplier = GameStateManager.GlobalValues().scenarioCustomizations.researchSpeedMultiplier.ToPercent("P0");
			this.controlPointMaintenanceFreebieBonus = GameStateManager.GlobalValues().scenarioCustomizations.controlPointMaintenanceFreebieBonus.ToString();
			this.controlPointMaintenanceFreebieBonusAI = GameStateManager.GlobalValues().scenarioCustomizations.controlPointMaintenanceFreebieBonusAI.ToString();
			this.missionControlBonus = GameStateManager.GlobalValues().scenarioCustomizations.missionControlBonus.ToString();
			this.missionControlBonusAI = GameStateManager.GlobalValues().scenarioCustomizations.missionControlBonusAI.ToString();
			this.alienProgressionSpeed = GameStateManager.GlobalValues().scenarioCustomizations.alienProgressionSpeed.ToPercent("P0");
			this.miningProductivityMultiplier = GameStateManager.GlobalValues().scenarioCustomizations.miningProductivityMultiplier.ToPercent("P0");
			this.nationalIPMultiplier = GameStateManager.GlobalValues().scenarioCustomizations.nationalIPMultiplier.ToPercent("P0");
			this.averageMonthlyEvents = GameStateManager.GlobalValues().scenarioCustomizations.averageMonthlyEvents.ToString();
			this.playerFactionIconPath = activePlayer.template.councilIcon256;
			this.playerFactionGradientPath = activePlayer.template.gradientPath;
			List<TIObjectiveTemplate> objectivesByTypeAndStatus = activePlayer.GetObjectivesByTypeAndStatus(ObjectiveType.Campaign, ObjectiveStatus.Completed);
			if (objectivesByTypeAndStatus.Count > 0)
			{
				this.lastCompletedObjectiveArtPath = objectivesByTypeAndStatus.Last<TIObjectiveTemplate>().completedIllustrationResource;
				this.lastCompletedObjectiveName = objectivesByTypeAndStatus.Last<TIObjectiveTemplate>().displayName(activePlayer);
			}
			else
			{
				List<TIObjectiveTemplate> objectivesByTypeAndStatus2 = activePlayer.GetObjectivesByTypeAndStatus(ObjectiveType.Campaign, ObjectiveStatus.Unlocked);
				this.lastCompletedObjectiveArtPath = ((objectivesByTypeAndStatus2.Count > 0) ? objectivesByTypeAndStatus2.Last<TIObjectiveTemplate>().assignedIllustrationResource : "");
				if (string.IsNullOrEmpty(this.lastCompletedObjectiveArtPath))
				{
					this.lastCompletedObjectiveArtPath = this.GetFirstFallbackObjectiveIllustration();
				}
				this.lastCompletedObjectiveName = ((objectivesByTypeAndStatus2.Count > 0) ? objectivesByTypeAndStatus2.Last<TIObjectiveTemplate>().displayName(activePlayer) : "");
			}
			if (string.IsNullOrEmpty(this.lastCompletedObjectiveArtPath))
			{
				this.lastCompletedObjectiveArtPath = activePlayer.template.gradientPath;
			}
			foreach (TIFactionState tifactionState in GameStateManager.AllFactions())
			{
				this.selectedFactionsForScenario.Add(tifactionState.templateName);
			}
		}

		// Token: 0x06003BE9 RID: 15337 RVA: 0x0016B0AF File Offset: 0x001692AF
		public string GetFirstFallbackObjectiveIllustration()
		{
			return TemplateManager.global.illus_alienCrashdown;
		}

		// Token: 0x06003BEA RID: 15338 RVA: 0x0016B0BB File Offset: 0x001692BB
		public override void PostInitializationInit_4()
		{
			this.SetValues();
		}

		// Token: 0x06003BEB RID: 15339 RVA: 0x0016B0C4 File Offset: 0x001692C4
		public static TIMetadataState LoadMetaData(string filePath, bool allowLongSearch = false)
		{
			if (filePath.Contains(".gz"))
			{
				string text = filePath.Replace(".gz", ".json");
				string text2 = filePath.Replace(".json", ".gz");
				if (TIPlayerProfileManager.compressSaves && File.Exists(text2))
				{
					using (FileStream fileStream = File.Open(text2, FileMode.Open))
					{
						using (FileStream fileStream2 = File.Create(text))
						{
							using (GZipStream gzipStream = new GZipStream(fileStream, CompressionMode.Decompress))
							{
								gzipStream.CopyTo(fileStream2);
								filePath = text;
							}
						}
					}
				}
			}
			TIMetadataState.FindMetadataFromSave(filePath, false);
			if (TIMetadataState.dataStrings.Count == 0 && allowLongSearch)
			{
				TIMetadataState.FindMetadataFromSave(filePath, true);
			}
			if (TIMetadataState.dataStrings.Count == 0)
			{
				if (TIPlayerProfileManager.compressSaves)
				{
					File.Delete(filePath);
				}
				return null;
			}
			TIMetadataState timetadataState = new TIMetadataState();
			timetadataState.playerFactionName = TIMetadataState.GetValue("playerFactionName");
			timetadataState.gameTimeString = TIMetadataState.GetValue("gameTimeString");
			timetadataState.difficulty = TIMetadataState.GetValue("difficulty");
			timetadataState.customDifficulty = TIMetadataState.GetBoolValueFromKey("customDifficulty", false);
			timetadataState.playedWithMods = TIMetadataState.GetBoolValueFromKey("playedWithMods", false);
			timetadataState.playerFactionIconPath = TIMetadataState.GetValue("playerFactionIconPath");
			timetadataState.playerFactionGradientPath = TIMetadataState.GetValue("playerFactionGradientPath");
			timetadataState.researchSpeedMultiplier = TIMetadataState.GetValue("researchSpeedMultiplier");
			timetadataState.controlPointMaintenanceFreebieBonus = TIMetadataState.GetValue("controlPointMaintenanceFreebieBonus");
			timetadataState.controlPointMaintenanceFreebieBonusAI = TIMetadataState.GetValue("controlPointMaintenanceFreebieBonusAI");
			timetadataState.missionControlBonus = TIMetadataState.GetValue("missionControlBonus");
			timetadataState.missionControlBonusAI = TIMetadataState.GetValue("missionControlBonusAI");
			timetadataState.alienProgressionSpeed = TIMetadataState.GetValue("alienProgressionSpeed");
			timetadataState.miningProductivityMultiplier = TIMetadataState.GetValue("miningProductivityMultiplier");
			timetadataState.nationalIPMultiplier = TIMetadataState.GetValue("nationalIPMultiplier");
			timetadataState.averageMonthlyEvents = TIMetadataState.GetValue("averageMonthlyEvents");
			timetadataState.selectedFactionsForScenario = TIMetadataState.GetListFromKey("selectedFactionsForScenario");
			timetadataState.lastCompletedObjectiveArtPath = TIMetadataState.GetValue("lastCompletedObjectiveArtPath");
			timetadataState.lastCompletedObjectiveName = TIMetadataState.GetValue("lastCompletedObjectiveName");
			if (TIPlayerProfileManager.compressSaves)
			{
				File.Delete(filePath);
			}
			return timetadataState;
		}

		// Token: 0x06003BEC RID: 15340 RVA: 0x0016B2FC File Offset: 0x001694FC
		private static void FindMetadataFromSave(string filePath, bool longSearch)
		{
			List<string> list = new List<string>();
			if (longSearch)
			{
				list = File.ReadLines(filePath).ToList<string>();
			}
			else
			{
				list = File.ReadLines(filePath).Take<string>(200).ToList<string>();
			}
			bool flag = false;
			bool flag2 = false;
			int num = 0;
			TIMetadataState.dataStrings.Clear();
			foreach (string text in list)
			{
				if (text.Contains("TIMetadataState") && text.Contains("["))
				{
					flag = true;
				}
				if (text.Contains("["))
				{
					num++;
				}
				if (flag && text.Contains("]"))
				{
					num--;
					if (num == 0)
					{
						flag2 = true;
					}
				}
				if (flag)
				{
					string text2 = text.TrimStart(Array.Empty<char>()).Replace("\"", "").TrimEnd(new char[] { ',' });
					TIMetadataState.dataStrings.Add(text2);
				}
				if (flag2)
				{
					break;
				}
			}
		}

		// Token: 0x06003BED RID: 15341 RVA: 0x0016B414 File Offset: 0x00169614
		private static bool GetBoolValueFromKey(string key, bool defaultValue)
		{
			bool flag;
			if (bool.TryParse(TIMetadataState.GetValue(key), out flag))
			{
				return flag;
			}
			return defaultValue;
		}

		// Token: 0x06003BEE RID: 15342 RVA: 0x0016B434 File Offset: 0x00169634
		private static List<string> GetListFromKey(string searchKey)
		{
			List<string> list = new List<string>();
			int num = 0;
			bool flag = false;
			foreach (string text in TIMetadataState.dataStrings)
			{
				if (text.Contains("]"))
				{
					break;
				}
				if (flag)
				{
					list.Add(text);
				}
				if (text.Split(new char[] { ':' })[0] == searchKey)
				{
					flag = true;
				}
				num++;
			}
			return list;
		}

		// Token: 0x06003BEF RID: 15343 RVA: 0x0016B4C8 File Offset: 0x001696C8
		private static string GetValue(string searchKey)
		{
			foreach (string text in TIMetadataState.dataStrings)
			{
				if (text.Split(new char[] { ':' })[0] == searchKey)
				{
					return text.Substring(text.IndexOf(':') + 1).TrimStart(new char[] { ' ' });
				}
			}
			return string.Empty;
		}

		// Token: 0x040025DC RID: 9692
		public string playerFactionName;

		// Token: 0x040025DD RID: 9693
		public string gameTimeString;

		// Token: 0x040025DE RID: 9694
		public string difficulty;

		// Token: 0x040025DF RID: 9695
		public bool playedWithMods;

		// Token: 0x040025E0 RID: 9696
		public bool customDifficulty;

		// Token: 0x040025E1 RID: 9697
		public List<string> selectedFactionsForScenario = new List<string>();

		// Token: 0x040025E2 RID: 9698
		public string researchSpeedMultiplier;

		// Token: 0x040025E3 RID: 9699
		public string controlPointMaintenanceFreebieBonus;

		// Token: 0x040025E4 RID: 9700
		public string controlPointMaintenanceFreebieBonusAI;

		// Token: 0x040025E5 RID: 9701
		public string missionControlBonus;

		// Token: 0x040025E6 RID: 9702
		public string missionControlBonusAI;

		// Token: 0x040025E7 RID: 9703
		public string alienProgressionSpeed;

		// Token: 0x040025E8 RID: 9704
		public string miningProductivityMultiplier;

		// Token: 0x040025E9 RID: 9705
		public string nationalIPMultiplier;

		// Token: 0x040025EA RID: 9706
		public string averageMonthlyEvents;

		// Token: 0x040025EB RID: 9707
		public string playerFactionIconPath;

		// Token: 0x040025EC RID: 9708
		public string playerFactionGradientPath;

		// Token: 0x040025ED RID: 9709
		public string lastCompletedObjectiveArtPath;

		// Token: 0x040025EE RID: 9710
		public string lastCompletedObjectiveName;

		// Token: 0x040025EF RID: 9711
		private static List<string> dataStrings = new List<string>();
	}
}
