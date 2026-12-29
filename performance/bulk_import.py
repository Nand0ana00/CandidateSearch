#!/usr/bin/env python3

import argparse
import csv
import os
import time
import bcrypt
import psycopg2
from psycopg2.extras import execute_values

TENANTS = {
    "tenant1": "11111111-1111-1111-1111-111111111111",
    "tenant2": "22222222-2222-2222-2222-222222222222",
}

def main():

    parser = argparse.ArgumentParser()

    parser.add_argument("--file", required=True)
    parser.add_argument("--tenant", choices=TENANTS, required=True)
    parser.add_argument("--batch-size", type=int, default=1000)
    parser.add_argument("--confirm", action="store_true")

    args = parser.parse_args()

    if args.batch_size < 1:
        parser.error("Batch size must be positive")

    expected_tenant = TENANTS[args.tenant]

    password = os.environ.get("DB_PASSWORD")

    if not password:
        raise SystemExit("Set DB_PASSWORD before running.")

    print("Preparing benchmark import...")

    password_hash = bcrypt.hashpw(
        b"Benchmark@123",
        bcrypt.gensalt(rounds=10)
    ).decode()

    users = []
    candidates = []

    with open(args.file, newline="", encoding="utf-8") as f:

        reader = csv.DictReader(f)

        required = {
            "user_id", "tenant_id", "email",
            "normalized_email", "name", "date_of_birth",
            "gender", "education", "location",
            "user_created_at", "candidate_created_at",
            "last_login_at"
        }

        if not reader.fieldnames or not required.issubset(reader.fieldnames):
            raise SystemExit("CSV columns do not match expected schema.")

        for row in reader:

            if row["tenant_id"] != expected_tenant:
                raise SystemExit("Tenant mismatch detected.")

            users.append((
                row["user_id"],
                row["tenant_id"],
                row["email"],
                row["normalized_email"],
                password_hash,
                row["user_created_at"]
            ))

            candidates.append((
                row["user_id"],
                row["tenant_id"],
                row["name"],
                row["date_of_birth"],
                row["gender"],
                row["education"],
                row["location"],
                row["candidate_created_at"],
                row["last_login_at"]
            ))

    if not users:
        raise SystemExit("CSV contains no records.")

    if len({u[0] for u in users}) != len(users):
        raise SystemExit("Duplicate user IDs detected.")

    if len({u[3] for u in users}) != len(users):
        raise SystemExit("Duplicate normalized emails detected.")

    print(f"Records prepared: {len(users):,}")
    print(f"Tenant: {args.tenant}")

    if not args.confirm:
        print("Dry run only. Add --confirm to import.")
        return

    start = time.perf_counter()

    conn = psycopg2.connect(
        host="localhost",
        port=5432,
        dbname="candidate_search_db",
        user="candidate_app",
        password=password
    )

    try:

        with conn:

            with conn.cursor() as cur:

                cur.execute("""
                    SELECT id FROM tenants WHERE id = %s
                """, (expected_tenant,))

                if cur.fetchone() is None:
                    raise RuntimeError("Tenant does not exist.")

                execute_values(
                    cur,
                    """
                    INSERT INTO users
                    (id, tenant_id, email, normalized_email,
                     password_hash, created_at)
                    VALUES %s
                    """,
                    users,
                    template="(%s,%s,%s,%s,%s,%s)",
                    page_size=args.batch_size
                )

                execute_values(
                    cur,
                    """
                    INSERT INTO candidates
                    (user_id, tenant_id, name, date_of_birth,
                     gender, education, location,
                     created_at, last_login_at)
                    VALUES %s
                    """,
                    candidates,
                    page_size=args.batch_size
                )

        elapsed = time.perf_counter() - start

        print("\nIMPORT SUCCESSFUL")
        print(f"Inserted: {len(users):,}")
        print(f"Time: {elapsed:.2f} seconds")
        print(f"Rate: {len(users)/elapsed:,.2f} records/sec")

    except Exception:
        conn.rollback()
        raise

    finally:
        conn.close()


if __name__ == "__main__":
    main()

