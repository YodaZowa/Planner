BEGIN;
SET LOCAL lock_timeout = '5s';

ALTER TABLE planner.task_item
    ADD COLUMN IF NOT EXISTS is_client_deploy boolean NOT NULL DEFAULT false,
    ADD COLUMN IF NOT EXISTS completed_at timestamp with time zone;

CREATE UNIQUE INDEX IF NOT EXISTS task_item_one_client_deploy
    ON planner.task_item (id_task)
    WHERE is_client_deploy AND is_active = 1;

COMMIT;
