namespace H_T_12;

public class PhotoBook
{
    public int _numPages { get; set; }
    public PhotoBook()
    {
        _numPages = 16;
    }
    public PhotoBook(int pages)
    {
        _numPages = pages;
    }
    public int GetNumberPages()
    {
        return _numPages;
    }
}
