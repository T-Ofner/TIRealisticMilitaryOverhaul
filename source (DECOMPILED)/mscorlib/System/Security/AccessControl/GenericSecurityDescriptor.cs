using System;
using System.Globalization;
using System.Security.Principal;
using System.Text;

namespace System.Security.AccessControl
{
	// Token: 0x020005F1 RID: 1521
	public abstract class GenericSecurityDescriptor
	{
		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x060042BE RID: 17086 RVA: 0x000EBCC8 File Offset: 0x000E9EC8
		public int BinaryLength
		{
			get
			{
				int num = 20;
				if (this.Owner != null)
				{
					num += this.Owner.BinaryLength;
				}
				if (this.Group != null)
				{
					num += this.Group.BinaryLength;
				}
				if (this.DaclPresent && !this.DaclIsUnmodifiedAefa)
				{
					num += this.InternalDacl.BinaryLength;
				}
				if (this.SaclPresent)
				{
					num += this.InternalSacl.BinaryLength;
				}
				return num;
			}
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x060042BF RID: 17087
		public abstract ControlFlags ControlFlags { get; }

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x060042C0 RID: 17088
		// (set) Token: 0x060042C1 RID: 17089
		public abstract SecurityIdentifier Group { get; set; }

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x060042C2 RID: 17090
		// (set) Token: 0x060042C3 RID: 17091
		public abstract SecurityIdentifier Owner { get; set; }

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x060042C4 RID: 17092 RVA: 0x00003B29 File Offset: 0x00001D29
		public static byte Revision
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x060042C5 RID: 17093 RVA: 0x0000A42E File Offset: 0x0000862E
		internal virtual GenericAcl InternalDacl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x060042C6 RID: 17094 RVA: 0x0000A42E File Offset: 0x0000862E
		internal virtual GenericAcl InternalSacl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x060042C7 RID: 17095 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal virtual byte InternalReservedField
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060042C8 RID: 17096 RVA: 0x000EBD48 File Offset: 0x000E9F48
		public void GetBinaryForm(byte[] binaryForm, int offset)
		{
			if (binaryForm == null)
			{
				throw new ArgumentNullException("binaryForm");
			}
			int binaryLength = this.BinaryLength;
			if (offset < 0 || offset > binaryForm.Length - binaryLength)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			ControlFlags controlFlags = this.ControlFlags;
			if (this.DaclIsUnmodifiedAefa)
			{
				controlFlags &= ~ControlFlags.DiscretionaryAclPresent;
			}
			binaryForm[offset] = GenericSecurityDescriptor.Revision;
			binaryForm[offset + 1] = this.InternalReservedField;
			this.WriteUShort((ushort)controlFlags, binaryForm, offset + 2);
			int num = 20;
			if (this.Owner != null)
			{
				this.WriteInt(num, binaryForm, offset + 4);
				this.Owner.GetBinaryForm(binaryForm, offset + num);
				num += this.Owner.BinaryLength;
			}
			else
			{
				this.WriteInt(0, binaryForm, offset + 4);
			}
			if (this.Group != null)
			{
				this.WriteInt(num, binaryForm, offset + 8);
				this.Group.GetBinaryForm(binaryForm, offset + num);
				num += this.Group.BinaryLength;
			}
			else
			{
				this.WriteInt(0, binaryForm, offset + 8);
			}
			GenericAcl internalSacl = this.InternalSacl;
			if (this.SaclPresent)
			{
				this.WriteInt(num, binaryForm, offset + 12);
				internalSacl.GetBinaryForm(binaryForm, offset + num);
				num += this.InternalSacl.BinaryLength;
			}
			else
			{
				this.WriteInt(0, binaryForm, offset + 12);
			}
			GenericAcl internalDacl = this.InternalDacl;
			if (this.DaclPresent && !this.DaclIsUnmodifiedAefa)
			{
				this.WriteInt(num, binaryForm, offset + 16);
				internalDacl.GetBinaryForm(binaryForm, offset + num);
				num += this.InternalDacl.BinaryLength;
				return;
			}
			this.WriteInt(0, binaryForm, offset + 16);
		}

		// Token: 0x060042C9 RID: 17097 RVA: 0x000EBEC8 File Offset: 0x000EA0C8
		public string GetSddlForm(AccessControlSections includeSections)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if ((includeSections & AccessControlSections.Owner) != AccessControlSections.None && this.Owner != null)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "O:{0}", this.Owner.GetSddlForm());
			}
			if ((includeSections & AccessControlSections.Group) != AccessControlSections.None && this.Group != null)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "G:{0}", this.Group.GetSddlForm());
			}
			if ((includeSections & AccessControlSections.Access) != AccessControlSections.None && this.DaclPresent && !this.DaclIsUnmodifiedAefa)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "D:{0}", this.InternalDacl.GetSddlForm(this.ControlFlags, true));
			}
			if ((includeSections & AccessControlSections.Audit) != AccessControlSections.None && this.SaclPresent)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "S:{0}", this.InternalSacl.GetSddlForm(this.ControlFlags, false));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060042CA RID: 17098 RVA: 0x00003B29 File Offset: 0x00001D29
		public static bool IsSddlConversionSupported()
		{
			return true;
		}

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x060042CB RID: 17099 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal virtual bool DaclIsUnmodifiedAefa
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x060042CC RID: 17100 RVA: 0x000EBFA7 File Offset: 0x000EA1A7
		private bool DaclPresent
		{
			get
			{
				return this.InternalDacl != null && (this.ControlFlags & ControlFlags.DiscretionaryAclPresent) > ControlFlags.None;
			}
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x060042CD RID: 17101 RVA: 0x000EBFBE File Offset: 0x000EA1BE
		private bool SaclPresent
		{
			get
			{
				return this.InternalSacl != null && (this.ControlFlags & ControlFlags.SystemAclPresent) > ControlFlags.None;
			}
		}

		// Token: 0x060042CE RID: 17102 RVA: 0x000EBFD6 File Offset: 0x000EA1D6
		private void WriteUShort(ushort val, byte[] buffer, int offset)
		{
			buffer[offset] = (byte)val;
			buffer[offset + 1] = (byte)(val >> 8);
		}

		// Token: 0x060042CF RID: 17103 RVA: 0x000EBFE6 File Offset: 0x000EA1E6
		private void WriteInt(int val, byte[] buffer, int offset)
		{
			buffer[offset] = (byte)val;
			buffer[offset + 1] = (byte)(val >> 8);
			buffer[offset + 2] = (byte)(val >> 16);
			buffer[offset + 3] = (byte)(val >> 24);
		}
	}
}
