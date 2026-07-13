using System;

namespace FullSerializer.Internal
{
	// Token: 0x0200047E RID: 1150
	public struct fsVersionedType
	{
		// Token: 0x06001898 RID: 6296 RVA: 0x0007F3CE File Offset: 0x0007D5CE
		public object Migrate(object ancestorInstance)
		{
			return Activator.CreateInstance(this.ModelType, new object[] { ancestorInstance });
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x0007F3E8 File Offset: 0x0007D5E8
		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "fsVersionedType [ModelType=";
			int num = 1;
			Type modelType = this.ModelType;
			array[num] = ((modelType != null) ? modelType.ToString() : null);
			array[2] = ", VersionString=";
			array[3] = this.VersionString;
			array[4] = ", Ancestors.Length=";
			array[5] = this.Ancestors.Length.ToString();
			array[6] = "]";
			return string.Concat(array);
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x0007F451 File Offset: 0x0007D651
		public static bool operator ==(fsVersionedType a, fsVersionedType b)
		{
			return a.ModelType == b.ModelType;
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x0007F464 File Offset: 0x0007D664
		public static bool operator !=(fsVersionedType a, fsVersionedType b)
		{
			return a.ModelType != b.ModelType;
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x0007F477 File Offset: 0x0007D677
		public override bool Equals(object obj)
		{
			return obj is fsVersionedType && this.ModelType == ((fsVersionedType)obj).ModelType;
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x0007F499 File Offset: 0x0007D699
		public override int GetHashCode()
		{
			return this.ModelType.GetHashCode();
		}

		// Token: 0x040015AE RID: 5550
		public fsVersionedType[] Ancestors;

		// Token: 0x040015AF RID: 5551
		public string VersionString;

		// Token: 0x040015B0 RID: 5552
		public Type ModelType;
	}
}
