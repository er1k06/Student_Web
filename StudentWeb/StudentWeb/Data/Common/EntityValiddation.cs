namespace StudentWeb.Data.Common
{
    public static class EntityValiddation
    {
        public static class Event
        {
            public const int NameMinLength = 5;
            public const int NameMaxLength = 100;
            public const int DescriptionMinLength = 10;
            public const int DescriptionMaxLength = 1000;
            public const int LocationMinLength = 5;
            public const int LocationMaxLength = 200;
            public const string StartDateColumnType = "smalldatetime";
            public const int ImageUrlMaxLength = 2048;
        }
        public static class Material
        {
            public const int TitleMinLength = 5;
            public const int TitleMaxLength = 100;
            public const int DescriptionMinLength = 10;
            public const int DescriptionMaxLength = 500;
            public const int FileNameMaxLength = 255;
            public const int FilePathMaxLength = 2048;
            public const int CategoryMinLength = 3;
            public const int CategoryMaxLength = 50;
        }
        public static class Task
        {
            public const int TitleMinLength = 5;
            public const int TitleMaxLength = 200;
        }
    }
        
}
