import os
import jwt
import requests
import json

BASE_URL = "http://localhost:5171"
ENDPOINT = f"{BASE_URL}/api/candidates/search?page=1&pageSize=5"

tokens = {
    "Tenant 1": os.getenv("TOKEN1"),
    "Tenant 2": os.getenv("TOKEN2")
}

def test_request(label, token):
    response = requests.get(
        ENDPOINT,
        headers={"Authorization": f"Bearer {token}"}
    )

    print(f"{label}: HTTP {response.status_code}")

def tamper_token(token, claim, value):
    parts = token.split(".")
    payload = jwt.decode(
        token,
        options={
            "verify_signature": False,
            "verify_exp": False
        }
    )

    payload[claim] = value

    new_payload = jwt.utils.base64url_encode(
        json.dumps(payload, separators=(",", ":")).encode()
    ).decode()

    return parts[0] + "." + new_payload + "." + parts[2]

for tenant, token in tokens.items():
    if not token:
        print(f"{tenant}: TOKEN MISSING")
        continue

    print(f"\n{tenant}")
    print("-" * 40)

    modified_tenant = tamper_token(
        token, "tenantId",
        "22222222-2222-2222-2222-222222222222"
        if tenant == "Tenant 1"
        else "11111111-1111-1111-1111-111111111111"
    )

    modified_candidate = tamper_token(
        token,
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier",
        "999999"
    )

    test_request("Original token", token)
    test_request("Modified tenant claim", modified_tenant)
    test_request("Modified candidate claim", modified_candidate)

print("\nJWT TAMPERING TEST COMPLETED")
