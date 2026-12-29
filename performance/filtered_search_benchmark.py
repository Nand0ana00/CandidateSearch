import os
import csv
import json
import time
import statistics
import urllib.request
import urllib.error
import urllib.parse

from concurrent.futures import ThreadPoolExecutor, as_completed
from datetime import datetime

BASE_URL = "http://localhost:5171/api/candidates/search"

REQUESTS = 50
WARMUP = 3
CONCURRENCY_LEVELS = [1, 5]

RESULT_DIR = "performance/results"

# Search scenarios
SCENARIOS = {
    "unfiltered": {},

    "name_search": {
        "name": "Nandana"
    },

    "gender_filter": {
        "gender": "Female"
    },

    "education_filter": {
        "education": "BTech"
    },

    "location_filter": {
        "location": "Kochi"
    },

    "age_filter": {
        "minAge": 25,
        "maxAge": 40
    },

    "created_date_filter": {
        "createdFrom": "2026-12-25T00:00:00Z"
    },

    "last_login_filter": {
        "lastLoginFrom": "2026-01-01T00:00:00Z"
    },

    "name_sorting": {
        "sortBy": "name",
        "sortOrder": "asc"
    },

    "pagination": {
        "page": 2,
        "pageSize": 50
    }
}


def make_request(token, params):

    query = urllib.parse.urlencode(params)

    url = f"{BASE_URL}?{query}"

    request = urllib.request.Request(
        url,
        headers={
            "Authorization": f"Bearer {token}",
            "Accept": "application/json"
        }
    )

    start = time.perf_counter()

    try:
        with urllib.request.urlopen(
            request, timeout=15
        ) as response:

            body = response.read()

            latency = (
                time.perf_counter() - start
            ) * 1000

            data = json.loads(body)

            return {
                "success": response.status == 200,
                "status": response.status,
                "latency": latency,
                "totalCount": data.get("totalCount", 0)
            }

    except urllib.error.HTTPError as e:

        return {
            "success": False,
            "status": e.code,
            "latency": (
                time.perf_counter() - start
            ) * 1000,
            "error": str(e)
        }

    except Exception as e:

        return {
            "success": False,
            "status": 0,
            "latency": (
                time.perf_counter() - start
            ) * 1000,
            "error": str(e)
        }


def percentile(values, p):

    values = sorted(values)

    if not values:
        return 0

    index = round(
        (p / 100) * (len(values) - 1)
    )

    return values[index]


def benchmark(tenant, token, scenario, params, workers):

    params = {
        "page": 1,
        "pageSize": 20,
        **params
    }

    print(
        f"\n{tenant} | {scenario} | "
        f"Concurrency: {workers}"
    )

    # Warmup
    for _ in range(WARMUP):
        make_request(token, params)

    results = []

    start = time.perf_counter()

    with ThreadPoolExecutor(
        max_workers=workers
    ) as executor:

        futures = [
            executor.submit(
                make_request,
                token,
                params
            )
            for _ in range(REQUESTS)
        ]

        for future in as_completed(futures):
            results.append(future.result())

    total_time = time.perf_counter() - start

    successful = [
        r for r in results if r["success"]
    ]

    failed = REQUESTS - len(successful)

    latencies = [
        r["latency"] for r in successful
    ]

    if latencies:

        avg = statistics.mean(latencies)
        minimum = min(latencies)
        maximum = max(latencies)
        median = statistics.median(latencies)

        p95 = percentile(latencies, 95)
        p99 = percentile(latencies, 99)

    else:
        avg = minimum = maximum = 0
        median = p95 = p99 = 0

    rps = (
        len(successful) / total_time
        if total_time else 0
    )

    counts = {
        r["totalCount"] for r in successful
    }

    result = {
        "tenant": tenant,
        "scenario": scenario,
        "concurrency": workers,
        "requests": REQUESTS,
        "successful": len(successful),
        "failed": failed,
        "total_time_sec": round(total_time, 3),
        "avg_ms": round(avg, 2),
        "min_ms": round(minimum, 2),
        "max_ms": round(maximum, 2),
        "median_ms": round(median, 2),
        "p95_ms": round(p95, 2),
        "p99_ms": round(p99, 2),
        "requests_per_sec": round(rps, 2),
        "result_count": (
            next(iter(counts))
            if len(counts) == 1 else -1
        )
    }

    print("-" * 45)
    print(f"Successful : {len(successful)}")
    print(f"Failed     : {failed}")
    print(f"Avg latency: {avg:.2f} ms")
    print(f"P95        : {p95:.2f} ms")
    print(f"P99        : {p99:.2f} ms")
    print(f"Throughput : {rps:.2f} RPS")
    print(f"Results    : {result['result_count']}")
    print("-" * 45)

    return result


def main():

    tokens = {
        "Tenant 1": os.getenv("TOKEN1"),
        "Tenant 2": os.getenv("TOKEN2")
    }

    for tenant, token in tokens.items():

        if not token:
            raise SystemExit(
                f"Missing token for {tenant}"
            )

    os.makedirs(RESULT_DIR, exist_ok=True)

    all_results = []

    print("=" * 60)
    print("FILTERED SEARCH PERFORMANCE BENCHMARK")
    print("=" * 60)

    print("Scenarios:", len(SCENARIOS))
    print("Requests per scenario:", REQUESTS)
    print("Concurrency:", CONCURRENCY_LEVELS)

    start = time.perf_counter()

    for tenant, token in tokens.items():

        for scenario, params in SCENARIOS.items():

            for workers in CONCURRENCY_LEVELS:

                result = benchmark(
                    tenant,
                    token,
                    scenario,
                    params,
                    workers
                )

                all_results.append(result)

    elapsed = time.perf_counter() - start

    timestamp = datetime.now().strftime(
        "%Y%m%d_%H%M%S"
    )

    output = os.path.join(
        RESULT_DIR,
        f"filtered_benchmark_{timestamp}.csv"
    )

    with open(
        output, "w", newline="", encoding="utf-8"
    ) as file:

        writer = csv.DictWriter(
            file,
            fieldnames=all_results[0].keys()
        )

        writer.writeheader()
        writer.writerows(all_results)

    print("\n" + "=" * 60)
    print("FILTERED BENCHMARK COMPLETED")
    print("=" * 60)

    print("Total scenarios:", len(all_results))
    print("Total measured requests:", len(all_results) * REQUESTS)
    print(f"Total execution time: {elapsed:.2f} seconds")
    print("Results saved:", output)


if __name__ == "__main__":
    main()
