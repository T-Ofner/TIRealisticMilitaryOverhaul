using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace UnityModManagerNet
{
	/// <summary>
	/// [0.20.0]
	/// </summary>
	// Token: 0x0200000E RID: 14
	[Serializable]
	public class KeyBinding
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00005958 File Offset: 0x00003B58
		internal int Index
		{
			get
			{
				if (this.m_Index == -1)
				{
					this.m_Index = Array.FindIndex<string>(KeyBinding.KeysCode, (string x) => x == this.keyCode.ToString());
				}
				if (this.m_Index == -1)
				{
					this.Change(KeyCode.None, 0);
					return 0;
				}
				return this.m_Index;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00005998 File Offset: 0x00003B98
		internal object KeyControl
		{
			get
			{
				if (!KeyBinding.LegacyInputDisabled || KeyBinding.keyboard == null)
				{
					return KeyBinding.KeyControlZero;
				}
				string text;
				if (this.m_KeyControl == null && this.keyCode != KeyCode.None && KeyBinding.LegacyToInputSystemMap.TryGetValue(this.keyCode.ToString(), out text))
				{
					this.m_KeyControl = KeyBinding.keyControlFromStringPI.GetValue(KeyBinding.keyboard, new object[] { text });
				}
				if (this.m_KeyControl == null)
				{
					this.m_KeyControl = KeyBinding.KeyControlZero;
					if (this.keyCode != KeyCode.None)
					{
						UnityModManager.Logger.Log(string.Format("Key {0} was not found in new Input System.", this.keyCode));
					}
				}
				return this.m_KeyControl;
			}
		}

		/// <summary>
		/// [0.22.12]
		/// </summary>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00005A42 File Offset: 0x00003C42
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00005A49 File Offset: 0x00003C49
		public static bool LegacyInputDisabled { get; private set; }

		// Token: 0x06000063 RID: 99 RVA: 0x00005A54 File Offset: 0x00003C54
		static KeyBinding()
		{
			IEnumerable<string> enumerable = KeyBinding.EnabledKeys.Keys.Intersect<string>(Enum.GetNames(typeof(KeyCode)));
			KeyBinding.KeysCode = enumerable.ToArray<string>();
			KeyBinding.KeysName = enumerable.Select<string, string>((string x) => KeyBinding.EnabledKeys[x]).ToArray<string>();
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000067C0 File Offset: 0x000049C0
		public override string ToString()
		{
			string text;
			KeyBinding.EnabledKeys.TryGetValue(this.keyCode.ToString(), out text);
			string text2 = "";
			if (this.modifiers != 0)
			{
				text2 = (((this.modifiers & 1) == 1) ? "Ctrl + " : "") + (((this.modifiers & 2) == 2) ? "Shift + " : "") + (((this.modifiers & 4) == 4) ? "Alt + " : "");
			}
			return text2 + (text ?? this.keyCode.ToString());
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00006860 File Offset: 0x00004A60
		internal static void Initialize()
		{
			try
			{
				if (Input.GetKey(KeyCode.Space))
				{
					KeyBinding.LegacyInputDisabled = false;
				}
			}
			catch (Exception)
			{
				KeyBinding.LegacyInputDisabled = true;
				UnityModManager.Logger.Log("Legacy Input is disabled.");
			}
			if (KeyBinding.LegacyInputDisabled)
			{
				try
				{
					Assembly assembly = Assembly.Load("Unity.InputSystem");
					KeyBinding.inputControlType = assembly.GetType("UnityEngine.InputSystem.InputControl");
					if (KeyBinding.inputControlType == null)
					{
						UnityModManager.Logger.Error("Type UnityEngine.InputSystem.InputControl not found.");
					}
					KeyBinding.keyboardType = assembly.GetType("UnityEngine.InputSystem.Keyboard");
					if (KeyBinding.keyboardType == null)
					{
						UnityModManager.Logger.Error("Type UnityEngine.InputSystem.Keyboard not found.");
					}
					KeyBinding.keyControlType = assembly.GetType("UnityEngine.InputSystem.Controls.KeyControl");
					if (KeyBinding.keyControlType == null)
					{
						UnityModManager.Logger.Error("Type UnityEngine.InputSystem.Controls.KeyControl not found.");
					}
					KeyBinding.currentKeyboardPI = KeyBinding.keyboardType.GetProperty("current", BindingFlags.Static | BindingFlags.Public);
					if (KeyBinding.currentKeyboardPI == null)
					{
						UnityModManager.Logger.Error("Property current not found.");
					}
					KeyBinding.keyControlFromStringPI = KeyBinding.inputControlType.GetProperty("Item");
					if (KeyBinding.keyControlFromStringPI == null)
					{
						UnityModManager.Logger.Error("Property Item not found.");
					}
					KeyBinding.isPressedPI = KeyBinding.keyControlType.GetProperty("isPressed");
					if (KeyBinding.isPressedPI == null)
					{
						UnityModManager.Logger.Error("Property isPressed not found.");
					}
					KeyBinding.wasPressedThisFramePI = KeyBinding.keyControlType.GetProperty("wasPressedThisFrame");
					if (KeyBinding.wasPressedThisFramePI == null)
					{
						UnityModManager.Logger.Error("Property wasPressedThisFrame not found.");
					}
					KeyBinding.wasReleasedThisFramePI = KeyBinding.keyControlType.GetProperty("wasReleasedThisFrame");
					if (KeyBinding.wasReleasedThisFramePI == null)
					{
						UnityModManager.Logger.Error("Property wasReleasedThisFrame not found.");
					}
					KeyBinding.hasErrors = KeyBinding.currentKeyboardPI == null || KeyBinding.keyControlFromStringPI == null || KeyBinding.isPressedPI == null || KeyBinding.wasPressedThisFramePI == null || KeyBinding.wasReleasedThisFramePI == null;
				}
				catch (Exception ex)
				{
					KeyBinding.hasErrors = true;
					UnityModManager.Logger.LogException(ex);
					UnityModManager.Logger.Error("Legacy Input was marked as disabled, but new Input System was not found.");
				}
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00006A3C File Offset: 0x00004C3C
		internal static void BindKeyboard()
		{
			if (KeyBinding.LegacyInputDisabled)
			{
				if (KeyBinding.hasErrors)
				{
					return;
				}
				object value = KeyBinding.currentKeyboardPI.GetValue(null, null);
				if (value != KeyBinding.keyboard)
				{
					KeyBinding.keyboard = value;
					if (KeyBinding.keyboard != null)
					{
						UnityModManager.Logger.Log("Detected keyboard.");
						KeyBinding.keyControlCtrl = KeyBinding.keyControlFromStringPI.GetValue(KeyBinding.keyboard, new object[] { "ctrl" });
						if (KeyBinding.keyControlCtrl == null)
						{
							UnityModManager.Logger.Error("Value keyControlCtrl is null.");
						}
						KeyBinding.keyControlShift = KeyBinding.keyControlFromStringPI.GetValue(KeyBinding.keyboard, new object[] { "shift" });
						if (KeyBinding.keyControlShift == null)
						{
							UnityModManager.Logger.Error("Value keyControlShift is null.");
						}
						KeyBinding.keyControlAlt = KeyBinding.keyControlFromStringPI.GetValue(KeyBinding.keyboard, new object[] { "alt" });
						if (KeyBinding.keyControlAlt == null)
						{
							UnityModManager.Logger.Error("Value keyControlAlt is null.");
						}
						KeyBinding.keyControlEscape = KeyBinding.keyControlFromStringPI.GetValue(KeyBinding.keyboard, new object[] { "escape" });
						if (KeyBinding.keyControlEscape == null)
						{
							UnityModManager.Logger.Error("Value keyControlEscape is null.");
						}
						KeyBinding.hasErrors = KeyBinding.hasErrors || KeyBinding.keyControlCtrl == null || KeyBinding.keyControlShift == null || KeyBinding.keyControlAlt == null;
					}
				}
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00006B7E File Offset: 0x00004D7E
		public static bool Ctrl()
		{
			if (KeyBinding.LegacyInputDisabled)
			{
				return !KeyBinding.hasErrors && (bool)KeyBinding.isPressedPI.GetValue(KeyBinding.keyControlCtrl, null);
			}
			return Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00006BBE File Offset: 0x00004DBE
		public static bool Shift()
		{
			if (KeyBinding.LegacyInputDisabled)
			{
				return !KeyBinding.hasErrors && (bool)KeyBinding.isPressedPI.GetValue(KeyBinding.keyControlShift, null);
			}
			return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00006BFE File Offset: 0x00004DFE
		public static bool Alt()
		{
			if (KeyBinding.LegacyInputDisabled)
			{
				return !KeyBinding.hasErrors && (bool)KeyBinding.isPressedPI.GetValue(KeyBinding.keyControlAlt, null);
			}
			return Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00006C3E File Offset: 0x00004E3E
		public void Change(KeyCode key, bool ctrl, bool shift, bool alt)
		{
			this.Change(key, (byte)(((ctrl > false) ? 1 : 0) + (shift ? 2 : 0) + (alt ? 4 : 0)));
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00006C5D File Offset: 0x00004E5D
		public void Change(KeyCode key, byte modifier = 0)
		{
			this.keyCode = key;
			this.modifiers = modifier;
			this.m_Index = -1;
			this.m_KeyControl = null;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00006C7C File Offset: 0x00004E7C
		private bool CheckModifierKeys()
		{
			return (((this.modifiers & 1) == 0 && !KeyBinding.Ctrl()) || ((this.modifiers & 1) == 1 && KeyBinding.Ctrl())) && (((this.modifiers & 2) == 0 && !KeyBinding.Shift()) || ((this.modifiers & 2) == 2 && KeyBinding.Shift())) && (((this.modifiers & 4) == 0 && !KeyBinding.Alt()) || ((this.modifiers & 4) == 4 && KeyBinding.Alt()));
		}

		/// <summary>
		/// Use to poll key status.
		/// </summary>
		// Token: 0x0600006D RID: 109 RVA: 0x00006CF8 File Offset: 0x00004EF8
		public bool Pressed()
		{
			bool flag = this.keyCode != KeyCode.None && this.CheckModifierKeys();
			if (KeyBinding.LegacyInputDisabled)
			{
				return !KeyBinding.hasErrors && flag && this.KeyControl != KeyBinding.KeyControlZero && (bool)KeyBinding.isPressedPI.GetValue(this.KeyControl, null);
			}
			return flag && Input.GetKey(this.keyCode);
		}

		/// <summary>
		/// Use to poll key status.
		/// </summary>
		// Token: 0x0600006E RID: 110 RVA: 0x00006D60 File Offset: 0x00004F60
		public bool Down()
		{
			bool flag = this.keyCode != KeyCode.None && this.CheckModifierKeys();
			if (KeyBinding.LegacyInputDisabled)
			{
				return !KeyBinding.hasErrors && flag && this.KeyControl != KeyBinding.KeyControlZero && (bool)KeyBinding.wasPressedThisFramePI.GetValue(this.KeyControl, null);
			}
			return flag && Input.GetKeyDown(this.keyCode);
		}

		/// <summary>
		/// Use to poll key status.
		/// </summary>
		// Token: 0x0600006F RID: 111 RVA: 0x00006DC8 File Offset: 0x00004FC8
		public bool Up()
		{
			bool flag = this.keyCode != KeyCode.None && this.CheckModifierKeys();
			if (KeyBinding.LegacyInputDisabled)
			{
				return !KeyBinding.hasErrors && flag && this.KeyControl != KeyBinding.KeyControlZero && (bool)KeyBinding.wasReleasedThisFramePI.GetValue(this.KeyControl, null);
			}
			return flag && Input.GetKeyUp(this.keyCode);
		}

		// Token: 0x04000024 RID: 36
		public KeyCode keyCode;

		// Token: 0x04000025 RID: 37
		public byte modifiers;

		// Token: 0x04000026 RID: 38
		private int m_Index = -1;

		// Token: 0x04000027 RID: 39
		internal static object KeyControlZero = new object();

		// Token: 0x04000028 RID: 40
		private object m_KeyControl;

		// Token: 0x0400002A RID: 42
		private static Type inputControlType;

		// Token: 0x0400002B RID: 43
		private static Type keyboardType;

		// Token: 0x0400002C RID: 44
		private static Type keyControlType;

		// Token: 0x0400002D RID: 45
		private static PropertyInfo currentKeyboardPI;

		// Token: 0x0400002E RID: 46
		private static PropertyInfo keyControlFromStringPI;

		// Token: 0x0400002F RID: 47
		private static PropertyInfo isPressedPI;

		// Token: 0x04000030 RID: 48
		private static PropertyInfo wasPressedThisFramePI;

		// Token: 0x04000031 RID: 49
		private static PropertyInfo wasReleasedThisFramePI;

		// Token: 0x04000032 RID: 50
		private static object keyboard;

		// Token: 0x04000033 RID: 51
		private static object keyControlCtrl;

		// Token: 0x04000034 RID: 52
		private static object keyControlShift;

		// Token: 0x04000035 RID: 53
		private static object keyControlAlt;

		// Token: 0x04000036 RID: 54
		internal static object keyControlEscape;

		// Token: 0x04000037 RID: 55
		internal static string[] KeysCode;

		// Token: 0x04000038 RID: 56
		internal static string[] KeysName;

		// Token: 0x04000039 RID: 57
		private static bool hasErrors = true;

		// Token: 0x0400003A RID: 58
		private static readonly Dictionary<string, string> EnabledKeys = new Dictionary<string, string>
		{
			{ "None", "None" },
			{ "BackQuote", "~" },
			{ "Tab", "Tab" },
			{ "Space", "Space" },
			{ "Return", "Enter" },
			{ "Alpha0", "0" },
			{ "Alpha1", "1" },
			{ "Alpha2", "2" },
			{ "Alpha3", "3" },
			{ "Alpha4", "4" },
			{ "Alpha5", "5" },
			{ "Alpha6", "6" },
			{ "Alpha7", "7" },
			{ "Alpha8", "8" },
			{ "Alpha9", "9" },
			{ "Minus", "-" },
			{ "Equals", "=" },
			{ "Backspace", "Backspace" },
			{ "F1", "F1" },
			{ "F2", "F2" },
			{ "F3", "F3" },
			{ "F4", "F4" },
			{ "F5", "F5" },
			{ "F6", "F6" },
			{ "F7", "F7" },
			{ "F8", "F8" },
			{ "F9", "F9" },
			{ "F10", "F10" },
			{ "F11", "F11" },
			{ "F12", "F12" },
			{ "A", "A" },
			{ "B", "B" },
			{ "C", "C" },
			{ "D", "D" },
			{ "E", "E" },
			{ "F", "F" },
			{ "G", "G" },
			{ "H", "H" },
			{ "I", "I" },
			{ "J", "J" },
			{ "K", "K" },
			{ "L", "L" },
			{ "M", "M" },
			{ "N", "N" },
			{ "O", "O" },
			{ "P", "P" },
			{ "Q", "Q" },
			{ "R", "R" },
			{ "S", "S" },
			{ "T", "T" },
			{ "U", "U" },
			{ "V", "V" },
			{ "W", "W" },
			{ "X", "X" },
			{ "Y", "Y" },
			{ "Z", "Z" },
			{ "LeftBracket", "[" },
			{ "RightBracket", "]" },
			{ "Semicolon", ";" },
			{ "Quote", "'" },
			{ "Backslash", "\\" },
			{ "Comma", "," },
			{ "Period", "." },
			{ "Slash", "/" },
			{ "Insert", "Insert" },
			{ "Home", "Home" },
			{ "Delete", "Delete" },
			{ "End", "End" },
			{ "PageUp", "Page Up" },
			{ "PageDown", "Page Down" },
			{ "UpArrow", "Up Arrow" },
			{ "DownArrow", "Down Arrow" },
			{ "RightArrow", "Right Arrow" },
			{ "LeftArrow", "Left Arrow" },
			{ "KeypadDivide", "Numpad /" },
			{ "KeypadMultiply", "Numpad *" },
			{ "KeypadMinus", "Numpad -" },
			{ "KeypadPlus", "Numpad +" },
			{ "KeypadEnter", "Numpad Enter" },
			{ "KeypadPeriod", "Numpad ." },
			{ "Keypad0", "Numpad 0" },
			{ "Keypad1", "Numpad 1" },
			{ "Keypad2", "Numpad 2" },
			{ "Keypad3", "Numpad 3" },
			{ "Keypad4", "Numpad 4" },
			{ "Keypad5", "Numpad 5" },
			{ "Keypad6", "Numpad 6" },
			{ "Keypad7", "Numpad 7" },
			{ "Keypad8", "Numpad 8" },
			{ "Keypad9", "Numpad 9" },
			{ "RightShift", "Right Shift" },
			{ "LeftShift", "Left Shift" },
			{ "RightControl", "Right Ctrl" },
			{ "LeftControl", "Left Ctrl" },
			{ "RightAlt", "Right Alt" },
			{ "LeftAlt", "Left Alt" },
			{ "Pause", "Pause" },
			{ "Break", "Pause" },
			{ "Escape", "Escape" },
			{ "Numlock", "Num Lock" },
			{ "CapsLock", "Caps Lock" },
			{ "ScrollLock", "Scroll Lock" },
			{ "Print", "Print Screen" },
			{ "SysReq", "Print Screen" }
		};

		// Token: 0x0400003B RID: 59
		private static readonly Dictionary<string, string> LegacyToInputSystemMap = new Dictionary<string, string>
		{
			{ "Backspace", "backspace" },
			{ "Tab", "tab" },
			{ "Pause", "pause" },
			{ "Escape", "escape" },
			{ "Space", "space" },
			{ "Return", "enter" },
			{ "Quote", "quote" },
			{ "Comma", "comma" },
			{ "Minus", "minus" },
			{ "Period", "period" },
			{ "Slash", "slash" },
			{ "Alpha0", "0" },
			{ "Alpha1", "1" },
			{ "Alpha2", "2" },
			{ "Alpha3", "3" },
			{ "Alpha4", "4" },
			{ "Alpha5", "5" },
			{ "Alpha6", "6" },
			{ "Alpha7", "7" },
			{ "Alpha8", "8" },
			{ "Alpha9", "9" },
			{ "Semicolon", "semicolon" },
			{ "Equals", "equals" },
			{ "LeftBracket", "leftBracket" },
			{ "Backslash", "backslash" },
			{ "RightBracket", "rightBracket" },
			{ "BackQuote", "backquote" },
			{ "A", "a" },
			{ "B", "b" },
			{ "C", "c" },
			{ "D", "d" },
			{ "E", "e" },
			{ "F", "f" },
			{ "G", "g" },
			{ "H", "h" },
			{ "I", "i" },
			{ "J", "j" },
			{ "K", "k" },
			{ "L", "l" },
			{ "M", "m" },
			{ "N", "n" },
			{ "O", "o" },
			{ "P", "p" },
			{ "Q", "q" },
			{ "R", "r" },
			{ "S", "s" },
			{ "T", "t" },
			{ "U", "u" },
			{ "V", "v" },
			{ "W", "w" },
			{ "X", "x" },
			{ "Y", "y" },
			{ "Z", "z" },
			{ "Keypad0", "numpad0" },
			{ "Keypad1", "numpad1" },
			{ "Keypad2", "numpad2" },
			{ "Keypad3", "numpad3" },
			{ "Keypad4", "numpad4" },
			{ "Keypad5", "numpad5" },
			{ "Keypad6", "numpad6" },
			{ "Keypad7", "numpad7" },
			{ "Keypad8", "numpad8" },
			{ "Keypad9", "numpad9" },
			{ "KeypadPeriod", "numpadPeriod" },
			{ "KeypadDivide", "numpadDivide" },
			{ "KeypadMultiply", "numpadMultiply" },
			{ "KeypadMinus", "numpadMinus" },
			{ "KeypadPlus", "numpadPlus" },
			{ "KeypadEnter", "numpadEnter" },
			{ "UpArrow", "upArrow" },
			{ "DownArrow", "downArrow" },
			{ "RightArrow", "rightArrow" },
			{ "LeftArrow", "leftArrow" },
			{ "Insert", "insert" },
			{ "Home", "home" },
			{ "End", "end" },
			{ "Delete", "delete" },
			{ "PageUp", "pageUp" },
			{ "PageDown", "pageDown" },
			{ "F1", "f1" },
			{ "F2", "f2" },
			{ "F3", "f3" },
			{ "F4", "f4" },
			{ "F5", "f5" },
			{ "F6", "f6" },
			{ "F7", "f7" },
			{ "F8", "f8" },
			{ "F9", "f9" },
			{ "F10", "f10" },
			{ "F11", "f11" },
			{ "F12", "f12" },
			{ "Numlock", "numLock" },
			{ "CapsLock", "capsLock" },
			{ "ScrollLock", "scrollLock" },
			{ "RightShift", "rightShift" },
			{ "LeftShift", "leftShift" },
			{ "RightControl", "rightCtrl" },
			{ "LeftControl", "leftCtrl" },
			{ "RightAlt", "rightAlt" },
			{ "LeftAlt", "leftAlt" },
			{ "Print", "printScreen" },
			{ "SysReq", "printScreen" },
			{ "Break", "pause" }
		};
	}
}
