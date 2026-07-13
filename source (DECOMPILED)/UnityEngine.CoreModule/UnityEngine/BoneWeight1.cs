using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000183 RID: 387
	[UsedByNativeCode]
	[Serializable]
	public struct BoneWeight1 : IEquatable<BoneWeight1>
	{
		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000F2C RID: 3884 RVA: 0x000143E4 File Offset: 0x000125E4
		// (set) Token: 0x06000F2D RID: 3885 RVA: 0x000143FC File Offset: 0x000125FC
		public float weight
		{
			get
			{
				return this.m_Weight;
			}
			set
			{
				this.m_Weight = value;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000F2E RID: 3886 RVA: 0x00014408 File Offset: 0x00012608
		// (set) Token: 0x06000F2F RID: 3887 RVA: 0x00014420 File Offset: 0x00012620
		public int boneIndex
		{
			get
			{
				return this.m_BoneIndex;
			}
			set
			{
				this.m_BoneIndex = value;
			}
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x0001442C File Offset: 0x0001262C
		public override bool Equals(object other)
		{
			return other is BoneWeight1 && this.Equals((BoneWeight1)other);
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00014458 File Offset: 0x00012658
		public bool Equals(BoneWeight1 other)
		{
			return this.boneIndex.Equals(other.boneIndex) && this.weight.Equals(other.weight);
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x0001449C File Offset: 0x0001269C
		public override int GetHashCode()
		{
			return this.boneIndex.GetHashCode() ^ this.weight.GetHashCode();
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x000144CC File Offset: 0x000126CC
		public static bool operator ==(BoneWeight1 lhs, BoneWeight1 rhs)
		{
			return lhs.boneIndex == rhs.boneIndex && lhs.weight == rhs.weight;
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00014504 File Offset: 0x00012704
		public static bool operator !=(BoneWeight1 lhs, BoneWeight1 rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x0400052A RID: 1322
		[SerializeField]
		private float m_Weight;

		// Token: 0x0400052B RID: 1323
		[SerializeField]
		private int m_BoneIndex;
	}
}
