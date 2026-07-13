using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003A7 RID: 935
	[RequiredByNativeCode]
	public class OnDemandRendering
	{
		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001DAC RID: 7596 RVA: 0x000303B4 File Offset: 0x0002E5B4
		public static bool willCurrentFrameRender
		{
			get
			{
				return Time.frameCount % OnDemandRendering.renderFrameInterval == 0;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001DAD RID: 7597 RVA: 0x000303D4 File Offset: 0x0002E5D4
		// (set) Token: 0x06001DAE RID: 7598 RVA: 0x000303EB File Offset: 0x0002E5EB
		public static int renderFrameInterval
		{
			get
			{
				return OnDemandRendering.m_RenderFrameInterval;
			}
			set
			{
				OnDemandRendering.m_RenderFrameInterval = Math.Max(1, value);
			}
		}

		// Token: 0x06001DAF RID: 7599 RVA: 0x000303FA File Offset: 0x0002E5FA
		[RequiredByNativeCode]
		internal static void GetRenderFrameInterval(out int frameInterval)
		{
			frameInterval = OnDemandRendering.renderFrameInterval;
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001DB0 RID: 7600 RVA: 0x00030404 File Offset: 0x0002E604
		public static int effectiveRenderFrameRate
		{
			get
			{
				bool flag = QualitySettings.vSyncCount > 0;
				int num;
				if (flag)
				{
					num = Screen.currentResolution.refreshRate / QualitySettings.vSyncCount / OnDemandRendering.renderFrameInterval;
				}
				else
				{
					bool flag2 = Application.targetFrameRate <= 0;
					if (flag2)
					{
						num = Application.targetFrameRate;
					}
					else
					{
						num = Application.targetFrameRate / OnDemandRendering.renderFrameInterval;
					}
				}
				return num;
			}
		}

		// Token: 0x04000B47 RID: 2887
		private static int m_RenderFrameInterval = 1;
	}
}
