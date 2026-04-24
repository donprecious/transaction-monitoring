import type {
  Transaction,
  PaginatedResponse,
  Summary,
  TransactionsFilter,
  ReviewRequest,
} from "../types";

// The backend exposes routes under /api and wraps every response — success or
// failure — in Result<T> = { isSuccess, data, message, errors }. VITE_API_URL
// is left unset by default so BASE_URL resolves to the relative "/api" and
// requests go through the Vite dev-server proxy (same-origin, no CORS). Set
// VITE_API_URL to a full origin (e.g. http://localhost:8081) to bypass the
// proxy and hit the API directly.
const API_ORIGIN = (import.meta.env.VITE_API_URL ?? "")
  .trim()
  .replace(/\/+$/, "");
const BASE_URL = `${API_ORIGIN}/api`;

interface ApiError {
  message: string;
  field?: string | null;
}

interface ApiEnvelope<T> {
  isSuccess: boolean;
  data: T | null;
  message: string | null;
  errors: ApiError[];
}

async function fetchJson<T>(url: string, options?: RequestInit): Promise<T> {
  const response = await fetch(url, {
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...options?.headers,
    },
  });

  const envelope = (await response
    .json()
    .catch(() => null)) as ApiEnvelope<T> | null;

  if (!response.ok || !envelope || envelope.isSuccess === false) {
    const detail = envelope?.errors
      ?.map((e) => e.message)
      .filter(Boolean)
      .join("; ");
    const message =
      envelope?.message ||
      detail ||
      response.statusText ||
      `HTTP ${response.status}`;
    throw new Error(message);
  }

  return envelope.data as T;
}

export const api = {
  getTransactions(
    filters: TransactionsFilter = {},
  ): Promise<PaginatedResponse<Transaction>> {
    const params = new URLSearchParams();
    if (filters.status) params.set("status", filters.status);
    if (filters.riskLevel) params.set("riskLevel", filters.riskLevel);
    if (filters.from) params.set("from", filters.from);
    if (filters.to) params.set("to", filters.to);
    if (filters.sortBy) params.set("sortBy", filters.sortBy);
    if (filters.sortDirection)
      params.set("sortDirection", filters.sortDirection);
    if (filters.pageNumber)
      params.set("pageNumber", String(filters.pageNumber));
    if (filters.pageSize) params.set("pageSize", String(filters.pageSize));

    const query = params.toString();
    return fetchJson<PaginatedResponse<Transaction>>(
      `${BASE_URL}/transactions${query ? `?${query}` : ""}`,
    );
  },

  getSummary(): Promise<Summary> {
    return fetchJson<Summary>(`${BASE_URL}/summary`);
  },

  reviewTransaction(id: number, body: ReviewRequest): Promise<void> {
    return fetchJson<void>(`${BASE_URL}/transactions/${id}/review`, {
      method: "POST",
      body: JSON.stringify(body),
    });
  },
};
