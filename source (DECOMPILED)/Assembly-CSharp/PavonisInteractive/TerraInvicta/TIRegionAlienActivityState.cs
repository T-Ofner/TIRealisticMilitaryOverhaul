using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000765 RID: 1893
	public class TIRegionAlienActivityState : TIRegionAlienEntityState
	{
		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x0600395E RID: 14686 RVA: 0x00152DF9 File Offset: 0x00150FF9
		public override TIRegionAlienActivityState ref_regionAlienActivity
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x0600395F RID: 14687 RVA: 0x00152DFC File Offset: 0x00150FFC
		public override bool isRegionAlienActivity
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003960 RID: 14688 RVA: 0x00152DFF File Offset: 0x00150FFF
		public void InitWithRegionState(TIRegionState region)
		{
			if (!this.gameStateSubjectCreated)
			{
				if (region.template == null)
				{
					return;
				}
				this.templateName = region.template.dataName;
				base.region = region;
				this.alienMissionsDetected = new Dictionary<TIFactionState, List<string>>();
			}
			this.gameStateSubjectCreated = true;
		}

		// Token: 0x06003961 RID: 14689 RVA: 0x00152E3C File Offset: 0x0015103C
		public override void PostAllStartUpInit_5()
		{
			foreach (TIFactionState tifactionState in GameStateManager.AllHumanFactions())
			{
				if (this.alienMissionsDetected.ContainsKey(tifactionState))
				{
					foreach (string text in this.alienMissionsDetected[tifactionState])
					{
						GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.ScheduledActivityExpiration), this.timeEventName(tifactionState, text), null, true, false);
					}
				}
			}
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x00152ED8 File Offset: 0x001510D8
		public override bool Extant()
		{
			return this.alienMissionsDetected.Count > 0;
		}

		// Token: 0x06003963 RID: 14691 RVA: 0x00152EE8 File Offset: 0x001510E8
		public override string GetIconResourcePath(TIFactionState faction)
		{
			if (this.MissionDetectedByFaction(faction, "TerrorizeRegion"))
			{
				return TemplateManager.global.pathGeoscapeTerrorize;
			}
			if (this.MissionDetectedByFaction(faction, "EnthrallElites") || this.MissionDetectedByFaction(faction, "EnthrallUnalignedElites") || this.MissionDetectedByFaction(faction, "EnthrallOrg"))
			{
				return TemplateManager.global.pathGeoscapeEnthrallElites;
			}
			if (this.MissionDetectedByFaction(faction, "EnthrallPublic"))
			{
				return TemplateManager.global.pathGeoscapeEnthrallPublic;
			}
			if (this.MissionDetectedByFaction(faction, "Abductions"))
			{
				return TemplateManager.global.pathGeoscapeAbductions;
			}
			return TemplateManager.global.pathGeoscapeAlienActivity;
		}

		// Token: 0x06003964 RID: 14692 RVA: 0x00152F80 File Offset: 0x00151180
		public override string GetIllustrationPath(TIFactionState faction)
		{
			if (this.MissionDetectedByFaction(faction, "TerrorizeRegion"))
			{
				return TemplateManager.global.illus_terrorize;
			}
			if (this.MissionDetectedByFaction(faction, "EnthrallElites") || this.MissionDetectedByFaction(faction, "EnthrallUnalignedElites") || this.MissionDetectedByFaction(faction, "EnthrallOrg"))
			{
				return TemplateManager.global.illus_enthrallElites;
			}
			if (this.MissionDetectedByFaction(faction, "EnthrallPublic"))
			{
				return TemplateManager.global.illus_enthrallPublic;
			}
			if (this.MissionDetectedByFaction(faction, "Abductions"))
			{
				return TemplateManager.global.illus_abductions;
			}
			return TemplateManager.global.illus_alienActivity;
		}

		// Token: 0x06003965 RID: 14693 RVA: 0x00153017 File Offset: 0x00151217
		private string timeEventName(TIFactionState faction, string mission)
		{
			return new StringBuilder("ExpireAlienActivity").Append(faction.template.dataName).Append(base.region.template.dataName).Append(mission)
				.ToString();
		}

		// Token: 0x06003966 RID: 14694 RVA: 0x00153054 File Offset: 0x00151254
		public void ActivitySightedByFaction(TIFactionState faction, TIMissionTemplate missionTemplate, TICouncilorState targetCouncilor, TIFactionState targetFaction, TIMissionState mission = null)
		{
			faction.SetIntel(this, 1f, null, false);
			if (!this.alienMissionsDetected.ContainsKey(faction))
			{
				this.alienMissionsDetected.Add(faction, new List<string>());
			}
			this.alienMissionsDetected[faction].Add(missionTemplate.dataName);
			TIDateTime tidateTime = TITimeState.Now();
			tidateTime.AddMonths(2);
			DateTime dateTime = tidateTime.ExportTime();
			DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, DateTime.DaysInMonth(dateTime.Year, dateTime.Month), 23, 59, 59);
			tidateTime.ImportTime(dateTime2);
			TITimeEvent.CreateNewTimeEvent(tidateTime, faction, null, missionTemplate, this.timeEventName(faction, missionTemplate.dataName), true, false, TITimeQueueRepeatType.None, 1, true, false);
			if (this.alienMissionsDetected[faction].Count == 1)
			{
				GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.ScheduledActivityExpiration), this.timeEventName(faction, missionTemplate.dataName), null, true, false);
			}
			GameControl.eventManager.TriggerEvent(new AlienRegionEntityUpdated(this, base.region), null, new object[] { base.region });
			string dataName = missionTemplate.dataName;
			if (dataName != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(dataName);
				if (num <= 2276976907U)
				{
					if (num <= 457615351U)
					{
						if (num != 431564165U)
						{
							if (num != 457615351U)
							{
								return;
							}
							if (!(dataName == "Xenoform"))
							{
								return;
							}
							TINotificationQueueState.LogXenoformMission(faction, base.region, false);
							faction.SetIntel(base.region.xenoforming, 1f, (mission != null) ? mission.councilor : null, false);
							return;
						}
						else
						{
							if (!(dataName == "Abductions"))
							{
								return;
							}
							TINotificationQueueState.LogAbductions(faction, base.region);
							return;
						}
					}
					else if (num != 1412701134U)
					{
						if (num != 2276976907U)
						{
							return;
						}
						if (!(dataName == "TerrorizeRegion"))
						{
							return;
						}
						TINotificationQueueState.LogTerrorize(faction, base.region);
						return;
					}
					else
					{
						if (!(dataName == "BuildFacility"))
						{
							return;
						}
						faction.SetIntel(base.region.alienFacility, 1f, null, false);
					}
				}
				else
				{
					if (num > 2592082955U)
					{
						if (num != 3176398323U)
						{
							if (num != 3917615220U)
							{
								return;
							}
							if (!(dataName == "EnthrallUnalignedElites"))
							{
								return;
							}
						}
						else if (!(dataName == "EnthrallElites"))
						{
							return;
						}
						TINotificationQueueState.LogEnthrallElites(faction, base.region);
						return;
					}
					if (num != 2349948754U)
					{
						if (num != 2592082955U)
						{
							return;
						}
						if (!(dataName == "EnthrallOrg"))
						{
							return;
						}
						if (mission != null)
						{
							TINotificationQueueState.LogEnthrallOrg(faction, base.region, mission.target.ref_org, targetCouncilor, targetFaction);
							return;
						}
					}
					else
					{
						if (!(dataName == "EnthrallPublic"))
						{
							return;
						}
						TINotificationQueueState.LogEnthrallPublic(faction, base.region);
						return;
					}
				}
			}
		}

		// Token: 0x06003967 RID: 14695 RVA: 0x001532F7 File Offset: 0x001514F7
		public void ScheduledActivityExpiration(TimeEventStart e)
		{
			this.RemoveMissionFromActivity(e.eventObject as TIFactionState, (e.eventDataTemplate as TIMissionTemplate).dataName);
		}

		// Token: 0x06003968 RID: 14696 RVA: 0x0015331C File Offset: 0x0015151C
		public void RemoveMissionFromActivity(TIFactionState faction, string mission)
		{
			this.alienMissionsDetected[faction].Remove(mission);
			if (!this.alienMissionsDetected[faction].Contains(mission))
			{
				GameControl.eventManager.RemoveListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.ScheduledActivityExpiration), this.timeEventName(faction, mission));
			}
			if (this.alienMissionsDetected[faction].Count == 0)
			{
				faction.ExpireIntel(this, true);
			}
			GameControl.eventManager.TriggerEvent(new AlienRegionEntityUpdated(this, base.region), null, new object[] { base.region });
		}

		// Token: 0x06003969 RID: 14697 RVA: 0x001533B0 File Offset: 0x001515B0
		public void RemoveActivity(TIFactionState faction)
		{
			foreach (string text in this.alienMissionsDetected[faction])
			{
				GameControl.eventManager.RemoveListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.ScheduledActivityExpiration), this.timeEventName(faction, text));
			}
			this.alienMissionsDetected[faction].Clear();
			faction.ExpireIntel(this, true);
			GameControl.eventManager.TriggerEvent(new AlienRegionEntityUpdated(this, base.region), null, new object[] { base.region });
		}

		// Token: 0x0600396A RID: 14698 RVA: 0x00153460 File Offset: 0x00151660
		public override bool VisibleToFaction(TIFactionState faction)
		{
			return this.alienMissionsDetected.ContainsKey(faction) && faction.GetIntel(this) > 0f && this.alienMissionsDetected[faction].Count > 0;
		}

		// Token: 0x0600396B RID: 14699 RVA: 0x00153494 File Offset: 0x00151694
		public List<string> GetMissionList(TIFactionState faction)
		{
			if (!this.alienMissionsDetected.ContainsKey(faction))
			{
				return new List<string>();
			}
			return this.alienMissionsDetected[faction];
		}

		// Token: 0x0600396C RID: 14700 RVA: 0x001534B6 File Offset: 0x001516B6
		public bool MissionDetectedByFaction(TIFactionState faction, string missionDataName)
		{
			return this.GetMissionList(faction).Contains(missionDataName);
		}

		// Token: 0x040024F1 RID: 9457
		[SerializeField]
		protected Dictionary<TIFactionState, List<string>> alienMissionsDetected;
	}
}
