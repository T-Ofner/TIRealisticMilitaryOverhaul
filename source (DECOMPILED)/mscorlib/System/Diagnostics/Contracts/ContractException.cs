using System;
using System.Runtime.Serialization;
using System.Security;

namespace System.Diagnostics.Contracts
{
	// Token: 0x02000A8C RID: 2700
	[Serializable]
	internal sealed class ContractException : Exception
	{
		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x0600624F RID: 25167 RVA: 0x0014134B File Offset: 0x0013F54B
		public ContractFailureKind Kind
		{
			get
			{
				return this._Kind;
			}
		}

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x06006250 RID: 25168 RVA: 0x00141353 File Offset: 0x0013F553
		public string Failure
		{
			get
			{
				return this.Message;
			}
		}

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x06006251 RID: 25169 RVA: 0x0014135B File Offset: 0x0013F55B
		public string UserMessage
		{
			get
			{
				return this._UserMessage;
			}
		}

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x06006252 RID: 25170 RVA: 0x00141363 File Offset: 0x0013F563
		public string Condition
		{
			get
			{
				return this._Condition;
			}
		}

		// Token: 0x06006253 RID: 25171 RVA: 0x0014136B File Offset: 0x0013F56B
		private ContractException()
		{
			base.HResult = -2146233022;
		}

		// Token: 0x06006254 RID: 25172 RVA: 0x0014137E File Offset: 0x0013F57E
		public ContractException(ContractFailureKind kind, string failure, string userMessage, string condition, Exception innerException)
			: base(failure, innerException)
		{
			base.HResult = -2146233022;
			this._Kind = kind;
			this._UserMessage = userMessage;
			this._Condition = condition;
		}

		// Token: 0x06006255 RID: 25173 RVA: 0x001413AA File Offset: 0x0013F5AA
		private ContractException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this._Kind = (ContractFailureKind)info.GetInt32("Kind");
			this._UserMessage = info.GetString("UserMessage");
			this._Condition = info.GetString("Condition");
		}

		// Token: 0x06006256 RID: 25174 RVA: 0x001413E8 File Offset: 0x0013F5E8
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("Kind", this._Kind);
			info.AddValue("UserMessage", this._UserMessage);
			info.AddValue("Condition", this._Condition);
		}

		// Token: 0x04003104 RID: 12548
		private readonly ContractFailureKind _Kind;

		// Token: 0x04003105 RID: 12549
		private readonly string _UserMessage;

		// Token: 0x04003106 RID: 12550
		private readonly string _Condition;
	}
}
