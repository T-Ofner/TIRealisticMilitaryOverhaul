using System;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002FA RID: 762
	internal sealed class AsyncMethodBodyDebugInformation : CustomDebugInformation
	{
		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001368 RID: 4968 RVA: 0x0003DEEB File Offset: 0x0003C0EB
		// (set) Token: 0x06001369 RID: 4969 RVA: 0x0003DEF3 File Offset: 0x0003C0F3
		public InstructionOffset CatchHandler
		{
			get
			{
				return this.catch_handler;
			}
			set
			{
				this.catch_handler = value;
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x0600136A RID: 4970 RVA: 0x0003DEFC File Offset: 0x0003C0FC
		public Collection<InstructionOffset> Yields
		{
			get
			{
				if (this.yields == null)
				{
					Interlocked.CompareExchange<Collection<InstructionOffset>>(ref this.yields, new Collection<InstructionOffset>(), null);
				}
				return this.yields;
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x0600136B RID: 4971 RVA: 0x0003DF1E File Offset: 0x0003C11E
		public Collection<InstructionOffset> Resumes
		{
			get
			{
				if (this.resumes == null)
				{
					Interlocked.CompareExchange<Collection<InstructionOffset>>(ref this.resumes, new Collection<InstructionOffset>(), null);
				}
				return this.resumes;
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x0600136C RID: 4972 RVA: 0x0003DF40 File Offset: 0x0003C140
		public Collection<MethodDefinition> ResumeMethods
		{
			get
			{
				Collection<MethodDefinition> collection;
				if ((collection = this.resume_methods) == null)
				{
					collection = (this.resume_methods = new Collection<MethodDefinition>());
				}
				return collection;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x0600136D RID: 4973 RVA: 0x0003DF65 File Offset: 0x0003C165
		public override CustomDebugInformationKind Kind
		{
			get
			{
				return CustomDebugInformationKind.AsyncMethodBody;
			}
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x0003DF68 File Offset: 0x0003C168
		internal AsyncMethodBodyDebugInformation(int catchHandler)
			: base(AsyncMethodBodyDebugInformation.KindIdentifier)
		{
			this.catch_handler = new InstructionOffset(catchHandler);
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x0003DF81 File Offset: 0x0003C181
		public AsyncMethodBodyDebugInformation(Instruction catchHandler)
			: base(AsyncMethodBodyDebugInformation.KindIdentifier)
		{
			this.catch_handler = new InstructionOffset(catchHandler);
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x0003DF9A File Offset: 0x0003C19A
		public AsyncMethodBodyDebugInformation()
			: base(AsyncMethodBodyDebugInformation.KindIdentifier)
		{
			this.catch_handler = new InstructionOffset(-1);
		}

		// Token: 0x040009B3 RID: 2483
		internal InstructionOffset catch_handler;

		// Token: 0x040009B4 RID: 2484
		internal Collection<InstructionOffset> yields;

		// Token: 0x040009B5 RID: 2485
		internal Collection<InstructionOffset> resumes;

		// Token: 0x040009B6 RID: 2486
		internal Collection<MethodDefinition> resume_methods;

		// Token: 0x040009B7 RID: 2487
		public static Guid KindIdentifier = new Guid("{54FD2AC5-E925-401A-9C2A-F94F171072F8}");
	}
}
