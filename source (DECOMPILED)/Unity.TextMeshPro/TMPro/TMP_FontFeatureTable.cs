using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TMPro
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public class TMP_FontFeatureTable
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600018E RID: 398 RVA: 0x0000944A File Offset: 0x0000764A
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00009452 File Offset: 0x00007652
		public List<MultipleSubstitutionRecord> multipleSubstitutionRecords
		{
			get
			{
				return this.m_MultipleSubstitutionRecords;
			}
			set
			{
				this.m_MultipleSubstitutionRecords = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000190 RID: 400 RVA: 0x0000945B File Offset: 0x0000765B
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00009463 File Offset: 0x00007663
		public List<LigatureSubstitutionRecord> ligatureRecords
		{
			get
			{
				return this.m_LigatureSubstitutionRecords;
			}
			set
			{
				this.m_LigatureSubstitutionRecords = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0000946C File Offset: 0x0000766C
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00009474 File Offset: 0x00007674
		public List<GlyphPairAdjustmentRecord> glyphPairAdjustmentRecords
		{
			get
			{
				return this.m_GlyphPairAdjustmentRecords;
			}
			set
			{
				this.m_GlyphPairAdjustmentRecords = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000194 RID: 404 RVA: 0x0000947D File Offset: 0x0000767D
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00009485 File Offset: 0x00007685
		public List<MarkToBaseAdjustmentRecord> MarkToBaseAdjustmentRecords
		{
			get
			{
				return this.m_MarkToBaseAdjustmentRecords;
			}
			set
			{
				this.m_MarkToBaseAdjustmentRecords = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000196 RID: 406 RVA: 0x0000948E File Offset: 0x0000768E
		// (set) Token: 0x06000197 RID: 407 RVA: 0x00009496 File Offset: 0x00007696
		public List<MarkToMarkAdjustmentRecord> MarkToMarkAdjustmentRecords
		{
			get
			{
				return this.m_MarkToMarkAdjustmentRecords;
			}
			set
			{
				this.m_MarkToMarkAdjustmentRecords = value;
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x000094A0 File Offset: 0x000076A0
		public TMP_FontFeatureTable()
		{
			this.m_LigatureSubstitutionRecords = new List<LigatureSubstitutionRecord>();
			this.m_LigatureSubstitutionRecordLookup = new Dictionary<uint, List<LigatureSubstitutionRecord>>();
			this.m_GlyphPairAdjustmentRecords = new List<GlyphPairAdjustmentRecord>();
			this.m_GlyphPairAdjustmentRecordLookup = new Dictionary<uint, GlyphPairAdjustmentRecord>();
			this.m_MarkToBaseAdjustmentRecords = new List<MarkToBaseAdjustmentRecord>();
			this.m_MarkToBaseAdjustmentRecordLookup = new Dictionary<uint, MarkToBaseAdjustmentRecord>();
			this.m_MarkToMarkAdjustmentRecords = new List<MarkToMarkAdjustmentRecord>();
			this.m_MarkToMarkAdjustmentRecordLookup = new Dictionary<uint, MarkToMarkAdjustmentRecord>();
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000950C File Offset: 0x0000770C
		public void SortGlyphPairAdjustmentRecords()
		{
			if (this.m_GlyphPairAdjustmentRecords.Count > 0)
			{
				this.m_GlyphPairAdjustmentRecords = (from s in this.m_GlyphPairAdjustmentRecords
					orderby s.firstAdjustmentRecord.glyphIndex, s.secondAdjustmentRecord.glyphIndex
					select s).ToList<GlyphPairAdjustmentRecord>();
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00009580 File Offset: 0x00007780
		public void SortMarkToBaseAdjustmentRecords()
		{
			if (this.m_MarkToBaseAdjustmentRecords.Count > 0)
			{
				this.m_MarkToBaseAdjustmentRecords = (from s in this.m_MarkToBaseAdjustmentRecords
					orderby s.baseGlyphID, s.markGlyphID
					select s).ToList<MarkToBaseAdjustmentRecord>();
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x000095F4 File Offset: 0x000077F4
		public void SortMarkToMarkAdjustmentRecords()
		{
			if (this.m_MarkToMarkAdjustmentRecords.Count > 0)
			{
				this.m_MarkToMarkAdjustmentRecords = (from s in this.m_MarkToMarkAdjustmentRecords
					orderby s.baseMarkGlyphID, s.combiningMarkGlyphID
					select s).ToList<MarkToMarkAdjustmentRecord>();
			}
		}

		// Token: 0x04000127 RID: 295
		[SerializeField]
		internal List<MultipleSubstitutionRecord> m_MultipleSubstitutionRecords;

		// Token: 0x04000128 RID: 296
		[SerializeField]
		internal List<LigatureSubstitutionRecord> m_LigatureSubstitutionRecords;

		// Token: 0x04000129 RID: 297
		[SerializeField]
		internal List<GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecords;

		// Token: 0x0400012A RID: 298
		[SerializeField]
		internal List<MarkToBaseAdjustmentRecord> m_MarkToBaseAdjustmentRecords;

		// Token: 0x0400012B RID: 299
		[SerializeField]
		internal List<MarkToMarkAdjustmentRecord> m_MarkToMarkAdjustmentRecords;

		// Token: 0x0400012C RID: 300
		internal Dictionary<uint, List<LigatureSubstitutionRecord>> m_LigatureSubstitutionRecordLookup;

		// Token: 0x0400012D RID: 301
		internal Dictionary<uint, GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecordLookup;

		// Token: 0x0400012E RID: 302
		internal Dictionary<uint, MarkToBaseAdjustmentRecord> m_MarkToBaseAdjustmentRecordLookup;

		// Token: 0x0400012F RID: 303
		internal Dictionary<uint, MarkToMarkAdjustmentRecord> m_MarkToMarkAdjustmentRecordLookup;
	}
}
