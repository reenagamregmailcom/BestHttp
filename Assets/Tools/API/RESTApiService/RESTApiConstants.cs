namespace API
{
    public class RESTApiConstants
    {

        public static string XAPIKEY = "x-api-key";
        public static string INTERNET_NOT_AVAILABLE = "Internet Not Available";

        public enum BadRequestType
        {
            None = 0,
            NoInternetConnection = 13,
            Success = 200,
            SomethingWentWrong = 1007,
            NotConnectedToSocket = 1016,
            InvalidType = 1022,
            TutorialCompleted = 1024,
            InvalidUserName = 1026,
            InvalidInputType = 1027,
            SigningFailed = 1030,
            InvalidTokenOnwership = 1035,
            InvalidToken = 1036,
            AccessTokenGotExpired = 1042,
            EmailNotRegistered = 404,
            InvalidPassword = 406,
            UnauthorizedUser = 401,
            ResponseDataNull = -1
        }
    }
}