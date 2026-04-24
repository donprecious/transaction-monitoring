import type { Summary as SummaryType } from '../types';

interface SummaryBarProps {
  data: SummaryType | null;
  loading: boolean;
}

export function SummaryBar({ data, loading }: SummaryBarProps) {
  if (loading) {
    return (
      <div className="flex gap-4 p-4 bg-white border border-gray-200 rounded-lg animate-pulse">
        <div className="h-16 bg-gray-200 rounded flex-1" />
        <div className="h-16 bg-gray-200 rounded flex-1" />
        <div className="h-16 bg-gray-200 rounded flex-1" />
      </div>
    );
  }

  if (!data) return null;

  const formatAmount = (amount: number) =>
    new Intl.NumberFormat('en-NG', { style: 'currency', currency: 'NGN' }).format(amount);

  const riskColors: Record<string, string> = {
    CRITICAL: 'bg-red-100 text-red-700 border-red-200',
    HIGH: 'bg-orange-100 text-orange-700 border-orange-200',
    MEDIUM: 'bg-yellow-100 text-yellow-700 border-yellow-200',
    LOW: 'bg-green-100 text-green-700 border-green-200',
    UNCLASSIFIED: 'bg-gray-100 text-gray-600 border-gray-200',
  };

  return (
    <div className="p-4 bg-white border border-gray-200 rounded-lg">
      <div className="flex flex-wrap gap-4">
        <div className="flex-1 min-w-[200px]">
          <p className="text-sm text-gray-500">Total Transactions</p>
          <p className="text-2xl font-semibold text-gray-900">{data.totalCount.toLocaleString()}</p>
        </div>
        <div className="flex-1 min-w-[200px]">
          <p className="text-sm text-gray-500">Total Amount</p>
          <p className="text-2xl font-semibold text-gray-900">{formatAmount(data.totalAmount)}</p>
        </div>
        <div className="flex-1 min-w-[200px]">
          <p className="text-sm text-gray-500 mb-2">By Risk Level</p>
          <div className="flex flex-wrap gap-2">
            {['CRITICAL', 'HIGH', 'MEDIUM', 'LOW', 'UNCLASSIFIED'].map((level) => (
              <span
                key={level}
                className={`px-2 py-1 text-sm rounded border ${riskColors[level]}`}
              >
                {level}: {data.byRiskLevel[level] || 0}
              </span>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}