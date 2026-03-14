using InterviewQuestion.Domain;
using System.Collections.Concurrent;

namespace InterviewQuestion.Repositories
{
    public sealed class InMemoryWalletRepository : IWalletRepository
    {
        private readonly ConcurrentDictionary<long, WalletUser> _users = new();
        private readonly ConcurrentQueue<TransactionRecord> _transactions = new();

        public InMemoryWalletRepository()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            _users.TryAdd(1, new WalletUser { UserId = 1, WalletBalance = 1000m, DailyTransferLimit = 500m, TransferredToday = 0m, LastTransferDate = today });
            _users.TryAdd(2, new WalletUser { UserId = 2, WalletBalance = 800m, DailyTransferLimit = 400m, TransferredToday = 0m, LastTransferDate = today });
            _users.TryAdd(3, new WalletUser { UserId = 3, WalletBalance = 1200m, DailyTransferLimit = 700m, TransferredToday = 0m, LastTransferDate = today });
        }

        public bool TryGetUser(long userId, out WalletUser? user)
        {
            var found = _users.TryGetValue(userId, out var localUser);
            user = localUser;
            return found;
        }

        public void AddTransaction(TransactionRecord transaction)
        {
            _transactions.Enqueue(transaction);
        }

        public IReadOnlyCollection<TransactionRecord> GetTransactions()
        {
            return _transactions.ToArray();
        }
    }
}
