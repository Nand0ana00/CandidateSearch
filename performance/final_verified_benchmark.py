import os
import csv
import json
import time
import statistics
import urllib.request
import urllib.parse
import urllib.error

from concurrent.futures import ThreadPoolExecutor, as_completed
from datetime import datetime

BASE = "http://localhost:5171/api/candidates/search"

SCENARIOS = {
    "unfiltered": {},
    "name_search": {"name": "Nandana"},
    "gender_filter": {"gender": "Female"},
    "education_filter": {"education": "BTech"},
    "location_filter": {"location": "Kochi"},
    "age_filter": {"minAge": 25, "maxAge": 40},
    "created_date_filter": {
        "createdFrom": "2026-01-01T00:00:00Z"
    },
    "last_login_filter": {
        "lastLoginFrom": "2026-01-01T00:00:00Z"
    },
    "sorting": {"sortBy": "createdAt", "sortOrder": "desc"},
    "pagination": {"page": 2, "pageSize": 50}
}

TENANTS = {
    "Organization One": os.environ["TOKEN1"],
    "Organization Two": os.environ["TOKEN2"]
}

def request(token, params):
    query = urllib.parse.urlencode({
        "page": 1,
        "pageSize": 20,
        **params
    })

    req = urllib.request.Request(
        BASE + "?" + query,
        headers={
            "Authorization": "Bearer " + token,
            "Accept": "application/json"
        }
    )

    start = time.perf_counter()

    try:
        with urllib.request.urlopen(req, timeout=30) as response:
            body = json.loads(response.read())

            return {
                "status": response.status,
                "latency": (time.perf_counter() - start) * 1000,
                "success": response.status == 200,
                "totalCount": body.get("totalCount", -1)
            }

    except urllib.error.HTTPError as e:
        return {
            "status": e.code,
            "latency": (time.perf_counter() - start) * 1000,
            "success": False,
            "totalCount": -1
        }

    except Exception as e:
        return {
            "status": 0,
            "latency": (time.perf_counter() - start) * 1000,
            "success": False,
            "totalCount": -1,
            "error": str(e)
        }

def percentile(values, p):
    return sorted(values)[round((len(values)-1)*p/100)] if values else 0

results = []

for tenant, token in TENANTS.items():

    print(f"\n========== {tenant} ==========")

    for scenario, params in SCENARIOS.items():

        for workers in [1, 5]:

            print(f"{scenario} | concurrency={workers}")

            # Warmup
            for _ in range(2):
                request(token, params)

            start = time.perf_counter()

            with ThreadPoolExecutor(max_workers=workers) as pool:
                futures = [
                    pool.submit(request, token, params)
                    for _ in range(25)
                ]

                responses = [f.result() for f in as_completed(futures)]

            elapsed = time.perf_counter() - start

            successful = [r for r in responses if r["success"]]
            latencies = [r["latency"] for r in successful]

            row = {
                "tenant": tenant,
                "scenario": scenario,
                "concurrency": workers,
                "requests": 25,
                "successful": len(successful),
                "failed": 25-len(successful),
                "total_time_sec": round(elapsed, 3),
                "avg_ms": round(statistics.mean(latencies), 2) if latencies else 0,
                "median_ms": round(statistics.median(latencies), 2) if latencies else 0,
                "p95_ms": round(percentile(latencies, 95), 2),
                "p99_ms": round(percentile(latencies, 99), 2),
                "requests_per_sec": round(len(successful)/elapsed, 2) if elapsed else 0,
                "result_count": successful[0]["totalCount"] if successful else -1
            }

            results.append(row)

            print(
                f"Success: {row['successful']}/25 | "
                f"Average: {row['avg_ms']} ms | "
                f"P95: {row['p95_ms']} ms | "
                f"RPS: {row['requests_per_sec']}"
            )

timestamp = datetime.now().strftime("%Y%m%d_%H%M%S")

output = f"performance/results/final_verified_benchmark_{timestamp}.csv"

with open(output, "w", newline="") as f:
    writer = csv.DictWriter(f, fieldnames=results[0].keys())
    writer.writeheader()
    writer.writerows(results)

total = sum(r["successful"] for r in results)
failed = sum(r["failed"] for r in results)

print("\n========== BENCHMARK SUMMARY ==========")
print("Total requests:", len(results)*25)
print("Successful:", total)
print("Failed:", failed)
print("Results:", output)

if failed:
    print("WARNING: Some requests failed. Investigate before claiming full verification.")
