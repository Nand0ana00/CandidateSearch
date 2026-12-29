import os
import jwt
import requests
from datetime import datetime, timedelta, timezone

BASE_URL = "http://localhost:5171"
ENDPOINT = f"{BASE_URL}/api/candidates/search?page=1&pageSize=5"

token = os.getenv("TOKEN1")

if not token:
    raise SystemExit("TOKEN1 missing")

key = input("JWT signing key (from development configuration): ")

claims = jwt.decode(
    token,
    options={
        "verify_signature": False,
        "verify_exp": False
    }
)

expired_token = jwt.encode(
    {
        **claims,
        "exp": datetime.now(timezone.utc) - timedelta(minutes=5)
    },
    key,
    algorithm="HS256"
)

response = requests.get(
    ENDPOINT,
    headers={"Authorization": f"Bearer {expired_token}"}
)

print("Expired token HTTP status:", response.status_code)
print("Result:", "PASS" if response.status_code == 401 else "FAIL")
