using System;

namespace System.Globalization
{
	// Token: 0x02000423 RID: 1059
	[Serializable]
	public sealed class SortVersion : IEquatable<SortVersion>
	{
		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x060032BC RID: 12988 RVA: 0x000B624E File Offset: 0x000B444E
		public int FullVersion
		{
			get
			{
				return this.m_NlsVersion;
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x060032BD RID: 12989 RVA: 0x000B6256 File Offset: 0x000B4456
		public Guid SortId
		{
			get
			{
				return this.m_SortId;
			}
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x000B625E File Offset: 0x000B445E
		public SortVersion(int fullVersion, Guid sortId)
		{
			this.m_SortId = sortId;
			this.m_NlsVersion = fullVersion;
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x000B6274 File Offset: 0x000B4474
		internal SortVersion(int nlsVersion, int effectiveId, Guid customVersion)
		{
			this.m_NlsVersion = nlsVersion;
			if (customVersion == Guid.Empty)
			{
				byte b = (byte)((uint)effectiveId >> 24);
				byte b2 = (byte)((effectiveId & 16711680) >> 16);
				byte b3 = (byte)((effectiveId & 65280) >> 8);
				byte b4 = (byte)(effectiveId & 255);
				customVersion = new Guid(0, 0, 0, 0, 0, 0, 0, b, b2, b3, b4);
			}
			this.m_SortId = customVersion;
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x000B62DC File Offset: 0x000B44DC
		public override bool Equals(object obj)
		{
			SortVersion sortVersion = obj as SortVersion;
			return sortVersion != null && this.Equals(sortVersion);
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x000B6302 File Offset: 0x000B4502
		public bool Equals(SortVersion other)
		{
			return !(other == null) && this.m_NlsVersion == other.m_NlsVersion && this.m_SortId == other.m_SortId;
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x000B6330 File Offset: 0x000B4530
		public override int GetHashCode()
		{
			return (this.m_NlsVersion * 7) | this.m_SortId.GetHashCode();
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x000B634C File Offset: 0x000B454C
		public static bool operator ==(SortVersion left, SortVersion right)
		{
			if (left != null)
			{
				return left.Equals(right);
			}
			return right == null || right.Equals(left);
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x000B6365 File Offset: 0x000B4565
		public static bool operator !=(SortVersion left, SortVersion right)
		{
			return !(left == right);
		}

		// Token: 0x04001AEF RID: 6895
		private int m_NlsVersion;

		// Token: 0x04001AF0 RID: 6896
		private Guid m_SortId;
	}
}
