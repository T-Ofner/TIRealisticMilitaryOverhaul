using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.AccessControl;
using Microsoft.Win32.SafeHandles;

namespace System.IO
{
	// Token: 0x020003C9 RID: 969
	[ComVisible(true)]
	[Serializable]
	public sealed class DirectoryInfo : FileSystemInfo
	{
		// Token: 0x06002D7F RID: 11647 RVA: 0x000A2CB9 File Offset: 0x000A0EB9
		public DirectoryInfo(string path)
			: this(path, false)
		{
		}

		// Token: 0x06002D80 RID: 11648 RVA: 0x000A2CC3 File Offset: 0x000A0EC3
		internal DirectoryInfo(string path, bool simpleOriginalPath)
		{
			this.CheckPath(path);
			this.FullPath = Path.GetFullPath(path);
			if (simpleOriginalPath)
			{
				this.OriginalPath = Path.GetFileName(this.FullPath);
			}
			else
			{
				this.OriginalPath = path;
			}
			this.Initialize();
		}

		// Token: 0x06002D81 RID: 11649 RVA: 0x000A2D01 File Offset: 0x000A0F01
		private DirectoryInfo(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.Initialize();
		}

		// Token: 0x06002D82 RID: 11650 RVA: 0x000A2D14 File Offset: 0x000A0F14
		private void Initialize()
		{
			int num = this.FullPath.Length - 1;
			if (num > 1 && this.FullPath[num] == Path.DirectorySeparatorChar)
			{
				num--;
			}
			int num2 = this.FullPath.LastIndexOf(Path.DirectorySeparatorChar, num);
			if (num2 == -1 || (num2 == 0 && num == 0))
			{
				this.current = this.FullPath;
				this.parent = null;
				return;
			}
			this.current = this.FullPath.Substring(num2 + 1, num - num2);
			if (num2 == 0 && !Environment.IsRunningOnWindows)
			{
				this.parent = Path.DirectorySeparatorStr;
			}
			else
			{
				this.parent = this.FullPath.Substring(0, num2);
			}
			if (Environment.IsRunningOnWindows && this.parent.Length == 2 && this.parent[1] == ':' && char.IsLetter(this.parent[0]))
			{
				this.parent += Path.DirectorySeparatorChar.ToString();
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06002D83 RID: 11651 RVA: 0x000A2E11 File Offset: 0x000A1011
		public override bool Exists
		{
			get
			{
				if (this._dataInitialised == -1)
				{
					base.Refresh();
				}
				return this._data.fileAttributes != (FileAttributes)(-1) && (this._data.fileAttributes & FileAttributes.Directory) != (FileAttributes)0;
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06002D84 RID: 11652 RVA: 0x000A2E45 File Offset: 0x000A1045
		public override string Name
		{
			get
			{
				return this.current;
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06002D85 RID: 11653 RVA: 0x000A2E4D File Offset: 0x000A104D
		public DirectoryInfo Parent
		{
			get
			{
				if (this.parent == null || this.parent.Length == 0)
				{
					return null;
				}
				return new DirectoryInfo(this.parent);
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06002D86 RID: 11654 RVA: 0x000A2E74 File Offset: 0x000A1074
		public DirectoryInfo Root
		{
			get
			{
				string pathRoot = Path.GetPathRoot(this.FullPath);
				if (pathRoot == null)
				{
					return null;
				}
				return new DirectoryInfo(pathRoot);
			}
		}

		// Token: 0x06002D87 RID: 11655 RVA: 0x000A2E98 File Offset: 0x000A1098
		public void Create()
		{
			Directory.CreateDirectory(this.FullPath);
		}

		// Token: 0x06002D88 RID: 11656 RVA: 0x000A2EA6 File Offset: 0x000A10A6
		public DirectoryInfo CreateSubdirectory(string path)
		{
			this.CheckPath(path);
			path = Path.Combine(this.FullPath, path);
			Directory.CreateDirectory(path);
			return new DirectoryInfo(path);
		}

		// Token: 0x06002D89 RID: 11657 RVA: 0x000A2ECA File Offset: 0x000A10CA
		public FileInfo[] GetFiles()
		{
			return this.GetFiles("*");
		}

		// Token: 0x06002D8A RID: 11658 RVA: 0x000A2ED8 File Offset: 0x000A10D8
		public FileInfo[] GetFiles(string searchPattern)
		{
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			string[] files = Directory.GetFiles(this.FullPath, searchPattern);
			FileInfo[] array = new FileInfo[files.Length];
			int num = 0;
			foreach (string text in files)
			{
				array[num++] = new FileInfo(text);
			}
			return array;
		}

		// Token: 0x06002D8B RID: 11659 RVA: 0x000A2F2D File Offset: 0x000A112D
		public DirectoryInfo[] GetDirectories()
		{
			return this.GetDirectories("*");
		}

		// Token: 0x06002D8C RID: 11660 RVA: 0x000A2F3C File Offset: 0x000A113C
		public DirectoryInfo[] GetDirectories(string searchPattern)
		{
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			string[] directories = Directory.GetDirectories(this.FullPath, searchPattern);
			DirectoryInfo[] array = new DirectoryInfo[directories.Length];
			int num = 0;
			foreach (string text in directories)
			{
				array[num++] = new DirectoryInfo(text);
			}
			return array;
		}

		// Token: 0x06002D8D RID: 11661 RVA: 0x000A2F91 File Offset: 0x000A1191
		public FileSystemInfo[] GetFileSystemInfos()
		{
			return this.GetFileSystemInfos("*");
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x000A2F9E File Offset: 0x000A119E
		public FileSystemInfo[] GetFileSystemInfos(string searchPattern)
		{
			return this.GetFileSystemInfos(searchPattern, SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x000A2FA8 File Offset: 0x000A11A8
		public FileSystemInfo[] GetFileSystemInfos(string searchPattern, SearchOption searchOption)
		{
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchOption != SearchOption.TopDirectoryOnly && searchOption != SearchOption.AllDirectories)
			{
				throw new ArgumentOutOfRangeException("searchOption", "Must be TopDirectoryOnly or AllDirectories");
			}
			if (!Directory.Exists(this.FullPath))
			{
				throw new IOException("Invalid directory");
			}
			List<FileSystemInfo> list = new List<FileSystemInfo>();
			this.InternalGetFileSystemInfos(searchPattern, searchOption, list);
			return list.ToArray();
		}

		// Token: 0x06002D90 RID: 11664 RVA: 0x000A3008 File Offset: 0x000A1208
		private void InternalGetFileSystemInfos(string searchPattern, SearchOption searchOption, List<FileSystemInfo> infos)
		{
			string[] directories = Directory.GetDirectories(this.FullPath, searchPattern);
			string[] files = Directory.GetFiles(this.FullPath, searchPattern);
			Array.ForEach<string>(directories, delegate(string dir)
			{
				infos.Add(new DirectoryInfo(dir));
			});
			Array.ForEach<string>(files, delegate(string file)
			{
				infos.Add(new FileInfo(file));
			});
			if (directories.Length == 0 || searchOption == SearchOption.TopDirectoryOnly)
			{
				return;
			}
			string[] array = directories;
			for (int i = 0; i < array.Length; i++)
			{
				new DirectoryInfo(array[i]).InternalGetFileSystemInfos(searchPattern, searchOption, infos);
			}
		}

		// Token: 0x06002D91 RID: 11665 RVA: 0x000A308B File Offset: 0x000A128B
		public override void Delete()
		{
			this.Delete(false);
		}

		// Token: 0x06002D92 RID: 11666 RVA: 0x000A3094 File Offset: 0x000A1294
		public void Delete(bool recursive)
		{
			Directory.Delete(this.FullPath, recursive);
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x000A30A4 File Offset: 0x000A12A4
		public void MoveTo(string destDirName)
		{
			if (destDirName == null)
			{
				throw new ArgumentNullException("destDirName");
			}
			if (destDirName.Length == 0)
			{
				throw new ArgumentException("An empty file name is not valid.", "destDirName");
			}
			Directory.Move(this.FullPath, Path.GetFullPath(destDirName));
			this.OriginalPath = destDirName;
			this.FullPath = destDirName;
			this.Initialize();
		}

		// Token: 0x06002D94 RID: 11668 RVA: 0x000A30FE File Offset: 0x000A12FE
		public override string ToString()
		{
			return this.OriginalPath;
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x000A3108 File Offset: 0x000A1308
		public DirectoryInfo[] GetDirectories(string searchPattern, SearchOption searchOption)
		{
			string[] directories = Directory.GetDirectories(this.FullPath, searchPattern, searchOption);
			DirectoryInfo[] array = new DirectoryInfo[directories.Length];
			for (int i = 0; i < directories.Length; i++)
			{
				string text = directories[i];
				array[i] = new DirectoryInfo(text);
			}
			return array;
		}

		// Token: 0x06002D96 RID: 11670 RVA: 0x000A3148 File Offset: 0x000A1348
		internal int GetFilesSubdirs(ArrayList l, string pattern)
		{
			FileInfo[] array = null;
			try
			{
				array = this.GetFiles(pattern);
			}
			catch (UnauthorizedAccessException)
			{
				return 0;
			}
			int num = array.Length;
			l.Add(array);
			foreach (DirectoryInfo directoryInfo in this.GetDirectories())
			{
				num += directoryInfo.GetFilesSubdirs(l, pattern);
			}
			return num;
		}

		// Token: 0x06002D97 RID: 11671 RVA: 0x000A31B0 File Offset: 0x000A13B0
		public FileInfo[] GetFiles(string searchPattern, SearchOption searchOption)
		{
			if (searchOption == SearchOption.TopDirectoryOnly)
			{
				return this.GetFiles(searchPattern);
			}
			if (searchOption != SearchOption.AllDirectories)
			{
				string text = Locale.GetText("Invalid enum value '{0}' for '{1}'.", new object[] { searchOption, "SearchOption" });
				throw new ArgumentOutOfRangeException("searchOption", text);
			}
			ArrayList arrayList = new ArrayList();
			int filesSubdirs = this.GetFilesSubdirs(arrayList, searchPattern);
			int num = 0;
			FileInfo[] array = new FileInfo[filesSubdirs];
			foreach (object obj in arrayList)
			{
				FileInfo[] array2 = (FileInfo[])obj;
				array2.CopyTo(array, num);
				num += array2.Length;
			}
			return array;
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x000A326C File Offset: 0x000A146C
		[MonoLimitation("DirectorySecurity isn't implemented")]
		public void Create(DirectorySecurity directorySecurity)
		{
			if (directorySecurity != null)
			{
				throw new UnauthorizedAccessException();
			}
			this.Create();
		}

		// Token: 0x06002D99 RID: 11673 RVA: 0x000A327D File Offset: 0x000A147D
		[MonoLimitation("DirectorySecurity isn't implemented")]
		public DirectoryInfo CreateSubdirectory(string path, DirectorySecurity directorySecurity)
		{
			if (directorySecurity != null)
			{
				throw new UnauthorizedAccessException();
			}
			return this.CreateSubdirectory(path);
		}

		// Token: 0x06002D9A RID: 11674 RVA: 0x000A328F File Offset: 0x000A148F
		public DirectorySecurity GetAccessControl()
		{
			return Directory.GetAccessControl(this.FullPath);
		}

		// Token: 0x06002D9B RID: 11675 RVA: 0x000A329C File Offset: 0x000A149C
		public DirectorySecurity GetAccessControl(AccessControlSections includeSections)
		{
			return Directory.GetAccessControl(this.FullPath, includeSections);
		}

		// Token: 0x06002D9C RID: 11676 RVA: 0x000A32AA File Offset: 0x000A14AA
		public void SetAccessControl(DirectorySecurity directorySecurity)
		{
			Directory.SetAccessControl(this.FullPath, directorySecurity);
		}

		// Token: 0x06002D9D RID: 11677 RVA: 0x000A32B8 File Offset: 0x000A14B8
		public IEnumerable<DirectoryInfo> EnumerateDirectories()
		{
			return this.EnumerateDirectories("*", SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002D9E RID: 11678 RVA: 0x000A32C6 File Offset: 0x000A14C6
		public IEnumerable<DirectoryInfo> EnumerateDirectories(string searchPattern)
		{
			return this.EnumerateDirectories(searchPattern, SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002D9F RID: 11679 RVA: 0x000A32D0 File Offset: 0x000A14D0
		public IEnumerable<DirectoryInfo> EnumerateDirectories(string searchPattern, SearchOption searchOption)
		{
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			return this.CreateEnumerateDirectoriesIterator(searchPattern, searchOption);
		}

		// Token: 0x06002DA0 RID: 11680 RVA: 0x000A32E8 File Offset: 0x000A14E8
		private IEnumerable<DirectoryInfo> CreateEnumerateDirectoriesIterator(string searchPattern, SearchOption searchOption)
		{
			foreach (string text in Directory.EnumerateDirectories(this.FullPath, searchPattern, searchOption))
			{
				yield return new DirectoryInfo(text);
			}
			IEnumerator<string> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x000A3306 File Offset: 0x000A1506
		public IEnumerable<FileInfo> EnumerateFiles()
		{
			return this.EnumerateFiles("*", SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002DA2 RID: 11682 RVA: 0x000A3314 File Offset: 0x000A1514
		public IEnumerable<FileInfo> EnumerateFiles(string searchPattern)
		{
			return this.EnumerateFiles(searchPattern, SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002DA3 RID: 11683 RVA: 0x000A331E File Offset: 0x000A151E
		public IEnumerable<FileInfo> EnumerateFiles(string searchPattern, SearchOption searchOption)
		{
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			return this.CreateEnumerateFilesIterator(searchPattern, searchOption);
		}

		// Token: 0x06002DA4 RID: 11684 RVA: 0x000A3336 File Offset: 0x000A1536
		private IEnumerable<FileInfo> CreateEnumerateFilesIterator(string searchPattern, SearchOption searchOption)
		{
			foreach (string text in Directory.EnumerateFiles(this.FullPath, searchPattern, searchOption))
			{
				yield return new FileInfo(text);
			}
			IEnumerator<string> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002DA5 RID: 11685 RVA: 0x000A3354 File Offset: 0x000A1554
		public IEnumerable<FileSystemInfo> EnumerateFileSystemInfos()
		{
			return this.EnumerateFileSystemInfos("*", SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002DA6 RID: 11686 RVA: 0x000A3362 File Offset: 0x000A1562
		public IEnumerable<FileSystemInfo> EnumerateFileSystemInfos(string searchPattern)
		{
			return this.EnumerateFileSystemInfos(searchPattern, SearchOption.TopDirectoryOnly);
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x000A336C File Offset: 0x000A156C
		public IEnumerable<FileSystemInfo> EnumerateFileSystemInfos(string searchPattern, SearchOption searchOption)
		{
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchOption != SearchOption.TopDirectoryOnly && searchOption != SearchOption.AllDirectories)
			{
				throw new ArgumentOutOfRangeException("searchoption");
			}
			return DirectoryInfo.EnumerateFileSystemInfos(this.FullPath, searchPattern, searchOption);
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x000A339B File Offset: 0x000A159B
		internal static IEnumerable<FileSystemInfo> EnumerateFileSystemInfos(string basePath, string searchPattern, SearchOption searchOption)
		{
			Path.Validate(basePath);
			SafeFindHandle findHandle = null;
			try
			{
				string text = Path.Combine(basePath, searchPattern);
				string text2;
				int num;
				int num2;
				try
				{
				}
				finally
				{
					findHandle = new SafeFindHandle(MonoIO.FindFirstFile(text, out text2, out num, out num2));
				}
				if (!findHandle.IsInvalid)
				{
					while (text2 != null)
					{
						if (!(text2 == ".") && !(text2 == ".."))
						{
							FileAttributes attrs = (FileAttributes)num;
							string fullPath = Path.Combine(basePath, text2);
							if ((attrs & FileAttributes.ReparsePoint) == (FileAttributes)0)
							{
								if ((attrs & FileAttributes.Directory) != (FileAttributes)0)
								{
									yield return new DirectoryInfo(fullPath);
								}
								else
								{
									yield return new FileInfo(fullPath);
								}
							}
							if ((attrs & FileAttributes.Directory) != (FileAttributes)0 && searchOption == SearchOption.AllDirectories)
							{
								foreach (FileSystemInfo fileSystemInfo in DirectoryInfo.EnumerateFileSystemInfos(fullPath, searchPattern, searchOption))
								{
									yield return fileSystemInfo;
								}
								IEnumerator<FileSystemInfo> enumerator = null;
							}
							fullPath = null;
						}
						int num3;
						if (!MonoIO.FindNextFile(findHandle.DangerousGetHandle(), out text2, out num, out num3))
						{
							goto JumpOutOfTryFinally-3;
						}
					}
					yield break;
				}
				MonoIOError monoIOError = (MonoIOError)num2;
				if (monoIOError != MonoIOError.ERROR_FILE_NOT_FOUND)
				{
					throw MonoIO.GetException(Path.GetDirectoryName(text), monoIOError);
				}
				yield break;
			}
			finally
			{
				if (findHandle != null)
				{
					findHandle.Dispose();
				}
			}
			JumpOutOfTryFinally-3:
			yield break;
			yield break;
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x000A33BC File Offset: 0x000A15BC
		internal void CheckPath(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (path.Length == 0)
			{
				throw new ArgumentException("An empty file name is not valid.");
			}
			if (path.IndexOfAny(Path.InvalidPathChars) != -1)
			{
				throw new ArgumentException("Illegal characters in path.");
			}
			if (Environment.IsRunningOnWindows)
			{
				int num = path.IndexOf(':');
				if (num >= 0 && num != 1)
				{
					throw new ArgumentException("path");
				}
			}
		}

		// Token: 0x04001797 RID: 6039
		private string current;

		// Token: 0x04001798 RID: 6040
		private string parent;
	}
}
