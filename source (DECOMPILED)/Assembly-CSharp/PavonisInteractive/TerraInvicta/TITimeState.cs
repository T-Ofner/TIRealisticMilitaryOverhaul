using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007D2 RID: 2002
	public class TITimeState : TIGameState
	{
		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x0600482F RID: 18479 RVA: 0x001DA216 File Offset: 0x001D8416
		public TIStartTimeTemplate template
		{
			get
			{
				return this.GetMyTemplate<TIStartTimeTemplate>();
			}
		}

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x06004830 RID: 18480 RVA: 0x001DA21E File Offset: 0x001D841E
		// (set) Token: 0x06004831 RID: 18481 RVA: 0x001DA226 File Offset: 0x001D8426
		public int daysInCampaign { get; private set; }

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x06004832 RID: 18482 RVA: 0x001DA22F File Offset: 0x001D842F
		// (set) Token: 0x06004833 RID: 18483 RVA: 0x001DA237 File Offset: 0x001D8437
		public int currentQuarterSinceStart { get; private set; }

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x06004834 RID: 18484 RVA: 0x001DA240 File Offset: 0x001D8440
		// (set) Token: 0x06004835 RID: 18485 RVA: 0x001DA248 File Offset: 0x001D8448
		public string masterMetaTemplateName { get; private set; }

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x06004836 RID: 18486 RVA: 0x001DA251 File Offset: 0x001D8451
		// (set) Token: 0x06004837 RID: 18487 RVA: 0x001DA259 File Offset: 0x001D8459
		public string scenarioMetaTemplateName { get; private set; }

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x06004838 RID: 18488 RVA: 0x001DA262 File Offset: 0x001D8462
		public TIMetaTemplate masterMetaTemplate
		{
			get
			{
				return TemplateManager.Find<TIMetaTemplate>(this.masterMetaTemplateName, false);
			}
		}

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x06004839 RID: 18489 RVA: 0x001DA270 File Offset: 0x001D8470
		public TIMetaTemplate scenarioMetaTemplate
		{
			get
			{
				return TemplateManager.Find<TIMetaTemplate>(this.scenarioMetaTemplateName, false);
			}
		}

		// Token: 0x0600483A RID: 18490 RVA: 0x001DA280 File Offset: 0x001D8480
		public override void InitWithTemplate(TIDataTemplate template)
		{
			TIStartTimeTemplate tistartTimeTemplate = template as TIStartTimeTemplate;
			if (tistartTimeTemplate == null)
			{
				return;
			}
			this.templateName = tistartTimeTemplate.dataName;
			this.currentDateTime = new TIDateTime();
			this.currentDateTime.SetTime(tistartTimeTemplate.year, tistartTimeTemplate.month, tistartTimeTemplate.day, tistartTimeTemplate.hour, tistartTimeTemplate.minute, tistartTimeTemplate.second, 0);
			base.InitWithTemplate(template);
		}

		// Token: 0x0600483B RID: 18491 RVA: 0x001DA2E6 File Offset: 0x001D84E6
		public void SetMasterMetaTemplate(string templateName, string scenarioTemplateName)
		{
			this.masterMetaTemplateName = templateName;
			this.scenarioMetaTemplateName = scenarioTemplateName;
		}

		// Token: 0x0600483C RID: 18492 RVA: 0x001DA2F6 File Offset: 0x001D84F6
		public void UpdateCurrentDateTime(double seconds)
		{
			this.currentDateTime.AddSeconds(seconds);
		}

		// Token: 0x0600483D RID: 18493 RVA: 0x001DA304 File Offset: 0x001D8504
		public void SetCurrentDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond)
		{
			this.currentDateTime.SetTime(year, month, day, hour, minute, second, millisecond);
		}

		// Token: 0x0600483E RID: 18494 RVA: 0x001DA31C File Offset: 0x001D851C
		public TIDateTime Time_Now()
		{
			return new TIDateTime(this.currentDateTime);
		}

		// Token: 0x0600483F RID: 18495 RVA: 0x001DA32C File Offset: 0x001D852C
		public static TIDateTime Now()
		{
			TITimeState titimeState = GameStateManager.Time();
			if (titimeState == null)
			{
				return null;
			}
			return new TIDateTime(titimeState.currentDateTime);
		}

		// Token: 0x06004840 RID: 18496 RVA: 0x001DA355 File Offset: 0x001D8555
		public DateTime Time_SystemNow()
		{
			return new TIDateTime(this.currentDateTime).ExportTime();
		}

		// Token: 0x06004841 RID: 18497 RVA: 0x001DA367 File Offset: 0x001D8567
		public static DateTime SystemNow()
		{
			return new TIDateTime(GameStateManager.Time().currentDateTime).ExportTime();
		}

		// Token: 0x06004842 RID: 18498 RVA: 0x001DA37D File Offset: 0x001D857D
		public void AddDayToCampaign()
		{
			this.daysInCampaign++;
		}

		// Token: 0x06004843 RID: 18499 RVA: 0x001DA38D File Offset: 0x001D858D
		public void AddQuarterToCampaign()
		{
			this.currentQuarterSinceStart++;
		}

		// Token: 0x06004844 RID: 18500 RVA: 0x001DA39D File Offset: 0x001D859D
		public static int CampaignDuration_days()
		{
			return GameStateManager.Time().daysInCampaign;
		}

		// Token: 0x06004845 RID: 18501 RVA: 0x001DA3A9 File Offset: 0x001D85A9
		public static int CurrentQuarter()
		{
			return GameStateManager.Time().currentQuarterSinceStart;
		}

		// Token: 0x06004846 RID: 18502 RVA: 0x001DA3B5 File Offset: 0x001D85B5
		public static int CampaignDuration_CompleteMonths()
		{
			return (int)Math.Truncate((double)((float)GameStateManager.Time().daysInCampaign / 30.436874f));
		}

		// Token: 0x06004847 RID: 18503 RVA: 0x001DA3CF File Offset: 0x001D85CF
		public static float CampaignDuration_months_Exact()
		{
			return (float)GameStateManager.Time().daysInCampaign / 30.436874f;
		}

		// Token: 0x06004848 RID: 18504 RVA: 0x001DA3E2 File Offset: 0x001D85E2
		public static int CampaignDuration_CompleteYears()
		{
			return (int)Math.Truncate((double)((float)GameStateManager.Time().daysInCampaign / 365.2422f));
		}

		// Token: 0x06004849 RID: 18505 RVA: 0x001DA3FC File Offset: 0x001D85FC
		public static float CampaignDuration_years_Exact()
		{
			return (float)GameStateManager.Time().daysInCampaign / 365.2422f;
		}

		// Token: 0x0400294F RID: 10575
		[SerializeField]
		private TIDateTime currentDateTime;
	}
}
