using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020002C1 RID: 705
public class TI2DCinematicTemplate : TIDataTemplate
{
	// Token: 0x06000A4D RID: 2637 RVA: 0x000328EC File Offset: 0x00030AEC
	public List<TI2DCinematicTemplate.CinematicTextSequence> GetCinematicTextSequences()
	{
		return this.cinematicSequences.Where<TI2DCinematicTemplate.CinematicTextSequence>((TI2DCinematicTemplate.CinematicTextSequence x) => x.displayTime[0] > 0f).ToList<TI2DCinematicTemplate.CinematicTextSequence>();
	}

	// Token: 0x0400088A RID: 2186
	public int textSequences;

	// Token: 0x0400088B RID: 2187
	public float textTimeStamp1;

	// Token: 0x0400088C RID: 2188
	public float textTimeStamp2;

	// Token: 0x0400088D RID: 2189
	public float textTimeStamp3;

	// Token: 0x0400088E RID: 2190
	public float textTimeStamp4;

	// Token: 0x0400088F RID: 2191
	public float textTimeStamp5;

	// Token: 0x04000890 RID: 2192
	public float textTimeStamp6;

	// Token: 0x04000891 RID: 2193
	public float textTimeStamp7;

	// Token: 0x04000892 RID: 2194
	public float textTimeStamp8;

	// Token: 0x04000893 RID: 2195
	public float textTimeStamp9;

	// Token: 0x04000894 RID: 2196
	public float textTimeStamp10;

	// Token: 0x04000895 RID: 2197
	public float textTimeStamp11;

	// Token: 0x04000896 RID: 2198
	public float textTimeStamp12;

	// Token: 0x04000897 RID: 2199
	public float textTimeStamp13;

	// Token: 0x04000898 RID: 2200
	public float textTimeStamp14;

	// Token: 0x04000899 RID: 2201
	public float textTimeStamp15;

	// Token: 0x0400089A RID: 2202
	public float textTimeStamp16;

	// Token: 0x0400089B RID: 2203
	public float textTimeStamp17;

	// Token: 0x0400089C RID: 2204
	public float textTimeStamp18;

	// Token: 0x0400089D RID: 2205
	public float textTimeStamp19;

	// Token: 0x0400089E RID: 2206
	public float textTimeStamp20;

	// Token: 0x0400089F RID: 2207
	public string trigger;

	// Token: 0x040008A0 RID: 2208
	public List<TI2DCinematicTemplate.CinematicTextSequence> cinematicSequences;

	// Token: 0x02000B45 RID: 2885
	public struct CinematicTextSequence
	{
		// Token: 0x04004991 RID: 18833
		public List<float> displayTime;

		// Token: 0x04004992 RID: 18834
		public List<string> voiceOverPath;

		// Token: 0x04004993 RID: 18835
		public List<string> locTextPath;
	}
}
