using AuthenticationSystem.Models;

namespace AuthenticationSystem.EventAggregator;

public class TwoAuthEvent : PubSubEvent<TwoAuthData>
{
}