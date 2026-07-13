using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000182 RID: 386
	[UsedByNativeCode]
	[Serializable]
	public struct BoneWeight : IEquatable<BoneWeight>
	{
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000F17 RID: 3863 RVA: 0x0001408C File Offset: 0x0001228C
		// (set) Token: 0x06000F18 RID: 3864 RVA: 0x000140A4 File Offset: 0x000122A4
		public float weight0
		{
			get
			{
				return this.m_Weight0;
			}
			set
			{
				this.m_Weight0 = value;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x000140B0 File Offset: 0x000122B0
		// (set) Token: 0x06000F1A RID: 3866 RVA: 0x000140C8 File Offset: 0x000122C8
		public float weight1
		{
			get
			{
				return this.m_Weight1;
			}
			set
			{
				this.m_Weight1 = value;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x000140D4 File Offset: 0x000122D4
		// (set) Token: 0x06000F1C RID: 3868 RVA: 0x000140EC File Offset: 0x000122EC
		public float weight2
		{
			get
			{
				return this.m_Weight2;
			}
			set
			{
				this.m_Weight2 = value;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x000140F8 File Offset: 0x000122F8
		// (set) Token: 0x06000F1E RID: 3870 RVA: 0x00014110 File Offset: 0x00012310
		public float weight3
		{
			get
			{
				return this.m_Weight3;
			}
			set
			{
				this.m_Weight3 = value;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000F1F RID: 3871 RVA: 0x0001411C File Offset: 0x0001231C
		// (set) Token: 0x06000F20 RID: 3872 RVA: 0x00014134 File Offset: 0x00012334
		public int boneIndex0
		{
			get
			{
				return this.m_BoneIndex0;
			}
			set
			{
				this.m_BoneIndex0 = value;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x00014140 File Offset: 0x00012340
		// (set) Token: 0x06000F22 RID: 3874 RVA: 0x00014158 File Offset: 0x00012358
		public int boneIndex1
		{
			get
			{
				return this.m_BoneIndex1;
			}
			set
			{
				this.m_BoneIndex1 = value;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x00014164 File Offset: 0x00012364
		// (set) Token: 0x06000F24 RID: 3876 RVA: 0x0001417C File Offset: 0x0001237C
		public int boneIndex2
		{
			get
			{
				return this.m_BoneIndex2;
			}
			set
			{
				this.m_BoneIndex2 = value;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000F25 RID: 3877 RVA: 0x00014188 File Offset: 0x00012388
		// (set) Token: 0x06000F26 RID: 3878 RVA: 0x000141A0 File Offset: 0x000123A0
		public int boneIndex3
		{
			get
			{
				return this.m_BoneIndex3;
			}
			set
			{
				this.m_BoneIndex3 = value;
			}
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x000141AC File Offset: 0x000123AC
		public override int GetHashCode()
		{
			return this.boneIndex0.GetHashCode() ^ (this.boneIndex1.GetHashCode() << 2) ^ (this.boneIndex2.GetHashCode() >> 2) ^ (this.boneIndex3.GetHashCode() >> 1) ^ (this.weight0.GetHashCode() << 5) ^ (this.weight1.GetHashCode() << 4) ^ (this.weight2.GetHashCode() >> 4) ^ (this.weight3.GetHashCode() >> 3);
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x00014244 File Offset: 0x00012444
		public override bool Equals(object other)
		{
			return other is BoneWeight && this.Equals((BoneWeight)other);
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x00014270 File Offset: 0x00012470
		public bool Equals(BoneWeight other)
		{
			return this.boneIndex0.Equals(other.boneIndex0) && this.boneIndex1.Equals(other.boneIndex1) && this.boneIndex2.Equals(other.boneIndex2) && this.boneIndex3.Equals(other.boneIndex3) && new Vector4(this.weight0, this.weight1, this.weight2, this.weight3).Equals(new Vector4(other.weight0, other.weight1, other.weight2, other.weight3));
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x0001432C File Offset: 0x0001252C
		public static bool operator ==(BoneWeight lhs, BoneWeight rhs)
		{
			return lhs.boneIndex0 == rhs.boneIndex0 && lhs.boneIndex1 == rhs.boneIndex1 && lhs.boneIndex2 == rhs.boneIndex2 && lhs.boneIndex3 == rhs.boneIndex3 && new Vector4(lhs.weight0, lhs.weight1, lhs.weight2, lhs.weight3) == new Vector4(rhs.weight0, rhs.weight1, rhs.weight2, rhs.weight3);
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x000143C8 File Offset: 0x000125C8
		public static bool operator !=(BoneWeight lhs, BoneWeight rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x04000522 RID: 1314
		[SerializeField]
		private float m_Weight0;

		// Token: 0x04000523 RID: 1315
		[SerializeField]
		private float m_Weight1;

		// Token: 0x04000524 RID: 1316
		[SerializeField]
		private float m_Weight2;

		// Token: 0x04000525 RID: 1317
		[SerializeField]
		private float m_Weight3;

		// Token: 0x04000526 RID: 1318
		[SerializeField]
		private int m_BoneIndex0;

		// Token: 0x04000527 RID: 1319
		[SerializeField]
		private int m_BoneIndex1;

		// Token: 0x04000528 RID: 1320
		[SerializeField]
		private int m_BoneIndex2;

		// Token: 0x04000529 RID: 1321
		[SerializeField]
		private int m_BoneIndex3;
	}
}
