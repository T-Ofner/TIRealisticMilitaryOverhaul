using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020008FA RID: 2298
	public abstract class GenericAce
	{
		// Token: 0x06005333 RID: 21299 RVA: 0x0012CF04 File Offset: 0x0012BF04
		internal void MarshalHeader(byte[] binaryForm, int offset)
		{
			int binaryLength = this.BinaryLength;
			if (binaryForm == null)
			{
				throw new ArgumentNullException("binaryForm");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			if (binaryForm.Length - offset < this.BinaryLength)
			{
				throw new ArgumentOutOfRangeException("binaryForm", Environment.GetResourceString("ArgumentOutOfRange_ArrayTooSmall"));
			}
			if (binaryLength > 65535)
			{
				throw new SystemException();
			}
			binaryForm[offset] = (byte)this.AceType;
			binaryForm[offset + 1] = (byte)this.AceFlags;
			binaryForm[offset + 2] = (byte)binaryLength;
			binaryForm[offset + 3] = (byte)(binaryLength >> 8);
		}

		// Token: 0x06005334 RID: 21300 RVA: 0x0012CF93 File Offset: 0x0012BF93
		internal GenericAce(AceType type, AceFlags flags)
		{
			this._type = type;
			this._flags = flags;
		}

		// Token: 0x06005335 RID: 21301 RVA: 0x0012CFAC File Offset: 0x0012BFAC
		internal static AceFlags AceFlagsFromAuditFlags(AuditFlags auditFlags)
		{
			AceFlags aceFlags = AceFlags.None;
			if ((auditFlags & AuditFlags.Success) != AuditFlags.None)
			{
				aceFlags |= AceFlags.SuccessfulAccess;
			}
			if ((auditFlags & AuditFlags.Failure) != AuditFlags.None)
			{
				aceFlags |= AceFlags.FailedAccess;
			}
			if (aceFlags == AceFlags.None)
			{
				throw new ArgumentException(Environment.GetResourceString("Arg_EnumAtLeastOneFlag"), "auditFlags");
			}
			return aceFlags;
		}

		// Token: 0x06005336 RID: 21302 RVA: 0x0012CFF0 File Offset: 0x0012BFF0
		internal static AceFlags AceFlagsFromInheritanceFlags(InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags)
		{
			AceFlags aceFlags = AceFlags.None;
			if ((inheritanceFlags & InheritanceFlags.ContainerInherit) != InheritanceFlags.None)
			{
				aceFlags |= AceFlags.ContainerInherit;
			}
			if ((inheritanceFlags & InheritanceFlags.ObjectInherit) != InheritanceFlags.None)
			{
				aceFlags |= AceFlags.ObjectInherit;
			}
			if (aceFlags != AceFlags.None)
			{
				if ((propagationFlags & PropagationFlags.NoPropagateInherit) != PropagationFlags.None)
				{
					aceFlags |= AceFlags.NoPropagateInherit;
				}
				if ((propagationFlags & PropagationFlags.InheritOnly) != PropagationFlags.None)
				{
					aceFlags |= AceFlags.InheritOnly;
				}
			}
			return aceFlags;
		}

		// Token: 0x06005337 RID: 21303 RVA: 0x0012D02C File Offset: 0x0012C02C
		internal static void VerifyHeader(byte[] binaryForm, int offset)
		{
			if (binaryForm == null)
			{
				throw new ArgumentNullException("binaryForm");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			if (binaryForm.Length - offset < 4)
			{
				throw new ArgumentOutOfRangeException("binaryForm", Environment.GetResourceString("ArgumentOutOfRange_ArrayTooSmall"));
			}
			if (((int)binaryForm[offset + 3] << 8) + (int)binaryForm[offset + 2] > binaryForm.Length - offset)
			{
				throw new ArgumentOutOfRangeException("binaryForm", Environment.GetResourceString("ArgumentOutOfRange_ArrayTooSmall"));
			}
		}

		// Token: 0x06005338 RID: 21304 RVA: 0x0012D0A8 File Offset: 0x0012C0A8
		public static GenericAce CreateFromBinaryForm(byte[] binaryForm, int offset)
		{
			GenericAce.VerifyHeader(binaryForm, offset);
			AceType aceType = (AceType)binaryForm[offset];
			GenericAce genericAce;
			if (aceType == AceType.AccessAllowed || aceType == AceType.AccessDenied || aceType == AceType.SystemAudit || aceType == AceType.SystemAlarm || aceType == AceType.AccessAllowedCallback || aceType == AceType.AccessDeniedCallback || aceType == AceType.SystemAuditCallback || aceType == AceType.SystemAlarmCallback)
			{
				AceQualifier aceQualifier;
				int num;
				SecurityIdentifier securityIdentifier;
				bool flag;
				byte[] array;
				if (!CommonAce.ParseBinaryForm(binaryForm, offset, out aceQualifier, out num, out securityIdentifier, out flag, out array))
				{
					goto IL_01A8;
				}
				AceFlags aceFlags = (AceFlags)binaryForm[offset + 1];
				genericAce = new CommonAce(aceFlags, aceQualifier, num, securityIdentifier, flag, array);
			}
			else if (aceType == AceType.AccessAllowedObject || aceType == AceType.AccessDeniedObject || aceType == AceType.SystemAuditObject || aceType == AceType.SystemAlarmObject || aceType == AceType.AccessAllowedCallbackObject || aceType == AceType.AccessDeniedCallbackObject || aceType == AceType.SystemAuditCallbackObject || aceType == AceType.SystemAlarmCallbackObject)
			{
				AceQualifier aceQualifier2;
				int num2;
				SecurityIdentifier securityIdentifier2;
				ObjectAceFlags objectAceFlags;
				Guid guid;
				Guid guid2;
				bool flag2;
				byte[] array2;
				if (!ObjectAce.ParseBinaryForm(binaryForm, offset, out aceQualifier2, out num2, out securityIdentifier2, out objectAceFlags, out guid, out guid2, out flag2, out array2))
				{
					goto IL_01A8;
				}
				AceFlags aceFlags2 = (AceFlags)binaryForm[offset + 1];
				genericAce = new ObjectAce(aceFlags2, aceQualifier2, num2, securityIdentifier2, objectAceFlags, guid, guid2, flag2, array2);
			}
			else if (aceType == AceType.AccessAllowedCompound)
			{
				int num3;
				CompoundAceType compoundAceType;
				SecurityIdentifier securityIdentifier3;
				if (!CompoundAce.ParseBinaryForm(binaryForm, offset, out num3, out compoundAceType, out securityIdentifier3))
				{
					goto IL_01A8;
				}
				AceFlags aceFlags3 = (AceFlags)binaryForm[offset + 1];
				genericAce = new CompoundAce(aceFlags3, num3, compoundAceType, securityIdentifier3);
			}
			else
			{
				AceFlags aceFlags4 = (AceFlags)binaryForm[offset + 1];
				byte[] array3 = null;
				int num4 = (int)binaryForm[offset + 2] + ((int)binaryForm[offset + 3] << 8);
				if (num4 % 4 != 0)
				{
					goto IL_01A8;
				}
				int num5 = num4 - 4;
				if (num5 > 0)
				{
					array3 = new byte[num5];
					for (int i = 0; i < num5; i++)
					{
						array3[i] = binaryForm[offset + num4 - num5 + i];
					}
				}
				genericAce = new CustomAce(aceType, aceFlags4, array3);
			}
			if ((genericAce is ObjectAce || (int)binaryForm[offset + 2] + ((int)binaryForm[offset + 3] << 8) == genericAce.BinaryLength) && (!(genericAce is ObjectAce) || (int)binaryForm[offset + 2] + ((int)binaryForm[offset + 3] << 8) == genericAce.BinaryLength || (int)binaryForm[offset + 2] + ((int)binaryForm[offset + 3] << 8) - 32 == genericAce.BinaryLength))
			{
				return genericAce;
			}
			IL_01A8:
			throw new ArgumentException(Environment.GetResourceString("ArgumentException_InvalidAceBinaryForm"), "binaryForm");
		}

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06005339 RID: 21305 RVA: 0x0012D271 File Offset: 0x0012C271
		public AceType AceType
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x0600533A RID: 21306 RVA: 0x0012D279 File Offset: 0x0012C279
		// (set) Token: 0x0600533B RID: 21307 RVA: 0x0012D281 File Offset: 0x0012C281
		public AceFlags AceFlags
		{
			get
			{
				return this._flags;
			}
			set
			{
				this._flags = value;
			}
		}

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x0600533C RID: 21308 RVA: 0x0012D28A File Offset: 0x0012C28A
		public bool IsInherited
		{
			get
			{
				return (byte)(this.AceFlags & AceFlags.Inherited) != 0;
			}
		}

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x0600533D RID: 21309 RVA: 0x0012D29C File Offset: 0x0012C29C
		public InheritanceFlags InheritanceFlags
		{
			get
			{
				InheritanceFlags inheritanceFlags = InheritanceFlags.None;
				if ((byte)(this.AceFlags & AceFlags.ContainerInherit) != 0)
				{
					inheritanceFlags |= InheritanceFlags.ContainerInherit;
				}
				if ((byte)(this.AceFlags & AceFlags.ObjectInherit) != 0)
				{
					inheritanceFlags |= InheritanceFlags.ObjectInherit;
				}
				return inheritanceFlags;
			}
		}

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x0600533E RID: 21310 RVA: 0x0012D2CC File Offset: 0x0012C2CC
		public PropagationFlags PropagationFlags
		{
			get
			{
				PropagationFlags propagationFlags = PropagationFlags.None;
				if ((byte)(this.AceFlags & AceFlags.InheritOnly) != 0)
				{
					propagationFlags |= PropagationFlags.InheritOnly;
				}
				if ((byte)(this.AceFlags & AceFlags.NoPropagateInherit) != 0)
				{
					propagationFlags |= PropagationFlags.NoPropagateInherit;
				}
				return propagationFlags;
			}
		}

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x0600533F RID: 21311 RVA: 0x0012D2FC File Offset: 0x0012C2FC
		public AuditFlags AuditFlags
		{
			get
			{
				AuditFlags auditFlags = AuditFlags.None;
				if ((byte)(this.AceFlags & AceFlags.SuccessfulAccess) != 0)
				{
					auditFlags |= AuditFlags.Success;
				}
				if ((byte)(this.AceFlags & AceFlags.FailedAccess) != 0)
				{
					auditFlags |= AuditFlags.Failure;
				}
				return auditFlags;
			}
		}

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06005340 RID: 21312
		public abstract int BinaryLength { get; }

		// Token: 0x06005341 RID: 21313
		public abstract void GetBinaryForm(byte[] binaryForm, int offset);

		// Token: 0x06005342 RID: 21314 RVA: 0x0012D330 File Offset: 0x0012C330
		public GenericAce Copy()
		{
			byte[] array = new byte[this.BinaryLength];
			this.GetBinaryForm(array, 0);
			return GenericAce.CreateFromBinaryForm(array, 0);
		}

		// Token: 0x06005343 RID: 21315 RVA: 0x0012D358 File Offset: 0x0012C358
		public sealed override bool Equals(object o)
		{
			if (o == null)
			{
				return false;
			}
			GenericAce genericAce = o as GenericAce;
			if (genericAce == null)
			{
				return false;
			}
			if (this.AceType != genericAce.AceType || this.AceFlags != genericAce.AceFlags)
			{
				return false;
			}
			int binaryLength = this.BinaryLength;
			int binaryLength2 = genericAce.BinaryLength;
			if (binaryLength != binaryLength2)
			{
				return false;
			}
			byte[] array = new byte[binaryLength];
			byte[] array2 = new byte[binaryLength2];
			this.GetBinaryForm(array, 0);
			genericAce.GetBinaryForm(array2, 0);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != array2[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06005344 RID: 21316 RVA: 0x0012D3F0 File Offset: 0x0012C3F0
		public sealed override int GetHashCode()
		{
			int binaryLength = this.BinaryLength;
			byte[] array = new byte[binaryLength];
			this.GetBinaryForm(array, 0);
			int num = 0;
			for (int i = 0; i < binaryLength; i += 4)
			{
				int num2 = (int)array[i] + ((int)array[i + 1] << 8) + ((int)array[i + 2] << 16) + ((int)array[i + 3] << 24);
				num ^= num2;
			}
			return num;
		}

		// Token: 0x06005345 RID: 21317 RVA: 0x0012D448 File Offset: 0x0012C448
		public static bool operator ==(GenericAce left, GenericAce right)
		{
			return (left == null && right == null) || (left != null && right != null && left.Equals(right));
		}

		// Token: 0x06005346 RID: 21318 RVA: 0x0012D470 File Offset: 0x0012C470
		public static bool operator !=(GenericAce left, GenericAce right)
		{
			return !(left == right);
		}

		// Token: 0x04002B31 RID: 11057
		internal const int HeaderLength = 4;

		// Token: 0x04002B32 RID: 11058
		private readonly AceType _type;

		// Token: 0x04002B33 RID: 11059
		private AceFlags _flags;

		// Token: 0x04002B34 RID: 11060
		internal ushort _indexInAcl;
	}
}
