using InterviewQuestion.DataObjects;
using InterviewQuestion.Domain;
using InterviewQuestion.Repositories;

namespace InterviewQuestion.Services
{
    public sealed class TransferService : ITransferService
    {
        private readonly IWalletRepository _walletRepository;

        public TransferService(IWalletRepository walletRepository)
        {
            _walletRepository = walletRepository;
        }

        public Task<TransferResponse> TransferAsync(TransferRequest request)
        {
            if (request.Amount <= 0)
            {
                return Task.FromResult(new TransferResponse(false, "Amount must be greater than zero."));
            }

            if (request.SenderId == request.ReceiverId)
            {
                return Task.FromResult(new TransferResponse(false, "Sender and receiver must be different users."));
            }

            if (!_walletRepository.TryGetUser(request.SenderId, out var sender) || sender is null)
            {
                return Task.FromResult(new TransferResponse(false, "Sender wallet not found."));
            }

            if (!_walletRepository.TryGetUser(request.ReceiverId, out var receiver) || receiver is null)
            {
                return Task.FromResult(new TransferResponse(false, "Receiver wallet not found."));
            }

            var firstLock = sender.UserId < receiver.UserId ? sender : receiver;
            var secondLock = sender.UserId < receiver.UserId ? receiver : sender;

            lock (firstLock.SyncRoot)
            {
                lock (secondLock.SyncRoot)
                {
                    var today = DateOnly.FromDateTime(DateTime.UtcNow);
                    ResetDailyTransferredIfNeeded(sender, today);
                    ResetDailyTransferredIfNeeded(receiver, today);

                    if (sender.WalletBalance < request.Amount)
                    {
                        _walletRepository.AddTransaction(CreateTransaction(request, "FailedInsufficientBalance"));
                        return Task.FromResult(new TransferResponse(false, "Insufficient wallet balance."));
                    }

                    if (sender.TransferredToday + request.Amount > sender.DailyTransferLimit)
                    {
                        _walletRepository.AddTransaction(CreateTransaction(request, "FailedDailyLimitExceeded"));
                        return Task.FromResult(new TransferResponse(false, "Daily transfer limit exceeded."));
                    }

                    sender.WalletBalance -= request.Amount;
                    receiver.WalletBalance += request.Amount;
                    sender.TransferredToday += request.Amount;
                    sender.LastTransferDate = today;
                    receiver.LastTransferDate = today;

                    _walletRepository.AddTransaction(CreateTransaction(request, "Completed"));

                    return Task.FromResult(new TransferResponse(true, "Transfer completed successfully."));
                }
            }
        }

        private static void ResetDailyTransferredIfNeeded(WalletUser user, DateOnly today)
        {
            if (user.LastTransferDate != today)
            {
                user.TransferredToday = 0m;
                user.LastTransferDate = today;
            }
        }

        private static TransactionRecord CreateTransaction(TransferRequest request, string status)
        {
            return new TransactionRecord
            {
                TransactionId = Guid.NewGuid(),
                SenderId = request.SenderId,
                ReceiverId = request.ReceiverId,
                Amount = request.Amount,
                Status = status,
                CreatedAtUtc = DateTimeOffset.UtcNow
            };
        }
    }
}
