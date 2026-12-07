
namespace StudentWeb.Helpers
{
    public static class DailyQuoteHelper
    {
        private static readonly string[] dailyQuotes =
        {
            "One task at a time. You've got this!",
            "Small steps lead to big results.",
            "Make today count!",
            "Believe in your progress.",
            "Every day is a new opportunity.",
            "Focus on progress, not perfection.",
            "Your future self will thank you.",
            "Keep going. You're doing great!",
            "Start somewhere. Start today.",
            "Great things take time."
        };

        public static string GetDailyQuote()
        {
            var quoteIndex = DateOnly.FromDateTime(DateTime.Today).DayNumber
                             % dailyQuotes.Length;

            return dailyQuotes[quoteIndex];
        }
    }
}
