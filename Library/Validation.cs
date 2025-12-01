namespace LibraryApp
{
    public static class Validation
    {
        public static bool IsValidYear(int year)
        {
            return year > 0 && year <= System.DateTime.Now.Year;
        }
    }
}
