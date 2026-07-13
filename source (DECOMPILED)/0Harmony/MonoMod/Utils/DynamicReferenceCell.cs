using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MonoMod.Utils
{
	// Token: 0x02000875 RID: 2165
	internal struct DynamicReferenceCell : IEquatable<DynamicReferenceCell>
	{
		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06002BDC RID: 11228 RVA: 0x00093FB5 File Offset: 0x000921B5
		// (set) Token: 0x06002BDD RID: 11229 RVA: 0x00093FBD File Offset: 0x000921BD
		public int Index { readonly get; internal set; }

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06002BDE RID: 11230 RVA: 0x00093FC6 File Offset: 0x000921C6
		// (set) Token: 0x06002BDF RID: 11231 RVA: 0x00093FCE File Offset: 0x000921CE
		public int Hash { readonly get; internal set; }

		// Token: 0x06002BE0 RID: 11232 RVA: 0x00093FD7 File Offset: 0x000921D7
		public DynamicReferenceCell(int idx, int hash)
		{
			this.Index = idx;
			this.Hash = hash;
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x00093FE8 File Offset: 0x000921E8
		[CompilerGenerated]
		public override readonly string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DynamicReferenceCell");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x00094034 File Offset: 0x00092234
		[CompilerGenerated]
		private readonly bool PrintMembers(StringBuilder builder)
		{
			builder.Append("Index = ");
			builder.Append(this.Index.ToString());
			builder.Append(", Hash = ");
			builder.Append(this.Hash.ToString());
			return true;
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x00094090 File Offset: 0x00092290
		[CompilerGenerated]
		public static bool operator !=(DynamicReferenceCell left, DynamicReferenceCell right)
		{
			return !(left == right);
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x0009409C File Offset: 0x0009229C
		[CompilerGenerated]
		public static bool operator ==(DynamicReferenceCell left, DynamicReferenceCell right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x000940A6 File Offset: 0x000922A6
		[CompilerGenerated]
		public override readonly int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(this.<Index>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<Hash>k__BackingField);
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x000940CF File Offset: 0x000922CF
		[CompilerGenerated]
		public override readonly bool Equals(object obj)
		{
			return obj is DynamicReferenceCell && this.Equals((DynamicReferenceCell)obj);
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x000940E7 File Offset: 0x000922E7
		[CompilerGenerated]
		public readonly bool Equals(DynamicReferenceCell other)
		{
			return EqualityComparer<int>.Default.Equals(this.<Index>k__BackingField, other.<Index>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<Hash>k__BackingField, other.<Hash>k__BackingField);
		}
	}
}
