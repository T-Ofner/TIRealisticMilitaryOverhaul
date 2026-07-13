using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002FE RID: 766
	internal sealed class SourceLinkDebugInformation : CustomDebugInformation
	{
		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06001386 RID: 4998 RVA: 0x0003E19A File Offset: 0x0003C39A
		// (set) Token: 0x06001387 RID: 4999 RVA: 0x0003E1A2 File Offset: 0x0003C3A2
		public string Content
		{
			get
			{
				return this.content;
			}
			set
			{
				this.content = value;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06001388 RID: 5000 RVA: 0x0003E1AB File Offset: 0x0003C3AB
		public override CustomDebugInformationKind Kind
		{
			get
			{
				return CustomDebugInformationKind.SourceLink;
			}
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x0003E1AE File Offset: 0x0003C3AE
		public SourceLinkDebugInformation(string content)
			: base(SourceLinkDebugInformation.KindIdentifier)
		{
			this.content = content;
		}

		// Token: 0x040009C2 RID: 2498
		internal string content;

		// Token: 0x040009C3 RID: 2499
		public static Guid KindIdentifier = new Guid("{CC110556-A091-4D38-9FEC-25AB9A351A6A}");
	}
}
