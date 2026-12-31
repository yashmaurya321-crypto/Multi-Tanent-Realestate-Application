namespace backend.Controllers;

public static class SearchText
{
    public static string Like(string text) =>
        $"%{text.Trim().Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_")}%";
}
