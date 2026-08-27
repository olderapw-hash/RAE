using System;

public class PckExtractorProgressEventArgs : EventArgs
{
	public PckExtractorStage Stage = PckExtractorStage.No;

	public int CurrentIndex = 0;

	public int TotalCount = 0;

	public long PassedSize;

	public long TotalSize;

	public string CurrentDir;

	public long PrevSize;

	public int TotalSizeMB => (int)(TotalSize / 1048576);

	public int PassedSizeMB => (int)(PassedSize / 1048576);

	public PckExtractorProgressEventArgs(int TotalCount, long TotalSize)
	{
		this.TotalCount = TotalCount;
		this.TotalSize = TotalSize;
	}

	public PckExtractorProgressEventArgs()
	{
	}
}
