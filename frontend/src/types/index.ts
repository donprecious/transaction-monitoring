export interface Transaction {
  id: number;
  walletId: string;
  walletName: string;
  amount: number;
  currency: string;
  transactionType: string;
  status: TransactionStatus;
  riskLevel: RiskLevel | null;
  createdAt: string;
  reviewedAt: string | null;
  reviewAction: ReviewAction | null;
  reviewNotes: string | null;
}

export type TransactionStatus = 'PENDING' | 'SETTLED' | 'FAILED';

export type RiskLevel = 'LOW' | 'MEDIUM' | 'HIGH' | 'CRITICAL';

export type ReviewAction = 'approve' | 'flag' | 'dismiss';

export interface PaginatedResponse<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface Summary {
  totalCount: number;
  totalAmount: number;
  byRiskLevel: Record<string, number>;
  byStatus: Record<string, number>;
}

export interface TransactionsFilter {
  status?: TransactionStatus;
  riskLevel?: RiskLevel | 'NULL';
  from?: string;
  to?: string;
  sortBy?: string;
  sortDirection?: 'asc' | 'desc';
  pageNumber?: number;
  pageSize?: number;
}

export interface ReviewRequest {
  action: ReviewAction;
  notes?: string;
}