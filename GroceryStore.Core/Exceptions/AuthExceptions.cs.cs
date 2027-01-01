namespace GroceryStore.Core.Exceptions;

public sealed class InvalidCredentialsException()
    : UnauthorizedAccessException("auth.invalid_credentials");

public sealed class AccountInactiveException()
    : UnauthorizedAccessException("auth.account_inactive");
