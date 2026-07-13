using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200016A RID: 362
public class NotificationSummaryItem
{
	// Token: 0x06000539 RID: 1337 RVA: 0x000175A0 File Offset: 0x000157A0
	public NotificationSummaryItem(string itemSummary, string iconResource, string iconBackgroundResource, Color backgroundColor, TIGameState gotoGameState, bool alienRelated, TIDateTime dateTime, string templateName, List<TIFactionState> timerFactions, List<TIFactionState> newsFeedFactions, List<TIFactionState> summaryLogFactions, TIMissionOutcome outcome)
	{
		this.itemSummary = itemSummary;
		this.dateTimeString = ((dateTime != null) ? dateTime.ToCustomDateString() : null) ?? string.Empty;
		this.iconResource = iconResource;
		this.iconBackgroundResource = iconBackgroundResource;
		this.backgroundColor = backgroundColor;
		this.gotoGameState = gotoGameState;
		this.alienRelated = alienRelated;
		this.dateTime = dateTime;
		this.templateName = templateName;
		this.timerFactions = timerFactions;
		this.newsFeedFactions = newsFeedFactions;
		this.summaryLogFactions = summaryLogFactions;
		this.outcome = outcome;
	}

	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x0600053A RID: 1338 RVA: 0x0001764E File Offset: 0x0001584E
	public TINotificationTemplate template
	{
		get
		{
			if (this._template == null)
			{
				this._template = TemplateManager.Find<TINotificationTemplate>(this.templateName, false);
			}
			return this._template;
		}
	}

	// Token: 0x0600053B RID: 1339 RVA: 0x00017670 File Offset: 0x00015870
	public void UpdateGotoGameState(TIGameState state)
	{
		this.gotoGameState = state;
	}

	// Token: 0x040004A9 RID: 1193
	public string templateName;

	// Token: 0x040004AA RID: 1194
	public string itemSummary;

	// Token: 0x040004AB RID: 1195
	public string dateTimeString;

	// Token: 0x040004AC RID: 1196
	public string iconResource;

	// Token: 0x040004AD RID: 1197
	public string iconBackgroundResource;

	// Token: 0x040004AE RID: 1198
	public Color backgroundColor;

	// Token: 0x040004AF RID: 1199
	public TIMissionOutcome outcome;

	// Token: 0x040004B0 RID: 1200
	public TIGameState gotoGameState;

	// Token: 0x040004B1 RID: 1201
	public bool alienRelated;

	// Token: 0x040004B2 RID: 1202
	public TIDateTime dateTime;

	// Token: 0x040004B3 RID: 1203
	private TINotificationTemplate _template;

	// Token: 0x040004B4 RID: 1204
	public List<TIFactionState> timerFactions = new List<TIFactionState>();

	// Token: 0x040004B5 RID: 1205
	public List<TIFactionState> newsFeedFactions = new List<TIFactionState>();

	// Token: 0x040004B6 RID: 1206
	public List<TIFactionState> summaryLogFactions = new List<TIFactionState>();
}
