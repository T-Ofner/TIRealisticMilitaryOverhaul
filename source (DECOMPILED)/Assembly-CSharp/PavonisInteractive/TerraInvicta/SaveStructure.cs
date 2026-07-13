using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006ED RID: 1773
	public class SaveStructure
	{
		// Token: 0x06002A0C RID: 10764 RVA: 0x000E4470 File Offset: 0x000E2670
		public static SaveStructure Load(string filepath)
		{
			if (!File.Exists(filepath) || filepath.Contains(".gz"))
			{
				string text = filepath.Replace(".gz", ".json");
				string text2 = filepath.Replace(".json", ".gz");
				if (TIPlayerProfileManager.compressSaves && File.Exists(text2))
				{
					using (FileStream fileStream = File.Open(text2, FileMode.Open))
					{
						using (FileStream fileStream2 = File.Create(text))
						{
							using (GZipStream gzipStream = new GZipStream(fileStream, CompressionMode.Decompress))
							{
								gzipStream.CopyTo(fileStream2);
								filepath = text;
							}
						}
					}
				}
			}
			if (!File.Exists(filepath))
			{
				GameControl.control.viewMgr.GotoView(ViewType.MainMenu);
				return null;
			}
			string text3 = File.ReadAllText(filepath);
			if (!text3.Contains("\"exists\": true"))
			{
				text3 = text3.Replace("\"archived\": false,", "\"archived\": false,\"exists\": true,");
			}
			object obj = StringSerializationAPI.Deserialize(typeof(SaveStructure), text3);
			if (TIPlayerProfileManager.compressSaves)
			{
				File.Delete(filepath);
			}
			return obj as SaveStructure;
		}

		// Token: 0x04002011 RID: 8209
		public GameStateID currentID;

		// Token: 0x04002012 RID: 8210
		public Dictionary<Type, Dictionary<GameStateID, TIGameState>> gamestates;
	}
}
