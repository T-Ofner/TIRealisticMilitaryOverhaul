using System;
using UnityEngine.Internal;

namespace UnityEngine.Rendering
{
	// Token: 0x020003C3 RID: 963
	public struct FilteringSettings : IEquatable<FilteringSettings>
	{
		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x0600205F RID: 8287 RVA: 0x0003672E File Offset: 0x0003492E
		public static FilteringSettings defaultValue
		{
			get
			{
				return new FilteringSettings(new RenderQueueRange?(RenderQueueRange.all), -1, uint.MaxValue, 0);
			}
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x00036744 File Offset: 0x00034944
		public FilteringSettings([DefaultValue("RenderQueueRange.all")] RenderQueueRange? renderQueueRange = null, int layerMask = -1, uint renderingLayerMask = 4294967295U, int excludeMotionVectorObjects = 0)
		{
			this = default(FilteringSettings);
			this.m_RenderQueueRange = renderQueueRange ?? RenderQueueRange.all;
			this.m_LayerMask = layerMask;
			this.m_RenderingLayerMask = renderingLayerMask;
			this.m_ExcludeMotionVectorObjects = excludeMotionVectorObjects;
			this.m_SortingLayerRange = SortingLayerRange.all;
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06002061 RID: 8289 RVA: 0x0003679C File Offset: 0x0003499C
		// (set) Token: 0x06002062 RID: 8290 RVA: 0x000367B4 File Offset: 0x000349B4
		public RenderQueueRange renderQueueRange
		{
			get
			{
				return this.m_RenderQueueRange;
			}
			set
			{
				this.m_RenderQueueRange = value;
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06002063 RID: 8291 RVA: 0x000367C0 File Offset: 0x000349C0
		// (set) Token: 0x06002064 RID: 8292 RVA: 0x000367D8 File Offset: 0x000349D8
		public int layerMask
		{
			get
			{
				return this.m_LayerMask;
			}
			set
			{
				this.m_LayerMask = value;
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06002065 RID: 8293 RVA: 0x000367E4 File Offset: 0x000349E4
		// (set) Token: 0x06002066 RID: 8294 RVA: 0x000367FC File Offset: 0x000349FC
		public uint renderingLayerMask
		{
			get
			{
				return this.m_RenderingLayerMask;
			}
			set
			{
				this.m_RenderingLayerMask = value;
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06002067 RID: 8295 RVA: 0x00036808 File Offset: 0x00034A08
		// (set) Token: 0x06002068 RID: 8296 RVA: 0x00036823 File Offset: 0x00034A23
		public bool excludeMotionVectorObjects
		{
			get
			{
				return this.m_ExcludeMotionVectorObjects != 0;
			}
			set
			{
				this.m_ExcludeMotionVectorObjects = (value ? 1 : 0);
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06002069 RID: 8297 RVA: 0x00036834 File Offset: 0x00034A34
		// (set) Token: 0x0600206A RID: 8298 RVA: 0x0003684C File Offset: 0x00034A4C
		public SortingLayerRange sortingLayerRange
		{
			get
			{
				return this.m_SortingLayerRange;
			}
			set
			{
				this.m_SortingLayerRange = value;
			}
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x00036858 File Offset: 0x00034A58
		public bool Equals(FilteringSettings other)
		{
			return this.m_RenderQueueRange.Equals(other.m_RenderQueueRange) && this.m_LayerMask == other.m_LayerMask && this.m_RenderingLayerMask == other.m_RenderingLayerMask && this.m_ExcludeMotionVectorObjects == other.m_ExcludeMotionVectorObjects;
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x000368AC File Offset: 0x00034AAC
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is FilteringSettings && this.Equals((FilteringSettings)obj);
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x000368E4 File Offset: 0x00034AE4
		public override int GetHashCode()
		{
			int num = this.m_RenderQueueRange.GetHashCode();
			num = (num * 397) ^ this.m_LayerMask;
			num = (num * 397) ^ (int)this.m_RenderingLayerMask;
			return (num * 397) ^ this.m_ExcludeMotionVectorObjects;
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x00036938 File Offset: 0x00034B38
		public static bool operator ==(FilteringSettings left, FilteringSettings right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x00036954 File Offset: 0x00034B54
		public static bool operator !=(FilteringSettings left, FilteringSettings right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000BF6 RID: 3062
		private RenderQueueRange m_RenderQueueRange;

		// Token: 0x04000BF7 RID: 3063
		private int m_LayerMask;

		// Token: 0x04000BF8 RID: 3064
		private uint m_RenderingLayerMask;

		// Token: 0x04000BF9 RID: 3065
		private int m_ExcludeMotionVectorObjects;

		// Token: 0x04000BFA RID: 3066
		private SortingLayerRange m_SortingLayerRange;
	}
}
