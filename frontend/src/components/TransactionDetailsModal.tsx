import type { Transaction } from "../types";
import { RiskBadge } from "./RiskBadge";

interface TransactionDetailsModalProps {
  transaction: Transaction;
  onClose: () => void;
  onReview?: (transaction: Transaction) => void;
}

const STATUS_STYLES: Record<Transaction["status"], string> = {
  SETTLED: "bg-green-100 text-green-700",
  PENDING: "bg-yellow-100 text-yellow-700",
  FAILED: "bg-red-100 text-red-700",
};

const REVIEW_STYLES: Record<NonNullable<Transaction["reviewAction"]>, string> = {
  approve: "bg-green-100 text-green-700",
  flag: "bg-orange-100 text-orange-700",
  dismiss: "bg-gray-200 text-gray-700",
};

function formatAmount(amount: number, currency: string) {
  return new Intl.NumberFormat("en-NG", { style: "currency", currency }).format(
    amount,
  );
}

function formatDateTime(iso: string | null) {
  if (!iso) return "—";
  return new Date(iso).toLocaleString("en-NG", {
    year: "numeric",
    month: "short",
    day: "numeric",
    hour: "2-digit",
    minute: "2-digit",
    second: "2-digit",
  });
}

function Field({ label, children }: { label: string; children: React.ReactNode }) {
  return (
    <div>
      <p className="text-xs uppercase tracking-wide text-gray-500">{label}</p>
      <div className="text-sm text-gray-900 mt-0.5 break-words">{children}</div>
    </div>
  );
}

export function TransactionDetailsModal({
  transaction,
  onClose,
  onReview,
}: TransactionDetailsModalProps) {
  const tx = transaction;
  const isReviewed = tx.reviewedAt !== null && tx.reviewAction !== null;

  return (
    <div
      className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4"
      onClick={onClose}
    >
      <div
        className="bg-white rounded-lg w-full max-w-2xl max-h-[90vh] overflow-y-auto"
        onClick={(e) => e.stopPropagation()}
      >
        <div className="flex items-start justify-between p-6 border-b border-gray-200">
          <div>
            <h2 className="text-lg font-semibold text-gray-900">
              Transaction #{tx.id}
            </h2>
            <p className="text-sm text-gray-500 mt-0.5">{tx.walletName}</p>
          </div>
          <button
            onClick={onClose}
            aria-label="Close"
            className="text-gray-400 hover:text-gray-600 text-xl leading-none"
          >
            ×
          </button>
        </div>

        <div className="p-6 space-y-6">
          <section className="grid grid-cols-2 gap-4">
            <Field label="Wallet ID">
              <span className="font-mono">{tx.walletId}</span>
            </Field>
            <Field label="Wallet Name">{tx.walletName}</Field>
            <Field label="Amount">
              <span className="font-medium">
                {formatAmount(tx.amount, tx.currency)}
              </span>
            </Field>
            <Field label="Transaction Type">{tx.transactionType}</Field>
            <Field label="Status">
              <span
                className={`inline-block px-2 py-0.5 text-xs rounded ${STATUS_STYLES[tx.status]}`}
              >
                {tx.status}
              </span>
            </Field>
            <Field label="Risk Level">
              <RiskBadge level={tx.riskLevel} />
            </Field>
            <Field label="Created At">{formatDateTime(tx.createdAt)}</Field>
            <Field label="Reviewed At">{formatDateTime(tx.reviewedAt)}</Field>
          </section>

          <section className="border-t border-gray-100 pt-4">
            <h3 className="text-sm font-medium text-gray-900 mb-3">
              Review Details
            </h3>
            {isReviewed ? (
              <div className="space-y-3">
                <Field label="Action">
                  <span
                    className={`inline-block px-2 py-0.5 text-xs rounded capitalize ${REVIEW_STYLES[tx.reviewAction!]}`}
                  >
                    {tx.reviewAction}
                  </span>
                </Field>
                <Field label="Notes">
                  {tx.reviewNotes ? (
                    <p className="whitespace-pre-wrap">{tx.reviewNotes}</p>
                  ) : (
                    <span className="text-gray-400 italic">No notes</span>
                  )}
                </Field>
              </div>
            ) : (
              <p className="text-sm text-gray-500 italic">
                This transaction has not been reviewed yet.
              </p>
            )}
          </section>
        </div>

        <div className="flex justify-end gap-2 px-6 py-4 border-t border-gray-200 bg-gray-50 rounded-b-lg">
          <button
            type="button"
            onClick={onClose}
            className="px-4 py-2 text-sm text-gray-700 border border-gray-300 rounded hover:bg-white"
          >
            Close
          </button>
          {onReview && (
            <button
              type="button"
              onClick={() => onReview(tx)}
              className="px-4 py-2 text-sm bg-purple-600 text-white rounded hover:bg-purple-700"
            >
              {isReviewed ? "Re-review" : "Review"}
            </button>
          )}
        </div>
      </div>
    </div>
  );
}
