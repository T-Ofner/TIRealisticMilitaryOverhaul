using System;

namespace System
{
	// Token: 0x02000240 RID: 576
	internal class TypeNames
	{
		// Token: 0x06001B34 RID: 6964 RVA: 0x000672AC File Offset: 0x000654AC
		internal static TypeName FromDisplay(string displayName)
		{
			return new TypeNames.Display(displayName);
		}

		// Token: 0x02000241 RID: 577
		internal abstract class ATypeName : TypeName, IEquatable<TypeName>
		{
			// Token: 0x170003AB RID: 939
			// (get) Token: 0x06001B36 RID: 6966
			public abstract string DisplayName { get; }

			// Token: 0x06001B37 RID: 6967
			public abstract TypeName NestedName(TypeIdentifier innerName);

			// Token: 0x06001B38 RID: 6968 RVA: 0x000672B4 File Offset: 0x000654B4
			public bool Equals(TypeName other)
			{
				return other != null && this.DisplayName == other.DisplayName;
			}

			// Token: 0x06001B39 RID: 6969 RVA: 0x000672CC File Offset: 0x000654CC
			public override int GetHashCode()
			{
				return this.DisplayName.GetHashCode();
			}

			// Token: 0x06001B3A RID: 6970 RVA: 0x000672D9 File Offset: 0x000654D9
			public override bool Equals(object other)
			{
				return this.Equals(other as TypeName);
			}
		}

		// Token: 0x02000242 RID: 578
		private class Display : TypeNames.ATypeName
		{
			// Token: 0x06001B3C RID: 6972 RVA: 0x000672E7 File Offset: 0x000654E7
			internal Display(string displayName)
			{
				this.displayName = displayName;
			}

			// Token: 0x170003AC RID: 940
			// (get) Token: 0x06001B3D RID: 6973 RVA: 0x000672F6 File Offset: 0x000654F6
			public override string DisplayName
			{
				get
				{
					return this.displayName;
				}
			}

			// Token: 0x06001B3E RID: 6974 RVA: 0x000672FE File Offset: 0x000654FE
			public override TypeName NestedName(TypeIdentifier innerName)
			{
				return new TypeNames.Display(this.DisplayName + "+" + innerName.DisplayName);
			}

			// Token: 0x04000F55 RID: 3925
			private string displayName;
		}
	}
}
