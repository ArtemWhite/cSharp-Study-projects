namespace Lab5.Domain.ValueObjects.EnumTypes;

public enum TransactionType
{
    Deposit,
    Withdrawal,
    BalanceCheck,
    TransferIn,
    TransferOut,
    AccountCreation,
    PinChange,
    PinVerification,
    SessionCreated,
    AdminSessionCreated,
    SessionTerminated,
}