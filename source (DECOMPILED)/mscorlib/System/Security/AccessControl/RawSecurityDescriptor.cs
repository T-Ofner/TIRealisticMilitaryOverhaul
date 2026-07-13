using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x0200060A RID: 1546
	public sealed class RawSecurityDescriptor : GenericSecurityDescriptor
	{
		// Token: 0x060043B0 RID: 17328 RVA: 0x000EDD09 File Offset: 0x000EBF09
		public RawSecurityDescriptor(string sddlForm)
		{
			if (sddlForm == null)
			{
				throw new ArgumentNullException("sddlForm");
			}
			this.ParseSddl(sddlForm.Replace(" ", ""));
			this.control_flags |= ControlFlags.SelfRelative;
		}

		// Token: 0x060043B1 RID: 17329 RVA: 0x000EDD48 File Offset: 0x000EBF48
		public RawSecurityDescriptor(byte[] binaryForm, int offset)
		{
			if (binaryForm == null)
			{
				throw new ArgumentNullException("binaryForm");
			}
			if (offset < 0 || offset > binaryForm.Length - 20)
			{
				throw new ArgumentOutOfRangeException("offset", offset, "Offset out of range");
			}
			if (binaryForm[offset] != 1)
			{
				throw new ArgumentException("Unrecognized Security Descriptor revision.", "binaryForm");
			}
			this.resourcemgr_control = binaryForm[offset + 1];
			this.control_flags = (ControlFlags)this.ReadUShort(binaryForm, offset + 2);
			int num = this.ReadInt(binaryForm, offset + 4);
			int num2 = this.ReadInt(binaryForm, offset + 8);
			int num3 = this.ReadInt(binaryForm, offset + 12);
			int num4 = this.ReadInt(binaryForm, offset + 16);
			if (num != 0)
			{
				this.owner_sid = new SecurityIdentifier(binaryForm, num);
			}
			if (num2 != 0)
			{
				this.group_sid = new SecurityIdentifier(binaryForm, num2);
			}
			if (num3 != 0)
			{
				this.system_acl = new RawAcl(binaryForm, num3);
			}
			if (num4 != 0)
			{
				this.discretionary_acl = new RawAcl(binaryForm, num4);
			}
		}

		// Token: 0x060043B2 RID: 17330 RVA: 0x000EDE2B File Offset: 0x000EC02B
		public RawSecurityDescriptor(ControlFlags flags, SecurityIdentifier owner, SecurityIdentifier group, RawAcl systemAcl, RawAcl discretionaryAcl)
		{
			this.control_flags = flags;
			this.owner_sid = owner;
			this.group_sid = group;
			this.system_acl = systemAcl;
			this.discretionary_acl = discretionaryAcl;
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x060043B3 RID: 17331 RVA: 0x000EDE58 File Offset: 0x000EC058
		public override ControlFlags ControlFlags
		{
			get
			{
				return this.control_flags;
			}
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x060043B4 RID: 17332 RVA: 0x000EDE60 File Offset: 0x000EC060
		// (set) Token: 0x060043B5 RID: 17333 RVA: 0x000EDE68 File Offset: 0x000EC068
		public RawAcl DiscretionaryAcl
		{
			get
			{
				return this.discretionary_acl;
			}
			set
			{
				this.discretionary_acl = value;
			}
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060043B6 RID: 17334 RVA: 0x000EDE71 File Offset: 0x000EC071
		// (set) Token: 0x060043B7 RID: 17335 RVA: 0x000EDE79 File Offset: 0x000EC079
		public override SecurityIdentifier Group
		{
			get
			{
				return this.group_sid;
			}
			set
			{
				this.group_sid = value;
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060043B8 RID: 17336 RVA: 0x000EDE82 File Offset: 0x000EC082
		// (set) Token: 0x060043B9 RID: 17337 RVA: 0x000EDE8A File Offset: 0x000EC08A
		public override SecurityIdentifier Owner
		{
			get
			{
				return this.owner_sid;
			}
			set
			{
				this.owner_sid = value;
			}
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060043BA RID: 17338 RVA: 0x000EDE93 File Offset: 0x000EC093
		// (set) Token: 0x060043BB RID: 17339 RVA: 0x000EDE9B File Offset: 0x000EC09B
		public byte ResourceManagerControl
		{
			get
			{
				return this.resourcemgr_control;
			}
			set
			{
				this.resourcemgr_control = value;
			}
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x060043BC RID: 17340 RVA: 0x000EDEA4 File Offset: 0x000EC0A4
		// (set) Token: 0x060043BD RID: 17341 RVA: 0x000EDEAC File Offset: 0x000EC0AC
		public RawAcl SystemAcl
		{
			get
			{
				return this.system_acl;
			}
			set
			{
				this.system_acl = value;
			}
		}

		// Token: 0x060043BE RID: 17342 RVA: 0x000EDEB5 File Offset: 0x000EC0B5
		public void SetFlags(ControlFlags flags)
		{
			this.control_flags = flags | ControlFlags.SelfRelative;
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x060043BF RID: 17343 RVA: 0x000EDEC4 File Offset: 0x000EC0C4
		internal override GenericAcl InternalDacl
		{
			get
			{
				return this.DiscretionaryAcl;
			}
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x060043C0 RID: 17344 RVA: 0x000EDECC File Offset: 0x000EC0CC
		internal override GenericAcl InternalSacl
		{
			get
			{
				return this.SystemAcl;
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x060043C1 RID: 17345 RVA: 0x000EDED4 File Offset: 0x000EC0D4
		internal override byte InternalReservedField
		{
			get
			{
				return this.ResourceManagerControl;
			}
		}

		// Token: 0x060043C2 RID: 17346 RVA: 0x000EDEDC File Offset: 0x000EC0DC
		private void ParseSddl(string sddlForm)
		{
			ControlFlags controlFlags = ControlFlags.None;
			int i = 0;
			while (i < sddlForm.Length - 2)
			{
				string text = sddlForm.Substring(i, 2);
				if (!(text == "O:"))
				{
					if (!(text == "G:"))
					{
						if (!(text == "D:"))
						{
							if (!(text == "S:"))
							{
								throw new ArgumentException("Invalid SDDL.", "sddlForm");
							}
							i += 2;
							this.SystemAcl = RawAcl.ParseSddlForm(sddlForm, false, ref controlFlags, ref i);
							controlFlags |= ControlFlags.SystemAclPresent;
						}
						else
						{
							i += 2;
							this.DiscretionaryAcl = RawAcl.ParseSddlForm(sddlForm, true, ref controlFlags, ref i);
							controlFlags |= ControlFlags.DiscretionaryAclPresent;
						}
					}
					else
					{
						i += 2;
						this.Group = SecurityIdentifier.ParseSddlForm(sddlForm, ref i);
					}
				}
				else
				{
					i += 2;
					this.Owner = SecurityIdentifier.ParseSddlForm(sddlForm, ref i);
				}
			}
			if (i != sddlForm.Length)
			{
				throw new ArgumentException("Invalid SDDL.", "sddlForm");
			}
			this.SetFlags(controlFlags);
		}

		// Token: 0x060043C3 RID: 17347 RVA: 0x000EDCFB File Offset: 0x000EBEFB
		private ushort ReadUShort(byte[] buffer, int offset)
		{
			return (ushort)((int)buffer[offset] | ((int)buffer[offset + 1] << 8));
		}

		// Token: 0x060043C4 RID: 17348 RVA: 0x000EDFCE File Offset: 0x000EC1CE
		private int ReadInt(byte[] buffer, int offset)
		{
			return (int)buffer[offset] | ((int)buffer[offset + 1] << 8) | ((int)buffer[offset + 2] << 16) | ((int)buffer[offset + 3] << 24);
		}

		// Token: 0x040021EE RID: 8686
		private ControlFlags control_flags;

		// Token: 0x040021EF RID: 8687
		private SecurityIdentifier owner_sid;

		// Token: 0x040021F0 RID: 8688
		private SecurityIdentifier group_sid;

		// Token: 0x040021F1 RID: 8689
		private RawAcl system_acl;

		// Token: 0x040021F2 RID: 8690
		private RawAcl discretionary_acl;

		// Token: 0x040021F3 RID: 8691
		private byte resourcemgr_control;
	}
}
