using System;

namespace System
{
	// Token: 0x0200013E RID: 318
	[Serializable]
	public struct ConsoleKeyInfo
	{
		// Token: 0x06000B9F RID: 2975 RVA: 0x00035B24 File Offset: 0x00033D24
		public ConsoleKeyInfo(char keyChar, ConsoleKey key, bool shift, bool alt, bool control)
		{
			if (key < (ConsoleKey)0 || key > (ConsoleKey)255)
			{
				throw new ArgumentOutOfRangeException("key", Environment.GetResourceString("Console key values must be between 0 and 255."));
			}
			this._keyChar = keyChar;
			this._key = key;
			this._mods = (ConsoleModifiers)0;
			if (shift)
			{
				this._mods |= ConsoleModifiers.Shift;
			}
			if (alt)
			{
				this._mods |= ConsoleModifiers.Alt;
			}
			if (control)
			{
				this._mods |= ConsoleModifiers.Control;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x00035B9C File Offset: 0x00033D9C
		public char KeyChar
		{
			get
			{
				return this._keyChar;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x00035BA4 File Offset: 0x00033DA4
		public ConsoleKey Key
		{
			get
			{
				return this._key;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x00035BAC File Offset: 0x00033DAC
		public ConsoleModifiers Modifiers
		{
			get
			{
				return this._mods;
			}
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x00035BB4 File Offset: 0x00033DB4
		public override bool Equals(object value)
		{
			return value is ConsoleKeyInfo && this.Equals((ConsoleKeyInfo)value);
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00035BCC File Offset: 0x00033DCC
		public bool Equals(ConsoleKeyInfo obj)
		{
			return obj._keyChar == this._keyChar && obj._key == this._key && obj._mods == this._mods;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00035BFA File Offset: 0x00033DFA
		public static bool operator ==(ConsoleKeyInfo a, ConsoleKeyInfo b)
		{
			return a.Equals(b);
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00035C04 File Offset: 0x00033E04
		public static bool operator !=(ConsoleKeyInfo a, ConsoleKeyInfo b)
		{
			return !(a == b);
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00035C10 File Offset: 0x00033E10
		public override int GetHashCode()
		{
			return (int)((ConsoleModifiers)this._keyChar | this._mods);
		}

		// Token: 0x04000879 RID: 2169
		private char _keyChar;

		// Token: 0x0400087A RID: 2170
		private ConsoleKey _key;

		// Token: 0x0400087B RID: 2171
		private ConsoleModifiers _mods;
	}
}
