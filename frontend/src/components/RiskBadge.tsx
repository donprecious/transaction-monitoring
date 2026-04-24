import type { RiskLevel } from '../types';

interface RiskBadgeProps {
  level: RiskLevel | null;
}

export function RiskBadge({ level }: RiskBadgeProps) {
  if (!level) {
    return <span className="px-2 py-1 text-xs rounded bg-gray-100 text-gray-500">UNCLASSIFIED</span>;
  }

  const styles: Record<RiskLevel, string> = {
    CRITICAL: 'bg-red-100 text-red-700 border-red-300',
    HIGH: 'bg-orange-100 text-orange-700 border-orange-300',
    MEDIUM: 'bg-yellow-100 text-yellow-700 border-yellow-300',
    LOW: 'bg-green-100 text-green-700 border-green-300',
  };

  return (
    <span className={`px-2 py-1 text-xs rounded border ${styles[level]}`}>
      {level}
    </span>
  );
}