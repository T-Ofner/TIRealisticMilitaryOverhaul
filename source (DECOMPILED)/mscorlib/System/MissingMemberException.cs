using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x0200019F RID: 415
	[ComVisible(true)]
	[Serializable]
	public class MissingMemberException : MemberAccessException, ISerializable
	{
		// Token: 0x06001188 RID: 4488 RVA: 0x00048184 File Offset: 0x00046384
		public MissingMemberException()
			: base(Environment.GetResourceString("Attempted to access a missing member."))
		{
			base.SetErrorCode(-2146233070);
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x000481A1 File Offset: 0x000463A1
		public MissingMemberException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233070);
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x000481B5 File Offset: 0x000463B5
		public MissingMemberException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233070);
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x000481CC File Offset: 0x000463CC
		protected MissingMemberException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.ClassName = info.GetString("MMClassName");
			this.MemberName = info.GetString("MMMemberName");
			this.Signature = (byte[])info.GetValue("MMSignature", typeof(byte[]));
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x0600118C RID: 4492 RVA: 0x00048224 File Offset: 0x00046424
		public override string Message
		{
			[SecuritySafeCritical]
			get
			{
				if (this.ClassName == null)
				{
					return base.Message;
				}
				return Environment.GetResourceString("Member '{0}' not found.", new object[] { this.ClassName + "." + this.MemberName + ((this.Signature != null) ? (" " + MissingMemberException.FormatSignature(this.Signature)) : "") });
			}
		}

		// Token: 0x0600118D RID: 4493
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string FormatSignature(byte[] signature);

		// Token: 0x0600118E RID: 4494 RVA: 0x0004828D File Offset: 0x0004648D
		private MissingMemberException(string className, string memberName, byte[] signature)
		{
			this.ClassName = className;
			this.MemberName = memberName;
			this.Signature = signature;
		}

		// Token: 0x0600118F RID: 4495 RVA: 0x000482AA File Offset: 0x000464AA
		public MissingMemberException(string className, string memberName)
		{
			this.ClassName = className;
			this.MemberName = memberName;
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x000482C0 File Offset: 0x000464C0
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("MMClassName", this.ClassName, typeof(string));
			info.AddValue("MMMemberName", this.MemberName, typeof(string));
			info.AddValue("MMSignature", this.Signature, typeof(byte[]));
		}

		// Token: 0x04000A39 RID: 2617
		protected string ClassName;

		// Token: 0x04000A3A RID: 2618
		protected string MemberName;

		// Token: 0x04000A3B RID: 2619
		protected byte[] Signature;
	}
}
