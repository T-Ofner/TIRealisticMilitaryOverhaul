using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x02000386 RID: 902
	[UsedByNativeCode]
	public struct VertexAttributeDescriptor : IEquatable<VertexAttributeDescriptor>
	{
		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06001D44 RID: 7492 RVA: 0x0002F854 File Offset: 0x0002DA54
		// (set) Token: 0x06001D45 RID: 7493 RVA: 0x0002F85C File Offset: 0x0002DA5C
		public VertexAttribute attribute { readonly get; set; }

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06001D46 RID: 7494 RVA: 0x0002F865 File Offset: 0x0002DA65
		// (set) Token: 0x06001D47 RID: 7495 RVA: 0x0002F86D File Offset: 0x0002DA6D
		public VertexAttributeFormat format { readonly get; set; }

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x0002F876 File Offset: 0x0002DA76
		// (set) Token: 0x06001D49 RID: 7497 RVA: 0x0002F87E File Offset: 0x0002DA7E
		public int dimension { readonly get; set; }

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06001D4A RID: 7498 RVA: 0x0002F887 File Offset: 0x0002DA87
		// (set) Token: 0x06001D4B RID: 7499 RVA: 0x0002F88F File Offset: 0x0002DA8F
		public int stream { readonly get; set; }

		// Token: 0x06001D4C RID: 7500 RVA: 0x0002F898 File Offset: 0x0002DA98
		public VertexAttributeDescriptor(VertexAttribute attribute = VertexAttribute.Position, VertexAttributeFormat format = VertexAttributeFormat.Float32, int dimension = 3, int stream = 0)
		{
			this.attribute = attribute;
			this.format = format;
			this.dimension = dimension;
			this.stream = stream;
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x0002F8BC File Offset: 0x0002DABC
		public override string ToString()
		{
			return string.Format("(attr={0} fmt={1} dim={2} stream={3})", new object[] { this.attribute, this.format, this.dimension, this.stream });
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x0002F918 File Offset: 0x0002DB18
		public override int GetHashCode()
		{
			int num = 17;
			num = (int)(num * 23 + this.attribute);
			num = (int)(num * 23 + this.format);
			num = num * 23 + this.dimension;
			return num * 23 + this.stream;
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x0002F960 File Offset: 0x0002DB60
		public override bool Equals(object other)
		{
			bool flag = !(other is VertexAttributeDescriptor);
			return !flag && this.Equals((VertexAttributeDescriptor)other);
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x0002F994 File Offset: 0x0002DB94
		public bool Equals(VertexAttributeDescriptor other)
		{
			return this.attribute == other.attribute && this.format == other.format && this.dimension == other.dimension && this.stream == other.stream;
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x0002F9E8 File Offset: 0x0002DBE8
		public static bool operator ==(VertexAttributeDescriptor lhs, VertexAttributeDescriptor rhs)
		{
			return lhs.Equals(rhs);
		}

		// Token: 0x06001D52 RID: 7506 RVA: 0x0002FA04 File Offset: 0x0002DC04
		public static bool operator !=(VertexAttributeDescriptor lhs, VertexAttributeDescriptor rhs)
		{
			return !lhs.Equals(rhs);
		}
	}
}
