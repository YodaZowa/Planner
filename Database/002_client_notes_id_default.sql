BEGIN;
SET LOCAL lock_timeout = '5s';

ALTER TABLE planner.client_notes
    ALTER COLUMN id SET DEFAULT nextval('planner.client_notes_id_seq'::regclass);

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'planner' AND table_name = 'client_notes'
          AND column_name = 'modified_by'
          AND column_default IN (
              'nextval(''client_notes_id_seq''::regclass)',
              'nextval(''planner.client_notes_id_seq''::regclass)'
          )
    ) THEN
        ALTER TABLE planner.client_notes ALTER COLUMN modified_by DROP DEFAULT;
    END IF;
END
$$;

ALTER SEQUENCE planner.client_notes_id_seq OWNED BY planner.client_notes.id;

SELECT setval('planner.client_notes_id_seq', greatest(
    coalesce((SELECT max(id)::bigint + 1 FROM planner.client_notes), 1),
    (SELECT last_value + CASE WHEN is_called THEN 1 ELSE 0 END FROM planner.client_notes_id_seq)
), false);

COMMIT;
