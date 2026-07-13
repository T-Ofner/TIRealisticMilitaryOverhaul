using System;

namespace System
{
	// Token: 0x02000243 RID: 579
	internal class TypeIdentifiers
	{
		// Token: 0x06001B3F RID: 6975 RVA: 0x0006731B File Offset: 0x0006551B
		internal static TypeIdentifier FromDisplay(string displayName)
		{
			return new TypeIdentifiers.Display(displayName);
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x00067323 File Offset: 0x00065523
		internal static TypeIdentifier FromInternal(string internalName)
		{
			return new TypeIdentifiers.Internal(internalName);
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x0006732B File Offset: 0x0006552B
		internal static TypeIdentifier FromInternal(string internalNameSpace, TypeIdentifier typeName)
		{
			return new TypeIdentifiers.Internal(internalNameSpace, typeName);
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x00067334 File Offset: 0x00065534
		internal static TypeIdentifier WithoutEscape(string simpleName)
		{
			return new TypeIdentifiers.NoEscape(simpleName);
		}

		// Token: 0x02000244 RID: 580
		private class Display : TypeNames.ATypeName, TypeIdentifier, TypeName, IEquatable<TypeName>
		{
			// Token: 0x06001B44 RID: 6980 RVA: 0x0006733C File Offset: 0x0006553C
			internal Display(string displayName)
			{
				this.displayName = displayName;
				this.internal_name = null;
			}

			// Token: 0x170003AD RID: 941
			// (get) Token: 0x06001B45 RID: 6981 RVA: 0x00067352 File Offset: 0x00065552
			public override string DisplayName
			{
				get
				{
					return this.displayName;
				}
			}

			// Token: 0x170003AE RID: 942
			// (get) Token: 0x06001B46 RID: 6982 RVA: 0x0006735A File Offset: 0x0006555A
			public string InternalName
			{
				get
				{
					if (this.internal_name == null)
					{
						this.internal_name = this.GetInternalName();
					}
					return this.internal_name;
				}
			}

			// Token: 0x06001B47 RID: 6983 RVA: 0x00067376 File Offset: 0x00065576
			private string GetInternalName()
			{
				return TypeSpec.UnescapeInternalName(this.displayName);
			}

			// Token: 0x06001B48 RID: 6984 RVA: 0x00067383 File Offset: 0x00065583
			public override TypeName NestedName(TypeIdentifier innerName)
			{
				return TypeNames.FromDisplay(this.DisplayName + "+" + innerName.DisplayName);
			}

			// Token: 0x04000F56 RID: 3926
			private string displayName;

			// Token: 0x04000F57 RID: 3927
			private string internal_name;
		}

		// Token: 0x02000245 RID: 581
		private class Internal : TypeNames.ATypeName, TypeIdentifier, TypeName, IEquatable<TypeName>
		{
			// Token: 0x06001B49 RID: 6985 RVA: 0x000673A0 File Offset: 0x000655A0
			internal Internal(string internalName)
			{
				this.internalName = internalName;
				this.display_name = null;
			}

			// Token: 0x06001B4A RID: 6986 RVA: 0x000673B6 File Offset: 0x000655B6
			internal Internal(string nameSpaceInternal, TypeIdentifier typeName)
			{
				this.internalName = nameSpaceInternal + "." + typeName.InternalName;
				this.display_name = null;
			}

			// Token: 0x170003AF RID: 943
			// (get) Token: 0x06001B4B RID: 6987 RVA: 0x000673DC File Offset: 0x000655DC
			public override string DisplayName
			{
				get
				{
					if (this.display_name == null)
					{
						this.display_name = this.GetDisplayName();
					}
					return this.display_name;
				}
			}

			// Token: 0x170003B0 RID: 944
			// (get) Token: 0x06001B4C RID: 6988 RVA: 0x000673F8 File Offset: 0x000655F8
			public string InternalName
			{
				get
				{
					return this.internalName;
				}
			}

			// Token: 0x06001B4D RID: 6989 RVA: 0x00067400 File Offset: 0x00065600
			private string GetDisplayName()
			{
				return TypeSpec.EscapeDisplayName(this.internalName);
			}

			// Token: 0x06001B4E RID: 6990 RVA: 0x00067383 File Offset: 0x00065583
			public override TypeName NestedName(TypeIdentifier innerName)
			{
				return TypeNames.FromDisplay(this.DisplayName + "+" + innerName.DisplayName);
			}

			// Token: 0x04000F58 RID: 3928
			private string internalName;

			// Token: 0x04000F59 RID: 3929
			private string display_name;
		}

		// Token: 0x02000246 RID: 582
		private class NoEscape : TypeNames.ATypeName, TypeIdentifier, TypeName, IEquatable<TypeName>
		{
			// Token: 0x06001B4F RID: 6991 RVA: 0x0006740D File Offset: 0x0006560D
			internal NoEscape(string simpleName)
			{
				this.simpleName = simpleName;
			}

			// Token: 0x170003B1 RID: 945
			// (get) Token: 0x06001B50 RID: 6992 RVA: 0x0006741C File Offset: 0x0006561C
			public override string DisplayName
			{
				get
				{
					return this.simpleName;
				}
			}

			// Token: 0x170003B2 RID: 946
			// (get) Token: 0x06001B51 RID: 6993 RVA: 0x0006741C File Offset: 0x0006561C
			public string InternalName
			{
				get
				{
					return this.simpleName;
				}
			}

			// Token: 0x06001B52 RID: 6994 RVA: 0x00067383 File Offset: 0x00065583
			public override TypeName NestedName(TypeIdentifier innerName)
			{
				return TypeNames.FromDisplay(this.DisplayName + "+" + innerName.DisplayName);
			}

			// Token: 0x04000F5A RID: 3930
			private string simpleName;
		}
	}
}
