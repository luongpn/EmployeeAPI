namespace EmployeeAPI.Constants
{
    public static class Constants
    {
        public const int SUCCESS = 1;
        public const int ERROR = 0;
        public const int SUCCESS_CODE = 200;
        public const string MESSAGE_SUCCESS = "Thành công";
        public const string SERVER_ERROR = "";
        public const int ERROR_CODE = 0;
        public const int TOKEN_INVALID = 401;

        public const int ACTIVE = 1;
        public const int INACTIVE = 0;

        public const string MESSAGE_TOKEN_INVALID = "Đăng nhập để thực hiện chức năng này";
        public const int TOKEN_ERROR = 403;
        public const string MESSAGE_TOKEN_ERROR = "Tài khoản của bạn đã đăng nhập ở nơi khác";

        public const string JWT_SECRET_KEY = "this is my custom Secret key for authentication";
    }
}
