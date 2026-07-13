using System;

namespace Iced.Intel
{
	// Token: 0x02000630 RID: 1584
	internal static class RegisterExtensions
	{
		// Token: 0x06002205 RID: 8709 RVA: 0x0006E596 File Offset: 0x0006C796
		public static bool IsSegmentRegister(this Register register)
		{
			return Register.ES <= register && register <= Register.GS;
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x0006E5A7 File Offset: 0x0006C7A7
		public static bool IsGPR(this Register register)
		{
			return Register.AL <= register && register <= Register.R15;
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x0006E5B7 File Offset: 0x0006C7B7
		public static bool IsGPR8(this Register register)
		{
			return Register.AL <= register && register <= Register.R15L;
		}

		// Token: 0x06002208 RID: 8712 RVA: 0x0006E5C7 File Offset: 0x0006C7C7
		public static bool IsGPR16(this Register register)
		{
			return Register.AX <= register && register <= Register.R15W;
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x0006E5D8 File Offset: 0x0006C7D8
		public static bool IsGPR32(this Register register)
		{
			return Register.EAX <= register && register <= Register.R15D;
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x0006E5E9 File Offset: 0x0006C7E9
		public static bool IsGPR64(this Register register)
		{
			return Register.RAX <= register && register <= Register.R15;
		}

		// Token: 0x0600220B RID: 8715 RVA: 0x0006E5FA File Offset: 0x0006C7FA
		public static bool IsXMM(this Register register)
		{
			return Register.XMM0 <= register && register <= Register.XMM31;
		}

		// Token: 0x0600220C RID: 8716 RVA: 0x0006E60B File Offset: 0x0006C80B
		public static bool IsYMM(this Register register)
		{
			return Register.YMM0 <= register && register <= Register.YMM31;
		}

		// Token: 0x0600220D RID: 8717 RVA: 0x0006E61F File Offset: 0x0006C81F
		public static bool IsZMM(this Register register)
		{
			return Register.ZMM0 <= register && register <= Register.ZMM31;
		}

		// Token: 0x0600220E RID: 8718 RVA: 0x0006E636 File Offset: 0x0006C836
		public static bool IsIP(this Register register)
		{
			return register == Register.EIP || register == Register.RIP;
		}

		// Token: 0x0600220F RID: 8719 RVA: 0x0006E644 File Offset: 0x0006C844
		public static bool IsK(this Register register)
		{
			return Register.K0 <= register && register <= Register.K7;
		}

		// Token: 0x06002210 RID: 8720 RVA: 0x0006E65B File Offset: 0x0006C85B
		public static bool IsCR(this Register register)
		{
			return Register.CR0 <= register && register <= Register.CR15;
		}

		// Token: 0x06002211 RID: 8721 RVA: 0x0006E672 File Offset: 0x0006C872
		public static bool IsDR(this Register register)
		{
			return Register.DR0 <= register && register <= Register.DR15;
		}

		// Token: 0x06002212 RID: 8722 RVA: 0x0006E689 File Offset: 0x0006C889
		public static bool IsTR(this Register register)
		{
			return Register.TR0 <= register && register <= Register.TR7;
		}

		// Token: 0x06002213 RID: 8723 RVA: 0x0006E6A0 File Offset: 0x0006C8A0
		public static bool IsST(this Register register)
		{
			return Register.ST0 <= register && register <= Register.ST7;
		}

		// Token: 0x06002214 RID: 8724 RVA: 0x0006E6B7 File Offset: 0x0006C8B7
		public static bool IsBND(this Register register)
		{
			return Register.BND0 <= register && register <= Register.BND3;
		}

		// Token: 0x06002215 RID: 8725 RVA: 0x0006E6CE File Offset: 0x0006C8CE
		public static bool IsMM(this Register register)
		{
			return Register.MM0 <= register && register <= Register.MM7;
		}

		// Token: 0x06002216 RID: 8726 RVA: 0x0006E6E5 File Offset: 0x0006C8E5
		public static bool IsTMM(this Register register)
		{
			return Register.TMM0 <= register && register <= Register.TMM7;
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x0006E6FC File Offset: 0x0006C8FC
		public static bool IsVectorRegister(this Register register)
		{
			return Register.XMM0 <= register && register <= Register.ZMM31;
		}
	}
}
