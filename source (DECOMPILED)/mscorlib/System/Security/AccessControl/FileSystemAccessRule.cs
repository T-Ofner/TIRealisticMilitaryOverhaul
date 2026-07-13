using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005EB RID: 1515
	public sealed class FileSystemAccessRule : AccessRule
	{
		// Token: 0x0600426F RID: 17007 RVA: 0x000EB1EB File Offset: 0x000E93EB
		public FileSystemAccessRule(IdentityReference identity, FileSystemRights fileSystemRights, AccessControlType type)
			: this(identity, fileSystemRights, InheritanceFlags.None, PropagationFlags.None, type)
		{
		}

		// Token: 0x06004270 RID: 17008 RVA: 0x000EB1F8 File Offset: 0x000E93F8
		public FileSystemAccessRule(string identity, FileSystemRights fileSystemRights, AccessControlType type)
			: this(new NTAccount(identity), fileSystemRights, InheritanceFlags.None, PropagationFlags.None, type)
		{
		}

		// Token: 0x06004271 RID: 17009 RVA: 0x000EB20A File Offset: 0x000E940A
		public FileSystemAccessRule(IdentityReference identity, FileSystemRights fileSystemRights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
			: this(identity, fileSystemRights, false, inheritanceFlags, propagationFlags, type)
		{
		}

		// Token: 0x06004272 RID: 17010 RVA: 0x000E8F6C File Offset: 0x000E716C
		internal FileSystemAccessRule(IdentityReference identity, FileSystemRights fileSystemRights, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
			: base(identity, (int)fileSystemRights, isInherited, inheritanceFlags, propagationFlags, type)
		{
		}

		// Token: 0x06004273 RID: 17011 RVA: 0x000EB21A File Offset: 0x000E941A
		public FileSystemAccessRule(string identity, FileSystemRights fileSystemRights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
			: this(new NTAccount(identity), fileSystemRights, inheritanceFlags, propagationFlags, type)
		{
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06004274 RID: 17012 RVA: 0x000EA796 File Offset: 0x000E8996
		public FileSystemRights FileSystemRights
		{
			get
			{
				return (FileSystemRights)base.AccessMask;
			}
		}
	}
}
