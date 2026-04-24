import { useState } from "react";
import type {
  Transaction,
  TransactionsFilter,
  ReviewAction,
  PaginatedResponse,
} from "../types";
import { RiskBadge } from "./RiskBadge";
import { ReviewModal } from "./ReviewModal";
import { TransactionDetailsModal } from "./TransactionDetailsModal";

type PageMeta = Omit<PaginatedResponse<Transaction>, "items">;

interface TransactionTableProps {
  transactions: Transaction[];
  loading: boolean;
  filters: TransactionsFilter;
  onFiltersChange: (filters: TransactionsFilter) => void;
  onReview: (id: number, action: ReviewAction, notes: string) => Promise<void>;
  pageMeta: PageMeta | null;
  onPageChange: (pageNumber: number) => void;
}

export function TransactionTable({
  transactions,
  loading,
  filters,
  onFiltersChange,
  onReview,
  pageMeta,
  onPageChange,
}: TransactionTableProps) {
  const [reviewingTransaction, setReviewingTransaction] =
    useState<Transaction | null>(null);
  const [viewingTransaction, setViewingTransaction] =
    useState<Transaction | null>(null);

  const handleSort = (column: string) => {
    const currentSort = filters.sortBy;
    const currentDir = filters.sortDirection;

    if (currentSort === column) {
      if (currentDir === "desc") {
        onFiltersChange({ ...filters, sortBy: column, sortDirection: "asc" });
      } else {
        onFiltersChange({ ...filters, sortBy: column, sortDirection: "desc" });
      }
    } else {
      onFiltersChange({ ...filters, sortBy: column, sortDirection: "desc" });
    }
  };

  const SortIcon = ({ column }: { column: string }) => {
    if (filters.sortBy !== column)
      return <span className="text-gray-400 ml-1">↕</span>;
    return filters.sortDirection === "asc" ? (
      <span className="text-purple-600 ml-1">↑</span>
    ) : (
      <span className="text-purple-600 ml-1">↓</span>
    );
  };

  const formatAmount = (amount: number, currency: string) =>
    new Intl.NumberFormat("en-NG", { style: "currency", currency }).format(
      amount,
    );

  const getRowClass = (tx: Transaction) => {
    if (tx.riskLevel === "CRITICAL") return "risk-critical";
    if (tx.riskLevel === "HIGH") return "risk-high";
    if (tx.riskLevel === "MEDIUM") return "risk-medium";
    return "";
  };

  const handleReviewSubmit = async (action: ReviewAction, notes: string) => {
    if (reviewingTransaction) {
      await onReview(reviewingTransaction.id, action, notes);
    }
  };

  if (loading && transactions.length === 0) {
    return (
      <div className="bg-white border border-gray-200 rounded-lg overflow-hidden">
        <table className="w-full">
          <thead className="bg-gray-50">
            <tr>
              <th className="px-4 py-3 text-left text-sm font-medium text-gray-600">
                Wallet
              </th>
              <th className="px-4 py-3 text-left text-sm font-medium text-gray-600">
                Amount
              </th>
              <th className="px-4 py-3 text-left text-sm font-medium text-gray-600">
                Type
              </th>
              <th className="px-4 py-3 text-left text-sm font-medium text-gray-600">
                Status
              </th>
              <th className="px-4 py-3 text-left text-sm font-medium text-gray-600">
                Risk
              </th>
              <th className="px-4 py-3 text-left text-sm font-medium text-gray-600">
                Date
              </th>
              <th className="px-4 py-3 text-left text-sm font-medium text-gray-600">
                Actions
              </th>
            </tr>
          </thead>
        </table>
        <div className="p-8 text-center text-gray-500">Loading...</div>
      </div>
    );
  }

  return (
    <>
      <div className="bg-white border border-gray-200 rounded-lg overflow-hidden">
        <div className="overflow-x-auto">
          <table className="w-full">
            <thead className="bg-gray-50">
              <tr>
                <th
                  onClick={() => handleSort("walletName")}
                  className="px-4 py-3 text-left text-sm font-medium text-gray-600 cursor-pointer hover:bg-gray-100"
                >
                  Wallet <SortIcon column="walletName" />
                </th>
                <th
                  onClick={() => handleSort("amount")}
                  className="px-4 py-3 text-left text-sm font-medium text-gray-600 cursor-pointer hover:bg-gray-100"
                >
                  Amount <SortIcon column="amount" />
                </th>
                <th className="px-4 py-3 text-left text-sm font-medium text-gray-600">
                  Type
                </th>
                <th
                  onClick={() => handleSort("status")}
                  className="px-4 py-3 text-left text-sm font-medium text-gray-600 cursor-pointer hover:bg-gray-100"
                >
                  Status <SortIcon column="status" />
                </th>
                <th
                  onClick={() => handleSort("riskLevel")}
                  className="px-4 py-3 text-left text-sm font-medium text-gray-600 cursor-pointer hover:bg-gray-100"
                >
                  Risk <SortIcon column="riskLevel" />
                </th>
                <th
                  onClick={() => handleSort("createdAt")}
                  className="px-4 py-3 text-left text-sm font-medium text-gray-600 cursor-pointer hover:bg-gray-100"
                >
                  Date <SortIcon column="createdAt" />
                </th>
                <th className="px-4 py-3 text-left text-sm font-medium text-gray-600">
                  Actions
                </th>
              </tr>
            </thead>
            <tbody>
              {transactions.length === 0 ? (
                <tr>
                  <td
                    colSpan={7}
                    className="px-4 py-8 text-center text-gray-500"
                  >
                    No transactions found
                  </td>
                </tr>
              ) : (
                transactions.map((tx) => (
                  <tr
                    key={tx.id}
                    className={`border-t border-gray-100 ${getRowClass(tx)}`}
                  >
                    <td className="px-4 py-3">
                      <p className="font-medium text-gray-900">
                        {tx.walletName}
                      </p>
                      <p className="text-xs text-gray-500">{tx.walletId}</p>
                    </td>
                    <td className="px-4 py-3 text-gray-900">
                      {formatAmount(tx.amount, tx.currency)}
                    </td>
                    <td className="px-4 py-3 text-gray-600 text-sm">
                      {tx.transactionType}
                    </td>
                    <td className="px-4 py-3">
                      <span
                        className={`px-2 py-1 text-xs rounded ${
                          tx.status === "SETTLED"
                            ? "bg-green-100 text-green-700"
                            : tx.status === "PENDING"
                              ? "bg-yellow-100 text-yellow-700"
                              : "bg-red-100 text-red-700"
                        }`}
                      >
                        {tx.status}
                      </span>
                    </td>
                    <td className="px-4 py-3">
                      <RiskBadge level={tx.riskLevel} />
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-600">
                      {new Date(tx.createdAt).toLocaleDateString("en-NG", {
                        year: "numeric",
                        month: "short",
                        day: "numeric",
                      })}
                    </td>
                    <td className="px-4 py-3">
                      <div className="flex gap-3">
                        <button
                          onClick={() => setViewingTransaction(tx)}
                          className="text-sm text-gray-600 hover:text-gray-900"
                        >
                          View
                        </button>
                        <button
                          onClick={() => setReviewingTransaction(tx)}
                          className="text-sm text-purple-600 hover:text-purple-800"
                        >
                          Review
                        </button>
                      </div>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
        {pageMeta && pageMeta.totalCount > 0 && (
          <PaginationBar meta={pageMeta} onPageChange={onPageChange} />
        )}
      </div>

      {viewingTransaction && (
        <TransactionDetailsModal
          transaction={viewingTransaction}
          onClose={() => setViewingTransaction(null)}
          onReview={(tx) => {
            setViewingTransaction(null);
            setReviewingTransaction(tx);
          }}
        />
      )}

      {reviewingTransaction && (
        <ReviewModal
          transaction={reviewingTransaction}
          onClose={() => setReviewingTransaction(null)}
          onSubmit={handleReviewSubmit}
        />
      )}
    </>
  );
}

interface PaginationBarProps {
  meta: PageMeta;
  onPageChange: (pageNumber: number) => void;
}

function PaginationBar({ meta, onPageChange }: PaginationBarProps) {
  const { pageNumber, pageSize, totalCount, totalPages } = meta;
  const first = (pageNumber - 1) * pageSize + 1;
  const last = Math.min(pageNumber * pageSize, totalCount);
  const canPrev = pageNumber > 1;
  const canNext = pageNumber < totalPages;

  return (
    <div className="flex items-center justify-between px-4 py-3 border-t border-gray-100 text-sm text-gray-600">
      <span>
        Showing <span className="font-medium text-gray-900">{first}</span>–
        <span className="font-medium text-gray-900">{last}</span> of{" "}
        <span className="font-medium text-gray-900">{totalCount}</span>
      </span>
      <div className="flex items-center gap-2">
        <button
          onClick={() => onPageChange(pageNumber - 1)}
          disabled={!canPrev}
          className="px-3 py-1 border border-gray-300 rounded hover:bg-gray-50 disabled:opacity-40 disabled:cursor-not-allowed"
        >
          Previous
        </button>
        <span className="px-2">
          Page {pageNumber} of {Math.max(totalPages, 1)}
        </span>
        <button
          onClick={() => onPageChange(pageNumber + 1)}
          disabled={!canNext}
          className="px-3 py-1 border border-gray-300 rounded hover:bg-gray-50 disabled:opacity-40 disabled:cursor-not-allowed"
        >
          Next
        </button>
      </div>
    </div>
  );
}
