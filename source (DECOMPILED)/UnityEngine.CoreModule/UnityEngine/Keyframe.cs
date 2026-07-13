using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000CD RID: 205
	[RequiredByNativeCode]
	public struct Keyframe
	{
		// Token: 0x0600031D RID: 797 RVA: 0x000058CC File Offset: 0x00003ACC
		public Keyframe(float time, float value)
		{
			this.m_Time = time;
			this.m_Value = value;
			this.m_InTangent = 0f;
			this.m_OutTangent = 0f;
			this.m_WeightedMode = 0;
			this.m_InWeight = 0f;
			this.m_OutWeight = 0f;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000591B File Offset: 0x00003B1B
		public Keyframe(float time, float value, float inTangent, float outTangent)
		{
			this.m_Time = time;
			this.m_Value = value;
			this.m_InTangent = inTangent;
			this.m_OutTangent = outTangent;
			this.m_WeightedMode = 0;
			this.m_InWeight = 0f;
			this.m_OutWeight = 0f;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00005958 File Offset: 0x00003B58
		public Keyframe(float time, float value, float inTangent, float outTangent, float inWeight, float outWeight)
		{
			this.m_Time = time;
			this.m_Value = value;
			this.m_InTangent = inTangent;
			this.m_OutTangent = outTangent;
			this.m_WeightedMode = 3;
			this.m_InWeight = inWeight;
			this.m_OutWeight = outWeight;
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000320 RID: 800 RVA: 0x00005990 File Offset: 0x00003B90
		// (set) Token: 0x06000321 RID: 801 RVA: 0x000059A8 File Offset: 0x00003BA8
		public float time
		{
			get
			{
				return this.m_Time;
			}
			set
			{
				this.m_Time = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000322 RID: 802 RVA: 0x000059B4 File Offset: 0x00003BB4
		// (set) Token: 0x06000323 RID: 803 RVA: 0x000059CC File Offset: 0x00003BCC
		public float value
		{
			get
			{
				return this.m_Value;
			}
			set
			{
				this.m_Value = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000324 RID: 804 RVA: 0x000059D8 File Offset: 0x00003BD8
		// (set) Token: 0x06000325 RID: 805 RVA: 0x000059F0 File Offset: 0x00003BF0
		public float inTangent
		{
			get
			{
				return this.m_InTangent;
			}
			set
			{
				this.m_InTangent = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000326 RID: 806 RVA: 0x000059FC File Offset: 0x00003BFC
		// (set) Token: 0x06000327 RID: 807 RVA: 0x00005A14 File Offset: 0x00003C14
		public float outTangent
		{
			get
			{
				return this.m_OutTangent;
			}
			set
			{
				this.m_OutTangent = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00005A20 File Offset: 0x00003C20
		// (set) Token: 0x06000329 RID: 809 RVA: 0x00005A38 File Offset: 0x00003C38
		public float inWeight
		{
			get
			{
				return this.m_InWeight;
			}
			set
			{
				this.m_InWeight = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00005A44 File Offset: 0x00003C44
		// (set) Token: 0x0600032B RID: 811 RVA: 0x00005A5C File Offset: 0x00003C5C
		public float outWeight
		{
			get
			{
				return this.m_OutWeight;
			}
			set
			{
				this.m_OutWeight = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00005A68 File Offset: 0x00003C68
		// (set) Token: 0x0600032D RID: 813 RVA: 0x00005A80 File Offset: 0x00003C80
		public WeightedMode weightedMode
		{
			get
			{
				return (WeightedMode)this.m_WeightedMode;
			}
			set
			{
				this.m_WeightedMode = (int)value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00005A8C File Offset: 0x00003C8C
		// (set) Token: 0x0600032F RID: 815 RVA: 0x00005AA4 File Offset: 0x00003CA4
		[Obsolete("Use AnimationUtility.SetKeyLeftTangentMode, AnimationUtility.SetKeyRightTangentMode, AnimationUtility.GetKeyLeftTangentMode or AnimationUtility.GetKeyRightTangentMode instead.")]
		public int tangentMode
		{
			get
			{
				return this.tangentModeInternal;
			}
			set
			{
				this.tangentModeInternal = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00005AB0 File Offset: 0x00003CB0
		// (set) Token: 0x06000331 RID: 817 RVA: 0x00004097 File Offset: 0x00002297
		internal int tangentModeInternal
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x0400028C RID: 652
		private float m_Time;

		// Token: 0x0400028D RID: 653
		private float m_Value;

		// Token: 0x0400028E RID: 654
		private float m_InTangent;

		// Token: 0x0400028F RID: 655
		private float m_OutTangent;

		// Token: 0x04000290 RID: 656
		private int m_WeightedMode;

		// Token: 0x04000291 RID: 657
		private float m_InWeight;

		// Token: 0x04000292 RID: 658
		private float m_OutWeight;
	}
}
