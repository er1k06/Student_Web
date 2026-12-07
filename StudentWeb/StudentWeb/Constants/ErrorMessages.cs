namespace StudentWeb.Constants
{
    public static class ErrorMessages
    {
        // General
        public const string RequiredField = "This field is required.";
        public const string InvalidInput = "Invalid input.";

        // Events
        public const string EventNameRequired = "Event name is required.";
        public const string EventDescriptionRequired = "Event description is required.";
        public const string EventDateRequired = "Event date is required.";
        public const string EventLocationRequired = "Event location is required.";

        // Tasks
        public const string TaskTitleRequired = "Task title is required.";
        public const string TaskTitleMaxLength = "Task title cannot exceed 100 characters.";
        public const string TaskTitleMinLength = "Task title must be at least 5 characters long.";

        // Blog
        public const string BlogTitleRequired = "Blog title is required.";

        // Materials
        public const string MaterialTitleRequired = "Material title is required.";
        public const string MaterialDescriptionRequired = "Material description is required.";
        public const string MaterialFileRequired = "Material file is required.";
        public const string MaterialCategoryRequired = "Material category is required.";
        public const string MaterialFileTypeInvalid = "Invalid file type. Only PDF, DOCX, and TXT files are allowed.";
        public const string MaterialFileSizeExceeded = "File size exceeded. Maximum allowed size is 10 MB.";
        public const string MaterialFileNameTooLong = "File name is too long. Maximum allowed length is 255 characters.";
        public const string MaterialFilePathTooLong = "File path is too long. Maximum allowed length is 2048 characters.";
        public const string MaterialTitleTooShort = "Material title is too short. Minimum allowed length is 5 characters.";
    }
}