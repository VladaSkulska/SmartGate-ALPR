namespace SmartGate.Api.Services;

public static class DecisionReasons
{
    public const string Granted = "granted";
    public const string NotInList = "not_in_list";
    public const string Expired = "expired";
    public const string Inactive = "inactive";
    public const string InvalidFormat = "invalid_format";
    public const string NotFound = "not_found";
    public const string LowConfidence = "low_confidence";
    public const string MlUnavailable = "ml_unavailable";

    public static string ToUkrainian(string reason) => reason switch
    {
        Granted => "Номер у білому списку",
        NotInList => "Номера немає в списку",
        Expired => "Термін доступу минув або ще не настав",
        Inactive => "Доступ вимкнено",
        InvalidFormat => "Номер не відповідає формату",
        NotFound => "Номер не знайдено на фото",
        LowConfidence => "Низька впевненість розпізнавання",
        MlUnavailable => "Сервіс розпізнавання недоступний",
        _ => reason,
    };
}
