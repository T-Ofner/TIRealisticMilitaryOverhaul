using System;
using System.IO;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x02000555 RID: 1365
	[ComVisible(true)]
	[Serializable]
	public sealed class ApplicationDirectory : EvidenceBase, IBuiltInEvidence
	{
		// Token: 0x06003D6A RID: 15722 RVA: 0x000DCEE4 File Offset: 0x000DB0E4
		public ApplicationDirectory(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length < 1)
			{
				throw new FormatException(Locale.GetText("Empty"));
			}
			this.directory = name;
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06003D6B RID: 15723 RVA: 0x000DCF1A File Offset: 0x000DB11A
		public string Directory
		{
			get
			{
				return this.directory;
			}
		}

		// Token: 0x06003D6C RID: 15724 RVA: 0x000DCF22 File Offset: 0x000DB122
		public object Copy()
		{
			return new ApplicationDirectory(this.Directory);
		}

		// Token: 0x06003D6D RID: 15725 RVA: 0x000DCF30 File Offset: 0x000DB130
		public override bool Equals(object o)
		{
			ApplicationDirectory applicationDirectory = o as ApplicationDirectory;
			if (applicationDirectory != null)
			{
				this.ThrowOnInvalid(applicationDirectory.directory);
				return this.directory == applicationDirectory.directory;
			}
			return false;
		}

		// Token: 0x06003D6E RID: 15726 RVA: 0x000DCF66 File Offset: 0x000DB166
		public override int GetHashCode()
		{
			return this.Directory.GetHashCode();
		}

		// Token: 0x06003D6F RID: 15727 RVA: 0x000DCF74 File Offset: 0x000DB174
		public override string ToString()
		{
			this.ThrowOnInvalid(this.Directory);
			SecurityElement securityElement = new SecurityElement("System.Security.Policy.ApplicationDirectory");
			securityElement.AddAttribute("version", "1");
			securityElement.AddChild(new SecurityElement("Directory", this.directory));
			return securityElement.ToString();
		}

		// Token: 0x06003D70 RID: 15728 RVA: 0x000DCFC2 File Offset: 0x000DB1C2
		int IBuiltInEvidence.GetRequiredSize(bool verbose)
		{
			return (verbose ? 3 : 1) + this.directory.Length;
		}

		// Token: 0x06003D71 RID: 15729 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO("IBuiltInEvidence")]
		int IBuiltInEvidence.InitFromBuffer(char[] buffer, int position)
		{
			return 0;
		}

		// Token: 0x06003D72 RID: 15730 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO("IBuiltInEvidence")]
		int IBuiltInEvidence.OutputToBuffer(char[] buffer, int position, bool verbose)
		{
			return 0;
		}

		// Token: 0x06003D73 RID: 15731 RVA: 0x000DCFD7 File Offset: 0x000DB1D7
		private void ThrowOnInvalid(string appdir)
		{
			if (appdir.IndexOfAny(Path.InvalidPathChars) != -1)
			{
				throw new ArgumentException(string.Format(Locale.GetText("Invalid character(s) in directory {0}"), appdir), "other");
			}
		}

		// Token: 0x04001F96 RID: 8086
		private string directory;
	}
}
