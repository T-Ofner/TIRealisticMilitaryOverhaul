using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Permissions;

namespace System.IO
{
	// Token: 0x0200038D RID: 909
	[ComVisible(true)]
	public static class Directory
	{
		// Token: 0x06002A41 RID: 10817 RVA: 0x000978D2 File Offset: 0x00095AD2
		public static string[] GetFiles(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			return Directory.InternalGetFiles(path, "*", SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002A42 RID: 10818 RVA: 0x000978EE File Offset: 0x00095AEE
		public static string[] GetFiles(string path, string searchPattern)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			return Directory.InternalGetFiles(path, searchPattern, SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002A43 RID: 10819 RVA: 0x00097914 File Offset: 0x00095B14
		public static string[] GetFiles(string path, string searchPattern, SearchOption searchOption)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchOption != SearchOption.TopDirectoryOnly && searchOption != SearchOption.AllDirectories)
			{
				throw new ArgumentOutOfRangeException("searchOption", Environment.GetResourceString("Enum value was out of legal range."));
			}
			return Directory.InternalGetFiles(path, searchPattern, searchOption);
		}

		// Token: 0x06002A44 RID: 10820 RVA: 0x00097961 File Offset: 0x00095B61
		private static string[] InternalGetFiles(string path, string searchPattern, SearchOption searchOption)
		{
			return Directory.InternalGetFileDirectoryNames(path, path, searchPattern, true, false, searchOption, true);
		}

		// Token: 0x06002A45 RID: 10821 RVA: 0x0009796F File Offset: 0x00095B6F
		[SecurityCritical]
		internal static string[] UnsafeGetFiles(string path, string searchPattern, SearchOption searchOption)
		{
			return Directory.InternalGetFileDirectoryNames(path, path, searchPattern, true, false, searchOption, false);
		}

		// Token: 0x06002A46 RID: 10822 RVA: 0x0009797D File Offset: 0x00095B7D
		public static string[] GetDirectories(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			return Directory.InternalGetDirectories(path, "*", SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002A47 RID: 10823 RVA: 0x00097999 File Offset: 0x00095B99
		public static string[] GetDirectories(string path, string searchPattern)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			return Directory.InternalGetDirectories(path, searchPattern, SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002A48 RID: 10824 RVA: 0x000979C0 File Offset: 0x00095BC0
		public static string[] GetDirectories(string path, string searchPattern, SearchOption searchOption)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchOption != SearchOption.TopDirectoryOnly && searchOption != SearchOption.AllDirectories)
			{
				throw new ArgumentOutOfRangeException("searchOption", Environment.GetResourceString("Enum value was out of legal range."));
			}
			return Directory.InternalGetDirectories(path, searchPattern, searchOption);
		}

		// Token: 0x06002A49 RID: 10825 RVA: 0x00097A0D File Offset: 0x00095C0D
		private static string[] InternalGetDirectories(string path, string searchPattern, SearchOption searchOption)
		{
			return Directory.InternalGetFileDirectoryNames(path, path, searchPattern, false, true, searchOption, true);
		}

		// Token: 0x06002A4A RID: 10826 RVA: 0x00097A1B File Offset: 0x00095C1B
		[SecurityCritical]
		internal static string[] UnsafeGetDirectories(string path, string searchPattern, SearchOption searchOption)
		{
			return Directory.InternalGetFileDirectoryNames(path, path, searchPattern, false, true, searchOption, false);
		}

		// Token: 0x06002A4B RID: 10827 RVA: 0x00097A29 File Offset: 0x00095C29
		public static string[] GetFileSystemEntries(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			return Directory.InternalGetFileSystemEntries(path, "*", SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002A4C RID: 10828 RVA: 0x00097A45 File Offset: 0x00095C45
		public static string[] GetFileSystemEntries(string path, string searchPattern)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			return Directory.InternalGetFileSystemEntries(path, searchPattern, SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002A4D RID: 10829 RVA: 0x00097A6C File Offset: 0x00095C6C
		public static string[] GetFileSystemEntries(string path, string searchPattern, SearchOption searchOption)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchOption != SearchOption.TopDirectoryOnly && searchOption != SearchOption.AllDirectories)
			{
				throw new ArgumentOutOfRangeException("searchOption", Environment.GetResourceString("Enum value was out of legal range."));
			}
			return Directory.InternalGetFileSystemEntries(path, searchPattern, searchOption);
		}

		// Token: 0x06002A4E RID: 10830 RVA: 0x00097AB9 File Offset: 0x00095CB9
		private static string[] InternalGetFileSystemEntries(string path, string searchPattern, SearchOption searchOption)
		{
			return Directory.InternalGetFileDirectoryNames(path, path, searchPattern, true, true, searchOption, true);
		}

		// Token: 0x06002A4F RID: 10831 RVA: 0x00097AC7 File Offset: 0x00095CC7
		internal static string[] InternalGetFileDirectoryNames(string path, string userPathOriginal, string searchPattern, bool includeFiles, bool includeDirs, SearchOption searchOption, bool checkHost)
		{
			return new List<string>(FileSystemEnumerableFactory.CreateFileNameIterator(path, userPathOriginal, searchPattern, includeFiles, includeDirs, searchOption, checkHost)).ToArray();
		}

		// Token: 0x06002A50 RID: 10832 RVA: 0x00097AE2 File Offset: 0x00095CE2
		public static IEnumerable<string> EnumerateDirectories(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			return Directory.InternalEnumerateDirectories(path, "*", SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002A51 RID: 10833 RVA: 0x00097AFE File Offset: 0x00095CFE
		public static IEnumerable<string> EnumerateDirectories(string path, string searchPattern)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			return Directory.InternalEnumerateDirectories(path, searchPattern, SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002A52 RID: 10834 RVA: 0x00097B24 File Offset: 0x00095D24
		public static IEnumerable<string> EnumerateDirectories(string path, string searchPattern, SearchOption searchOption)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchOption != SearchOption.TopDirectoryOnly && searchOption != SearchOption.AllDirectories)
			{
				throw new ArgumentOutOfRangeException("searchOption", Environment.GetResourceString("Enum value was out of legal range."));
			}
			return Directory.InternalEnumerateDirectories(path, searchPattern, searchOption);
		}

		// Token: 0x06002A53 RID: 10835 RVA: 0x00097B71 File Offset: 0x00095D71
		private static IEnumerable<string> InternalEnumerateDirectories(string path, string searchPattern, SearchOption searchOption)
		{
			return Directory.EnumerateFileSystemNames(path, searchPattern, searchOption, false, true);
		}

		// Token: 0x06002A54 RID: 10836 RVA: 0x00097B7D File Offset: 0x00095D7D
		public static IEnumerable<string> EnumerateFiles(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			return Directory.InternalEnumerateFiles(path, "*", SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002A55 RID: 10837 RVA: 0x00097B99 File Offset: 0x00095D99
		public static IEnumerable<string> EnumerateFiles(string path, string searchPattern)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			return Directory.InternalEnumerateFiles(path, searchPattern, SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002A56 RID: 10838 RVA: 0x00097BC0 File Offset: 0x00095DC0
		public static IEnumerable<string> EnumerateFiles(string path, string searchPattern, SearchOption searchOption)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchOption != SearchOption.TopDirectoryOnly && searchOption != SearchOption.AllDirectories)
			{
				throw new ArgumentOutOfRangeException("searchOption", Environment.GetResourceString("Enum value was out of legal range."));
			}
			return Directory.InternalEnumerateFiles(path, searchPattern, searchOption);
		}

		// Token: 0x06002A57 RID: 10839 RVA: 0x00097C0D File Offset: 0x00095E0D
		private static IEnumerable<string> InternalEnumerateFiles(string path, string searchPattern, SearchOption searchOption)
		{
			return Directory.EnumerateFileSystemNames(path, searchPattern, searchOption, true, false);
		}

		// Token: 0x06002A58 RID: 10840 RVA: 0x00097C19 File Offset: 0x00095E19
		public static IEnumerable<string> EnumerateFileSystemEntries(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			return Directory.InternalEnumerateFileSystemEntries(path, "*", SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002A59 RID: 10841 RVA: 0x00097C35 File Offset: 0x00095E35
		public static IEnumerable<string> EnumerateFileSystemEntries(string path, string searchPattern)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			return Directory.InternalEnumerateFileSystemEntries(path, searchPattern, SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002A5A RID: 10842 RVA: 0x00097C5C File Offset: 0x00095E5C
		public static IEnumerable<string> EnumerateFileSystemEntries(string path, string searchPattern, SearchOption searchOption)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchOption != SearchOption.TopDirectoryOnly && searchOption != SearchOption.AllDirectories)
			{
				throw new ArgumentOutOfRangeException("searchOption", Environment.GetResourceString("Enum value was out of legal range."));
			}
			return Directory.InternalEnumerateFileSystemEntries(path, searchPattern, searchOption);
		}

		// Token: 0x06002A5B RID: 10843 RVA: 0x00097CA9 File Offset: 0x00095EA9
		private static IEnumerable<string> InternalEnumerateFileSystemEntries(string path, string searchPattern, SearchOption searchOption)
		{
			return Directory.EnumerateFileSystemNames(path, searchPattern, searchOption, true, true);
		}

		// Token: 0x06002A5C RID: 10844 RVA: 0x00097CB5 File Offset: 0x00095EB5
		private static IEnumerable<string> EnumerateFileSystemNames(string path, string searchPattern, SearchOption searchOption, bool includeFiles, bool includeDirs)
		{
			return FileSystemEnumerableFactory.CreateFileNameIterator(path, path, searchPattern, includeFiles, includeDirs, searchOption, true);
		}

		// Token: 0x06002A5D RID: 10845 RVA: 0x00097CC4 File Offset: 0x00095EC4
		public static string GetDirectoryRoot(string path)
		{
			Path.Validate(path);
			return new string(Path.DirectorySeparatorChar, 1);
		}

		// Token: 0x06002A5E RID: 10846 RVA: 0x00097CD8 File Offset: 0x00095ED8
		public static DirectoryInfo CreateDirectory(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (path.Length == 0)
			{
				throw new ArgumentException("Path is empty");
			}
			if (path.IndexOfAny(Path.InvalidPathChars) != -1)
			{
				throw new ArgumentException("Path contains invalid chars");
			}
			if (path.Trim().Length == 0)
			{
				throw new ArgumentException("Only blank characters in path");
			}
			if (File.Exists(path))
			{
				throw new IOException("Cannot create " + path + " because a file with the same name already exists.");
			}
			if (Environment.IsRunningOnWindows && path == ":")
			{
				throw new ArgumentException("Only ':' In path");
			}
			return Directory.CreateDirectoriesInternal(path);
		}

		// Token: 0x06002A5F RID: 10847 RVA: 0x00097D7A File Offset: 0x00095F7A
		[MonoLimitation("DirectorySecurity not implemented")]
		public static DirectoryInfo CreateDirectory(string path, DirectorySecurity directorySecurity)
		{
			return Directory.CreateDirectory(path);
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x00097D84 File Offset: 0x00095F84
		private static DirectoryInfo CreateDirectoriesInternal(string path)
		{
			if (SecurityManager.SecurityEnabled)
			{
				new FileIOPermission(FileIOPermissionAccess.Read | FileIOPermissionAccess.Write, path).Demand();
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(path, true);
			if (directoryInfo.Parent != null && !directoryInfo.Parent.Exists)
			{
				directoryInfo.Parent.Create();
			}
			MonoIOError monoIOError;
			if (!MonoIO.CreateDirectory(directoryInfo.FullName, out monoIOError) && monoIOError != MonoIOError.ERROR_ALREADY_EXISTS && monoIOError != MonoIOError.ERROR_FILE_EXISTS)
			{
				throw MonoIO.GetException(path, monoIOError);
			}
			return directoryInfo;
		}

		// Token: 0x06002A61 RID: 10849 RVA: 0x00097DF4 File Offset: 0x00095FF4
		public static void Delete(string path)
		{
			Path.Validate(path);
			if (Environment.IsRunningOnWindows && path == ":")
			{
				throw new NotSupportedException("Only ':' In path");
			}
			MonoIOError monoIOError;
			bool flag;
			if (MonoIO.ExistsSymlink(path, out monoIOError))
			{
				flag = MonoIO.DeleteFile(path, out monoIOError);
			}
			else
			{
				flag = MonoIO.RemoveDirectory(path, out monoIOError);
			}
			if (flag)
			{
				return;
			}
			if (monoIOError != MonoIOError.ERROR_FILE_NOT_FOUND)
			{
				throw MonoIO.GetException(path, monoIOError);
			}
			if (File.Exists(path))
			{
				throw new IOException("Directory does not exist, but a file of the same name exists.");
			}
			throw new DirectoryNotFoundException("Directory does not exist.");
		}

		// Token: 0x06002A62 RID: 10850 RVA: 0x00097E74 File Offset: 0x00096074
		private static void RecursiveDelete(string path)
		{
			foreach (string text in Directory.GetDirectories(path))
			{
				MonoIOError monoIOError;
				if (MonoIO.ExistsSymlink(text, out monoIOError))
				{
					MonoIO.DeleteFile(text, out monoIOError);
				}
				else
				{
					Directory.RecursiveDelete(text);
				}
			}
			string[] array = Directory.GetFiles(path);
			for (int i = 0; i < array.Length; i++)
			{
				File.Delete(array[i]);
			}
			Directory.Delete(path);
		}

		// Token: 0x06002A63 RID: 10851 RVA: 0x00097ED8 File Offset: 0x000960D8
		public static void Delete(string path, bool recursive)
		{
			Path.Validate(path);
			if (recursive)
			{
				Directory.RecursiveDelete(path);
				return;
			}
			Directory.Delete(path);
		}

		// Token: 0x06002A64 RID: 10852 RVA: 0x00097EF0 File Offset: 0x000960F0
		public static bool Exists(string path)
		{
			if (path == null)
			{
				return false;
			}
			if (!SecurityManager.CheckElevatedPermissions())
			{
				return false;
			}
			string fullPath;
			try
			{
				fullPath = Path.GetFullPath(path);
			}
			catch
			{
				return false;
			}
			MonoIOError monoIOError;
			return MonoIO.ExistsDirectory(fullPath, out monoIOError);
		}

		// Token: 0x06002A65 RID: 10853 RVA: 0x00097F34 File Offset: 0x00096134
		public static DateTime GetLastAccessTime(string path)
		{
			return File.GetLastAccessTime(path);
		}

		// Token: 0x06002A66 RID: 10854 RVA: 0x00097F3C File Offset: 0x0009613C
		public static DateTime GetLastAccessTimeUtc(string path)
		{
			return Directory.GetLastAccessTime(path).ToUniversalTime();
		}

		// Token: 0x06002A67 RID: 10855 RVA: 0x00097F57 File Offset: 0x00096157
		public static DateTime GetLastWriteTime(string path)
		{
			return File.GetLastWriteTime(path);
		}

		// Token: 0x06002A68 RID: 10856 RVA: 0x00097F60 File Offset: 0x00096160
		public static DateTime GetLastWriteTimeUtc(string path)
		{
			return Directory.GetLastWriteTime(path).ToUniversalTime();
		}

		// Token: 0x06002A69 RID: 10857 RVA: 0x00097F7B File Offset: 0x0009617B
		public static DateTime GetCreationTime(string path)
		{
			return File.GetCreationTime(path);
		}

		// Token: 0x06002A6A RID: 10858 RVA: 0x00097F84 File Offset: 0x00096184
		public static DateTime GetCreationTimeUtc(string path)
		{
			return Directory.GetCreationTime(path).ToUniversalTime();
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x00097FA0 File Offset: 0x000961A0
		public static string GetCurrentDirectory()
		{
			string text = Directory.InsecureGetCurrentDirectory();
			if (text != null && text.Length > 0 && SecurityManager.SecurityEnabled)
			{
				new FileIOPermission(FileIOPermissionAccess.PathDiscovery, text).Demand();
			}
			return text;
		}

		// Token: 0x06002A6C RID: 10860 RVA: 0x00097FD4 File Offset: 0x000961D4
		internal static string InsecureGetCurrentDirectory()
		{
			MonoIOError monoIOError;
			string currentDirectory = MonoIO.GetCurrentDirectory(out monoIOError);
			if (monoIOError != MonoIOError.ERROR_SUCCESS)
			{
				throw MonoIO.GetException(monoIOError);
			}
			return currentDirectory;
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x00097FF2 File Offset: 0x000961F2
		public static string[] GetLogicalDrives()
		{
			return Environment.GetLogicalDrives();
		}

		// Token: 0x06002A6E RID: 10862 RVA: 0x00097FF9 File Offset: 0x000961F9
		private static bool IsRootDirectory(string path)
		{
			return (Path.DirectorySeparatorChar == '/' && path == "/") || (Path.DirectorySeparatorChar == '\\' && path.Length == 3 && path.EndsWith(":\\"));
		}

		// Token: 0x06002A6F RID: 10863 RVA: 0x00098038 File Offset: 0x00096238
		public static DirectoryInfo GetParent(string path)
		{
			Path.Validate(path);
			if (Directory.IsRootDirectory(path))
			{
				return null;
			}
			string text = Path.GetDirectoryName(path);
			if (text.Length == 0)
			{
				text = Directory.GetCurrentDirectory();
			}
			return new DirectoryInfo(text);
		}

		// Token: 0x06002A70 RID: 10864 RVA: 0x00098070 File Offset: 0x00096270
		public static void Move(string sourceDirName, string destDirName)
		{
			if (sourceDirName == null)
			{
				throw new ArgumentNullException("sourceDirName");
			}
			if (destDirName == null)
			{
				throw new ArgumentNullException("destDirName");
			}
			if (sourceDirName.Trim().Length == 0 || sourceDirName.IndexOfAny(Path.InvalidPathChars) != -1)
			{
				throw new ArgumentException("Invalid source directory name: " + sourceDirName, "sourceDirName");
			}
			if (destDirName.Trim().Length == 0 || destDirName.IndexOfAny(Path.InvalidPathChars) != -1)
			{
				throw new ArgumentException("Invalid target directory name: " + destDirName, "destDirName");
			}
			if (sourceDirName == destDirName)
			{
				throw new IOException("Source and destination path must be different.");
			}
			if (Directory.Exists(destDirName))
			{
				throw new IOException(destDirName + " already exists.");
			}
			if (!Directory.Exists(sourceDirName) && !File.Exists(sourceDirName))
			{
				throw new DirectoryNotFoundException(sourceDirName + " does not exist");
			}
			MonoIOError monoIOError;
			if (!MonoIO.MoveFile(sourceDirName, destDirName, out monoIOError))
			{
				throw MonoIO.GetException(monoIOError);
			}
		}

		// Token: 0x06002A71 RID: 10865 RVA: 0x0009815B File Offset: 0x0009635B
		public static void SetAccessControl(string path, DirectorySecurity directorySecurity)
		{
			if (directorySecurity == null)
			{
				throw new ArgumentNullException("directorySecurity");
			}
			directorySecurity.PersistModifications(path);
		}

		// Token: 0x06002A72 RID: 10866 RVA: 0x00098172 File Offset: 0x00096372
		public static void SetCreationTime(string path, DateTime creationTime)
		{
			File.SetCreationTime(path, creationTime);
		}

		// Token: 0x06002A73 RID: 10867 RVA: 0x0009817B File Offset: 0x0009637B
		public static void SetCreationTimeUtc(string path, DateTime creationTimeUtc)
		{
			Directory.SetCreationTime(path, creationTimeUtc.ToLocalTime());
		}

		// Token: 0x06002A74 RID: 10868 RVA: 0x0009818C File Offset: 0x0009638C
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public static void SetCurrentDirectory(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (path.Trim().Length == 0)
			{
				throw new ArgumentException("path string must not be an empty string or whitespace string");
			}
			if (!Directory.Exists(path))
			{
				throw new DirectoryNotFoundException("Directory \"" + path + "\" not found.");
			}
			MonoIOError monoIOError;
			MonoIO.SetCurrentDirectory(path, out monoIOError);
			if (monoIOError != MonoIOError.ERROR_SUCCESS)
			{
				throw MonoIO.GetException(path, monoIOError);
			}
		}

		// Token: 0x06002A75 RID: 10869 RVA: 0x000981F1 File Offset: 0x000963F1
		public static void SetLastAccessTime(string path, DateTime lastAccessTime)
		{
			File.SetLastAccessTime(path, lastAccessTime);
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x000981FA File Offset: 0x000963FA
		public static void SetLastAccessTimeUtc(string path, DateTime lastAccessTimeUtc)
		{
			Directory.SetLastAccessTime(path, lastAccessTimeUtc.ToLocalTime());
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x00098209 File Offset: 0x00096409
		public static void SetLastWriteTime(string path, DateTime lastWriteTime)
		{
			File.SetLastWriteTime(path, lastWriteTime);
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x00098212 File Offset: 0x00096412
		public static void SetLastWriteTimeUtc(string path, DateTime lastWriteTimeUtc)
		{
			Directory.SetLastWriteTime(path, lastWriteTimeUtc.ToLocalTime());
		}

		// Token: 0x06002A79 RID: 10873 RVA: 0x00098221 File Offset: 0x00096421
		public static DirectorySecurity GetAccessControl(string path, AccessControlSections includeSections)
		{
			return new DirectorySecurity(path, includeSections);
		}

		// Token: 0x06002A7A RID: 10874 RVA: 0x0009822A File Offset: 0x0009642A
		public static DirectorySecurity GetAccessControl(string path)
		{
			return Directory.GetAccessControl(path, AccessControlSections.Access | AccessControlSections.Owner | AccessControlSections.Group);
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x00098234 File Offset: 0x00096434
		internal static string GetDemandDir(string fullPath, bool thisDirOnly)
		{
			string text;
			if (thisDirOnly)
			{
				if (fullPath.EndsWith(Path.DirectorySeparatorChar) || fullPath.EndsWith(Path.AltDirectorySeparatorChar))
				{
					text = fullPath + ".";
				}
				else
				{
					text = fullPath + Path.DirectorySeparatorCharAsString + ".";
				}
			}
			else if (!fullPath.EndsWith(Path.DirectorySeparatorChar) && !fullPath.EndsWith(Path.AltDirectorySeparatorChar))
			{
				text = fullPath + Path.DirectorySeparatorCharAsString;
			}
			else
			{
				text = fullPath;
			}
			return text;
		}

		// Token: 0x0200038E RID: 910
		internal sealed class SearchData
		{
			// Token: 0x06002A7C RID: 10876 RVA: 0x000982AA File Offset: 0x000964AA
			public SearchData(string fullPath, string userPath, SearchOption searchOption)
			{
				this.fullPath = fullPath;
				this.userPath = userPath;
				this.searchOption = searchOption;
			}

			// Token: 0x04001681 RID: 5761
			public readonly string fullPath;

			// Token: 0x04001682 RID: 5762
			public readonly string userPath;

			// Token: 0x04001683 RID: 5763
			public readonly SearchOption searchOption;
		}
	}
}
