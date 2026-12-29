#!/usr/bin/env python3

import argparse
import csv
import random
import uuid
from datetime import date, datetime, timedelta, timezone
from pathlib import Path

TENANTS = {
    "tenant1": "11111111-1111-1111-1111-111111111111",
    "tenant2": "22222222-2222-2222-2222-222222222222",
}

FIRST_NAMES = [
    "Arun", "Rahul", "Nandana", "Anjali", "Akhil",
    "Meera", "Vishnu", "Neha", "Adarsh", "Diya",
    "Kiran", "Sneha", "Aparna", "Rohit", "Amal"
]

LAST_NAMES = [
    "Kumar", "Menon", "Nair", "Varma", "Pillai",
    "Thomas", "Joseph", "Das", "Reddy", "Sharma"
]

EDUCATION = [
    "BTech", "MTech", "MBA", "BSc", "MSc",
    "BCA", "MCA", "BCom", "BA", "Diploma"
]

LOCATIONS = [
    "Kochi", "Thiruvananthapuram", "Kozhikode",
    "Palakkad", "Thrissur", "Bengaluru",
    "Chennai", "Hyderabad", "Mumbai", "Delhi"
]

GENDERS = ["Male", "Female", "Other"]


def random_date_of_birth():
    today = date.today()

    min_date = today - timedelta(days=55 * 365)
    max_date = today - timedelta(days=18 * 365)

    days = (max_date - min_date).days

    return min_date + timedelta(days=random.randint(0, days))


def generate_candidates(count, tenant_name, output_dir, seed, start_index):

    random.seed(seed)

    tenant_id = TENANTS[tenant_name]

    output_dir = Path(output_dir)
    output_dir.mkdir(parents=True, exist_ok=True)

    filename = output_dir / f"{tenant_name}_{count}_from_{start_index}.csv"

    if filename.exists():
        raise SystemExit(f"Refusing to overwrite {filename}")

    now = datetime.now(timezone.utc)

    with open(filename, "w", newline="", encoding="utf-8") as file:

        writer = csv.writer(file)

        writer.writerow([
            "user_id",
            "tenant_id",
            "email",
            "normalized_email",
            "password_hash",
            "name",
            "date_of_birth",
            "gender",
            "education",
            "location",
            "user_created_at",
            "candidate_created_at",
            "last_login_at"
        ])

        for i in range(start_index, start_index + count):

            user_id = str(uuid.uuid4())

            email = f"{tenant_name}_{i}@benchmark.example"

            name = (
                f"{random.choice(FIRST_NAMES)} "
                f"{random.choice(LAST_NAMES)}"
            )

            dob = random_date_of_birth()

            created_at = now - timedelta(
                days=random.randint(0, 1500)
            )

            last_login = (
                now - timedelta(
                    days=random.randint(0, 365)
                )
            )

            writer.writerow([
                user_id,
                tenant_id,
                email,
                email.upper(),
                "BENCHMARK_HASH_PLACEHOLDER",
                name,
                dob.isoformat(),
                random.choice(GENDERS),
                random.choice(EDUCATION),
                random.choice(LOCATIONS),
                created_at.isoformat(),
                created_at.isoformat(),
                last_login.isoformat()
            ])

    print(f"Generated {count:,} records")
    print(f"Tenant: {tenant_name}")
    print(f"File: {filename}")
    print(f"Size: {filename.stat().st_size / (1024 * 1024):.2f} MB")


if __name__ == "__main__":

    parser = argparse.ArgumentParser(
        description="Generate synthetic candidate benchmark data"
    )

    parser.add_argument(
        "--count",
        type=int,
        default=10000
    )

    parser.add_argument(
        "--tenant",
        choices=TENANTS.keys(),
        required=True
    )

    parser.add_argument(
        "--output",
        default="performance/results"
    )

    parser.add_argument(
        "--start-index",
        type=int,
        default=0
    )

    parser.add_argument(
        "--seed",
        type=int,
        default=42
    )

    args = parser.parse_args()

    if args.count <= 0 or args.start_index < 0:
        parser.error("Count must be positive")

    generate_candidates(
        args.count,
        args.tenant,
        args.output,
        args.seed,
        args.start_index
    )
