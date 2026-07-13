using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001C7 RID: 455
	[UsedByNativeCode]
	public struct PropertyName : IEquatable<PropertyName>
	{
		// Token: 0x0600145A RID: 5210 RVA: 0x000210DE File Offset: 0x0001F2DE
		public PropertyName(string name)
		{
			this = new PropertyName(PropertyNameUtils.PropertyNameFromString(name));
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x000210EE File Offset: 0x0001F2EE
		public PropertyName(PropertyName other)
		{
			this.id = other.id;
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x000210FD File Offset: 0x0001F2FD
		public PropertyName(int id)
		{
			this.id = id;
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x00021108 File Offset: 0x0001F308
		public static bool IsNullOrEmpty(PropertyName prop)
		{
			return prop.id == 0;
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x00021124 File Offset: 0x0001F324
		public static bool operator ==(PropertyName lhs, PropertyName rhs)
		{
			return lhs.id == rhs.id;
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x00021144 File Offset: 0x0001F344
		public static bool operator !=(PropertyName lhs, PropertyName rhs)
		{
			return lhs.id != rhs.id;
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x00021168 File Offset: 0x0001F368
		public override int GetHashCode()
		{
			return this.id;
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x00021180 File Offset: 0x0001F380
		public override bool Equals(object other)
		{
			return other is PropertyName && this.Equals((PropertyName)other);
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x000211AC File Offset: 0x0001F3AC
		public bool Equals(PropertyName other)
		{
			return this == other;
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x000211CC File Offset: 0x0001F3CC
		public static implicit operator PropertyName(string name)
		{
			return new PropertyName(name);
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x000211E4 File Offset: 0x0001F3E4
		public static implicit operator PropertyName(int id)
		{
			return new PropertyName(id);
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x000211FC File Offset: 0x0001F3FC
		public override string ToString()
		{
			return string.Format("Unknown:{0}", this.id);
		}

		// Token: 0x04000736 RID: 1846
		internal int id;
	}
}
