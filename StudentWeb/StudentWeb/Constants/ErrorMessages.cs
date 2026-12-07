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
        public const string EventNameMaxLength = "Event name cannot exceed 100 characters.";
        public const string EventNameMinLength = "Event name must be at least 5 characters long.";
        public const string EventDescriptionMaxLength = "Event description cannot exceed 500 characters.";
        public const string EventDescriptionMinLength = "Event description must be at least 10 characters long.";
        public const string EventLocationMaxLength = "Event location cannot exceed 200 characters.";
        public const string EventLocationMinLength = "Event location must be at least 5 characters long.";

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
        public const string MaterialTitleTooShort = "Material title is too short. Minimum allowed length is 5 characters.";
        public const string MaterialTitleTooLong = "Material title is too long. Maximum allowed length is 100 characters.";
        public const string MaterialDescriptionTooShort = "Material description is too short. Minimum allowed length is 10 characters.";
        public const string MaterialDescriptionTooLong = "Material description is too long. Maximum allowed length is 500 characters.";
        public const string MaterialCategoryTooShort = "Material category is too short. Minimum allowed length is 3 characters.";
        public const string MaterialCategoryTooLong = "Material category is too long. Maximum allowed length is 50 characters.";
    }
}