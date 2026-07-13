using System;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TMPro
{
	// Token: 0x02000033 RID: 51
	[Serializable]
	public class TMP_GlyphPairAdjustmentRecord
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001AE RID: 430 RVA: 0x000097ED File Offset: 0x000079ED
		// (set) Token: 0x060001AF RID: 431 RVA: 0x000097F5 File Offset: 0x000079F5
		public TMP_GlyphAdjustmentRecord firstAdjustmentRecord
		{
			get
			{
				return this.m_FirstAdjustmentRecord;
			}
			set
			{
				this.m_FirstAdjustmentRecord = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x000097FE File Offset: 0x000079FE
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00009806 File Offset: 0x00007A06
		public TMP_GlyphAdjustmentRecord secondAdjustmentRecord
		{
			get
			{
				return this.m_SecondAdjustmentRecord;
			}
			set
			{
				this.m_SecondAdjustmentRecord = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x0000980F File Offset: 0x00007A0F
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00009817 File Offset: 0x00007A17
		public FontFeatureLookupFlags featureLookupFlags
		{
			get
			{
				return this.m_FeatureLookupFlags;
			}
			set
			{
				this.m_FeatureLookupFlags = value;
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00009820 File Offset: 0x00007A20
		public TMP_GlyphPairAdjustmentRecord(TMP_GlyphAdjustmentRecord firstAdjustmentRecord, TMP_GlyphAdjustmentRecord secondAdjustmentRecord)
		{
			this.m_FirstAdjustmentRecord = firstAdjustmentRecord;
			this.m_SecondAdjustmentRecord = secondAdjustmentRecord;
			this.m_FeatureLookupFlags = FontFeatureLookupFlags.None;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000983D File Offset: 0x00007A3D
		internal TMP_GlyphPairAdjustmentRecord(GlyphPairAdjustmentRecord glyphPairAdjustmentRecord)
		{
			this.m_FirstAdjustmentRecord = new TMP_GlyphAdjustmentRecord(glyphPairAdjustmentRecord.firstAdjustmentRecord);
			this.m_SecondAdjustmentRecord = new TMP_GlyphAdjustmentRecord(glyphPairAdjustmentRecord.secondAdjustmentRecord);
			this.m_FeatureLookupFlags = FontFeatureLookupFlags.None;
		}

		// Token: 0x0400013A RID: 314
		[SerializeField]
		internal TMP_GlyphAdjustmentRecord m_FirstAdjustmentRecord;

		// Token: 0x0400013B RID: 315
		[SerializeField]
		internal TMP_GlyphAdjustmentRecord m_SecondAdjustmentRecord;

		// Token: 0x0400013C RID: 316
		[SerializeField]
		internal FontFeatureLookupFlags m_FeatureLookupFlags;
	}
}
