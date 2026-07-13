using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using MonoMod.Utils;

namespace MonoMod
{
	// Token: 0x020007DC RID: 2012
	[NullableContext(1)]
	[Nullable(0)]
	internal static class Switches
	{
		// Token: 0x060025C5 RID: 9669 RVA: 0x0008300C File Offset: 0x0008120C
		static Switches()
		{
			Type type = Switches.tAppContext;
			Switches.miTryGetSwitch = ((type != null) ? type.GetMethod("TryGetSwitch", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(string),
				typeof(bool).MakeByRefType()
			}, null) : null);
			MethodInfo methodInfo = Switches.miTryGetSwitch;
			Switches.dTryGetSwitch = ((methodInfo != null) ? methodInfo.TryCreateDelegate<Switches.TryGetSwitchFunc>() : null);
			foreach (object obj in Environment.GetEnvironmentVariables())
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = (string)dictionaryEntry.Key;
				if (text.StartsWith("MONOMOD_", StringComparison.Ordinal) && dictionaryEntry.Value != null)
				{
					string text2 = text.Substring("MONOMOD_".Length);
					Switches.switchValues.TryAdd(text2, Switches.BestEffortParseEnvVar((string)dictionaryEntry.Value));
				}
			}
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x00083140 File Offset: 0x00081340
		[return: Nullable(2)]
		private static object BestEffortParseEnvVar(string value)
		{
			if (value.Length == 0)
			{
				return null;
			}
			int num;
			if (int.TryParse(value, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out num))
			{
				return num;
			}
			long num2;
			if (long.TryParse(value, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out num2))
			{
				return num2;
			}
			if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
			{
				return num;
			}
			if (long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2))
			{
				return num2;
			}
			char c = value[0];
			if (c <= 'Y')
			{
				if (c <= 'N')
				{
					if (c != 'F' && c != 'N')
					{
						goto IL_00B7;
					}
				}
				else if (c != 'T' && c != 'Y')
				{
					goto IL_00B7;
				}
			}
			else if (c <= 'n')
			{
				if (c != 'f' && c != 'n')
				{
					goto IL_00B7;
				}
			}
			else if (c != 't' && c != 'y')
			{
				goto IL_00B7;
			}
			bool flag = true;
			goto IL_00B9;
			IL_00B7:
			flag = false;
			IL_00B9:
			if (flag)
			{
				bool flag2;
				if (bool.TryParse(value, out flag2))
				{
					return flag2;
				}
				if (value.Equals("yes", StringComparison.OrdinalIgnoreCase) || value.Equals("y", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				if (value.Equals("no", StringComparison.OrdinalIgnoreCase) || value.Equals("n", StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
			}
			return value;
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x00083262 File Offset: 0x00081462
		public static void SetSwitchValue(string @switch, [Nullable(2)] object value)
		{
			Switches.switchValues[@switch] = value;
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x00083270 File Offset: 0x00081470
		public static void ClearSwitchValue(string @switch)
		{
			object obj;
			Switches.switchValues.TryRemove(@switch, out obj);
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x0008328C File Offset: 0x0008148C
		[return: Nullable(new byte[] { 1, 1, 2 })]
		private static Func<string, object> MakeGetDataDelegate()
		{
			Type type = Switches.tAppContext;
			MethodInfo methodInfo = ((type != null) ? type.GetMethod("GetData", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(string) }, null) : null);
			Func<string, object> func = ((methodInfo != null) ? methodInfo.TryCreateDelegate<Func<string, object>>() : null);
			if (func != null)
			{
				try
				{
					func("MonoMod.LogToFile");
				}
				catch
				{
					func = null;
				}
			}
			if (func == null)
			{
				func = new Func<string, object>(AppDomain.CurrentDomain.GetData);
			}
			return func;
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x00083310 File Offset: 0x00081510
		public static bool TryGetSwitchValue(string @switch, [Nullable(2)] out object value)
		{
			if (Switches.switchValues.TryGetValue(@switch, out value))
			{
				return true;
			}
			if (Switches.dGetData != null || Switches.dTryGetSwitch != null)
			{
				string text = "MonoMod." + @switch;
				Func<string, object> func = Switches.dGetData;
				object obj = ((func != null) ? func(text) : null);
				if (obj != null)
				{
					value = obj;
					return true;
				}
				Switches.TryGetSwitchFunc tryGetSwitchFunc = Switches.dTryGetSwitch;
				bool flag;
				if (tryGetSwitchFunc != null && tryGetSwitchFunc(text, out flag))
				{
					value = flag;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x00083384 File Offset: 0x00081584
		public static bool TryGetSwitchEnabled(string @switch, out bool isEnabled)
		{
			object obj;
			if (Switches.switchValues.TryGetValue(@switch, out obj) && obj != null && Switches.TryProcessBoolData(obj, out isEnabled))
			{
				return true;
			}
			if (Switches.dGetData != null || Switches.dTryGetSwitch != null)
			{
				string text = "MonoMod." + @switch;
				Switches.TryGetSwitchFunc tryGetSwitchFunc = Switches.dTryGetSwitch;
				if (tryGetSwitchFunc != null && tryGetSwitchFunc(text, out isEnabled))
				{
					return true;
				}
				Func<string, object> func = Switches.dGetData;
				object obj2 = ((func != null) ? func(text) : null);
				if (obj2 != null && Switches.TryProcessBoolData(obj2, out isEnabled))
				{
					return true;
				}
			}
			isEnabled = false;
			return false;
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x00083404 File Offset: 0x00081604
		private static bool TryProcessBoolData(object data, out bool boolVal)
		{
			if (data is bool)
			{
				bool flag = (bool)data;
				bool flag2 = flag;
				boolVal = flag2;
				return true;
			}
			if (data is int)
			{
				int num = (int)data;
				int num2 = num;
				boolVal = num2 != 0;
				return true;
			}
			if (data is long)
			{
				long num3 = (long)data;
				long num4 = num3;
				boolVal = num4 != 0L;
				return true;
			}
			string text = data as string;
			IConvertible convertible;
			if (text == null)
			{
				convertible = data as IConvertible;
				if (convertible == null)
				{
					boolVal = false;
					return false;
				}
			}
			else
			{
				if (bool.TryParse(text, out boolVal))
				{
					return true;
				}
				convertible = (IConvertible)data;
			}
			IConvertible convertible2 = convertible;
			boolVal = convertible2.ToBoolean(CultureInfo.CurrentCulture);
			return true;
		}

		// Token: 0x040038F9 RID: 14585
		[Nullable(new byte[] { 1, 1, 2 })]
		private static readonly ConcurrentDictionary<string, object> switchValues = new ConcurrentDictionary<string, object>();

		// Token: 0x040038FA RID: 14586
		private const string Prefix = "MONOMOD_";

		// Token: 0x040038FB RID: 14587
		public const string RunningOnWine = "RunningOnWine";

		// Token: 0x040038FC RID: 14588
		public const string DebugClr = "DebugClr";

		// Token: 0x040038FD RID: 14589
		public const string JitPath = "JitPath";

		// Token: 0x040038FE RID: 14590
		public const string LogRecordHoles = "LogRecordHoles";

		// Token: 0x040038FF RID: 14591
		public const string LogInMemory = "LogInMemory";

		// Token: 0x04003900 RID: 14592
		public const string LogSpam = "LogSpam";

		// Token: 0x04003901 RID: 14593
		public const string LogReplayQueueLength = "LogReplayQueueLength";

		// Token: 0x04003902 RID: 14594
		public const string LogToFile = "LogToFile";

		// Token: 0x04003903 RID: 14595
		public const string LogToFileFilter = "LogToFileFilter";

		// Token: 0x04003904 RID: 14596
		public const string DMDType = "DMDType";

		// Token: 0x04003905 RID: 14597
		public const string DMDDebug = "DMDDebug";

		// Token: 0x04003906 RID: 14598
		public const string DMDDumpTo = "DMDDumpTo";

		// Token: 0x04003907 RID: 14599
		[Nullable(2)]
		private static readonly Type tAppContext = typeof(AppDomain).Assembly.GetType("System.AppContext");

		// Token: 0x04003908 RID: 14600
		[Nullable(new byte[] { 1, 1, 2 })]
		private static readonly Func<string, object> dGetData = Switches.MakeGetDataDelegate();

		// Token: 0x04003909 RID: 14601
		[Nullable(2)]
		private static readonly MethodInfo miTryGetSwitch;

		// Token: 0x0400390A RID: 14602
		[Nullable(2)]
		private static readonly Switches.TryGetSwitchFunc dTryGetSwitch;

		// Token: 0x020007DD RID: 2013
		// (Invoke) Token: 0x060025CE RID: 9678
		[NullableContext(0)]
		private delegate bool TryGetSwitchFunc(string @switch, out bool isEnabled);
	}
}
