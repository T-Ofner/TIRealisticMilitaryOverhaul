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
	// Token: 0x02000826 RID: 2086
	public class CalendarDayGridItemController : MonoBehaviour
	{
		// Token: 0x06004AD2 RID: 19154 RVA: 0x001F2098 File Offset: 0x001F0298
		public void ClearGridItem()
		{
			this.dayNumber.SetText(string.Empty);
			this.alarmButton.gameObject.SetActive(false);
			this.tip.enabled = false;
			this.todaysEventList.SetListSize<CalendarItemListItemController>(0, false, false);
		}

		// Token: 0x06004AD3 RID: 19155 RVA: 0x001F20D8 File Offset: 0x001F02D8
		private string SetTip(List<CalendarDayGridItemController.CalendarItem> todaysEvents)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(this.date.ToCustomDateString());
			for (int i = 0; i < todaysEvents.Count; i++)
			{
				stringBuilder.AppendLine(Loc.T("UI.Council.Calendar.FullEvent", new object[]
				{
					todaysEvents[i].dateTime.ToCustomTimeString(),
					todaysEvents[i].description
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004AD4 RID: 19156 RVA: 0x001F2150 File Offset: 0x001F0350
		public void UpdateGridItem(TIDateTime date, List<CalendarDayGridItemController.CalendarItem> todaysEvents)
		{
			this.dayNumber.SetText(date.day.ToString("N0"));
			this.date = date;
			this.todaysEventList.SetListSize<CalendarItemListItemController>(todaysEvents.Count, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.todaysEventList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (CalendarDayGridItemController.<>o__7.<>p__0 == null)
					{
						CalendarDayGridItemController.<>o__7.<>p__0 = CallSite<Func<CallSite, object, CalendarItemListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(CalendarItemListItemController), typeof(CalendarDayGridItemController)));
					}
					CalendarDayGridItemController.<>o__7.<>p__0.Target(CalendarDayGridItemController.<>o__7.<>p__0, enumerator.Current).UpdateListItem(this, todaysEvents[num].description, todaysEvents[num].dateTime, todaysEvents[num].alarm, todaysEvents[num].flag1, todaysEvents[num].flag2, todaysEvents[num].icon);
					num++;
				}
			}
			if (todaysEvents.Count > 0)
			{
				this.tip.SetDelegate("BodyText", () => this.SetTip(todaysEvents));
				this.tip.enabled = true;
			}
			else
			{
				this.tip.enabled = false;
			}
			this.alarmButton.gameObject.SetActive(date >= TITimeState.Now());
		}

		// Token: 0x06004AD5 RID: 19157 RVA: 0x001F22FC File Offset: 0x001F04FC
		public void OnAlarmClicked()
		{
			GeneralControlsController.Singleton.OpenAlarmPanel(this.date, "");
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		}

		// Token: 0x06004AD6 RID: 19158 RVA: 0x001F231F File Offset: 0x001F051F
		public void OnItemButtonClicked(TIDateTime dateTime, string description)
		{
			GeneralControlsController.Singleton.OpenAlarmPanel(dateTime, description);
		}

		// Token: 0x06004AD7 RID: 19159 RVA: 0x001F2330 File Offset: 0x001F0530
		public static SortedList<int, List<CalendarDayGridItemController.CalendarItem>> GetMonthlyEvents(TIFactionState faction, TIDateTime date)
		{
			int month = date.month;
			int year = date.year;
			SortedList<int, List<CalendarDayGridItemController.CalendarItem>> sortedList = new SortedList<int, List<CalendarDayGridItemController.CalendarItem>>();
			for (int i = 1; i < 32; i++)
			{
				sortedList[i] = new List<CalendarDayGridItemController.CalendarItem>();
			}
			List<CalendarDayGridItemController.CooldownPair> list = new List<CalendarDayGridItemController.CooldownPair>();
			using (IEnumerator<TINationState> enumerator = GameStateManager.AllExtantNations().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TINationState nation = enumerator.Current;
					foreach (TIControlPoint ticontrolPoint in nation.controlPoints)
					{
						if (ticontrolPoint.faction == faction)
						{
							if (ticontrolPoint.benefitsDisabled && ticontrolPoint.crackdownExpiration.year == year && ticontrolPoint.crackdownExpiration.month == month)
							{
								sortedList[ticontrolPoint.crackdownExpiration.day].Add(new CalendarDayGridItemController.CalendarItem(ticontrolPoint.crackdownExpiration, Loc.T("UI.Council.Calendar.CrackdownExpires", new object[] { ticontrolPoint.displayName }), false, "", ticontrolPoint.nation.flagResource, ""));
							}
							else if (ticontrolPoint.defended && ticontrolPoint.defendExpiration.year == year && ticontrolPoint.defendExpiration.month == month)
							{
								sortedList[ticontrolPoint.defendExpiration.day].Add(new CalendarDayGridItemController.CalendarItem(ticontrolPoint.defendExpiration, Loc.T("UI.Council.Calendar.DefendInterestsExpires", new object[] { ticontrolPoint.displayName }), false, "", ticontrolPoint.nation.flagResource, ""));
							}
						}
					}
					if (nation.executiveFaction == faction)
					{
						TIDateTime tidateTime = nation.ExecutivePowerConsolidationDate();
						if (tidateTime != null && tidateTime.year == year && tidateTime.month == month)
						{
							sortedList[tidateTime.day].Add(new CalendarDayGridItemController.CalendarItem(tidateTime, Loc.T("UI.Council.Calendar.ExecutivePowerConsolidated", new object[] { nation.displayName }), false, "", nation.flagResource, ""));
						}
						using (Dictionary<TINationState, TIDateTime>.Enumerator enumerator3 = nation.improveRelationsCooldowns.GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								KeyValuePair<TINationState, TIDateTime> cooldown = enumerator3.Current;
								if (cooldown.Value.year == year && cooldown.Value.month == month && list.None<CalendarDayGridItemController.CooldownPair>((CalendarDayGridItemController.CooldownPair x) => x.nation1 == cooldown.Key && x.nation2 == nation))
								{
									sortedList[cooldown.Value.day].Add(new CalendarDayGridItemController.CalendarItem(cooldown.Value, Loc.T("UI.Council.Calendar.ImproveRelationsCooldownEnds", new object[]
									{
										nation.displayName,
										cooldown.Key.displayName
									}), false, "", nation.flagResource, cooldown.Key.flagResource));
									list.Add(new CalendarDayGridItemController.CooldownPair
									{
										nation1 = nation,
										nation2 = cooldown.Key
									});
								}
							}
						}
					}
				}
			}
			foreach (TIHabState tihabState in faction.habs)
			{
				foreach (TIHabModuleState tihabModuleState in tihabState.AllModules())
				{
					if (((!tihabModuleState.completed && new TIDateTime(tihabModuleState.completionDate) >= TITimeState.Now()) || (tihabModuleState.completed && new TIDateTime(tihabModuleState.completionDate) < TITimeState.Now())) && tihabModuleState.completionDate.Year == year && tihabModuleState.completionDate.Month == month)
					{
						sortedList[tihabModuleState.completionDate.Day].Add(new CalendarDayGridItemController.CalendarItem(new TIDateTime(tihabModuleState.completionDate), Loc.T("UI.Council.Calendar.HabModuleCompleted", new object[] { tihabState.displayName, tihabModuleState.displayName }), false, tihabState.iconResource, "", ""));
					}
					else if (tihabModuleState.decommissioning && tihabModuleState.decommissionDate.Year == year && tihabModuleState.decommissionDate.Month == month)
					{
						sortedList[tihabModuleState.decommissionDate.Day].Add(new CalendarDayGridItemController.CalendarItem(new TIDateTime(tihabModuleState.decommissionDate), Loc.T("UI.Council.Calendar.HabModuleDecommissioned", new object[] { tihabState.displayName, tihabModuleState.displayName }), false, tihabState.iconResource, "", ""));
					}
				}
			}
			foreach (TISpaceBodyState tispaceBodyState in GameStateManager.AllSpaceBodies())
			{
				TIDateTime tidateTime2 = faction.ProspectorArrival(tispaceBodyState);
				if (tidateTime2 != null && tidateTime2.year == year && tidateTime2.month == month)
				{
					sortedList[tidateTime2.day].Add(new CalendarDayGridItemController.CalendarItem(tidateTime2, Loc.T("UI.Council.Calendar.SpaceBodyProspected", new object[] { tispaceBodyState.displayName }), false, tispaceBodyState.iconResource, "", ""));
				}
			}
			foreach (TICouncilorState ticouncilorState in faction.councilors)
			{
				if (ticouncilorState.HasMission)
				{
					TIDateTime resolveTime = ticouncilorState.activeMission.resolveTime;
					if (resolveTime != null && resolveTime.year == year)
					{
						TIDateTime resolveTime2 = ticouncilorState.activeMission.resolveTime;
						if (resolveTime2 != null && resolveTime2.month == month)
						{
							List<CalendarDayGridItemController.CalendarItem> list2 = sortedList[ticouncilorState.activeMission.resolveTime.day];
							TIDateTime resolveTime3 = ticouncilorState.activeMission.resolveTime;
							string text = Loc.T("UI.Council.Calendar.MissionResolution", new object[]
							{
								ticouncilorState.activeMission.displayName,
								ticouncilorState.activeMission.target.GetDisplayName(ticouncilorState.faction),
								ticouncilorState.displayName
							});
							bool flag = false;
							string iconResource = ticouncilorState.iconResource;
							TINationState ref_nation = ticouncilorState.activeMission.target.ref_nation;
							list2.Add(new CalendarDayGridItemController.CalendarItem(resolveTime3, text, flag, iconResource, ((ref_nation != null) ? ref_nation.flagResource : null) ?? "", ""));
						}
					}
				}
			}
			foreach (TISpaceFleetState tispaceFleetState in faction.KnownFleets)
			{
				if (tispaceFleetState.inTransfer && tispaceFleetState.trajectory.arrivalTime.year == year && tispaceFleetState.trajectory.arrivalTime.month == month)
				{
					TIOrbitState ref_orbit = tispaceFleetState.trajectory.destination.ref_orbit;
					if (ref_orbit != null && ref_orbit.OrbitOfInterest(faction, 3))
					{
						sortedList[tispaceFleetState.trajectory.arrivalTime.day].Add(new CalendarDayGridItemController.CalendarItem(tispaceFleetState.trajectory.arrivalTime, Loc.T("UI.Council.Calendar.FleetArrival", new object[]
						{
							tispaceFleetState.GetDisplayName(faction),
							TIUtilities.GetLocationString(tispaceFleetState.trajectory.destination, true, true)
						}), false, tispaceFleetState.iconResource, "", ""));
					}
				}
			}
			sortedList[1].Add(new CalendarDayGridItemController.CalendarItem(new TIDateTime(year, month, 1), Loc.T("UI.Council.Calendar.NewCouncilors"), false, "", "", ""));
			sortedList[15].Add(new CalendarDayGridItemController.CalendarItem(new TIDateTime(year, month, 15), Loc.T("UI.Council.Calendar.NewOrgs"), false, "", "", ""));
			TIDateTime tidateTime3 = new TIDateTime(year, month, 1);
			tidateTime3.AddDays(-1f);
			bool flag2 = false;
			int num = 0;
			while (!flag2 && num < 32)
			{
				TIDateTime tidateTime4 = TIControlPoint.FindMissionPhaseAfter(tidateTime3);
				if (tidateTime4.month == month && tidateTime4.year == year)
				{
					sortedList[tidateTime4.day].Add(new CalendarDayGridItemController.CalendarItem(new TIDateTime(year, month, tidateTime4.day, tidateTime4.hour, tidateTime4.minute), Loc.T("UI.Council.Calendar.MissionAssignments"), false, "", "", ""));
					tidateTime3 = tidateTime4;
				}
				else
				{
					flag2 = true;
				}
				num++;
			}
			foreach (Alarm alarm in faction.alarms)
			{
				if (alarm.time != null && alarm.time.year == year && alarm.time.month == month && (alarm.alarmType != AlarmType.FleetApproaching || TIGameState.Valid(alarm.associatedGameState)))
				{
					sortedList[alarm.time.day].Add(new CalendarDayGridItemController.CalendarItem(alarm.time, TINotificationQueueState.AlarmString(GameControl.control.activePlayer, alarm.alarmEvent.eventObject2, alarm), true, TemplateManager.global.pathWarningIcon, "", ""));
				}
			}
			return sortedList;
		}

		// Token: 0x04002B6B RID: 11115
		public TMP_Text dayNumber;

		// Token: 0x04002B6C RID: 11116
		public ListManagerBase todaysEventList;

		// Token: 0x04002B6D RID: 11117
		public Button alarmButton;

		// Token: 0x04002B6E RID: 11118
		public TooltipTrigger tip;

		// Token: 0x04002B6F RID: 11119
		private TIDateTime date;

		// Token: 0x02001003 RID: 4099
		public struct CooldownPair
		{
			// Token: 0x040060AD RID: 24749
			public TINationState nation1;

			// Token: 0x040060AE RID: 24750
			public TINationState nation2;
		}

		// Token: 0x02001004 RID: 4100
		public struct CalendarItem
		{
			// Token: 0x0600813D RID: 33085 RVA: 0x0031FB7E File Offset: 0x0031DD7E
			public CalendarItem(TIDateTime dateTime, string description, bool alarm = false, string icon = "", string flag1 = "", string flag2 = "")
			{
				this.dateTime = dateTime;
				this.description = description;
				this.flag1 = flag1;
				this.flag2 = flag2;
				this.icon = icon;
				this.alarm = alarm;
			}

			// Token: 0x040060AF RID: 24751
			public TIDateTime dateTime;

			// Token: 0x040060B0 RID: 24752
			public string description;

			// Token: 0x040060B1 RID: 24753
			public string icon;

			// Token: 0x040060B2 RID: 24754
			public string flag1;

			// Token: 0x040060B3 RID: 24755
			public string flag2;

			// Token: 0x040060B4 RID: 24756
			public bool alarm;
		}
	}
}
