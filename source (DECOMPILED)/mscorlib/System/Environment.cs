using System;
using System.Collections;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.Win32;
using Mono;

namespace System
{
	// Token: 0x020001F7 RID: 503
	[ComVisible(true)]
	public static class Environment
	{
		// Token: 0x0600176C RID: 5996 RVA: 0x00002119 File Offset: 0x00000319
		internal static string GetResourceString(string key)
		{
			return key;
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x00002119 File Offset: 0x00000319
		internal static string GetResourceString(string key, CultureInfo culture)
		{
			return key;
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x0005BB57 File Offset: 0x00059D57
		internal static string GetResourceString(string key, params object[] values)
		{
			return string.Format(CultureInfo.InvariantCulture, key, values);
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x00002119 File Offset: 0x00000319
		internal static string GetRuntimeResourceString(string key)
		{
			return key;
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x0005BB57 File Offset: 0x00059D57
		internal static string GetRuntimeResourceString(string key, params object[] values)
		{
			return string.Format(CultureInfo.InvariantCulture, key, values);
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x0005BB68 File Offset: 0x00059D68
		internal static string GetResourceStringEncodingName(int codePage)
		{
			if (codePage <= 12000)
			{
				if (codePage == 1200)
				{
					return Environment.GetResourceString("Unicode");
				}
				if (codePage == 1201)
				{
					return Environment.GetResourceString("Unicode (Big-Endian)");
				}
				if (codePage == 12000)
				{
					return Environment.GetResourceString("Unicode (UTF-32)");
				}
			}
			else if (codePage <= 20127)
			{
				if (codePage == 12001)
				{
					return Environment.GetResourceString("Unicode (UTF-32 Big-Endian)");
				}
				if (codePage == 20127)
				{
					return Environment.GetResourceString("US-ASCII");
				}
			}
			else
			{
				if (codePage == 65000)
				{
					return Environment.GetResourceString("Unicode (UTF-7)");
				}
				if (codePage == 65001)
				{
					return Environment.GetResourceString("Unicode (UTF-8)");
				}
			}
			return codePage.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06001772 RID: 6002 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal static bool IsWindows8OrAbove
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06001773 RID: 6003 RVA: 0x0005BC1C File Offset: 0x00059E1C
		public static string CommandLine
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in Environment.GetCommandLineArgs())
				{
					bool flag = false;
					string text2 = "";
					string text3 = text;
					for (int j = 0; j < text3.Length; j++)
					{
						if (text2.Length == 0 && char.IsWhiteSpace(text3[j]))
						{
							text2 = "\"";
						}
						else if (text3[j] == '"')
						{
							flag = true;
						}
					}
					if (flag && text2.Length != 0)
					{
						text3 = text3.Replace("\"", "\\\"");
					}
					stringBuilder.AppendFormat("{0}{1}{0} ", text2, text3);
				}
				if (stringBuilder.Length > 0)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					int i = stringBuilder2.Length;
					stringBuilder2.Length = i - 1;
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06001774 RID: 6004 RVA: 0x0005BCEC File Offset: 0x00059EEC
		// (set) Token: 0x06001775 RID: 6005 RVA: 0x0005BCF3 File Offset: 0x00059EF3
		public static string CurrentDirectory
		{
			get
			{
				return Directory.GetCurrentDirectory();
			}
			set
			{
				Directory.SetCurrentDirectory(value);
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06001776 RID: 6006 RVA: 0x0005BCFB File Offset: 0x00059EFB
		public static int CurrentManagedThreadId
		{
			get
			{
				return Thread.CurrentThread.ManagedThreadId;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06001777 RID: 6007
		// (set) Token: 0x06001778 RID: 6008
		public static extern int ExitCode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06001779 RID: 6009
		public static extern bool HasShutdownStarted
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600177A RID: 6010
		public static extern string MachineName
		{
			[EnvironmentPermission(SecurityAction.Demand, Read = "COMPUTERNAME")]
			[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x0600177B RID: 6011
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string GetNewLine();

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600177C RID: 6012 RVA: 0x0005BD07 File Offset: 0x00059F07
		public static string NewLine
		{
			get
			{
				if (Environment.nl != null)
				{
					return Environment.nl;
				}
				Environment.nl = Environment.GetNewLine();
				return Environment.nl;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600177D RID: 6013
		internal static extern PlatformID Platform
		{
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x0600177E RID: 6014
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string GetOSVersionString();

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x0600177F RID: 6015 RVA: 0x0005BD28 File Offset: 0x00059F28
		public static OperatingSystem OSVersion
		{
			get
			{
				if (Environment.os == null)
				{
					Version version = Environment.CreateVersionFromString(Environment.GetOSVersionString());
					PlatformID platformID = Environment.Platform;
					if (platformID == PlatformID.MacOSX)
					{
						platformID = PlatformID.Unix;
					}
					Environment.os = new OperatingSystem(platformID, version);
				}
				return Environment.os;
			}
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x0005BD64 File Offset: 0x00059F64
		internal static Version CreateVersionFromString(string info)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 1;
			int num6 = -1;
			if (info == null)
			{
				return new Version(0, 0, 0, 0);
			}
			foreach (char c in info)
			{
				if (char.IsDigit(c))
				{
					if (num6 < 0)
					{
						num6 = (int)(c - '0');
					}
					else
					{
						num6 = num6 * 10 + (int)(c - '0');
					}
				}
				else if (num6 >= 0)
				{
					switch (num5)
					{
					case 1:
						num = num6;
						break;
					case 2:
						num2 = num6;
						break;
					case 3:
						num3 = num6;
						break;
					case 4:
						num4 = num6;
						break;
					}
					num6 = -1;
					num5++;
				}
				if (num5 == 5)
				{
					break;
				}
			}
			if (num6 >= 0)
			{
				switch (num5)
				{
				case 1:
					num = num6;
					break;
				case 2:
					num2 = num6;
					break;
				case 3:
					num3 = num6;
					break;
				case 4:
					num4 = num6;
					break;
				}
			}
			return new Version(num, num2, num3, num4);
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06001781 RID: 6017 RVA: 0x0005BE4C File Offset: 0x0005A04C
		public static string StackTrace
		{
			[EnvironmentPermission(SecurityAction.Demand, Unrestricted = true)]
			get
			{
				return new StackTrace(0, true).ToString();
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06001782 RID: 6018 RVA: 0x0005BE5A File Offset: 0x0005A05A
		public static string SystemDirectory
		{
			get
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.System);
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06001783 RID: 6019
		public static extern int TickCount
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06001784 RID: 6020 RVA: 0x0005BE63 File Offset: 0x0005A063
		public static string UserDomainName
		{
			[EnvironmentPermission(SecurityAction.Demand, Read = "USERDOMAINNAME")]
			get
			{
				return Environment.MachineName;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06001785 RID: 6021 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO("Currently always returns false, regardless of interactive state")]
		public static bool UserInteractive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06001786 RID: 6022
		public static extern string UserName
		{
			[EnvironmentPermission(SecurityAction.Demand, Read = "USERNAME;USER")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06001787 RID: 6023 RVA: 0x0005BE6A File Offset: 0x0005A06A
		public static Version Version
		{
			get
			{
				return new Version("4.0.30319.42000");
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06001788 RID: 6024 RVA: 0x0005BE76 File Offset: 0x0005A076
		[MonoTODO("Currently always returns zero")]
		public static long WorkingSet
		{
			[EnvironmentPermission(SecurityAction.Demand, Unrestricted = true)]
			get
			{
				return 0L;
			}
		}

		// Token: 0x06001789 RID: 6025
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Exit(int exitCode);

		// Token: 0x0600178A RID: 6026 RVA: 0x0005BE7A File Offset: 0x0005A07A
		internal static void _Exit(int exitCode)
		{
			Environment.Exit(exitCode);
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x0005BE84 File Offset: 0x0005A084
		public static string ExpandEnvironmentVariables(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			int num = name.IndexOf('%');
			if (num == -1)
			{
				return name;
			}
			int length = name.Length;
			int num2;
			if (num == length - 1 || (num2 = name.IndexOf('%', num + 1)) == -1)
			{
				return name;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(name, 0, num);
			Hashtable hashtable = null;
			do
			{
				string text = name.Substring(num + 1, num2 - num - 1);
				string text2 = Environment.GetEnvironmentVariable(text);
				if (text2 == null && Environment.IsRunningOnWindows)
				{
					if (hashtable == null)
					{
						hashtable = Environment.GetEnvironmentVariablesNoCase();
					}
					text2 = hashtable[text] as string;
				}
				int num3 = num2;
				if (text2 == null)
				{
					stringBuilder.Append('%');
					stringBuilder.Append(text);
					num2--;
				}
				else
				{
					stringBuilder.Append(text2);
				}
				int num4 = num2;
				num = name.IndexOf('%', num2 + 1);
				num2 = ((num == -1 || num2 > length - 1) ? (-1) : name.IndexOf('%', num + 1));
				int num5;
				if (num == -1 || num2 == -1)
				{
					num5 = length - num4 - 1;
				}
				else if (text2 != null)
				{
					num5 = num - num4 - 1;
				}
				else
				{
					num5 = num - num3;
				}
				if (num >= num4 || num == -1)
				{
					stringBuilder.Append(name, num4 + 1, num5);
				}
			}
			while (num2 > -1 && num2 < length);
			return stringBuilder.ToString();
		}

		// Token: 0x0600178C RID: 6028
		[EnvironmentPermission(SecurityAction.Demand, Read = "PATH")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern string[] GetCommandLineArgs();

		// Token: 0x0600178D RID: 6029
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string internalGetEnvironmentVariable_native(IntPtr variable);

		// Token: 0x0600178E RID: 6030 RVA: 0x0005BFC0 File Offset: 0x0005A1C0
		internal static string internalGetEnvironmentVariable(string variable)
		{
			if (variable == null)
			{
				return null;
			}
			string text;
			using (SafeStringMarshal safeStringMarshal = RuntimeMarshal.MarshalString(variable))
			{
				text = Environment.internalGetEnvironmentVariable_native(safeStringMarshal.Value);
			}
			return text;
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x0005C008 File Offset: 0x0005A208
		public static string GetEnvironmentVariable(string variable)
		{
			return Environment.internalGetEnvironmentVariable(variable);
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x0005C010 File Offset: 0x0005A210
		private static Hashtable GetEnvironmentVariablesNoCase()
		{
			Hashtable hashtable = new Hashtable(CaseInsensitiveHashCodeProvider.Default, CaseInsensitiveComparer.Default);
			foreach (string text in Environment.GetEnvironmentVariableNames())
			{
				hashtable[text] = Environment.internalGetEnvironmentVariable(text);
			}
			return hashtable;
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x0005C054 File Offset: 0x0005A254
		public static IDictionary GetEnvironmentVariables()
		{
			StringBuilder stringBuilder = null;
			if (SecurityManager.SecurityEnabled)
			{
				stringBuilder = new StringBuilder();
			}
			Hashtable hashtable = new Hashtable();
			foreach (string text in Environment.GetEnvironmentVariableNames())
			{
				hashtable[text] = Environment.internalGetEnvironmentVariable(text);
				if (stringBuilder != null)
				{
					stringBuilder.Append(text);
					stringBuilder.Append(";");
				}
			}
			if (stringBuilder != null)
			{
				new EnvironmentPermission(EnvironmentPermissionAccess.Read, stringBuilder.ToString()).Demand();
			}
			return hashtable;
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x0005C0CB File Offset: 0x0005A2CB
		public static string GetFolderPath(Environment.SpecialFolder folder)
		{
			return Environment.GetFolderPath(folder, Environment.SpecialFolderOption.None);
		}

		// Token: 0x06001793 RID: 6035
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string GetWindowsFolderPath(int folder);

		// Token: 0x06001794 RID: 6036 RVA: 0x0005C0D4 File Offset: 0x0005A2D4
		public static string GetFolderPath(Environment.SpecialFolder folder, Environment.SpecialFolderOption option)
		{
			string text;
			if (Environment.IsRunningOnWindows)
			{
				text = Environment.GetWindowsFolderPath((int)folder);
			}
			else
			{
				text = Environment.UnixGetFolderPath(folder, option);
			}
			return text;
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x0005C0FC File Offset: 0x0005A2FC
		private static string ReadXdgUserDir(string config_dir, string home_dir, string key, string fallback)
		{
			string text = Environment.internalGetEnvironmentVariable(key);
			if (text != null && text != string.Empty)
			{
				return text;
			}
			string text2 = Path.Combine(config_dir, "user-dirs.dirs");
			if (!File.Exists(text2))
			{
				return Path.Combine(home_dir, fallback);
			}
			try
			{
				using (StreamReader streamReader = new StreamReader(text2))
				{
					string text3;
					while ((text3 = streamReader.ReadLine()) != null)
					{
						text3 = text3.Trim();
						int num = text3.IndexOf('=');
						if (num > 8 && text3.Substring(0, num) == key)
						{
							string text4 = text3.Substring(num + 1).Trim(new char[] { '"' });
							bool flag = false;
							if (text4.StartsWithOrdinalUnchecked("$HOME/"))
							{
								flag = true;
								text4 = text4.Substring(6);
							}
							else if (!text4.StartsWithOrdinalUnchecked("/"))
							{
								flag = true;
							}
							return flag ? Path.Combine(home_dir, text4) : text4;
						}
					}
				}
			}
			catch (FileNotFoundException)
			{
			}
			return Path.Combine(home_dir, fallback);
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x0005C218 File Offset: 0x0005A418
		internal static string UnixGetFolderPath(Environment.SpecialFolder folder, Environment.SpecialFolderOption option)
		{
			string text = Environment.internalGetHome();
			string text2 = Environment.internalGetEnvironmentVariable("XDG_DATA_HOME");
			if (text2 == null || text2 == string.Empty)
			{
				text2 = Path.Combine(text, ".local");
				text2 = Path.Combine(text2, "share");
			}
			string text3 = Environment.internalGetEnvironmentVariable("XDG_CONFIG_HOME");
			if (text3 == null || text3 == string.Empty)
			{
				text3 = Path.Combine(text, ".config");
			}
			switch (folder)
			{
			case Environment.SpecialFolder.Desktop:
			case Environment.SpecialFolder.DesktopDirectory:
				return Environment.ReadXdgUserDir(text3, text, "XDG_DESKTOP_DIR", "Desktop");
			case Environment.SpecialFolder.Programs:
			case Environment.SpecialFolder.Startup:
			case Environment.SpecialFolder.Recent:
			case Environment.SpecialFolder.SendTo:
			case Environment.SpecialFolder.StartMenu:
			case Environment.SpecialFolder.NetworkShortcuts:
			case Environment.SpecialFolder.CommonStartMenu:
			case Environment.SpecialFolder.CommonPrograms:
			case Environment.SpecialFolder.CommonStartup:
			case Environment.SpecialFolder.CommonDesktopDirectory:
			case Environment.SpecialFolder.PrinterShortcuts:
			case Environment.SpecialFolder.Cookies:
			case Environment.SpecialFolder.History:
			case Environment.SpecialFolder.Windows:
			case Environment.SpecialFolder.System:
			case Environment.SpecialFolder.SystemX86:
			case Environment.SpecialFolder.ProgramFilesX86:
			case Environment.SpecialFolder.CommonProgramFiles:
			case Environment.SpecialFolder.CommonProgramFilesX86:
			case Environment.SpecialFolder.CommonDocuments:
			case Environment.SpecialFolder.CommonAdminTools:
			case Environment.SpecialFolder.AdminTools:
			case Environment.SpecialFolder.CommonMusic:
			case Environment.SpecialFolder.CommonPictures:
			case Environment.SpecialFolder.CommonVideos:
			case Environment.SpecialFolder.Resources:
			case Environment.SpecialFolder.LocalizedResources:
			case Environment.SpecialFolder.CommonOemLinks:
			case Environment.SpecialFolder.CDBurning:
				return string.Empty;
			case Environment.SpecialFolder.MyDocuments:
				return text;
			case Environment.SpecialFolder.Favorites:
				if (Environment.Platform == PlatformID.MacOSX)
				{
					return Path.Combine(text, "Library", "Favorites");
				}
				return string.Empty;
			case Environment.SpecialFolder.MyMusic:
				if (Environment.Platform == PlatformID.MacOSX)
				{
					return Path.Combine(text, "Music");
				}
				return Environment.ReadXdgUserDir(text3, text, "XDG_MUSIC_DIR", "Music");
			case Environment.SpecialFolder.MyVideos:
				return Environment.ReadXdgUserDir(text3, text, "XDG_VIDEOS_DIR", "Videos");
			case Environment.SpecialFolder.MyComputer:
				return string.Empty;
			case Environment.SpecialFolder.Fonts:
				if (Environment.Platform == PlatformID.MacOSX)
				{
					return Path.Combine(text, "Library", "Fonts");
				}
				return Path.Combine(text, ".fonts");
			case Environment.SpecialFolder.Templates:
				return Environment.ReadXdgUserDir(text3, text, "XDG_TEMPLATES_DIR", "Templates");
			case Environment.SpecialFolder.ApplicationData:
				return text3;
			case Environment.SpecialFolder.LocalApplicationData:
				return text2;
			case Environment.SpecialFolder.InternetCache:
				if (Environment.Platform == PlatformID.MacOSX)
				{
					return Path.Combine(text, "Library", "Caches");
				}
				return string.Empty;
			case Environment.SpecialFolder.CommonApplicationData:
				return "/usr/share";
			case Environment.SpecialFolder.ProgramFiles:
				if (Environment.Platform == PlatformID.MacOSX)
				{
					return "/Applications";
				}
				return string.Empty;
			case Environment.SpecialFolder.MyPictures:
				if (Environment.Platform == PlatformID.MacOSX)
				{
					return Path.Combine(text, "Pictures");
				}
				return Environment.ReadXdgUserDir(text3, text, "XDG_PICTURES_DIR", "Pictures");
			case Environment.SpecialFolder.UserProfile:
				return text;
			case Environment.SpecialFolder.CommonTemplates:
				return "/usr/share/templates";
			}
			throw new ArgumentException("Invalid SpecialFolder");
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x0005C4A3 File Offset: 0x0005A6A3
		[EnvironmentPermission(SecurityAction.Demand, Unrestricted = true)]
		public static string[] GetLogicalDrives()
		{
			return Environment.GetLogicalDrivesInternal();
		}

		// Token: 0x06001798 RID: 6040
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void internalBroadcastSettingChange();

		// Token: 0x06001799 RID: 6041 RVA: 0x0005C4AC File Offset: 0x0005A6AC
		public static string GetEnvironmentVariable(string variable, EnvironmentVariableTarget target)
		{
			switch (target)
			{
			case EnvironmentVariableTarget.Process:
				return Environment.GetEnvironmentVariable(variable);
			case EnvironmentVariableTarget.User:
				break;
			case EnvironmentVariableTarget.Machine:
			{
				new EnvironmentPermission(PermissionState.Unrestricted).Demand();
				if (!Environment.IsRunningOnWindows)
				{
					return null;
				}
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Environment"))
				{
					object value = registryKey.GetValue(variable);
					return (value == null) ? null : value.ToString();
				}
				break;
			}
			default:
				goto IL_00AC;
			}
			new EnvironmentPermission(PermissionState.Unrestricted).Demand();
			if (!Environment.IsRunningOnWindows)
			{
				return null;
			}
			using (RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("Environment", false))
			{
				object value2 = registryKey2.GetValue(variable);
				return (value2 == null) ? null : value2.ToString();
			}
			IL_00AC:
			throw new ArgumentException("target");
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x0005C590 File Offset: 0x0005A790
		public static IDictionary GetEnvironmentVariables(EnvironmentVariableTarget target)
		{
			IDictionary dictionary = new Hashtable();
			switch (target)
			{
			case EnvironmentVariableTarget.Process:
				return Environment.GetEnvironmentVariables();
			case EnvironmentVariableTarget.User:
				break;
			case EnvironmentVariableTarget.Machine:
			{
				new EnvironmentPermission(PermissionState.Unrestricted).Demand();
				if (!Environment.IsRunningOnWindows)
				{
					return dictionary;
				}
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Environment"))
				{
					foreach (string text in registryKey.GetValueNames())
					{
						dictionary.Add(text, registryKey.GetValue(text));
					}
					return dictionary;
				}
				break;
			}
			default:
				goto IL_00E0;
			}
			new EnvironmentPermission(PermissionState.Unrestricted).Demand();
			if (!Environment.IsRunningOnWindows)
			{
				return dictionary;
			}
			using (RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("Environment"))
			{
				foreach (string text2 in registryKey2.GetValueNames())
				{
					dictionary.Add(text2, registryKey2.GetValue(text2));
				}
				return dictionary;
			}
			IL_00E0:
			throw new ArgumentException("target");
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x0005C6A8 File Offset: 0x0005A8A8
		[EnvironmentPermission(SecurityAction.Demand, Unrestricted = true)]
		public static void SetEnvironmentVariable(string variable, string value)
		{
			Environment.SetEnvironmentVariable(variable, value, EnvironmentVariableTarget.Process);
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x0005C6B4 File Offset: 0x0005A8B4
		[EnvironmentPermission(SecurityAction.Demand, Unrestricted = true)]
		public static void SetEnvironmentVariable(string variable, string value, EnvironmentVariableTarget target)
		{
			if (variable == null)
			{
				throw new ArgumentNullException("variable");
			}
			if (variable == string.Empty)
			{
				throw new ArgumentException("String cannot be of zero length.", "variable");
			}
			if (variable.IndexOf('=') != -1)
			{
				throw new ArgumentException("Environment variable name cannot contain an equal character.", "variable");
			}
			if (variable[0] == '\0')
			{
				throw new ArgumentException("The first char in the string is the null character.", "variable");
			}
			switch (target)
			{
			case EnvironmentVariableTarget.Process:
				Environment.InternalSetEnvironmentVariable(variable, value);
				return;
			case EnvironmentVariableTarget.User:
				break;
			case EnvironmentVariableTarget.Machine:
			{
				if (!Environment.IsRunningOnWindows)
				{
					return;
				}
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Environment", true))
				{
					if (string.IsNullOrEmpty(value))
					{
						registryKey.DeleteValue(variable, false);
					}
					else
					{
						registryKey.SetValue(variable, value);
					}
					Environment.internalBroadcastSettingChange();
					return;
				}
				break;
			}
			default:
				goto IL_0106;
			}
			if (!Environment.IsRunningOnWindows)
			{
				return;
			}
			using (RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("Environment", true))
			{
				if (string.IsNullOrEmpty(value))
				{
					registryKey2.DeleteValue(variable, false);
				}
				else
				{
					registryKey2.SetValue(variable, value);
				}
				Environment.internalBroadcastSettingChange();
				return;
			}
			IL_0106:
			throw new ArgumentException("target");
		}

		// Token: 0x0600179D RID: 6045
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void InternalSetEnvironmentVariable(string variable, string value);

		// Token: 0x0600179E RID: 6046 RVA: 0x0002126B File Offset: 0x0001F46B
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		public static void FailFast(string message)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x0002126B File Offset: 0x0001F46B
		internal static void FailFast(string message, uint exitCode)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x0005C7F0 File Offset: 0x0005A9F0
		[SecurityCritical]
		public static void FailFast(string message, Exception exception)
		{
			throw new ExecutionEngineException(message, exception);
		}

		// Token: 0x060017A1 RID: 6049
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool GetIs64BitOperatingSystem();

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060017A2 RID: 6050 RVA: 0x0005C7F9 File Offset: 0x0005A9F9
		public static bool Is64BitOperatingSystem
		{
			get
			{
				return Environment.GetIs64BitOperatingSystem();
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060017A3 RID: 6051 RVA: 0x0005C800 File Offset: 0x0005AA00
		public static int SystemPageSize
		{
			get
			{
				return Environment.GetPageSize();
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060017A4 RID: 6052 RVA: 0x0005C807 File Offset: 0x0005AA07
		public static bool Is64BitProcess
		{
			get
			{
				return IntPtr.Size == 8;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060017A5 RID: 6053
		public static extern int ProcessorCount
		{
			[EnvironmentPermission(SecurityAction.Demand, Read = "NUMBER_OF_PROCESSORS")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060017A6 RID: 6054 RVA: 0x0005C811 File Offset: 0x0005AA11
		internal static bool IsRunningOnWindows
		{
			get
			{
				return Environment.Platform < PlatformID.Unix;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060017A7 RID: 6055 RVA: 0x0005C81C File Offset: 0x0005AA1C
		private static string GacPath
		{
			get
			{
				if (Environment.IsRunningOnWindows)
				{
					return Path.Combine(Path.Combine(new DirectoryInfo(Path.GetDirectoryName(typeof(int).Assembly.Location)).Parent.Parent.FullName, "mono"), "gac");
				}
				return Path.Combine(Path.Combine(Environment.internalGetGacPath(), "mono"), "gac");
			}
		}

		// Token: 0x060017A8 RID: 6056
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string internalGetGacPath();

		// Token: 0x060017A9 RID: 6057
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string[] GetLogicalDrivesInternal();

		// Token: 0x060017AA RID: 6058
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string[] GetEnvironmentVariableNames();

		// Token: 0x060017AB RID: 6059
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string GetMachineConfigPath();

		// Token: 0x060017AC RID: 6060
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string internalGetHome();

		// Token: 0x060017AD RID: 6061
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int GetPageSize();

		// Token: 0x060017AE RID: 6062
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string get_bundled_machine_config();

		// Token: 0x060017AF RID: 6063 RVA: 0x0005C88B File Offset: 0x0005AA8B
		internal static string GetBundledMachineConfig()
		{
			return Environment.get_bundled_machine_config();
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060017B0 RID: 6064 RVA: 0x0005C894 File Offset: 0x0005AA94
		internal static bool IsUnix
		{
			get
			{
				int platform = (int)Environment.Platform;
				return platform == 4 || platform == 128 || platform == 6;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x0005C8B9 File Offset: 0x0005AAB9
		internal static bool IsMacOS
		{
			get
			{
				return Environment.Platform == PlatformID.MacOSX;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060017B2 RID: 6066 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal static bool IsCLRHosted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x00002194 File Offset: 0x00000394
		internal static void TriggerCodeContractFailure(ContractFailureKind failureKind, string message, string condition, string exceptionAsString)
		{
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x0005C8C4 File Offset: 0x0005AAC4
		internal static string GetStackTrace(Exception e, bool needFileInfo)
		{
			StackTrace stackTrace;
			if (e == null)
			{
				stackTrace = new StackTrace(needFileInfo);
			}
			else
			{
				stackTrace = new StackTrace(e, needFileInfo);
			}
			return stackTrace.ToString(global::System.Diagnostics.StackTrace.TraceFormat.Normal);
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060017B5 RID: 6069 RVA: 0x00003B29 File Offset: 0x00001D29
		internal static bool IsWinRTSupported
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000C17 RID: 3095
		private const int mono_corlib_version = 1051100001;

		// Token: 0x04000C18 RID: 3096
		private static string nl;

		// Token: 0x04000C19 RID: 3097
		private static OperatingSystem os;

		// Token: 0x020001F8 RID: 504
		[ComVisible(true)]
		public enum SpecialFolder
		{
			// Token: 0x04000C1C RID: 3100
			MyDocuments = 5,
			// Token: 0x04000C1D RID: 3101
			Desktop = 0,
			// Token: 0x04000C1E RID: 3102
			MyComputer = 17,
			// Token: 0x04000C1F RID: 3103
			Programs = 2,
			// Token: 0x04000C20 RID: 3104
			Personal = 5,
			// Token: 0x04000C21 RID: 3105
			Favorites,
			// Token: 0x04000C22 RID: 3106
			Startup,
			// Token: 0x04000C23 RID: 3107
			Recent,
			// Token: 0x04000C24 RID: 3108
			SendTo,
			// Token: 0x04000C25 RID: 3109
			StartMenu = 11,
			// Token: 0x04000C26 RID: 3110
			MyMusic = 13,
			// Token: 0x04000C27 RID: 3111
			DesktopDirectory = 16,
			// Token: 0x04000C28 RID: 3112
			Templates = 21,
			// Token: 0x04000C29 RID: 3113
			ApplicationData = 26,
			// Token: 0x04000C2A RID: 3114
			LocalApplicationData = 28,
			// Token: 0x04000C2B RID: 3115
			InternetCache = 32,
			// Token: 0x04000C2C RID: 3116
			Cookies,
			// Token: 0x04000C2D RID: 3117
			History,
			// Token: 0x04000C2E RID: 3118
			CommonApplicationData,
			// Token: 0x04000C2F RID: 3119
			System = 37,
			// Token: 0x04000C30 RID: 3120
			ProgramFiles,
			// Token: 0x04000C31 RID: 3121
			MyPictures,
			// Token: 0x04000C32 RID: 3122
			CommonProgramFiles = 43,
			// Token: 0x04000C33 RID: 3123
			MyVideos = 14,
			// Token: 0x04000C34 RID: 3124
			NetworkShortcuts = 19,
			// Token: 0x04000C35 RID: 3125
			Fonts,
			// Token: 0x04000C36 RID: 3126
			CommonStartMenu = 22,
			// Token: 0x04000C37 RID: 3127
			CommonPrograms,
			// Token: 0x04000C38 RID: 3128
			CommonStartup,
			// Token: 0x04000C39 RID: 3129
			CommonDesktopDirectory,
			// Token: 0x04000C3A RID: 3130
			PrinterShortcuts = 27,
			// Token: 0x04000C3B RID: 3131
			Windows = 36,
			// Token: 0x04000C3C RID: 3132
			UserProfile = 40,
			// Token: 0x04000C3D RID: 3133
			SystemX86,
			// Token: 0x04000C3E RID: 3134
			ProgramFilesX86,
			// Token: 0x04000C3F RID: 3135
			CommonProgramFilesX86 = 44,
			// Token: 0x04000C40 RID: 3136
			CommonTemplates,
			// Token: 0x04000C41 RID: 3137
			CommonDocuments,
			// Token: 0x04000C42 RID: 3138
			CommonAdminTools,
			// Token: 0x04000C43 RID: 3139
			AdminTools,
			// Token: 0x04000C44 RID: 3140
			CommonMusic = 53,
			// Token: 0x04000C45 RID: 3141
			CommonPictures,
			// Token: 0x04000C46 RID: 3142
			CommonVideos,
			// Token: 0x04000C47 RID: 3143
			Resources,
			// Token: 0x04000C48 RID: 3144
			LocalizedResources,
			// Token: 0x04000C49 RID: 3145
			CommonOemLinks,
			// Token: 0x04000C4A RID: 3146
			CDBurning
		}

		// Token: 0x020001F9 RID: 505
		public enum SpecialFolderOption
		{
			// Token: 0x04000C4C RID: 3148
			None,
			// Token: 0x04000C4D RID: 3149
			DoNotVerify = 16384,
			// Token: 0x04000C4E RID: 3150
			Create = 32768
		}
	}
}
