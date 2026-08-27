public class IMPORT_RESULT
{
	public IMPORT_RESULT_LIST ResultList;

	public int iAddedItems = 0;

	public int iReplacedItems = 0;

	public int iSkippedItems = 0;

	public int iAddedSubitems = 0;

	public bool bSomeSubitemsDupliacted = false;

	public int iTotalAddedItems => iAddedSubitems + iAddedItems;

	public int iTotalItems
	{
		get
		{
			int num = iSkippedItems;
			return iChangedItems + num;
		}
	}

	public int iChangedItems => iAddedSubitems + iReplacedItems + iAddedItems;
}
