using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200016B RID: 363
public class NotificationQueueItem
{
	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x0600053C RID: 1340 RVA: 0x00017679 File Offset: 0x00015879
	public TINotificationTemplate template
	{
		get
		{
			return TemplateManager.Find<TINotificationTemplate>(this.templateName, false);
		}
	}

	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x0600053D RID: 1341 RVA: 0x00017687 File Offset: 0x00015887
	public string itemHammer
	{
		get
		{
			return Loc.T(this.template.alertHammerLoc);
		}
	}

	// Token: 0x0600053E RID: 1342 RVA: 0x00017699 File Offset: 0x00015899
	private List<TIFactionState> DefaultAudienceFactions(NotificationAudience audience)
	{
		switch (audience)
		{
		case NotificationAudience.AllFactions:
			return GameStateManager.AllFactions().ToList<TIFactionState>();
		case NotificationAudience.PrimaryFactions:
			return this.primaryFactions;
		case NotificationAudience.RelevantFactions:
			return this.relevantFactions;
		}
		return new List<TIFactionState>();
	}

	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x0600053F RID: 1343 RVA: 0x000176D4 File Offset: 0x000158D4
	public List<TIFactionState> alertFactions
	{
		get
		{
			List<TIFactionState> list = new List<TIFactionState>(this.DefaultAudienceFactions(this.template.alertAudience));
			List<TIFactionState> list2 = new List<TIFactionState>(this.primaryFactions);
			list2.AddRangeUnique<TIFactionState>(this.relevantFactions);
			foreach (TIFactionState tifactionState in list2)
			{
				if (tifactionState.checkNotificationOverrides && this.template.firstAlertOverride && TINotificationQueueState.FirstNotificationOfType(tifactionState, this.templateName))
				{
					list.AddUnique(tifactionState);
				}
				if (tifactionState.notificationOverrides.ContainsKey(this.templateName))
				{
					NotificationOverrideBehavior alert = tifactionState.notificationOverrides[this.templateName].alert;
					if (alert != NotificationOverrideBehavior.Add)
					{
						if (alert == NotificationOverrideBehavior.Remove)
						{
							list.Remove(tifactionState);
						}
					}
					else
					{
						list.AddUnique(tifactionState);
					}
				}
			}
			return list;
		}
	}

	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x06000540 RID: 1344 RVA: 0x000177C0 File Offset: 0x000159C0
	public List<TIFactionState> timerFactions
	{
		get
		{
			List<TIFactionState> list = new List<TIFactionState>(this.DefaultAudienceFactions(this.template.timerAudience));
			List<TIFactionState> list2 = new List<TIFactionState>(this.primaryFactions);
			list2.AddRangeUnique<TIFactionState>(this.relevantFactions);
			foreach (TIFactionState tifactionState in list2)
			{
				if (tifactionState.checkNotificationOverrides && tifactionState.notificationOverrides.ContainsKey(this.templateName))
				{
					NotificationOverrideBehavior timerFeed = tifactionState.notificationOverrides[this.templateName].timerFeed;
					if (timerFeed != NotificationOverrideBehavior.Add)
					{
						if (timerFeed == NotificationOverrideBehavior.Remove)
						{
							list.Remove(tifactionState);
						}
					}
					else
					{
						list.AddUnique(tifactionState);
					}
				}
			}
			return list;
		}
	}

	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x06000541 RID: 1345 RVA: 0x00017884 File Offset: 0x00015A84
	public List<TIFactionState> newsFeedFactions
	{
		get
		{
			List<TIFactionState> list = new List<TIFactionState>(this.DefaultAudienceFactions(this.template.newsFeedAudience));
			List<TIFactionState> list2 = new List<TIFactionState>(this.primaryFactions);
			list2.AddRangeUnique<TIFactionState>(this.relevantFactions);
			foreach (TIFactionState tifactionState in list2)
			{
				if (tifactionState.checkNotificationOverrides && tifactionState.notificationOverrides.ContainsKey(this.templateName))
				{
					NotificationOverrideBehavior newsFeed = tifactionState.notificationOverrides[this.templateName].newsFeed;
					if (newsFeed != NotificationOverrideBehavior.Add)
					{
						if (newsFeed == NotificationOverrideBehavior.Remove)
						{
							list.Remove(tifactionState);
						}
					}
					else
					{
						list.AddUnique(tifactionState);
					}
				}
			}
			return list;
		}
	}

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x06000542 RID: 1346 RVA: 0x00017948 File Offset: 0x00015B48
	public List<TIFactionState> summaryLogFactions
	{
		get
		{
			List<TIFactionState> list = new List<TIFactionState>(this.DefaultAudienceFactions(this.template.summaryAudience.audience));
			List<TIFactionState> list2 = new List<TIFactionState>(this.primaryFactions);
			list2.AddRangeUnique<TIFactionState>(this.relevantFactions);
			foreach (TIFactionState tifactionState in list2)
			{
				if (tifactionState.checkNotificationOverrides && tifactionState.notificationOverrides.ContainsKey(this.templateName))
				{
					NotificationOverrideBehavior summaryFeed = tifactionState.notificationOverrides[this.templateName].summaryFeed;
					if (summaryFeed != NotificationOverrideBehavior.Add)
					{
						if (summaryFeed == NotificationOverrideBehavior.Remove)
						{
							list.Remove(tifactionState);
						}
					}
					else
					{
						list.AddUnique(tifactionState);
					}
				}
			}
			return list;
		}
	}

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x06000543 RID: 1347 RVA: 0x00017A10 File Offset: 0x00015C10
	public bool putInTimerQueue
	{
		get
		{
			return this.timerFactions.Any<TIFactionState>((TIFactionState x) => x.showTimerNotifications);
		}
	}

	// Token: 0x170000AB RID: 171
	// (get) Token: 0x06000544 RID: 1348 RVA: 0x00017A3C File Offset: 0x00015C3C
	public bool putInNewsFeed
	{
		get
		{
			return this.newsFeedFactions.Any<TIFactionState>((TIFactionState x) => x.showRegularNotifications);
		}
	}

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x06000545 RID: 1349 RVA: 0x00017A68 File Offset: 0x00015C68
	public bool putInSummaryLog
	{
		get
		{
			if (this.template.summaryAudience.category != SummaryCategory.None)
			{
				return this.summaryLogFactions.Any<TIFactionState>((TIFactionState x) => x.showSummaryLogs);
			}
			return false;
		}
	}

	// Token: 0x040004B7 RID: 1207
	public string templateName;

	// Token: 0x040004B8 RID: 1208
	public List<TIFactionState> primaryFactions;

	// Token: 0x040004B9 RID: 1209
	public List<TIFactionState> relevantFactions;

	// Token: 0x040004BA RID: 1210
	public string itemHeadline;

	// Token: 0x040004BB RID: 1211
	public string itemSummary;

	// Token: 0x040004BC RID: 1212
	public string itemDetail;

	// Token: 0x040004BD RID: 1213
	public string dateTimeString;

	// Token: 0x040004BE RID: 1214
	public string icon;

	// Token: 0x040004BF RID: 1215
	public string iconBackgroundResource;

	// Token: 0x040004C0 RID: 1216
	public Dictionary<TIFactionState, string> factionSpecificDetail;

	// Token: 0x040004C1 RID: 1217
	public string popupResource1;

	// Token: 0x040004C2 RID: 1218
	public string popup1BackgroundResource;

	// Token: 0x040004C3 RID: 1219
	public string popupResource2;

	// Token: 0x040004C4 RID: 1220
	public string illustrationResource = string.Empty;

	// Token: 0x040004C5 RID: 1221
	public string videoResource;

	// Token: 0x040004C6 RID: 1222
	public string movieResource;

	// Token: 0x040004C7 RID: 1223
	public string animationSpriteSheetPath;

	// Token: 0x040004C8 RID: 1224
	public Color backgroundColor;

	// Token: 0x040004C9 RID: 1225
	public TIMissionOutcome outcome;

	// Token: 0x040004CA RID: 1226
	public TIFactionState alertBlockFaction;

	// Token: 0x040004CB RID: 1227
	public TIGameState promptingGameState;

	// Token: 0x040004CC RID: 1228
	public TIGameState alertRelatedState;

	// Token: 0x040004CD RID: 1229
	public TIDataTemplate relatedTemplate;

	// Token: 0x040004CE RID: 1230
	public int utilityValue;

	// Token: 0x040004CF RID: 1231
	public string alertBlockEventName;

	// Token: 0x040004D0 RID: 1232
	public bool controlPointsRelevant;

	// Token: 0x040004D1 RID: 1233
	public IList<TIGameState> oldControlPoints;

	// Token: 0x040004D2 RID: 1234
	public IList<TIGameState> newControlPoints;

	// Token: 0x040004D3 RID: 1235
	public Dictionary<TIGameState, TIGameState> allNarrativeEventTargetsAndSeconds;

	// Token: 0x040004D4 RID: 1236
	public string soundToPlay;

	// Token: 0x040004D5 RID: 1237
	public string fanfareToPlay;

	// Token: 0x040004D6 RID: 1238
	public float musicIntensityDelta;

	// Token: 0x040004D7 RID: 1239
	public Action OnOpenNotification;

	// Token: 0x040004D8 RID: 1240
	public Action OnCloseNotification;

	// Token: 0x040004D9 RID: 1241
	public TIMissionState mission;

	// Token: 0x040004DA RID: 1242
	public ActorOperationData operation;

	// Token: 0x040004DB RID: 1243
	public TIGameState gotoGameState;

	// Token: 0x040004DC RID: 1244
	public bool narrativeEventAlert;

	// Token: 0x040004DD RID: 1245
	public bool triggerEndGame;

	// Token: 0x040004DE RID: 1246
	public bool showSideArt;

	// Token: 0x040004DF RID: 1247
	public string customButtonTemplateName;

	// Token: 0x040004E0 RID: 1248
	public TIDateTime dateTime;

	// Token: 0x040004E1 RID: 1249
	public List<SpecialNotificationDelegate> notificationDelegates = new List<SpecialNotificationDelegate>();
}
