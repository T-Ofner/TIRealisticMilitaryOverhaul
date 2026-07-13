using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace HarmonyLib
{
	// Token: 0x020001AA RID: 426
	public static class FileLog
	{
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x00017514 File Offset: 0x00015714
		// (set) Token: 0x0600072A RID: 1834 RVA: 0x0001751B File Offset: 0x0001571B
		public static StreamWriter LogWriter { get; set; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x00017524 File Offset: 0x00015724
		public static string LogPath
		{
			get
			{
				object obj = FileLog.fileLock;
				string logPath;
				lock (obj)
				{
					if (!FileLog._logPathInited)
					{
						FileLog._logPathInited = true;
						string environmentVariable = Environment.GetEnvironmentVariable("HARMONY_NO_LOG");
						if (!string.IsNullOrEmpty(environmentVariable))
						{
							return null;
						}
						FileLog._logPath = Environment.GetEnvironmentVariable("HARMONY_LOG_FILE");
						if (string.IsNullOrEmpty(FileLog._logPath))
						{
							string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
							Directory.CreateDirectory(folderPath);
							FileLog._logPath = Path.Combine(folderPath, "harmony.log.txt");
						}
					}
					logPath = FileLog._logPath;
				}
				return logPath;
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x000175C4 File Offset: 0x000157C4
		private static string IndentString()
		{
			return new string(FileLog.indentChar, FileLog.indentLevel);
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x000175D8 File Offset: 0x000157D8
		public static void ChangeIndent(int delta)
		{
			object obj = FileLog.fileLock;
			lock (obj)
			{
				FileLog.indentLevel = Math.Max(0, FileLog.indentLevel + delta);
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00017624 File Offset: 0x00015824
		public static void LogBuffered(string str)
		{
			object obj = FileLog.fileLock;
			lock (obj)
			{
				FileLog.buffer.Add(FileLog.IndentString() + str);
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00017674 File Offset: 0x00015874
		public static void LogBuffered(List<string> strings)
		{
			object obj = FileLog.fileLock;
			lock (obj)
			{
				FileLog.buffer.AddRange(strings);
			}
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x000176B8 File Offset: 0x000158B8
		public static List<string> GetBuffer(bool clear)
		{
			object obj = FileLog.fileLock;
			List<string> list2;
			lock (obj)
			{
				List<string> list = FileLog.buffer;
				if (clear)
				{
					FileLog.buffer = new List<string>();
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00017708 File Offset: 0x00015908
		public static void SetBuffer(List<string> buffer)
		{
			object obj = FileLog.fileLock;
			lock (obj)
			{
				FileLog.buffer = buffer;
			}
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00017748 File Offset: 0x00015948
		public static void FlushBuffer()
		{
			if (FileLog.LogWriter != null)
			{
				foreach (string text in FileLog.buffer)
				{
					FileLog.LogWriter.WriteLine(text);
				}
				FileLog.buffer.Clear();
				return;
			}
			if (FileLog.LogPath == null)
			{
				return;
			}
			object obj = FileLog.fileLock;
			lock (obj)
			{
				if (FileLog.buffer.Count > 0)
				{
					using (StreamWriter streamWriter = File.AppendText(FileLog.LogPath))
					{
						foreach (string text2 in FileLog.buffer)
						{
							streamWriter.WriteLine(text2);
						}
						FileLog.buffer.Clear();
					}
				}
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00017864 File Offset: 0x00015A64
		public static void Log(string str)
		{
			if (FileLog.LogWriter != null)
			{
				FileLog.LogWriter.WriteLine(FileLog.IndentString() + str);
				return;
			}
			if (FileLog.LogPath == null)
			{
				return;
			}
			object obj = FileLog.fileLock;
			lock (obj)
			{
				using (StreamWriter streamWriter = File.AppendText(FileLog.LogPath))
				{
					streamWriter.WriteLine(FileLog.IndentString() + str);
				}
			}
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x000178F4 File Offset: 0x00015AF4
		public static void Debug(string str)
		{
			if (Harmony.DEBUG)
			{
				FileLog.Log(str);
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00017904 File Offset: 0x00015B04
		public static void Reset()
		{
			object obj = FileLog.fileLock;
			lock (obj)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
				defaultInterpolatedStringHandler.AppendFormatted(Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
				defaultInterpolatedStringHandler.AppendFormatted<char>(Path.DirectorySeparatorChar);
				defaultInterpolatedStringHandler.AppendLiteral("harmony.log.txt");
				string text = defaultInterpolatedStringHandler.ToStringAndClear();
				File.Delete(text);
			}
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0001797C File Offset: 0x00015B7C
		public unsafe static void LogBytes(long ptr, int len)
		{
			object obj = FileLog.fileLock;
			lock (obj)
			{
				byte* ptr2 = ptr;
				string text = "";
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
				for (int i = 1; i <= len; i++)
				{
					if (text.Length == 0)
					{
						text = "#  ";
					}
					string text2 = text;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
					defaultInterpolatedStringHandler.AppendFormatted<byte>(*ptr2, "X2");
					defaultInterpolatedStringHandler.AppendLiteral(" ");
					text = text2 + defaultInterpolatedStringHandler.ToStringAndClear();
					if (i > 1 || len == 1)
					{
						if (i % 8 == 0 || i == len)
						{
							FileLog.Log(text);
							text = "";
						}
						else if (i % 4 == 0)
						{
							text += " ";
						}
					}
					ptr2++;
				}
				byte[] array = new byte[len];
				Marshal.Copy((IntPtr)ptr, array, 0, len);
				MD5 md = MD5.Create();
				byte[] array2 = md.ComputeHash(array);
				StringBuilder stringBuilder = new StringBuilder();
				for (int j = 0; j < array2.Length; j++)
				{
					stringBuilder.Append(array2[j].ToString("X2"));
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
				defaultInterpolatedStringHandler.AppendLiteral("HASH: ");
				defaultInterpolatedStringHandler.AppendFormatted<StringBuilder>(stringBuilder);
				FileLog.Log(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}

		// Token: 0x04000228 RID: 552
		private static readonly object fileLock = new object();

		// Token: 0x04000229 RID: 553
		private static bool _logPathInited;

		// Token: 0x0400022A RID: 554
		private static string _logPath;

		// Token: 0x0400022C RID: 556
		public static char indentChar = '\t';

		// Token: 0x0400022D RID: 557
		public static int indentLevel = 0;

		// Token: 0x0400022E RID: 558
		private static List<string> buffer = new List<string>();
	}
}
