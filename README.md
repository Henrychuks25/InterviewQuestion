# InterviewQuestion

## Wallet Transfer Service

This project implements a simplified wallet transfer API with business-rule validation, atomic balance updates, and concurrency-safe execution.

### Implemented API

- Endpoint: `POST /api/transaction/transfer`
- Payload:

```json
{
	"senderId": 1,
	"receiverId": 2,
	"amount": 100
}
```

- Response:
	- Success: `200 OK` with `{"success": true, "message": "Transfer completed successfully."}`
	- Validation/business failure: `400 BadRequest` with a meaningful message

### Approach

- `TransferService.TransferAsync(TransferRequest request)` is the core use-case entry point.
- Business rules enforced:
	- sender and receiver must be different
	- amount must be positive
	- sender must have sufficient balance
	- sender must not exceed daily transfer limit
- Valid transfer debits sender and credits receiver in the same critical section.

### Data consistency and atomicity

- In-memory repository stores wallet users and transaction records.
- Transfer logic locks both wallet objects in deterministic user-id order to prevent deadlocks.
- All read/validate/update operations for both users happen inside the same nested lock block.
- Failed and successful attempts are recorded as transactions with status.

### Concurrency handling

- Per-wallet synchronization (`SyncRoot`) protects balance and daily-transfer mutations.
- Ordered lock acquisition (`min(UserId)` then `max(UserId)`) prevents lock inversion.
- This ensures concurrent requests cannot create double-spend/inconsistent balances in memory.

### Scalability and reliability notes

- Current implementation uses in-memory state (good for interview/demo, not durable).
- Production evolution path:
	- move to persistent DB with ACID transactions
	- enforce idempotency keys
	- add optimistic concurrency/version checks
	- publish transaction events for downstream processing
