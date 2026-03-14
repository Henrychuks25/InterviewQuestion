using InterviewQuestion.Domain;

namespace InterviewQuestion.Repositories
{
    public interface IWalletRepository
    {
        bool TryGetUser(long userId, out WalletUser? user);
        void AddTransaction(TransactionRecord transaction);
        IReadOnlyCollection<TransactionRecord> GetTransactions();
    }
}
