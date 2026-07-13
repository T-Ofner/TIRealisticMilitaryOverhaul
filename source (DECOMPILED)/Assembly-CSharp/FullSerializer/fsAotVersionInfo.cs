using System;
using FullSerializer.Internal;

namespace FullSerializer
{
	// Token: 0x02000451 RID: 1105
	public struct fsAotVersionInfo
	{
		// Token: 0x04001550 RID: 5456
		public bool IsConstructorPublic;

		// Token: 0x04001551 RID: 5457
		public fsAotVersionInfo.Member[] Members;

		// Token: 0x02000C41 RID: 3137
		public struct Member
		{
			// Token: 0x06006BBB RID: 27579 RVA: 0x002FAB38 File Offset: 0x002F8D38
			public Member(fsMetaProperty property)
			{
				this.MemberName = property.MemberName;
				this.JsonName = property.JsonName;
				this.StorageType = property.StorageType.CSharpName(true);
				this.OverrideConverterType = null;
				if (property.OverrideConverterType != null)
				{
					this.OverrideConverterType = property.OverrideConverterType.CSharpName();
				}
			}

			// Token: 0x06006BBC RID: 27580 RVA: 0x002FAB95 File Offset: 0x002F8D95
			public override bool Equals(object obj)
			{
				return obj is fsAotVersionInfo.Member && this == (fsAotVersionInfo.Member)obj;
			}

			// Token: 0x06006BBD RID: 27581 RVA: 0x002FABB4 File Offset: 0x002F8DB4
			public override int GetHashCode()
			{
				return this.MemberName.GetHashCode() + 17 * this.JsonName.GetHashCode() + 17 * this.StorageType.GetHashCode() + (string.IsNullOrEmpty(this.OverrideConverterType) ? 0 : (17 * this.OverrideConverterType.GetHashCode()));
			}

			// Token: 0x06006BBE RID: 27582 RVA: 0x002FAC0C File Offset: 0x002F8E0C
			public static bool operator ==(fsAotVersionInfo.Member a, fsAotVersionInfo.Member b)
			{
				return a.MemberName == b.MemberName && a.JsonName == b.JsonName && a.StorageType == b.StorageType && a.OverrideConverterType == b.OverrideConverterType;
			}

			// Token: 0x06006BBF RID: 27583 RVA: 0x002FAC65 File Offset: 0x002F8E65
			public static bool operator !=(fsAotVersionInfo.Member a, fsAotVersionInfo.Member b)
			{
				return !(a == b);
			}

			// Token: 0x04004D5D RID: 19805
			public string MemberName;

			// Token: 0x04004D5E RID: 19806
			public string JsonName;

			// Token: 0x04004D5F RID: 19807
			public string StorageType;

			// Token: 0x04004D60 RID: 19808
			public string OverrideConverterType;
		}
	}
}
