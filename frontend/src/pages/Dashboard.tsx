import { useState, useEffect, useCallback } from "react";
import type {
  TransactionsFilter,
  ReviewAction,
  Summary,
  Transaction,
  PaginatedResponse,
} from "../types";
import { api } from "../services/api";
import { SummaryBar } from "../components/SummaryBar";
import { Filters } from "../components/Filters";
import { TransactionTable } from "../components/TransactionTable";
import { Toast, type ToastState } from "../components/Toast";

const DEFAULT_FILTERS: TransactionsFilter = {
  sortBy: "createdAt",
  sortDirection: "desc",
  pageNumber: 1,
  pageSize: 20,
};

type PageMeta = Omit<PaginatedResponse<Transaction>, "items">;

export function Dashboard() {
  const [summary, setSummary] = useState<Summary | null>(null);
  const [transactions, setTransactions] = useState<Transaction[]>([]);
  const [pageMeta, setPageMeta] = useState<PageMeta | null>(null);
  const [loading, setLoading] = useState(true);
  const [summaryLoading, setSummaryLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [toast, setToast] = useState<ToastState | null>(null);
  const [filters, setFilters] = useState<TransactionsFilter>(DEFAULT_FILTERS);

  const fetchSummary = useCallback(async () => {
    setSummaryLoading(true);
    try {
      setSummary(await api.getSummary());
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load summary");
    } finally {
      setSummaryLoading(false);
    }
  }, []);

  const fetchTransactions = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const { items, ...meta } = await api.getTransactions(filters);
      setTransactions(items);
      setPageMeta(meta);
    } catch (err) {
      setTransactions([]);
      setPageMeta(null);
      setError(
        err instanceof Error ? err.message : "Failed to load transactions",
      );
    } finally {
      setLoading(false);
    }
  }, [filters]);

  useEffect(() => {
    fetchSummary();
  }, [fetchSummary]);

  useEffect(() => {
    fetchTransactions();
  }, [fetchTransactions]);

  const handleReview = async (
    id: number,
    action: ReviewAction,
    notes: string,
  ) => {
    try {
      await api.reviewTransaction(id, { action, notes });
      setToast({
        kind: "success",
        message: `Transaction #${id} ${action}ed successfully.`,
      });
      await Promise.all([fetchTransactions(), fetchSummary()]);
    } catch (err) {
      const message =
        err instanceof Error ? err.message : "Failed to submit review";
      setToast({ kind: "error", message });
      throw err;
    }
  };

  const handlePageChange = (pageNumber: number) =>
    setFilters((f) => ({ ...f, pageNumber }));

  return (
    <div className="min-h-screen bg-gray-50">
      <header className="bg-white border-b border-gray-200 px-6 py-4">
        <h1 className="text-2xl font-semibold text-gray-900">
          Transaction Monitoring
        </h1>
      </header>

      <main className="p-6 space-y-6">
        <SummaryBar data={summary} loading={summaryLoading} />

        <Filters
          filters={filters}
          onFiltersChange={setFilters}
          defaults={DEFAULT_FILTERS}
        />

        {error && (
          <div
            role="alert"
            className="px-4 py-3 bg-red-50 border border-red-200 text-red-700 rounded-lg text-sm"
          >
            {error}
          </div>
        )}

        <TransactionTable
          transactions={transactions}
          loading={loading}
          filters={filters}
          onFiltersChange={setFilters}
          onReview={handleReview}
          pageMeta={pageMeta}
          onPageChange={handlePageChange}
        />
      </main>

      <Toast toast={toast} onDismiss={() => setToast(null)} />
    </div>
  );
}
