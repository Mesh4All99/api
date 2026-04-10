namespace Application_Layer.Helper
{
    public static class Routing
    {
        public const string ApiPrefix = "api/";
        public const string BaseAdmin = ApiPrefix + "admin/";
        public const string BaseOwner = ApiPrefix + "owner/";
        public const string BaseCustomer = ApiPrefix + "customer/";

        public static class AdminDashboard
        {
            public const string Prefix = BaseAdmin + "dashboard";

            public const string GetLatestOrders = Prefix + "/latest-orders";
            public const string GetOrdersStatus = Prefix + "/orders-status";
            public const string GetById = Prefix + "/{id:int}";
        }

        public static class Categories
        {
            public const string Prefix = BaseAdmin + "categories";

            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Create = Prefix;
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }


        public static class CustomerCategories
        {
            public const string Prefix = BaseCustomer + "categories";

            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
    
        }


        public static class Requests
        {
            public const string Prefix = BaseAdmin + "requests";

            public const string GetAll = Prefix;
            public const string Details = Prefix + "/{id:int}/details";
            public const string Accept = Prefix + "/{id:int}/accept";
            public const string Reject = Prefix + "/{id:int}/reject";
        }

        public static class Stores
        {
            public const string Prefix = BaseAdmin + "stores";

            public const string GetAll = Prefix;
            public const string Statistics = Prefix + "/statistics";
            public const string Suspend = Prefix + "/{id:int}/suspend";
            public const string Activate = Prefix + "/{id:int}/activate";
            public const string Delete = Prefix + "/{id:int}";
            public const string ChangeStatus = Prefix + "/{id:int}/status";
        }


        public static class Users
        {
            public const string Prefix = BaseAdmin + "users";

            public const string GetAll = Prefix;
            public const string Suspend = Prefix + "/{id:int}/suspend";
            public const string Activate = Prefix + "/{id:int}/activate";
            public const string ChangeStatus = Prefix + "/{id:int}/status";
        }
        public static class OwnerDashboard
        {
            public const string Prefix = BaseOwner + "dashboard";

            public const string Statistics = Prefix + "/statistics";
        }

        public static class OwnerPlaces
        {
            public const string Prefix = BaseOwner + "places";

            public const string GetAll = Prefix;
            public const string Details = Prefix + "/{id:int}/Details";
            public const string GetById = Prefix + "/{id:int}";
            public const string Create = Prefix;
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }

     

        public static class Authentication
        {
            private const string Prefix = ApiPrefix + "Auth";
            
            public const string Register = Prefix + "/register";
            public const string Login = Prefix + "/login";
            public const string RefreshToken = Prefix + "/refresh-token";
            public const string ForgetPassword = Prefix + "/forget-password";
            public const string ResetPassword = Prefix + "/reset-password";
            public const string IsEmailVerified = Prefix + "/is-email-verified";
            public const string EmailVerified = Prefix + "/EmailConfirm";
            public const string EmailVerified = Prefix + "/EmailConfirm";
            public const string ResendEmailConfirmation = Prefix + "/ResendEmailConfirmation";
            public const string Logout = Prefix + "/Logout";
        }
    }
}