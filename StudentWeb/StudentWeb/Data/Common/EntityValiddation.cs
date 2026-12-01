namespace StudentWeb.Data.Common
{
    public static class EntityValiddation
    {
        public  static class Event
        {
            public const int NameMinLength = 5;
            public const int NameMaxLength = 100;
            public const int DescriptionMinLength = 10;
            public const int DescriptionMaxLength = 1000;
            public  const int LocationMinLength = 5;
            public const int LocationMaxLength = 200;
            public const string StartDateColumnType="smalldatetime";
            public const int ImageUrlMaxLength = 2048;
        }
    }
}
