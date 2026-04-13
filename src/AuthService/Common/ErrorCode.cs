namespace AuthService.Common;

public static class ErrorCode {
    public static class Auth
    {
        public static class Email
        {
            public const string EmailDuplicate       = "AUTH.EMAIL.DUPLICATE";
            public const string EmailInvalidFormat   = "AUTH.EMAIL.INVALID_FORMAT";
            public const string EmailDomainBlocked   = "AUTH.EMAIL.DOMAIN_BLOCKED";
        }
        public static class Password
        {
            public const string PasswordTooShort     = "AUTH.PASWORD.TOO_SHORT";
            public const string PasswordTooWeak      = "AUTH.REGISTER.TOO_WEAK";
            public const string PasswordNoDigit      = "AUTH.REGISTER.NO_DIGIT";
            public const string PasswordNoUppercase  = "AUTH.REGISTER.NO_UPPERCASE";
        }
        public static class Username
        {
            public const string UsernameDuplicate    = "AUTH.USERNAME.CUPLICATE";
            public const string UsernameInvalidChars = "AUTH.USERNAME.INVALID_CHARS";
            public const string UsernameTooShort     = "AUTH.USERNAME.TOO_SHORT";
        }
        public static class Confirm
        {
            public const string CodeInvalid            = "AUTH.CONFIRM.CODE_INVALID";
            public const string CodeExpired            = "AUTH.CONFIRM.CODE_EXPIRED";
            public const string AlreadyDone            = "AUTH.CONFIRM.ALREADY_CONFIRMED";
            public const string InformationNotFound    = "AUTH.CONFIRM.INFORMATION_NOT_FOUND";
        }

         public static class Account
        {
            public const string InvalidCredentials            = "AUTH.ACCOUNT.INVALID_CREDENTIALS";
            public const string AccountLocked            = "AUTH.ACCOUNT.ACCOUNT_LOCKED";
            public const string NotConfirmed            = "AUTH.ACCOUNT.NOT_CONFIRMED";
        }

      


    }
}