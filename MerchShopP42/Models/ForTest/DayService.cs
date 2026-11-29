namespace MerchShopP42.Models.ForTest;

public class DayService(ISystemClock systemClock)
{
    public string GetGreeting()
    {
        var morinig = "Добрий ранок";
        var day = "Добрий день";
        var evening = "Добрий вечір";
        var night = "Доброї ночі";

        var currentTime = systemClock.GetCurrentTime;

        var currentHour = currentTime.Hour;

        return currentHour switch
        {
            >= 6 and < 12 => morinig,
            >= 12 and < 18 => day,
            >= 18 and < 22 => evening,
            _ => night
        };
    }
}
