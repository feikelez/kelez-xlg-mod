using StardewValley;

namespace xlg_screenshot.Screenshot
{
    public class ScreenshotHelper
    {
        public string GetSeasonName()
        {
            return Game1.currentSeason?.ToLower() switch
            {
                "spring" => "春季",
                "summer" => "夏季",
                "fall" => "秋季",
                "winter" => "冬季",
                _ => Game1.currentSeason ?? "未知"
            };
        }

        public string GetTimeOfDayString()
        {
            int time = Game1.timeOfDay;
            int hours = time / 100;
            int minutes = time % 100;

            string timePeriod;
            if (hours < 6)
            {
                timePeriod = "凌晨" + hours;
            }
            else if (hours == 6)
            {
                timePeriod = "早上6:00";
            }
            else if (hours < 12)
            {
                timePeriod = "上午" + hours;
            }
            else if (hours == 12)
            {
                timePeriod = "中午12:00";
            }
            else if (hours < 18)
            {
                timePeriod = "下午" + (hours - 12);
            }
            else if (hours == 18)
            {
                timePeriod = "傍晚6:00";
            }
            else
            {
                timePeriod = "晚上" + (hours - 12);
            }

            return $"{timePeriod}:{minutes:D2}";
        }

        public string GetLocationName()
        {
            return Game1.currentLocation?.DisplayName ?? "未知地点";
        }

        public string GetFullInfoString()
        {
            string season = GetSeasonName();
            int day = Game1.dayOfMonth;
            string time = GetTimeOfDayString();
            string location = GetLocationName();

            return $"{season}第{day}天 {time}";
        }
    }
}