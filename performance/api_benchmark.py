#!/usr/bin/env python3

import os
import csv
import json
import time
import argparse
import statistics
import urllib.request
import urllib.error

from concurrent.futures import ThreadPoolExecutor, as_completed
from datetime import datetime

BASE_URL = "http://localhost:5171/api/candidates/search"

REQUESTS = 100
WARMUP = 5
CONCURRENCY_LEVELS = [1, 5, 10]

RESULT_DIR = "performance/results"


def make_request(token):
    url = f"{BASE_URL}?page=1&pageSize=20"

    req = urllib.request.Request(
        url,
        headers={
            "Authorization": f"Bearer {token}",
            "Accept": "application/json"
        }
    )

    start = time.perf_counter()

    try:
        with urllib.request.urlopen(req, timeout=15) as response:
            body = response.read()
            elapsed = (time.perf_counter() - start) * 1000

            data = json.loads(body)

            return {
                "status": response.status,
                "latency": elapsed,
                "success": response.status == 200,
                "totalCount": data.get("totalCount", 0)
            }

    except Exception as e:
        elapsed = (time.perf_counter() - start) * 1000

        return {
            "status": 0,
            "latency": elapsed,
            "success": False,
            "error": str(e)
        }


def percentile(values, p):
    sorted_values = sorted(values)

    if not sorted_values:
        return 0

    index = round((p / 100) * (len(sorted_values) - 1))

    return sorted_values[index]


def run_benchmark(tenant, token, workers):

    print(f"\nTesting {tenant} | Concurrency: {workers}")

    # Warmup requests
    for _ in range(WARMUP):
        make_request(token)

    results = []

    start = time.perf_counter()

    with ThreadPoolExecutor(max_workers=workers) as executor:

        futures = [
            executor.submit(make_request, token)
            for _ in range(REQUESTS)
        ]

        for future in as_completed(futures):
            results.append(future.result())

    total_time = time.perf_counter() - start

    latencies = [
        r["latency"] for r in results
        if r["success"]
    ]

    successful = len(latencies)
    failed = REQUESTS - successful

    if latencies:

        avg = statistics.mean(latencies)
        minimum = min(latencies)
        maximum = max(latencies)
        median = statistics.median(latencies)

        p95 = percentile(latencies, 95)
        p99 = percentile(latencies, 99)

    else:
        avg = minimum = maximum = median = p95 = p99 = 0

    rps = successful / total_time if total_time else 0

    summary = {
        "tenant": tenant,
        "concurrency": workers,
        "requests": REQUESTS,
        "successful": successful,
        "failed": failed,
        "total_time_sec": round(total_time, 3),
        "avg_ms": round(avg, 2),
        "min_ms": round(minimum, 2),
        "max_ms": round(maximum, 2),
        "median_ms": round(median, 2),
        "p95_ms": round(p95, 2),
        "p99_ms": round(p99, 2),
        "requests_per_sec": round(rps, 2)
    }

    print("-" * 45)
    print(f"Successful requests : {successful}")
    print(f"Failed requests     : {failed}")
    print(f"Total time          : {total_time:.3f} sec")
    print(f"Average latency     : {avg:.2f} ms")
    print(f"Minimum latency     : {minimum:.2f} ms")
    print(f"Maximum latency     : {maximum:.2f} ms")
    print(f"Median latency      : {median:.2f} ms")
    print(f"P95 latency         : {p95:.2f} ms")
    print(f"P99 latency         : {p99:.2f} ms")
    print(f"Throughput          : {rps:.2f} req/sec")
    print("-" * 45)

    return summary


def main():

    parser = argparse.ArgumentParser()

    parser.add_argument(
        "--tenant1",
        action="store_true",
        help="Benchmark Tenant 1"
    )

    parser.add_argument(
        "--tenant2",
        action="store_true",
        help="Benchmark Tenant 2"
    )

    args = parser.parse_args()

    if not args.tenant1 and not args.tenant2:
        args.tenant1 = True
        args.tenant2 = True

    tenants = []

    if args.tenant1:
        tenants.append(("Tenant 1", os.getenv("TOKEN1")))

    if args.tenant2:
        tenants.append(("Tenant 2", os.getenv("TOKEN2")))

    for tenant, token in tenants:
        if not token:
            parser.error(
                f"Missing authentication token for {tenant}. "
                "Set TOKEN1 or TOKEN2."
            )

    os.makedirs(RESULT_DIR, exist_ok=True)

    all_results = []

    print("=" * 55)
    print("CANDIDATE SEARCH API PERFORMANCE BENCHMARK")
    print("=" * 55)

    print(f"Requests per test: {REQUESTS}")
    print(f"Warmup requests: {WARMUP}")
    print(f"Concurrency levels: {CONCURRENCY_LEVELS}")

    benchmark_start = time.perf_counter()

    for tenant, token in tenants:

        for workers in CONCURRENCY_LEVELS:

            result = run_benchmark(
                tenant,
                token,
                workers
            )

            all_results.append(result)

    total_elapsed = time.perf_counter() - benchmark_start

    timestamp = datetime.now().strftime("%Y%m%d_%H%M%S")

    output_file = os.path.join(
        RESULT_DIR,
        f"api_benchmark_{timestamp}.csv"
    )

    with open(output_file, "w", newline="") as f:

        writer = csv.DictWriter(
            f,
            fieldnames=all_results[0].keys()
        )

        writer.writeheader()
        writer.writerows(all_results)

    print("\n" + "=" * 55)
    print("BENCHMARK COMPLETED")
    print("=" * 55)

    print(f"Total benchmark time: {total_elapsed:.2f} sec")
    print(f"Results saved to: {output_file}")


if __name__ == "__main__":
    main()
