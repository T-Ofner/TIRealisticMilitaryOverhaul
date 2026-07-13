using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003B4 RID: 948
	[UsedByNativeCode]
	internal struct CoreCameraValues : IEquatable<CoreCameraValues>
	{
		// Token: 0x06001FDD RID: 8157 RVA: 0x00034BB8 File Offset: 0x00032DB8
		public bool Equals(CoreCameraValues other)
		{
			return this.filterMode == other.filterMode && this.cullingMask == other.cullingMask && this.instanceID == other.instanceID;
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x00034BF8 File Offset: 0x00032DF8
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is CoreCameraValues && this.Equals((CoreCameraValues)obj);
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x00034C30 File Offset: 0x00032E30
		public override int GetHashCode()
		{
			int num = this.filterMode;
			num = (num * 397) ^ (int)this.cullingMask;
			return (num * 397) ^ this.instanceID;
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x00034C6C File Offset: 0x00032E6C
		public static bool operator ==(CoreCameraValues left, CoreCameraValues right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x00034C88 File Offset: 0x00032E88
		public static bool operator !=(CoreCameraValues left, CoreCameraValues right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000B90 RID: 2960
		private int filterMode;

		// Token: 0x04000B91 RID: 2961
		private uint cullingMask;

		// Token: 0x04000B92 RID: 2962
		private int instanceID;
	}
}
