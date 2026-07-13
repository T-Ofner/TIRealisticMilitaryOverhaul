using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Text;

namespace System.IO
{
	// Token: 0x020003D0 RID: 976
	[ComVisible(true)]
	public static class File
	{
		// Token: 0x06002DDC RID: 11740 RVA: 0x000A3D2C File Offset: 0x000A1F2C
		public static void AppendAllText(string path, string contents)
		{
			using (TextWriter textWriter = new StreamWriter(path, true))
			{
				textWriter.Write(contents);
			}
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x000A3D64 File Offset: 0x000A1F64
		public static void AppendAllText(string path, string contents, Encoding encoding)
		{
			using (TextWriter textWriter = new StreamWriter(path, true, encoding))
			{
				textWriter.Write(contents);
			}
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x000A3DA0 File Offset: 0x000A1FA0
		public static StreamWriter AppendText(string path)
		{
			return new StreamWriter(path, true);
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x000A3DA9 File Offset: 0x000A1FA9
		public static void Copy(string sourceFileName, string destFileName)
		{
			File.Copy(sourceFileName, destFileName, false);
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x000A3DB4 File Offset: 0x000A1FB4
		public static void Copy(string sourceFileName, string destFileName, bool overwrite)
		{
			if (sourceFileName == null)
			{
				throw new ArgumentNullException("sourceFileName");
			}
			if (destFileName == null)
			{
				throw new ArgumentNullException("destFileName");
			}
			if (sourceFileName.Length == 0)
			{
				throw new ArgumentException("An empty file name is not valid.", "sourceFileName");
			}
			if (sourceFileName.Trim().Length == 0 || sourceFileName.IndexOfAny(Path.InvalidPathChars) != -1)
			{
				throw new ArgumentException("The file name is not valid.");
			}
			if (destFileName.Length == 0)
			{
				throw new ArgumentException("An empty file name is not valid.", "destFileName");
			}
			if (destFileName.Trim().Length == 0 || destFileName.IndexOfAny(Path.InvalidPathChars) != -1)
			{
				throw new ArgumentException("The file name is not valid.");
			}
			MonoIOError monoIOError;
			if (!MonoIO.Exists(sourceFileName, out monoIOError))
			{
				throw new FileNotFoundException(Locale.GetText("{0} does not exist", new object[] { sourceFileName }), sourceFileName);
			}
			if ((File.GetAttributes(sourceFileName) & FileAttributes.Directory) == FileAttributes.Directory)
			{
				throw new ArgumentException(Locale.GetText("{0} is a directory", new object[] { sourceFileName }));
			}
			if (MonoIO.Exists(destFileName, out monoIOError))
			{
				if ((File.GetAttributes(destFileName) & FileAttributes.Directory) == FileAttributes.Directory)
				{
					throw new ArgumentException(Locale.GetText("{0} is a directory", new object[] { destFileName }));
				}
				if (!overwrite)
				{
					throw new IOException(Locale.GetText("{0} already exists", new object[] { destFileName }));
				}
			}
			string directoryName = Path.GetDirectoryName(destFileName);
			if (directoryName != string.Empty && !Directory.Exists(directoryName))
			{
				throw new DirectoryNotFoundException(Locale.GetText("Destination directory not found: {0}", new object[] { directoryName }));
			}
			if (!MonoIO.CopyFile(sourceFileName, destFileName, overwrite, out monoIOError))
			{
				throw MonoIO.GetException(Locale.GetText("{0}\" or \"{1}", new object[] { sourceFileName, destFileName }), monoIOError);
			}
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x000A3F54 File Offset: 0x000A2154
		internal static string InternalCopy(string sourceFileName, string destFileName, bool overwrite, bool checkHost)
		{
			string fullPathInternal = Path.GetFullPathInternal(sourceFileName);
			string fullPathInternal2 = Path.GetFullPathInternal(destFileName);
			MonoIOError monoIOError;
			if (!MonoIO.CopyFile(fullPathInternal, fullPathInternal2, overwrite, out monoIOError))
			{
				throw MonoIO.GetException(Locale.GetText("{0}\" or \"{1}", new object[] { sourceFileName, destFileName }), monoIOError);
			}
			return fullPathInternal2;
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x000A3F99 File Offset: 0x000A2199
		public static FileStream Create(string path)
		{
			return File.Create(path, 8192);
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x000A3FA6 File Offset: 0x000A21A6
		public static FileStream Create(string path, int bufferSize)
		{
			return new FileStream(path, FileMode.Create, FileAccess.ReadWrite, FileShare.None, bufferSize);
		}

		// Token: 0x06002DE4 RID: 11748 RVA: 0x000A3FB2 File Offset: 0x000A21B2
		[MonoLimitation("FileOptions are ignored")]
		public static FileStream Create(string path, int bufferSize, FileOptions options)
		{
			return new FileStream(path, FileMode.Create, FileAccess.ReadWrite, FileShare.None, bufferSize, options);
		}

		// Token: 0x06002DE5 RID: 11749 RVA: 0x000A3FB2 File Offset: 0x000A21B2
		[MonoLimitation("FileOptions and FileSecurity are ignored")]
		public static FileStream Create(string path, int bufferSize, FileOptions options, FileSecurity fileSecurity)
		{
			return new FileStream(path, FileMode.Create, FileAccess.ReadWrite, FileShare.None, bufferSize, options);
		}

		// Token: 0x06002DE6 RID: 11750 RVA: 0x000A3FBF File Offset: 0x000A21BF
		public static StreamWriter CreateText(string path)
		{
			return new StreamWriter(path, false);
		}

		// Token: 0x06002DE7 RID: 11751 RVA: 0x000A3FC8 File Offset: 0x000A21C8
		public static void Delete(string path)
		{
			Path.Validate(path);
			if (Directory.Exists(path))
			{
				throw new UnauthorizedAccessException(Locale.GetText("{0} is a directory", new object[] { path }));
			}
			string directoryName = Path.GetDirectoryName(path);
			if (directoryName != string.Empty && !Directory.Exists(directoryName))
			{
				throw new DirectoryNotFoundException(Locale.GetText("Could not find a part of the path \"{0}\".", new object[] { path }));
			}
			MonoIOError monoIOError;
			if (!MonoIO.DeleteFile(path, out monoIOError) && monoIOError != MonoIOError.ERROR_FILE_NOT_FOUND)
			{
				throw MonoIO.GetException(path, monoIOError);
			}
		}

		// Token: 0x06002DE8 RID: 11752 RVA: 0x000A404C File Offset: 0x000A224C
		public static bool Exists(string path)
		{
			MonoIOError monoIOError;
			return !string.IsNullOrWhiteSpace(path) && path.IndexOfAny(Path.InvalidPathChars) < 0 && SecurityManager.CheckElevatedPermissions() && MonoIO.ExistsFile(path, out monoIOError);
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x000A4082 File Offset: 0x000A2282
		public static FileSecurity GetAccessControl(string path)
		{
			return File.GetAccessControl(path, AccessControlSections.Access | AccessControlSections.Owner | AccessControlSections.Group);
		}

		// Token: 0x06002DEA RID: 11754 RVA: 0x000A408C File Offset: 0x000A228C
		public static FileSecurity GetAccessControl(string path, AccessControlSections includeSections)
		{
			return new FileSecurity(path, includeSections);
		}

		// Token: 0x06002DEB RID: 11755 RVA: 0x000A4098 File Offset: 0x000A2298
		public static FileAttributes GetAttributes(string path)
		{
			Path.Validate(path);
			MonoIOError monoIOError;
			FileAttributes fileAttributes = MonoIO.GetFileAttributes(path, out monoIOError);
			if (monoIOError != MonoIOError.ERROR_SUCCESS)
			{
				throw MonoIO.GetException(path, monoIOError);
			}
			return fileAttributes;
		}

		// Token: 0x06002DEC RID: 11756 RVA: 0x000A40C0 File Offset: 0x000A22C0
		public static DateTime GetCreationTime(string path)
		{
			Path.Validate(path);
			MonoIOStat monoIOStat;
			MonoIOError monoIOError;
			if (MonoIO.GetFileStat(path, out monoIOStat, out monoIOError))
			{
				return DateTime.FromFileTime(monoIOStat.CreationTime);
			}
			if (monoIOError == MonoIOError.ERROR_PATH_NOT_FOUND || monoIOError == MonoIOError.ERROR_FILE_NOT_FOUND)
			{
				return File.DefaultLocalFileTime;
			}
			throw new IOException(path);
		}

		// Token: 0x06002DED RID: 11757 RVA: 0x000A4100 File Offset: 0x000A2300
		public static DateTime GetCreationTimeUtc(string path)
		{
			return File.GetCreationTime(path).ToUniversalTime();
		}

		// Token: 0x06002DEE RID: 11758 RVA: 0x000A411C File Offset: 0x000A231C
		public static DateTime GetLastAccessTime(string path)
		{
			Path.Validate(path);
			MonoIOStat monoIOStat;
			MonoIOError monoIOError;
			if (MonoIO.GetFileStat(path, out monoIOStat, out monoIOError))
			{
				return DateTime.FromFileTime(monoIOStat.LastAccessTime);
			}
			if (monoIOError == MonoIOError.ERROR_PATH_NOT_FOUND || monoIOError == MonoIOError.ERROR_FILE_NOT_FOUND)
			{
				return File.DefaultLocalFileTime;
			}
			throw new IOException(path);
		}

		// Token: 0x06002DEF RID: 11759 RVA: 0x000A415C File Offset: 0x000A235C
		public static DateTime GetLastAccessTimeUtc(string path)
		{
			return File.GetLastAccessTime(path).ToUniversalTime();
		}

		// Token: 0x06002DF0 RID: 11760 RVA: 0x000A4178 File Offset: 0x000A2378
		public static DateTime GetLastWriteTime(string path)
		{
			Path.Validate(path);
			MonoIOStat monoIOStat;
			MonoIOError monoIOError;
			if (MonoIO.GetFileStat(path, out monoIOStat, out monoIOError))
			{
				return DateTime.FromFileTime(monoIOStat.LastWriteTime);
			}
			if (monoIOError == MonoIOError.ERROR_PATH_NOT_FOUND || monoIOError == MonoIOError.ERROR_FILE_NOT_FOUND)
			{
				return File.DefaultLocalFileTime;
			}
			throw new IOException(path);
		}

		// Token: 0x06002DF1 RID: 11761 RVA: 0x000A41B8 File Offset: 0x000A23B8
		public static DateTime GetLastWriteTimeUtc(string path)
		{
			return File.GetLastWriteTime(path).ToUniversalTime();
		}

		// Token: 0x06002DF2 RID: 11762 RVA: 0x000A41D4 File Offset: 0x000A23D4
		public static void Move(string sourceFileName, string destFileName)
		{
			if (sourceFileName == null)
			{
				throw new ArgumentNullException("sourceFileName");
			}
			if (destFileName == null)
			{
				throw new ArgumentNullException("destFileName");
			}
			if (sourceFileName.Length == 0)
			{
				throw new ArgumentException("An empty file name is not valid.", "sourceFileName");
			}
			if (sourceFileName.Trim().Length == 0 || sourceFileName.IndexOfAny(Path.InvalidPathChars) != -1)
			{
				throw new ArgumentException("The file name is not valid.");
			}
			if (destFileName.Length == 0)
			{
				throw new ArgumentException("An empty file name is not valid.", "destFileName");
			}
			if (destFileName.Trim().Length == 0 || destFileName.IndexOfAny(Path.InvalidPathChars) != -1)
			{
				throw new ArgumentException("The file name is not valid.");
			}
			MonoIOError monoIOError;
			if (!MonoIO.Exists(sourceFileName, out monoIOError))
			{
				throw new FileNotFoundException(Locale.GetText("{0} does not exist", new object[] { sourceFileName }), sourceFileName);
			}
			string directoryName = Path.GetDirectoryName(destFileName);
			if (directoryName != string.Empty && !Directory.Exists(directoryName))
			{
				throw new DirectoryNotFoundException(Locale.GetText("Could not find a part of the path."));
			}
			if (MonoIO.MoveFile(sourceFileName, destFileName, out monoIOError))
			{
				return;
			}
			if (monoIOError == MonoIOError.ERROR_ALREADY_EXISTS)
			{
				throw MonoIO.GetException(monoIOError);
			}
			if (monoIOError == MonoIOError.ERROR_SHARING_VIOLATION)
			{
				throw MonoIO.GetException(sourceFileName, monoIOError);
			}
			throw MonoIO.GetException(monoIOError);
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x000A42F8 File Offset: 0x000A24F8
		public static FileStream Open(string path, FileMode mode)
		{
			return new FileStream(path, mode, (mode == FileMode.Append) ? FileAccess.Write : FileAccess.ReadWrite, FileShare.None);
		}

		// Token: 0x06002DF4 RID: 11764 RVA: 0x000A430A File Offset: 0x000A250A
		public static FileStream Open(string path, FileMode mode, FileAccess access)
		{
			return new FileStream(path, mode, access, FileShare.None);
		}

		// Token: 0x06002DF5 RID: 11765 RVA: 0x000A4315 File Offset: 0x000A2515
		public static FileStream Open(string path, FileMode mode, FileAccess access, FileShare share)
		{
			return new FileStream(path, mode, access, share);
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x000A4320 File Offset: 0x000A2520
		public static FileStream OpenRead(string path)
		{
			return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		}

		// Token: 0x06002DF7 RID: 11767 RVA: 0x000A432B File Offset: 0x000A252B
		public static StreamReader OpenText(string path)
		{
			return new StreamReader(path);
		}

		// Token: 0x06002DF8 RID: 11768 RVA: 0x000A4333 File Offset: 0x000A2533
		public static FileStream OpenWrite(string path)
		{
			return new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x000A433E File Offset: 0x000A253E
		public static void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName)
		{
			File.Replace(sourceFileName, destinationFileName, destinationBackupFileName, false);
		}

		// Token: 0x06002DFA RID: 11770 RVA: 0x000A434C File Offset: 0x000A254C
		public static void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors)
		{
			if (sourceFileName == null)
			{
				throw new ArgumentNullException("sourceFileName");
			}
			if (destinationFileName == null)
			{
				throw new ArgumentNullException("destinationFileName");
			}
			if (sourceFileName.Trim().Length == 0 || sourceFileName.IndexOfAny(Path.InvalidPathChars) != -1)
			{
				throw new ArgumentException("sourceFileName");
			}
			if (destinationFileName.Trim().Length == 0 || destinationFileName.IndexOfAny(Path.InvalidPathChars) != -1)
			{
				throw new ArgumentException("destinationFileName");
			}
			string fullPath = Path.GetFullPath(sourceFileName);
			string fullPath2 = Path.GetFullPath(destinationFileName);
			MonoIOError monoIOError;
			if (MonoIO.ExistsDirectory(fullPath, out monoIOError))
			{
				throw new IOException(Locale.GetText("{0} is a directory", new object[] { sourceFileName }));
			}
			if (MonoIO.ExistsDirectory(fullPath2, out monoIOError))
			{
				throw new IOException(Locale.GetText("{0} is a directory", new object[] { destinationFileName }));
			}
			if (!File.Exists(fullPath))
			{
				throw new FileNotFoundException(Locale.GetText("{0} does not exist", new object[] { sourceFileName }), sourceFileName);
			}
			if (!File.Exists(fullPath2))
			{
				throw new FileNotFoundException(Locale.GetText("{0} does not exist", new object[] { destinationFileName }), destinationFileName);
			}
			if (fullPath == fullPath2)
			{
				throw new IOException(Locale.GetText("Source and destination arguments are the same file."));
			}
			string text = null;
			if (destinationBackupFileName != null)
			{
				if (destinationBackupFileName.Trim().Length == 0 || destinationBackupFileName.IndexOfAny(Path.InvalidPathChars) != -1)
				{
					throw new ArgumentException("destinationBackupFileName");
				}
				text = Path.GetFullPath(destinationBackupFileName);
				if (MonoIO.ExistsDirectory(text, out monoIOError))
				{
					throw new IOException(Locale.GetText("{0} is a directory", new object[] { destinationBackupFileName }));
				}
				if (fullPath == text)
				{
					throw new IOException(Locale.GetText("Source and backup arguments are the same file."));
				}
				if (fullPath2 == text)
				{
					throw new IOException(Locale.GetText("Destination and backup arguments are the same file."));
				}
			}
			if ((File.GetAttributes(fullPath2) & FileAttributes.ReadOnly) != (FileAttributes)0)
			{
				throw MonoIO.GetException(MonoIOError.ERROR_ACCESS_DENIED);
			}
			if (!MonoIO.ReplaceFile(fullPath, fullPath2, text, ignoreMetadataErrors, out monoIOError))
			{
				throw MonoIO.GetException(monoIOError);
			}
		}

		// Token: 0x06002DFB RID: 11771 RVA: 0x000A4526 File Offset: 0x000A2726
		public static void SetAccessControl(string path, FileSecurity fileSecurity)
		{
			if (fileSecurity == null)
			{
				throw new ArgumentNullException("fileSecurity");
			}
			fileSecurity.PersistModifications(path);
		}

		// Token: 0x06002DFC RID: 11772 RVA: 0x000A4540 File Offset: 0x000A2740
		public static void SetAttributes(string path, FileAttributes fileAttributes)
		{
			Path.Validate(path);
			MonoIOError monoIOError;
			if (!MonoIO.SetFileAttributes(path, fileAttributes, out monoIOError))
			{
				throw MonoIO.GetException(path, monoIOError);
			}
		}

		// Token: 0x06002DFD RID: 11773 RVA: 0x000A4568 File Offset: 0x000A2768
		public static void SetCreationTime(string path, DateTime creationTime)
		{
			Path.Validate(path);
			MonoIOError monoIOError;
			if (!MonoIO.Exists(path, out monoIOError))
			{
				throw MonoIO.GetException(path, monoIOError);
			}
			if (!MonoIO.SetCreationTime(path, creationTime, out monoIOError))
			{
				throw MonoIO.GetException(path, monoIOError);
			}
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x000A45A0 File Offset: 0x000A27A0
		public static void SetCreationTimeUtc(string path, DateTime creationTimeUtc)
		{
			File.SetCreationTime(path, creationTimeUtc.ToLocalTime());
		}

		// Token: 0x06002DFF RID: 11775 RVA: 0x000A45B0 File Offset: 0x000A27B0
		public static void SetLastAccessTime(string path, DateTime lastAccessTime)
		{
			Path.Validate(path);
			MonoIOError monoIOError;
			if (!MonoIO.Exists(path, out monoIOError))
			{
				throw MonoIO.GetException(path, monoIOError);
			}
			if (!MonoIO.SetLastAccessTime(path, lastAccessTime, out monoIOError))
			{
				throw MonoIO.GetException(path, monoIOError);
			}
		}

		// Token: 0x06002E00 RID: 11776 RVA: 0x000A45E8 File Offset: 0x000A27E8
		public static void SetLastAccessTimeUtc(string path, DateTime lastAccessTimeUtc)
		{
			File.SetLastAccessTime(path, lastAccessTimeUtc.ToLocalTime());
		}

		// Token: 0x06002E01 RID: 11777 RVA: 0x000A45F8 File Offset: 0x000A27F8
		public static void SetLastWriteTime(string path, DateTime lastWriteTime)
		{
			Path.Validate(path);
			MonoIOError monoIOError;
			if (!MonoIO.Exists(path, out monoIOError))
			{
				throw MonoIO.GetException(path, monoIOError);
			}
			if (!MonoIO.SetLastWriteTime(path, lastWriteTime, out monoIOError))
			{
				throw MonoIO.GetException(path, monoIOError);
			}
		}

		// Token: 0x06002E02 RID: 11778 RVA: 0x000A4630 File Offset: 0x000A2830
		public static void SetLastWriteTimeUtc(string path, DateTime lastWriteTimeUtc)
		{
			File.SetLastWriteTime(path, lastWriteTimeUtc.ToLocalTime());
		}

		// Token: 0x06002E03 RID: 11779 RVA: 0x000A4640 File Offset: 0x000A2840
		public static byte[] ReadAllBytes(string path)
		{
			byte[] array2;
			using (FileStream fileStream = File.OpenRead(path))
			{
				long length = fileStream.Length;
				if (length > 2147483647L)
				{
					throw new IOException("Reading more than 2GB with this call is not supported");
				}
				int num = 0;
				int i = (int)length;
				byte[] array = new byte[length];
				while (i > 0)
				{
					int num2 = fileStream.Read(array, num, i);
					if (num2 == 0)
					{
						throw new IOException("Unexpected end of stream");
					}
					num += num2;
					i -= num2;
				}
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x000A46C8 File Offset: 0x000A28C8
		public static string[] ReadAllLines(string path)
		{
			string[] array;
			using (StreamReader streamReader = File.OpenText(path))
			{
				array = File.ReadAllLines(streamReader);
			}
			return array;
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x000A4700 File Offset: 0x000A2900
		public static string[] ReadAllLines(string path, Encoding encoding)
		{
			string[] array;
			using (StreamReader streamReader = new StreamReader(path, encoding))
			{
				array = File.ReadAllLines(streamReader);
			}
			return array;
		}

		// Token: 0x06002E06 RID: 11782 RVA: 0x000A473C File Offset: 0x000A293C
		private static string[] ReadAllLines(StreamReader reader)
		{
			List<string> list = new List<string>();
			while (!reader.EndOfStream)
			{
				list.Add(reader.ReadLine());
			}
			return list.ToArray();
		}

		// Token: 0x06002E07 RID: 11783 RVA: 0x000A476C File Offset: 0x000A296C
		public static string ReadAllText(string path)
		{
			string text;
			using (StreamReader streamReader = new StreamReader(path))
			{
				text = streamReader.ReadToEnd();
			}
			return text;
		}

		// Token: 0x06002E08 RID: 11784 RVA: 0x000A47A4 File Offset: 0x000A29A4
		public static string ReadAllText(string path, Encoding encoding)
		{
			string text;
			using (StreamReader streamReader = new StreamReader(path, encoding))
			{
				text = streamReader.ReadToEnd();
			}
			return text;
		}

		// Token: 0x06002E09 RID: 11785 RVA: 0x000A47E0 File Offset: 0x000A29E0
		public static void WriteAllBytes(string path, byte[] bytes)
		{
			using (Stream stream = File.Create(path))
			{
				stream.Write(bytes, 0, bytes.Length);
			}
		}

		// Token: 0x06002E0A RID: 11786 RVA: 0x000A481C File Offset: 0x000A2A1C
		public static void WriteAllLines(string path, string[] contents)
		{
			using (StreamWriter streamWriter = new StreamWriter(path))
			{
				File.WriteAllLines(streamWriter, contents);
			}
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x000A4854 File Offset: 0x000A2A54
		public static void WriteAllLines(string path, string[] contents, Encoding encoding)
		{
			using (StreamWriter streamWriter = new StreamWriter(path, false, encoding))
			{
				File.WriteAllLines(streamWriter, contents);
			}
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x000A4890 File Offset: 0x000A2A90
		private static void WriteAllLines(StreamWriter writer, string[] contents)
		{
			foreach (string text in contents)
			{
				writer.WriteLine(text);
			}
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x000A48B8 File Offset: 0x000A2AB8
		public static void WriteAllText(string path, string contents)
		{
			File.WriteAllText(path, contents, EncodingHelper.UTF8Unmarked);
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x000A48C8 File Offset: 0x000A2AC8
		public static void WriteAllText(string path, string contents, Encoding encoding)
		{
			using (StreamWriter streamWriter = new StreamWriter(path, false, encoding))
			{
				streamWriter.Write(contents);
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06002E0F RID: 11791 RVA: 0x000A4904 File Offset: 0x000A2B04
		private static DateTime DefaultLocalFileTime
		{
			get
			{
				if (File.defaultLocalFileTime == null)
				{
					File.defaultLocalFileTime = new DateTime?(new DateTime(1601, 1, 1).ToLocalTime());
				}
				return File.defaultLocalFileTime.Value;
			}
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x000A4945 File Offset: 0x000A2B45
		[MonoLimitation("File encryption isn't supported (even on NTFS).")]
		public static void Encrypt(string path)
		{
			throw new NotSupportedException(Locale.GetText("File encryption isn't supported on any file system."));
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x000A4945 File Offset: 0x000A2B45
		[MonoLimitation("File encryption isn't supported (even on NTFS).")]
		public static void Decrypt(string path)
		{
			throw new NotSupportedException(Locale.GetText("File encryption isn't supported on any file system."));
		}

		// Token: 0x06002E12 RID: 11794 RVA: 0x000A4956 File Offset: 0x000A2B56
		public static IEnumerable<string> ReadLines(string path)
		{
			return File.ReadLines(File.OpenText(path));
		}

		// Token: 0x06002E13 RID: 11795 RVA: 0x000A4963 File Offset: 0x000A2B63
		public static IEnumerable<string> ReadLines(string path, Encoding encoding)
		{
			return File.ReadLines(new StreamReader(path, encoding));
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x000A4971 File Offset: 0x000A2B71
		private static IEnumerable<string> ReadLines(StreamReader reader)
		{
			using (reader)
			{
				string s;
				while ((s = reader.ReadLine()) != null)
				{
					yield return s;
				}
				s = null;
			}
			StreamReader streamReader = null;
			yield break;
			yield break;
		}

		// Token: 0x06002E15 RID: 11797 RVA: 0x000A4984 File Offset: 0x000A2B84
		public static void AppendAllLines(string path, IEnumerable<string> contents)
		{
			Path.Validate(path);
			if (contents == null)
			{
				return;
			}
			using (TextWriter textWriter = new StreamWriter(path, true))
			{
				foreach (string text in contents)
				{
					textWriter.WriteLine(text);
				}
			}
		}

		// Token: 0x06002E16 RID: 11798 RVA: 0x000A49F4 File Offset: 0x000A2BF4
		public static void AppendAllLines(string path, IEnumerable<string> contents, Encoding encoding)
		{
			Path.Validate(path);
			if (contents == null)
			{
				return;
			}
			using (TextWriter textWriter = new StreamWriter(path, true, encoding))
			{
				foreach (string text in contents)
				{
					textWriter.WriteLine(text);
				}
			}
		}

		// Token: 0x06002E17 RID: 11799 RVA: 0x000A4A68 File Offset: 0x000A2C68
		public static void WriteAllLines(string path, IEnumerable<string> contents)
		{
			Path.Validate(path);
			if (contents == null)
			{
				return;
			}
			using (TextWriter textWriter = new StreamWriter(path, false))
			{
				foreach (string text in contents)
				{
					textWriter.WriteLine(text);
				}
			}
		}

		// Token: 0x06002E18 RID: 11800 RVA: 0x000A4AD8 File Offset: 0x000A2CD8
		public static void WriteAllLines(string path, IEnumerable<string> contents, Encoding encoding)
		{
			Path.Validate(path);
			if (contents == null)
			{
				return;
			}
			using (TextWriter textWriter = new StreamWriter(path, false, encoding))
			{
				foreach (string text in contents)
				{
					textWriter.WriteLine(text);
				}
			}
		}

		// Token: 0x06002E19 RID: 11801 RVA: 0x000A4B4C File Offset: 0x000A2D4C
		internal static int FillAttributeInfo(string path, ref MonoIOStat data, bool tryagain, bool returnErrorOnNotFound)
		{
			if (tryagain)
			{
				throw new NotImplementedException();
			}
			MonoIOError monoIOError;
			MonoIO.GetFileStat(path, out data, out monoIOError);
			if (!returnErrorOnNotFound && (monoIOError == MonoIOError.ERROR_FILE_NOT_FOUND || monoIOError == MonoIOError.ERROR_PATH_NOT_FOUND || monoIOError == MonoIOError.ERROR_NOT_READY))
			{
				data = default(MonoIOStat);
				data.fileAttributes = (FileAttributes)(-1);
				return 0;
			}
			return (int)monoIOError;
		}

		// Token: 0x040017C3 RID: 6083
		private static DateTime? defaultLocalFileTime;
	}
}
