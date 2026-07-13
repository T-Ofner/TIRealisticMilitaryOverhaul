using System;

namespace System
{
	// Token: 0x02000256 RID: 598
	internal struct InputRecord
	{
		// Token: 0x04000F8A RID: 3978
		public short EventType;

		// Token: 0x04000F8B RID: 3979
		public bool KeyDown;

		// Token: 0x04000F8C RID: 3980
		public short RepeatCount;

		// Token: 0x04000F8D RID: 3981
		public short VirtualKeyCode;

		// Token: 0x04000F8E RID: 3982
		public short VirtualScanCode;

		// Token: 0x04000F8F RID: 3983
		public char Character;

		// Token: 0x04000F90 RID: 3984
		public int ControlKeyState;

		// Token: 0x04000F91 RID: 3985
		private int pad1;

		// Token: 0x04000F92 RID: 3986
		private bool pad2;
	}
}
