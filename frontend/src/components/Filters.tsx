import type {
  TransactionsFilter,
  TransactionStatus,
  RiskLevel,
} from "../types";

interface FiltersProps {
  filters: TransactionsFilter;
  onFiltersChange: (filters: TransactionsFilter) => void;
  defaults?: TransactionsFilter;
}

const STATUSES: TransactionStatus[] = ["PENDING", "SETTLED", "FAILED"];
const RISK_LEVELS: (RiskLevel | "NULL")[] = [
  "CRITICAL",
  "HIGH",
  "MEDIUM",
  "LOW",
  "NULL",
];
const SORT_OPTIONS = [
  { value: "createdAt", label: "Date" },
  { value: "amount", label: "Amount" },
  { value: "walletName", label: "Wallet Name" },
  { value: "status", label: "Status" },
  { value: "riskLevel", label: "Risk Level" },
];

export function Filters({ filters, onFiltersChange, defaults }: FiltersProps) {
  const handleChange = (key: keyof TransactionsFilter, value: string) => {
    onFiltersChange({
      ...filters,
      [key]: value || undefined,
      pageNumber: 1,
    });
  };

  const handleClear = () => onFiltersChange({ ...(defaults ?? {}) });

  return (
    <div className="flex flex-wrap gap-3 p-4 bg-white border border-gray-200 rounded-lg">
      <div>
        <label className="block text-xs text-gray-500 mb-1">Status</label>
        <select
          value={filters.status || ""}
          onChange={(e) => handleChange("status", e.target.value)}
          className="px-2 py-1 border border-gray-300 rounded text-sm"
        >
          <option value="">All</option>
          {STATUSES.map((s) => (
            <option key={s} value={s}>
              {s}
            </option>
          ))}
        </select>
      </div>

      <div>
        <label className="block text-xs text-gray-500 mb-1">Risk Level</label>
        <select
          value={filters.riskLevel || ""}
          onChange={(e) => handleChange("riskLevel", e.target.value)}
          className="px-2 py-1 border border-gray-300 rounded text-sm"
        >
          <option value="">All</option>
          {RISK_LEVELS.map((r) => (
            <option key={r} value={r}>
              {r === "NULL" ? "Unclassified" : r}
            </option>
          ))}
        </select>
      </div>

      <div>
        <label className="block text-xs text-gray-500 mb-1">From</label>
        <input
          type="date"
          value={filters.from || ""}
          onChange={(e) => handleChange("from", e.target.value)}
          className="px-2 py-1 border border-gray-300 rounded text-sm"
        />
      </div>

      <div>
        <label className="block text-xs text-gray-500 mb-1">To</label>
        <input
          type="date"
          value={filters.to || ""}
          onChange={(e) => handleChange("to", e.target.value)}
          className="px-2 py-1 border border-gray-300 rounded text-sm"
        />
      </div>

      <div>
        <label className="block text-xs text-gray-500 mb-1">Sort By</label>
        <select
          value={filters.sortBy || "createdAt"}
          onChange={(e) => handleChange("sortBy", e.target.value)}
          className="px-2 py-1 border border-gray-300 rounded text-sm"
        >
          {SORT_OPTIONS.map((o) => (
            <option key={o.value} value={o.value}>
              {o.label}
            </option>
          ))}
        </select>
      </div>

      <div>
        <label className="block text-xs text-gray-500 mb-1">Direction</label>
        <select
          value={filters.sortDirection || "desc"}
          onChange={(e) => handleChange("sortDirection", e.target.value)}
          className="px-2 py-1 border border-gray-300 rounded text-sm"
        >
          <option value="desc">Desc</option>
          <option value="asc">Asc</option>
        </select>
      </div>

      <div className="self-end">
        <button
          onClick={handleClear}
          className="px-3 py-1 text-sm text-gray-600 border border-gray-300 rounded hover:bg-gray-50"
        >
          Clear
        </button>
      </div>
    </div>
  );
}
