using System;

namespace PavonisInteractive.TerraInvicta.Settings
{
	// Token: 0x02000959 RID: 2393
	[Serializable]
	public class CameraConfig
	{
		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06005B17 RID: 23319 RVA: 0x002B3C2D File Offset: 0x002B1E2D
		public double DragRateNormal
		{
			get
			{
				return TemplateManager.global.strategyCamera_DragRateNormal;
			}
		}

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x06005B18 RID: 23320 RVA: 0x002B3C39 File Offset: 0x002B1E39
		public double DragRateSlow
		{
			get
			{
				return TemplateManager.global.strategyCamera_DragRateSlow;
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06005B19 RID: 23321 RVA: 0x002B3C45 File Offset: 0x002B1E45
		public double ZoomRateNormal
		{
			get
			{
				return TemplateManager.global.strategyCamera_ZoomRateNormal;
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06005B1A RID: 23322 RVA: 0x002B3C51 File Offset: 0x002B1E51
		public double ZoomRateSlow
		{
			get
			{
				return TemplateManager.global.strategyCamera_ZoomRateSlow;
			}
		}

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06005B1B RID: 23323 RVA: 0x002B3C5D File Offset: 0x002B1E5D
		public double ZoomRateLongDistanceMultiplier
		{
			get
			{
				return TemplateManager.global.strategyCamera_ZoomLongDistanceMultiplier;
			}
		}

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x06005B1C RID: 23324 RVA: 0x002B3C69 File Offset: 0x002B1E69
		public double ZoomRateMediumDistanceMultiplier
		{
			get
			{
				return TemplateManager.global.strategyCamera_ZoomMediumDistanceMultiplier;
			}
		}

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x06005B1D RID: 23325 RVA: 0x002B3C75 File Offset: 0x002B1E75
		public double ZoomRateLongDistanceThreshold
		{
			get
			{
				return TemplateManager.global.strategyCamera_ZoomLongDistanceThreshold;
			}
		}

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x06005B1E RID: 23326 RVA: 0x002B3C81 File Offset: 0x002B1E81
		public double ZoomRateMediumDistanceThreshold
		{
			get
			{
				return TemplateManager.global.strategyCamera_ZoomMediumDistanceThreshold;
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06005B1F RID: 23327 RVA: 0x002B3C8D File Offset: 0x002B1E8D
		public double ZoomRateShortDistanceThreshold
		{
			get
			{
				return TemplateManager.global.strategyCamera_ZoomShortDistanceThreshold;
			}
		}

		// Token: 0x06005B20 RID: 23328 RVA: 0x002B3C99 File Offset: 0x002B1E99
		public double ZoomLimit(bool Earth)
		{
			if (!Earth)
			{
				return TemplateManager.global.strategyCamera_ZoomLimit;
			}
			return TemplateManager.global.strategyCamera_ZoomLimitEarth;
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06005B21 RID: 23329 RVA: 0x002B3CB3 File Offset: 0x002B1EB3
		public double MaxZoomStep
		{
			get
			{
				return TemplateManager.global.strategyCamera_MaxZoomStep;
			}
		}

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06005B22 RID: 23330 RVA: 0x002B3CBF File Offset: 0x002B1EBF
		public double MinDistanceFromCamera
		{
			get
			{
				return TemplateManager.global.strategyCamera_MinDistanceFromCamera;
			}
		}

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06005B23 RID: 23331 RVA: 0x002B3CCB File Offset: 0x002B1ECB
		public double LogScaleDistanceFromCamera
		{
			get
			{
				return TemplateManager.global.strategyCamera_LogScaleDistanceFromCamera;
			}
		}
	}
}
