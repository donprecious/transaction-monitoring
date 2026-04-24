-- Baseline schema + demo dataset for the transactions table.
--
-- Shipped as an embedded resource in the Infrastructure assembly and executed by
-- ApplicationDbContextInitialiser on first startup when the table is empty. Every
-- statement is idempotent (IF NOT EXISTS) so the file is also safe to run by hand
-- in psql against a partially-initialised database.

CREATE TABLE IF NOT EXISTS transactions (
    id              SERIAL PRIMARY KEY,
    wallet_id       TEXT NOT NULL,
    wallet_name     TEXT NOT NULL,
    amount          NUMERIC(15,2) NOT NULL,
    currency        TEXT NOT NULL DEFAULT 'NGN',
    transaction_type TEXT NOT NULL,
    status          TEXT NOT NULL,
    risk_level      TEXT,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT now(),
    reviewed_at     TIMESTAMPTZ,
    review_action   TEXT,
    review_notes    TEXT
);

CREATE INDEX IF NOT EXISTS idx_transactions_wallet  ON transactions (wallet_id);
CREATE INDEX IF NOT EXISTS idx_transactions_risk    ON transactions (risk_level);
CREATE INDEX IF NOT EXISTS idx_transactions_created ON transactions (created_at);

INSERT INTO transactions (wallet_id, wallet_name, amount, transaction_type, status, risk_level, created_at) VALUES
('8161433238', 'EBODU MATHEW',       250000.00, 'Outward_Transfer', 'SETTLED', 'HIGH',     '2026-04-19 08:59:14+00'),
('8161433238', 'EBODU MATHEW',       224000.00, 'Outward_Transfer', 'SETTLED', 'HIGH',     '2026-04-19 08:00:29+00'),
('8161433238', 'EBODU MATHEW',        50000.00, 'Outward_Transfer', 'SETTLED', 'MEDIUM',   '2026-04-19 06:46:46+00'),
('8161433238', 'EBODU MATHEW',        50000.00, 'Outward_Transfer', 'FAILED',  NULL,       '2026-04-19 10:33:24+00'),
('8161433238', 'EBODU MATHEW',       250000.00, 'Outward_Transfer', 'PENDING', NULL,       '2026-04-19 10:22:45+00'),
('7043779635', 'Bright Stores',       15000.00, 'AirtimeTopup',     'SETTLED', NULL,       '2026-04-19 05:28:41+00'),
('7043779635', 'Bright Stores',       15000.00, 'AirtimeTopup',     'SETTLED', NULL,       '2026-04-19 11:15:00+00'),
('7043779635', 'Bright Stores',       20000.00, 'Outward_Transfer', 'SETTLED', NULL,       '2026-04-19 14:30:00+00'),
('7043779635', 'Bright Stores',       18000.00, 'AirtimeTopup',     'SETTLED', NULL,       '2026-04-19 16:45:00+00'),
('8032679331', 'Kareem Mobile',       85000.00, 'Outward_Transfer', 'SETTLED', NULL,       '2026-04-18 05:46:29+00'),
('8032679331', 'Kareem Mobile',       12000.00, 'AirtimeTopup',     'SETTLED', NULL,       '2026-04-18 09:10:00+00'),
('8109071687', 'Anu Ventures',        45000.00, 'Outward_Transfer', 'FAILED',  NULL,       '2026-04-18 05:55:45+00'),
('8109071687', 'Anu Ventures',        45000.00, 'Outward_Transfer', 'FAILED',  NULL,       '2026-04-18 05:58:14+00'),
('8109071687', 'Anu Ventures',        45000.00, 'Outward_Transfer', 'SETTLED', NULL,       '2026-04-18 06:02:00+00'),
('8028557607', 'Stanley Adams',      750000.00, 'Outward_Transfer', 'SETTLED', 'CRITICAL', '2026-04-18 16:14:50+00'),
('8028557607', 'Stanley Adams',       30000.00, 'BillPayment',      'SETTLED', NULL,       '2026-04-18 16:30:00+00'),
('8065056931', 'Evelyn Agagbe',       22000.00, 'AirtimeTopup',     'SETTLED', NULL,       '2026-04-18 02:18:35+00'),
('8094887674', 'Tayebo Solutions',   120000.00, 'Outward_Transfer', 'SETTLED', NULL,       '2026-04-18 15:16:07+00'),
('8094887674', 'Tayebo Solutions',    95000.00, 'Outward_Transfer', 'PENDING', NULL,       '2026-04-18 15:20:00+00'),
('8166154204', 'Malgwi Integrated', 1200000.00, 'Outward_Transfer', 'SETTLED', NULL,       '2026-04-18 16:12:11+00'),
('8166154204', 'Malgwi Integrated',   50000.00, 'BillPayment',      'SETTLED', NULL,       '2026-04-18 16:20:00+00'),
('9035894210', 'Osomhe Aleogho',      35000.00, 'Inward_Transfer',  'SETTLED', NULL,       '2026-04-17 12:00:00+00'),
('9035894210', 'Osomhe Aleogho',      42000.00, 'Outward_Transfer', 'SETTLED', NULL,       '2026-04-17 14:30:00+00'),
('8082432519', 'Danraul Venture',     98000.00, 'Outward_Transfer', 'SETTLED', NULL,       '2026-04-17 09:00:00+00'),
('8082432519', 'Danraul Venture',     98000.00, 'Outward_Transfer', 'SETTLED', NULL,       '2026-04-17 09:15:00+00'),
('8082432519', 'Danraul Venture',     98000.00, 'Outward_Transfer', 'SETTLED', NULL,       '2026-04-17 09:30:00+00'),
('8082432519', 'Danraul Venture',    102000.00, 'Outward_Transfer', 'SETTLED', NULL,       '2026-04-17 09:45:00+00');
