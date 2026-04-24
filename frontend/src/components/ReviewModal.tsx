import { useState } from "react";
import type { Transaction, ReviewAction } from "../types";

interface ReviewModalProps {
  transaction: Transaction;
  onClose: () => void;
  onSubmit: (action: ReviewAction, notes: string) => Promise<void>;
}

export function ReviewModal({
  transaction,
  onClose,
  onSubmit,
}: ReviewModalProps) {
  const [action, setAction] = useState<ReviewAction | "">("");
  const [notes, setNotes] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!action) {
      setError("Please select an action");
      return;
    }

    setLoading(true);
    setError("");
    try {
      await onSubmit(action, notes);
      onClose();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to submit review");
    } finally {
      setLoading(false);
    }
  };

  const formatAmount = (amount: number) =>
    new Intl.NumberFormat("en-NG", {
      style: "currency",
      currency: transaction.currency,
    }).format(amount);

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50">
      <div className="bg-white rounded-lg p-6 w-full max-w-md">
        <h2 className="text-lg font-semibold mb-4">Review Transaction</h2>

        <div className="mb-4 p-3 bg-gray-50 rounded">
          <p className="font-medium">{transaction.walletName}</p>
          <p className="text-sm text-gray-600">
            {formatAmount(transaction.amount)}
          </p>
          <p className="text-xs text-gray-500">
            {new Date(transaction.createdAt).toLocaleString("en-NG", {
              year: "numeric",
              month: "short",
              day: "numeric",
              hour: "2-digit",
              minute: "2-digit",
            })}
          </p>
        </div>

        <form onSubmit={handleSubmit}>
          <div className="mb-4">
            <label className="block text-sm font-medium mb-2">Action</label>
            <div className="flex gap-2">
              {(["approve", "flag", "dismiss"] as ReviewAction[]).map((a) => (
                <button
                  key={a}
                  type="button"
                  onClick={() => setAction(a)}
                  className={`px-3 py-2 rounded text-sm capitalize ${
                    action === a
                      ? "bg-purple-600 text-white"
                      : "bg-gray-100 text-gray-700 hover:bg-gray-200"
                  }`}
                >
                  {a}
                </button>
              ))}
            </div>
          </div>

          <div className="mb-4">
            <label className="block text-sm font-medium mb-2">
              Notes (optional)
            </label>
            <textarea
              value={notes}
              onChange={(e) => setNotes(e.target.value)}
              rows={3}
              className="w-full px-3 py-2 border border-gray-300 rounded text-sm"
              placeholder="Add review notes..."
            />
          </div>

          {error && <p className="text-red-600 text-sm mb-4">{error}</p>}

          <div className="flex gap-2 justify-end">
            <button
              type="button"
              onClick={onClose}
              className="px-4 py-2 text-sm text-gray-600 border border-gray-300 rounded hover:bg-gray-50"
              disabled={loading}
            >
              Cancel
            </button>
            <button
              type="submit"
              disabled={loading}
              className="px-4 py-2 text-sm bg-purple-600 text-white rounded hover:bg-purple-700 disabled:opacity-50"
            >
              {loading ? "Submitting..." : "Submit Review"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
