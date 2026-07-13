using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security
{
	// Token: 0x02000544 RID: 1348
	[ComVisible(true)]
	[Serializable]
	public sealed class NamedPermissionSet : PermissionSet
	{
		// Token: 0x06003C8E RID: 15502 RVA: 0x000D9BC6 File Offset: 0x000D7DC6
		internal NamedPermissionSet()
		{
		}

		// Token: 0x06003C8F RID: 15503 RVA: 0x000D9BCE File Offset: 0x000D7DCE
		public NamedPermissionSet(string name, PermissionSet permSet)
			: base(permSet)
		{
			this.Name = name;
		}

		// Token: 0x06003C90 RID: 15504 RVA: 0x000D9BDE File Offset: 0x000D7DDE
		public NamedPermissionSet(string name, PermissionState state)
			: base(state)
		{
			this.Name = name;
		}

		// Token: 0x06003C91 RID: 15505 RVA: 0x000D9BEE File Offset: 0x000D7DEE
		public NamedPermissionSet(NamedPermissionSet permSet)
			: base(permSet)
		{
			this.name = permSet.name;
			this.description = permSet.description;
		}

		// Token: 0x06003C92 RID: 15506 RVA: 0x000D9C0F File Offset: 0x000D7E0F
		public NamedPermissionSet(string name)
			: this(name, PermissionState.Unrestricted)
		{
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06003C93 RID: 15507 RVA: 0x000D9C19 File Offset: 0x000D7E19
		// (set) Token: 0x06003C94 RID: 15508 RVA: 0x000D9C21 File Offset: 0x000D7E21
		public string Description
		{
			get
			{
				return this.description;
			}
			set
			{
				this.description = value;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06003C95 RID: 15509 RVA: 0x000D9C2A File Offset: 0x000D7E2A
		// (set) Token: 0x06003C96 RID: 15510 RVA: 0x000D9C32 File Offset: 0x000D7E32
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				if (value == null || value == string.Empty)
				{
					throw new ArgumentException(Locale.GetText("invalid name"));
				}
				this.name = value;
			}
		}

		// Token: 0x06003C97 RID: 15511 RVA: 0x000D9C5B File Offset: 0x000D7E5B
		public override PermissionSet Copy()
		{
			return new NamedPermissionSet(this);
		}

		// Token: 0x06003C98 RID: 15512 RVA: 0x000D9C63 File Offset: 0x000D7E63
		public NamedPermissionSet Copy(string name)
		{
			return new NamedPermissionSet(this)
			{
				Name = name
			};
		}

		// Token: 0x06003C99 RID: 15513 RVA: 0x000D9C72 File Offset: 0x000D7E72
		public override void FromXml(SecurityElement et)
		{
			base.FromXml(et);
			this.name = et.Attribute("Name");
			this.description = et.Attribute("Description");
			if (this.description == null)
			{
				this.description = string.Empty;
			}
		}

		// Token: 0x06003C9A RID: 15514 RVA: 0x000D9CB0 File Offset: 0x000D7EB0
		public override SecurityElement ToXml()
		{
			SecurityElement securityElement = base.ToXml();
			if (this.name != null)
			{
				securityElement.AddAttribute("Name", this.name);
			}
			if (this.description != null)
			{
				securityElement.AddAttribute("Description", this.description);
			}
			return securityElement;
		}

		// Token: 0x06003C9B RID: 15515 RVA: 0x000D9CF8 File Offset: 0x000D7EF8
		[ComVisible(false)]
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			NamedPermissionSet namedPermissionSet = obj as NamedPermissionSet;
			return namedPermissionSet != null && this.name == namedPermissionSet.Name && base.Equals(obj);
		}

		// Token: 0x06003C9C RID: 15516 RVA: 0x000D9D34 File Offset: 0x000D7F34
		[ComVisible(false)]
		public override int GetHashCode()
		{
			int num = base.GetHashCode();
			if (this.name != null)
			{
				num ^= this.name.GetHashCode();
			}
			return num;
		}

		// Token: 0x04001F4D RID: 8013
		private string name;

		// Token: 0x04001F4E RID: 8014
		private string description;
	}
}
