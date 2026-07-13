using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003D4 RID: 980
	[UsedByNativeCode]
	public struct ShadowDrawingSettings : IEquatable<ShadowDrawingSettings>
	{
		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06002161 RID: 8545 RVA: 0x00038410 File Offset: 0x00036610
		// (set) Token: 0x06002162 RID: 8546 RVA: 0x00038428 File Offset: 0x00036628
		public CullingResults cullingResults
		{
			get
			{
				return this.m_CullingResults;
			}
			set
			{
				this.m_CullingResults = value;
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x00038434 File Offset: 0x00036634
		// (set) Token: 0x06002164 RID: 8548 RVA: 0x0003844C File Offset: 0x0003664C
		public int lightIndex
		{
			get
			{
				return this.m_LightIndex;
			}
			set
			{
				this.m_LightIndex = value;
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x00038458 File Offset: 0x00036658
		// (set) Token: 0x06002166 RID: 8550 RVA: 0x00038473 File Offset: 0x00036673
		public bool useRenderingLayerMaskTest
		{
			get
			{
				return this.m_UseRenderingLayerMaskTest != 0;
			}
			set
			{
				this.m_UseRenderingLayerMaskTest = (value ? 1 : 0);
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06002167 RID: 8551 RVA: 0x00038484 File Offset: 0x00036684
		// (set) Token: 0x06002168 RID: 8552 RVA: 0x0003849C File Offset: 0x0003669C
		public ShadowSplitData splitData
		{
			get
			{
				return this.m_SplitData;
			}
			set
			{
				this.m_SplitData = value;
			}
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x000384A6 File Offset: 0x000366A6
		public ShadowDrawingSettings(CullingResults cullingResults, int lightIndex)
		{
			this.m_CullingResults = cullingResults;
			this.m_LightIndex = lightIndex;
			this.m_UseRenderingLayerMaskTest = 0;
			this.m_SplitData = default(ShadowSplitData);
			this.m_SplitData.shadowCascadeBlendCullingFactor = 1f;
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x000384DC File Offset: 0x000366DC
		public bool Equals(ShadowDrawingSettings other)
		{
			return this.m_CullingResults.Equals(other.m_CullingResults) && this.m_LightIndex == other.m_LightIndex && this.m_SplitData.Equals(other.m_SplitData) && this.m_UseRenderingLayerMaskTest.Equals(other.m_UseRenderingLayerMaskTest);
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x00038538 File Offset: 0x00036738
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is ShadowDrawingSettings && this.Equals((ShadowDrawingSettings)obj);
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x00038570 File Offset: 0x00036770
		public override int GetHashCode()
		{
			int num = this.m_CullingResults.GetHashCode();
			num = (num * 397) ^ this.m_LightIndex;
			num = (num * 397) ^ this.m_UseRenderingLayerMaskTest;
			return (num * 397) ^ this.m_SplitData.GetHashCode();
		}

		// Token: 0x0600216D RID: 8557 RVA: 0x000385D0 File Offset: 0x000367D0
		public static bool operator ==(ShadowDrawingSettings left, ShadowDrawingSettings right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x000385EC File Offset: 0x000367EC
		public static bool operator !=(ShadowDrawingSettings left, ShadowDrawingSettings right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000C47 RID: 3143
		private CullingResults m_CullingResults;

		// Token: 0x04000C48 RID: 3144
		private int m_LightIndex;

		// Token: 0x04000C49 RID: 3145
		private int m_UseRenderingLayerMaskTest;

		// Token: 0x04000C4A RID: 3146
		private ShadowSplitData m_SplitData;
	}
}
