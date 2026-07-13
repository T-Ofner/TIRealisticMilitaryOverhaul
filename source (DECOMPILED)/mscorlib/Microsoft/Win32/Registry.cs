using System;
using System.Runtime.InteropServices;

namespace Microsoft.Win32
{
	// Token: 0x020000AD RID: 173
	[ComVisible(true)]
	public static class Registry
	{
		// Token: 0x06000582 RID: 1410 RVA: 0x0001F154 File Offset: 0x0001D354
		private static RegistryKey ToKey(string keyName, bool setting)
		{
			if (keyName == null)
			{
				throw new ArgumentException("Not a valid registry key name", "keyName");
			}
			string[] array = keyName.Split(new char[] { '\\' });
			string text = array[0];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			RegistryKey registryKey;
			if (num <= 1097425318U)
			{
				if (num != 126972219U)
				{
					if (num != 457190004U)
					{
						if (num == 1097425318U)
						{
							if (text == "HKEY_CLASSES_ROOT")
							{
								registryKey = Registry.ClassesRoot;
								goto IL_0146;
							}
						}
					}
					else if (text == "HKEY_LOCAL_MACHINE")
					{
						registryKey = Registry.LocalMachine;
						goto IL_0146;
					}
				}
				else if (text == "HKEY_CURRENT_CONFIG")
				{
					registryKey = Registry.CurrentConfig;
					goto IL_0146;
				}
			}
			else if (num <= 1568329430U)
			{
				if (num != 1198714601U)
				{
					if (num == 1568329430U)
					{
						if (text == "HKEY_CURRENT_USER")
						{
							registryKey = Registry.CurrentUser;
							goto IL_0146;
						}
					}
				}
				else if (text == "HKEY_USERS")
				{
					registryKey = Registry.Users;
					goto IL_0146;
				}
			}
			else if (num != 2823865611U)
			{
				if (num == 3554990456U)
				{
					if (text == "HKEY_PERFORMANCE_DATA")
					{
						registryKey = Registry.PerformanceData;
						goto IL_0146;
					}
				}
			}
			else if (text == "HKEY_DYN_DATA")
			{
				registryKey = Registry.DynData;
				goto IL_0146;
			}
			throw new ArgumentException("Keyname does not start with a valid registry root", "keyName");
			IL_0146:
			for (int i = 1; i < array.Length; i++)
			{
				RegistryKey registryKey2 = registryKey.OpenSubKey(array[i], setting);
				if (registryKey2 == null)
				{
					if (!setting)
					{
						return null;
					}
					registryKey2 = registryKey.CreateSubKey(array[i]);
				}
				registryKey = registryKey2;
			}
			return registryKey;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0001F2DF File Offset: 0x0001D4DF
		public static void SetValue(string keyName, string valueName, object value)
		{
			RegistryKey registryKey = Registry.ToKey(keyName, true);
			if (valueName.Length > 255)
			{
				throw new ArgumentException("valueName is larger than 255 characters", "valueName");
			}
			if (registryKey == null)
			{
				throw new ArgumentException("cant locate that keyName", "keyName");
			}
			registryKey.SetValue(valueName, value);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0001F320 File Offset: 0x0001D520
		public static void SetValue(string keyName, string valueName, object value, RegistryValueKind valueKind)
		{
			RegistryKey registryKey = Registry.ToKey(keyName, true);
			if (valueName.Length > 255)
			{
				throw new ArgumentException("valueName is larger than 255 characters", "valueName");
			}
			if (registryKey == null)
			{
				throw new ArgumentException("cant locate that keyName", "keyName");
			}
			registryKey.SetValue(valueName, value, valueKind);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001F36C File Offset: 0x0001D56C
		public static object GetValue(string keyName, string valueName, object defaultValue)
		{
			RegistryKey registryKey = Registry.ToKey(keyName, false);
			if (registryKey == null)
			{
				return defaultValue;
			}
			return registryKey.GetValue(valueName, defaultValue);
		}

		// Token: 0x0400060E RID: 1550
		public static readonly RegistryKey ClassesRoot = new RegistryKey(RegistryHive.ClassesRoot);

		// Token: 0x0400060F RID: 1551
		public static readonly RegistryKey CurrentConfig = new RegistryKey(RegistryHive.CurrentConfig);

		// Token: 0x04000610 RID: 1552
		public static readonly RegistryKey CurrentUser = new RegistryKey(RegistryHive.CurrentUser);

		// Token: 0x04000611 RID: 1553
		[Obsolete("Use PerformanceData instead")]
		public static readonly RegistryKey DynData = new RegistryKey(RegistryHive.DynData);

		// Token: 0x04000612 RID: 1554
		public static readonly RegistryKey LocalMachine = new RegistryKey(RegistryHive.LocalMachine);

		// Token: 0x04000613 RID: 1555
		public static readonly RegistryKey PerformanceData = new RegistryKey(RegistryHive.PerformanceData);

		// Token: 0x04000614 RID: 1556
		public static readonly RegistryKey Users = new RegistryKey(RegistryHive.Users);
	}
}
