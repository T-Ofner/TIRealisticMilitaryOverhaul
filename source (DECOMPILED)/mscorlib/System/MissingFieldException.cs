using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x0200019E RID: 414
	[ComVisible(true)]
	[Serializable]
	public class MissingFieldException : MissingMemberException, ISerializable
	{
		// Token: 0x06001181 RID: 4481 RVA: 0x00048097 File Offset: 0x00046297
		public MissingFieldException()
			: base(Environment.GetResourceString("Attempted to access a non-existing field."))
		{
			base.SetErrorCode(-2146233071);
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x000480B4 File Offset: 0x000462B4
		public MissingFieldException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233071);
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x000480C8 File Offset: 0x000462C8
		public MissingFieldException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233071);
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x000480DD File Offset: 0x000462DD
		protected MissingFieldException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x000480E8 File Offset: 0x000462E8
		public override string Message
		{
			[SecuritySafeCritical]
			get
			{
				if (this.ClassName == null)
				{
					return base.Message;
				}
				return Environment.GetResourceString("Field '{0}' not found.", new object[] { ((this.Signature != null) ? (MissingMemberException.FormatSignature(this.Signature) + " ") : "") + this.ClassName + "." + this.MemberName });
			}
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x00048151 File Offset: 0x00046351
		private MissingFieldException(string className, string fieldName, byte[] signature)
		{
			this.ClassName = className;
			this.MemberName = fieldName;
			this.Signature = signature;
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x0004816E File Offset: 0x0004636E
		public MissingFieldException(string className, string fieldName)
		{
			this.ClassName = className;
			this.MemberName = fieldName;
		}
	}
}
