namespace MerchShopP42.Models.ForTest;

public class SystemClock : ISystemClock
{

    public DateTime GetCurrentTime => DateTime.UtcNow;

}
